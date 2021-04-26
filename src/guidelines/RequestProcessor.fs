namespace Guidelines

open Guidelines.Questions

module RequestProcessor =
    
    open Types
    open UserUpdater
    open QuestionGenerator
    open QuestionResponder
    open Firestore
    open FlowTypes
    
    type RequestProcessorMessages =
        | RetrieveNextSimpleQuestion of User * AsyncReplyChannel<Result<NextQuestionPayload,string>>
        | PostAnsweredSimpleQuestion of User * QuestionStore * AsyncReplyChannel<Result<User, string>>
        | KillRequestProcessor
    
    type RequestProcessor(userConnector, questionConnector) =
        let userConnector:UserConnector = userConnector
        let questionConnector:QuestionsConnector = questionConnector
        let questionResponder:QuestionResponder = QuestionResponder()
        
        let agent = MailboxProcessor<RequestProcessorMessages>.Start(fun inbox ->
            
            let rec loop () = async {
                let! msg = inbox.Receive()
                match msg with                  
                | RetrieveNextSimpleQuestion (userState, channel) ->
                    // Retrieve Next Question
                    let nextQuestionStoreContextOption = getNextQuestionStoreContext userState userState.LastProcessedGuidelineId
                    match nextQuestionStoreContextOption with
                    (* 1. New Question Exists *)
                    | Some questionStoreContext ->
                        // Return QuestionStore and User
                        channel.Reply (Success({NextQuestionStore = Some(questionStoreContext.NextQuestionStore); UserState = Some(userState) }))                        
                        return! loop()
                    (* 1. No New Question *)
                    | None ->
                        printf "Roadmap Completed for user:  %s" userState.Id
                        // Update User Locally
                        let updatedUser = {userState with RoadmapStatus = Complete}
                        // Save Updated User
                        let writtenUser = userConnector.saveUser updatedUser
                        // Return User
                        channel.Reply (Success({ NextQuestionStore = None; UserState = Some(writtenUser) }))
                        return! loop()
                    
                | PostAnsweredSimpleQuestion (userState, newQuestionStore, channel) ->
                    // Update User Locally
                    let updatedUser = updateUserFromAnswer userState userState.QuestionsStore newQuestionStore
                    // Save Updated User
                    let writtenUser = userConnector.saveUser updatedUser
                    channel.Reply (Success(writtenUser))         
                    return! loop()
                    
                | KillRequestProcessor -> return () 
            }
            loop()
        )

        member this.ReadUser userId =
            userConnector.readUser userId
        
        member private this.tryAnswerQuestion (userState:User) (nextQuestionPayloadOptionResult:Result<NextQuestionPayload,string>): Result<NextQuestionPayload,string> =
            match nextQuestionPayloadOptionResult with
            | Success nextQuestionPayloadOption ->
                match nextQuestionPayloadOption.NextQuestionStore with
                | Some nextQuestionStore ->
                    match nextQuestionStore.Question.QuestionType with
                    | QuestionType.AutoSolve ->
                        // Question is AutoSolve
                        let answer = questionResponder.respondToQuestion userState nextQuestionStore
                        let writtenUserOption = this.PostAnsweredSimpleQuestion (userState, answer)
                        match writtenUserOption with
                        | Success writtenUser -> 
                            this.NextSimpleQuestion writtenUser
                        | Failure f -> failwith f
                    | _ -> 
                        // Question is Other. Return QuestionStore and User
                        Success({NextQuestionStore = Some(nextQuestionStore); UserState = Some(userState) })
                | None -> nextQuestionPayloadOptionResult
            | Failure f -> failwith f
            
        member this.NextSimpleQuestion (userId:UserId):Result<NextQuestionPayload , string>=
            (* Retrieve User *)
            let userResult = userConnector.readUser userId
            match userResult with
            (* Continue Only If User Exists *)
            | Success userState ->
                let nextQuestionPayloadOptionResult = agent.PostAndReply (fun channel -> RetrieveNextSimpleQuestion(userState, channel))
                this.tryAnswerQuestion userState nextQuestionPayloadOptionResult
            (* Retrieve User Failure *)
            | Failure f ->
                printf "Failure: %s" f
                Failure(sprintf "Failed to retrieve user with Id: %s" userId)
                
        member this.NextSimpleQuestion (userState:User):Result<NextQuestionPayload , string>=
            let nextQuestionOptionResult = agent.PostAndReply (fun channel -> RetrieveNextSimpleQuestion(userState, channel))
            this.tryAnswerQuestion userState nextQuestionOptionResult

        member this.PostAnsweredSimpleQuestion (userId:UserId, newQuestionStore:QuestionStore):Result<User, string> =
            (* Retrieve User *)
            let userResult = userConnector.readUser userId
            match userResult with
            (* Continue Only If User Exists *)
            | Success userState ->
                agent.PostAndReply (fun channel -> PostAnsweredSimpleQuestion(userState, newQuestionStore, channel))
            (* Retrieve User Failure *)
            | Failure f ->
                printf "Failure: %s" f
                Failure(sprintf "Failed to retrieve user with Id: %s" userId)
                
        member this.PostAnsweredSimpleQuestion (userState:User, newQuestionStore:QuestionStore):Result<User, string> =
            agent.PostAndReply (fun channel -> PostAnsweredSimpleQuestion(userState, newQuestionStore, channel))    
        
        member this.Kill() = agent.Post KillRequestProcessor

    type ProcessorPool(factorySize: int) =

        let mutable lastServed = -1
        
        let firestoreConnector = FirestoreConnector()
        
        member private this.factoryPool = [ for _ in 0 .. factorySize -> RequestProcessor(UserConnector(firestoreConnector), QuestionsConnector(firestoreConnector))]    
        
        member this.getWorker =
            lastServed <- lastServed + 1
            let nextIndex = lastServed % factorySize
            
            this.factoryPool.[nextIndex]