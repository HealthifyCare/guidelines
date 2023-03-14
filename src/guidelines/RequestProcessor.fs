namespace Guidelines

open System
open Guidelines.Questions
open Logger

module RequestProcessor =
    
    open Types
    open UserUpdater
    open QuestionGenerator
    open QuestionResponder
    open Firestore
    open FlowTypes
    open RoadmapGenerator
    open UserDataExtender
    
    type RequestProcessorMessages =
        | RetrieveNextSimpleQuestion of User * AsyncReplyChannel<Result<NextQuestionPayload,string>>
        | PostAnsweredSimpleQuestion of User * QuestionStore * AsyncReplyChannel<Result<User, string>>
        | PostSaveRegistrationData of User * AsyncReplyChannel<Result<User, string>>
        | RetrieveRoadmap of User * Boolean * AsyncReplyChannel<Result<Roadmap, string>>
        | KillRequestProcessor
    
    type RequestProcessor(userConnector, questionConnector) =
        let userConnector:UserConnector = userConnector
        let questionConnector:QuestionsConnector = questionConnector
        let questionResponder:QuestionResponder = QuestionResponder()
        
        let logger = Logger.Logger("RequestProcessor")
        
        let agent = MailboxProcessor<RequestProcessorMessages>.Start(fun inbox ->
            
            let rec loop () = async {
                let! msg = inbox.Receive()
                match msg with                  
                | RetrieveNextSimpleQuestion (userState, channel) ->
                    
                    logger.debug("RetrieveNextSimpleQuestion", [userState.Id])
                    // Retrieve Next Question
                    let nextQuestionStoreContextOption =
                        try 
                            getNextQuestionStoreContext userState userState.LastProcessedGuidelineId;
                        with 
                        | :? Exception as e ->
                            logger.error("RetrieveNextSimpleQuestion", [userState, e], "Failed to getNextQuestionStoreContext")
                            failwith (sprintf "Failed to getNextQuestionStoreContext: %A. \n \n Error: \n %A" userState e)
                    
                    match nextQuestionStoreContextOption with
                    (* 1. New Question Exists *)
                    | Some questionStoreContext ->
                        logger.debug("RetrieveNextSimpleQuestion", [], "Some questionStoreContext")
                        // Return QuestionStore and User
                        channel.Reply (Success({NextQuestionStore = Some(questionStoreContext.NextQuestionStore); UserState = Some(userState) }))                        
                        return! loop()
                    (* 1. No New Question *)
                    | None ->
                        logger.debug("RetrieveNextSimpleQuestion", [], "Roadmap Completed for user:")
                        // Update User Locally
                        let updatedUser = {userState with RoadmapStatus = Complete}
                        // Save Updated User
                        let writtenUser = userConnector.saveUser updatedUser
                        logger.debug("RetrieveNextSimpleQuestion", [], "Roadmap Complete: writtenUser")
                        // Return User
                        channel.Reply (Success({ NextQuestionStore = None; UserState = Some(writtenUser) }))
                        return! loop()
                    
                | PostAnsweredSimpleQuestion (userState, newQuestionStore, channel) ->
                    // Update User Locally
                    logger.debug("PostAnsweredSimpleQuestion", [], "Posting Answer")
                    let updatedUser = updateUserFromAnswer userState userState.QuestionsStore newQuestionStore
                    // Save Updated User
                    let writtenUser = userConnector.saveUser updatedUser
                    logger.debug("PostAnsweredSimpleQuestion", [], "Saved updated user")
                    channel.Reply (Success(writtenUser))         
                    return! loop()
                    
                | PostSaveRegistrationData (userState, channel) ->
                    logger.debug("PostSaveRegistrationData", [userState], "Posting Data")
                    
                    let updatedUser = deriveDataFromRegistration userState
                    logger.debug("PostSaveRegistrationData", [updatedUser], "After Data Derived")
                    
                    let savedUser = userConnector.saveUser updatedUser
                    logger.debug("PostSaveRegistrationData", [savedUser], "Saved updated user")
                    
                    channel.Reply(Success savedUser)
                    return! loop()
                    
                | RetrieveRoadmap (userState, onlyValidRecommendations, channel) ->
                    logger.debug("RetrieveRoadmap", [], "Retrieving Roadmap")
                    match userState.RoadmapStatus with
                    | Complete ->
                        // Retrieve User Roadmap
                        let userRoadmap =
                            match onlyValidRecommendations with
                            | true -> RoadmapGenerator(userState).retrieveUserRoadmap
                            | false -> RoadmapGenerator(userState).retrieveGenericRoadmap 
                        logger.debug("RetrieveRoadmap", [], "Retrieved Roadmap")
                        // TODO Save Roadmap if wanted
    //                    let writtenUser = userConnector.saveRoadmap userRoadmap
                        channel.Reply (Success(userRoadmap))
                    | Incomplete ->
                        logger.debug("RetrieveRoadmap", [userState.Id], "Roadmap Status Incomplete")
                        channel.Reply (Failure("User Roadmap Status is Incomplete"))
                    return! loop()
                    
                | KillRequestProcessor -> return () 
            }
            loop()
        )

        member this.ReadUser userId =
            logger.debug("ReadUser()", [userId])
            userConnector.readUser userId
        
        member private this.tryAnswerQuestion (userState:User) (nextQuestionPayloadOptionResult:Result<NextQuestionPayload,string>): Result<NextQuestionPayload,string> =
            logger.debug("tryAnswerQuestion()", [userState.Id], "With userId")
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
                        | Failure f ->
                            logger.error("tryAnswerQuestion()", [userState, nextQuestionPayloadOptionResult, f], "Failure")
                            failwith f
                    | _ -> 
                        // Question is Other. Return QuestionStore and User
                        Success({NextQuestionStore = Some(nextQuestionStore); UserState = Some(userState) })
                | None -> nextQuestionPayloadOptionResult
            | Failure f ->
                logger.error("tryAnswerQuestion()", [userState, nextQuestionPayloadOptionResult, f], "Failure")
                failwith f
            
        member this.NextSimpleQuestion (userId:UserId):Result<NextQuestionPayload , string>=
            (* Retrieve User *)
            logger.debug("NextSimpleQuestion()", [userId], "With userId")
            let userResult = userConnector.readUser userId
            
            match userResult with
            (* Continue Only If User Exists *)
            | Success userState ->
                logger.debug("NextSimpleQuestion()", [], "Successful userState")
                
                let nextQuestionPayloadOptionResult = agent.PostAndReply (fun channel -> RetrieveNextSimpleQuestion(userState, channel))
                this.tryAnswerQuestion userState nextQuestionPayloadOptionResult
            (* Retrieve User Failure *)
            | Failure f ->
                logger.error("NextSimpleQuestion()", [userId], "Failed to retrieve user with Id")
                Failure(sprintf "Failed to retrieve user with Id: %s" userId)
                
        member this.NextSimpleQuestion (userState:User):Result<NextQuestionPayload , string>=
            logger.debug("NextSimpleQuestion()", [], "With userState")
            let nextQuestionOptionResult = agent.PostAndReply (fun channel -> RetrieveNextSimpleQuestion(userState, channel))
            this.tryAnswerQuestion userState nextQuestionOptionResult

        member this.PostAnsweredSimpleQuestion (userId:UserId, newQuestionStore:QuestionStore):Result<User, string> =
            (* Retrieve User *)
            logger.debug("PostAnsweredSimpleQuestion()", [userId])
            let userResult = userConnector.readUser userId
            match userResult with
            (* Continue Only If User Exists *)
            | Success userState ->
                logger.debug("PostAnsweredSimpleQuestion()", [])
                agent.PostAndReply (fun channel -> PostAnsweredSimpleQuestion(userState, newQuestionStore, channel))
            (* Retrieve User Failure *)
            | Failure f ->
                logger.error("PostAnsweredSimpleQuestion()", [userId, f], "Failed to retrieve user with Id")
                Failure(sprintf "Failed to retrieve user with Id: %s" userId)
                
        member this.PostAnsweredSimpleQuestion (userState:User, newQuestionStore:QuestionStore):Result<User, string> =
            agent.PostAndReply (fun channel -> PostAnsweredSimpleQuestion(userState, newQuestionStore, channel))    
        
        member this.SaveRegistrationData (userState: User): Result<User, string> =
            logger.debug("SaveRegistrationData()", [userState], "With userState")
            agent.PostAndReply (fun channel -> PostSaveRegistrationData(userState, channel))
            
        member this.RetrieveRoadmap (userId:UserId, onlyValidRecommendations:Boolean):Result<Roadmap,string>=
            (* Retrieve User *)
            logger.debug("RetrieveRoadmap()", [userId], "With userId")
            let userResult = userConnector.readUser userId
            
            match userResult with
            (* Continue Only If User Exists *)
            | Success userState ->
                logger.debug("RetrieveRoadmap()", [], "Successful userState")
                agent.PostAndReply (fun channel -> RetrieveRoadmap(userState, onlyValidRecommendations, channel))
            (* Retrieve User Failure *)
            | Failure f ->
                logger.error("RetrieveRoadmap()", [userId], "Failed to retrieve user with Id")
                Failure(sprintf "Failed to retrieve user with Id: %s" userId)
                
        member this.Kill() = agent.Post KillRequestProcessor

    type ProcessorPool(factorySize: int) =

        let mutable lastServed = -1
        
        let firestoreConnector = FirestoreConnector()
        
        member private this.factoryPool = [ for _ in 0 .. factorySize -> RequestProcessor(UserConnector(firestoreConnector), QuestionsConnector(firestoreConnector))]    
        
        member this.getWorker =
            lastServed <- lastServed + 1
            let nextIndex = lastServed % factorySize
            
            this.factoryPool.[nextIndex]