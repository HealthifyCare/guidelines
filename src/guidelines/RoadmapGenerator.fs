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
        member this.RetrieveRoadmap() = agent.PostAndReply RetrieveRoadmap
        member this.Kill() = agent.Post KillRoadmapGenerator

    type UserFactoryMessage = 
        | NewUser of UserSeed
        | APIMessage of string * RoadmapGeneratorMessages 
    
    type UserFactory() =
        let userDict = Dictionary<string, RoadmapGenerator>()
        let factoryAgent = MailboxProcessor<UserFactoryMessage>.Start(fun inbox -> 
            let rec loop () = async {
                let! msg = inbox.Receive()



                return! loop ()
            }

            loop ()
        )
        
        member this.NewUser (seed: UserSeed) = ()
        member this.UpdateSeed (seed: UserSeed) = agent.Post (UpdateSeed seed)
        member this.RetrieveUserState() = agent.PostAndReply RetrieveUserState
        member this.Push msg = agent.Post msg
        member this.NextQuestion() = agent.PostAndReply RetrieveNextQuestion
        member this.NextSimpleQuestion() = agent.PostAndReply RetrieveNextSimpleQuestion
        member this.RetrieveRoadmap() = agent.PostAndReply RetrieveRoadmap
        member this.Kill() = agent.Post KillRoadmapGenerator

