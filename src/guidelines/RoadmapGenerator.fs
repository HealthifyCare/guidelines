namespace Guidelines
module RoadmapGenerator =
    open System
    open System.Collections.Generic
    open Types
    open Questions
    open RoadmapGeneratorUtils
    open GuidelinesGlobal


    type RoadmapGeneratorMessages =
        | UpdateSeed of UserSeed
        | RetrieveUserState of AsyncReplyChannel<User>
        | RetrieveRoadmap of AsyncReplyChannel<Roadmap>
        | RetrieveAllQuestions of AsyncReplyChannel<Question list>
        | RetrieveNextQuestion of AsyncReplyChannel<Question Option>
        | RetrieveNextSimpleQuestion of AsyncReplyChannel<SimpleQuestion Option>
        | RetrieveNextComplexQuestion of AsyncReplyChannel<ComplexQuestion Option>
        | PostAnsweredQuestion of Question
        | PostAnsweredSimpleQuestion of SimpleQuestion
        | PostAnsweredComplexQuestion of ComplexQuestion
        | KillRoadmapGenerator

    type GeneratorState = {
        User: User
        QuestionStore: {| QuestionId: string; Question: SimpleQuestion; BiometricRules: BiometricRules |} list
        CurrentGuideline: int
        RoadmapStatus: RoadmapStatus
    }    
    
    type RoadmapGenerator(seed: UserSeed) =
        let agent = MailboxProcessor<RoadmapGeneratorMessages>.Start(fun inbox ->
            let iniUser : User = {
                Id = seed.Id
                DateBirth = seed.DateBirth
                Country = seed.Country
                Age = getAge seed.DateBirth
                Sex = seed.Sex
                Weight = seed.Weight
                Height = seed.Height
                LastSeedMod = seed.LastSeedMod
                MedicalConditions = []
                RejectedMedicalConditions = []
                Scores = []
                Biometrics = []
            }
            let rec loop (state: GeneratorState) = async {
                let! msg = inbox.Receive()

                match msg with
                | UpdateSeed newSeed -> return! loop { state with User = (newSeed |> updateUserFromSeed state.User) }
                | RetrieveUserState channel ->
                    channel.Reply state.User
                    return! loop state
                | RetrieveRoadmap channel ->
                    let allRecs = retrieveAllGuidelinesRecommendations state.User 
                    channel.Reply (retrieveRoadmap state.User state.RoadmapStatus)
                    return! loop state
                | PostAnsweredSimpleQuestion question -> 
                    return! loop { state with User = updateUserFromAnswer state.User state.QuestionStore question.AnswerRecipient}                    
                | RetrieveNextSimpleQuestion channel ->
                    let nQuestion = retrieveNextQuestion state.User state.CurrentGuideline
                    match nQuestion with
                    | None -> 
                        channel.Reply None
                        return! loop { state with RoadmapStatus = Complete }
                    | Some r -> 
                        channel.Reply (Some (r.QuestionContext.Question))
                        return! loop { state with CurrentGuideline = r.CurrentGuidelineId }
                | RetrieveNextQuestion channel ->
                    let nQuestion = retrieveNextQuestion state.User state.CurrentGuideline
                    match nQuestion with
                    | None -> 
                        channel.Reply None
                        return! loop { state with RoadmapStatus = Complete }
                    | Some r -> 
                        channel.Reply (Some (Simple r.QuestionContext.Question))
                        return! loop { state with CurrentGuideline = r.CurrentGuidelineId }
                    return! loop state
                | KillRoadmapGenerator -> return ()
                
            }

            loop { User = iniUser; QuestionStore = []; CurrentGuideline = 0; RoadmapStatus = Incomplete })

        member this.UpdateSeed (seed: UserSeed) = agent.Post (UpdateSeed seed)
        member this.RetrieveUserState() = agent.PostAndReply RetrieveUserState
        member this.Push msg = agent.Post msg
        member this.NextQuestion() = agent.PostAndReply RetrieveNextQuestion
        member this.NextSimpleQuestion() = agent.PostAndReply RetrieveNextSimpleQuestion
        member this.PostAnsweredSimpleQuestion question = agent.Post (PostAnsweredSimpleQuestion question)
        member this.PostAnsweredQuestion question = agent.Post (PostAnsweredQuestion question)
        member this.PostAnsweredComplexQuestion question = agent.Post (PostAnsweredComplexQuestion question)
        member this.RetrieveRoadmap() = agent.PostAndReply RetrieveRoadmap
        member this.Kill() = agent.Post KillRoadmapGenerator

    type UserFactoryMessage = 
        | Die
        | NewUser of UserSeed
        | UpdateUser of UserSeed
        | DeleteUser of UserID
        | RetrieveRoadmapGenerator of string * (AsyncReplyChannel<RoadmapGenerator Option>)
    
    type UserFactory() =
        // to do - async stuff
        let userDict = Dictionary<string, RoadmapGenerator>()
        let factoryAgent = MailboxProcessor<UserFactoryMessage>.Start(fun inbox -> 
            let rec loop () = async {
                let! msg = inbox.Receive()
                match msg with
                | NewUser seed -> 
                    if userDict.ContainsKey seed.Id <> true
                    then
                        let rg = RoadmapGenerator(seed)
                        userDict.Add(seed.Id, rg)
                    return! loop ()
                | UpdateUser seed -> 
                    if userDict.ContainsKey seed.Id
                    then
                        let rg = RoadmapGenerator(seed)
                        userDict.[seed.Id] <- rg
                    return! loop ()
                | DeleteUser userId ->
                    let id = userId.Id
                    if userDict.ContainsKey id 
                    then userDict.Remove id |> ignore
                    return! loop ()
                |RetrieveRoadmapGenerator (id, channel) ->
                    if userDict.ContainsKey id
                    then channel.Reply(Some userDict.[id])
                    else channel.Reply(None)
                    return! loop ()
                | Die -> return ()
                return! loop ()
            }
            loop ()
        )
        
        member this.NewUser (seed: UserSeed) = factoryAgent.Post (NewUser seed)
        member this.UpdateUser (seed: UserSeed) = factoryAgent.Post (UpdateUser seed)
        // member this.UpdateSeed (seed: UserSeed) = agent.Post (UpdateSeed seed)
        member this.DeleteUser (id: UserID) = factoryAgent.Post (DeleteUser id)
        member this.RetrieveRoadmapGenerator id =
            factoryAgent.PostAndReply (fun channel -> RetrieveRoadmapGenerator(id, channel))
        member this.RetrieveUserState id = 
            let agent = this.RetrieveRoadmapGenerator id
            match agent with
            | Some agent -> agent.RetrieveUserState() |> Some
            | None -> None            
        member this.Push id msg =
            let agent = this.RetrieveRoadmapGenerator id
            match agent with
            | None -> ()
            | Some agent -> agent.Push msg
        member this.NextSimpleQuestion id = 
            let agent = this.RetrieveRoadmapGenerator id
            match agent with
            | None -> None
            | Some agent -> agent.NextSimpleQuestion()
        member this.NextQuestion id = 
            let agent = this.RetrieveRoadmapGenerator id
            match agent with
            | None -> None
            | Some agent -> agent.NextQuestion()
        member this.RetrieveRoadmap id = 
            let agent = this.RetrieveRoadmapGenerator id
            match agent with
            | None -> None
            | Some agent -> Some (agent.RetrieveRoadmap())
        member this.Kill() = factoryAgent.Post Die
        
        member this.RetrieveAllUsers =
            // printfn "%A" (userDict |> Seq.map(fun (KeyValue(k, v)) -> v.RetrieveUserState()))
            userDict
