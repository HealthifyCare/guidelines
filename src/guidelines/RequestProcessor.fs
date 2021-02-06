namespace Guidelines

module RequestProcessor =
    
    open Types
    open Questions
    open UserUpdater
    open QuestionGenerator
    open Firestore
    
    type RequestProcessorMessages =
        | RetrieveNextSimpleQuestion of User * AsyncReplyChannel<SimpleQuestion Option>
        | PostAnsweredSimpleQuestion of User * SimpleQuestion * AsyncReplyChannel<User Option>
        | KillRequestProcessor

    type RequestProcessor() =
        let agent = MailboxProcessor<RequestProcessorMessages>.Start(fun inbox ->
            
            let rec loop () = async {
                let! msg = inbox.Receive()
                match msg with                  
                | RetrieveNextSimpleQuestion (userState, channel) ->
                    let nQuestion = retrieveNextQuestion userState userState.LastProcessedGuidelineId
                    match nQuestion with
                    | None ->
                        UserConnector().saveUser {userState with RoadmapStatus = Complete} |> ignore
                        channel.Reply None
                        return! loop()
                    | Some r ->
                        UserConnector().saveUser {userState with LastProcessedGuidelineId = r.CurrentGuidelineId} |> ignore
                        channel.Reply (Some (r.QuestionContext.Question))                        
                        return! loop()
                    return! loop()
                | PostAnsweredSimpleQuestion (userState, question, channel) ->
                    let updatedUser = updateUserFromAnswer userState userState.QuestionsStore question.AnswerRecipient
                    let writtenUser = UserConnector().saveUser updatedUser
                    
                    channel.Reply (Some (writtenUser))               
                    
                    return! loop()      
                | KillRequestProcessor -> return () 
            }
            loop()
        )

        member private this.userConnector = UserConnector()
        
        member this.ReadUser userId =
            this.userConnector.readUser userId

        member this.NextSimpleQuestion userState =
            agent.PostAndReply (fun channel -> RetrieveNextSimpleQuestion(userState, channel))
            
        member this.PostAnsweredSimpleQuestion userState question =
            agent.PostAndReply (fun channel -> PostAnsweredSimpleQuestion(userState, question, channel))
//            printfn "Failed to PostAnsweredSimpleQuestion with: %A" f
        
        member this.Kill() = agent.Post KillRequestProcessor

    type ProcessorPool(factorySize: int) =

        let mutable lastServed = -1
        
        member private this.factoryPool = [ for _ in 0 .. factorySize -> RequestProcessor()]    
        
        member this.getWorker =
            lastServed <- lastServed + 1
            let nextIndex = lastServed % factorySize
            
            this.factoryPool.[nextIndex]      