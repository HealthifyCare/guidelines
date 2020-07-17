namespace Guidelines
module RoadmapGenerator =
    open System
    open Types
    open Questions
    open RoadmapGeneratorUtils
    open GuidelinesGlobal

    type RoadmapGeneratorMessages =
        | UpdateSeed of UserSeed
        | RetrieveUserState of AsyncReplyChannel<User>
        | RetrieveRoadmap of AsyncReplyChannel<Roadmap>
        | RetrieveAllQuestions of AsyncReplyChannel<Question list>
        | RetrieveNextQuestion of AsyncReplyChannel<Question>
        | RetrieveNextSimpleQuestion of AsyncReplyChannel<SimpleQuestion>
        | RetrieveNextComplexQuestion of AsyncReplyChannel<ComplexQuestion>
        | PostAnsweredQuestion of Question
        | PostAnsweredSimpleQuestion of SimpleQuestion
        | PostAnsweredComplexQuestion of ComplexQuestion
        | KillRoadmapGenerator

    type GeneratorState = {
        User: User
        QuestionStore: {| QuestionId: string; Question: SimpleQuestion; BiometricRules: BiometricRules |} list
        CurrentGuideline: int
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
                    //channel.reply...
                    return! loop state
                | PostAnsweredSimpleQuestion question -> 
                    return! loop { state with User = updateUserFromAnswer state.User state.QuestionStore question.AnswerRecipient}

                    //updateUserFromAnswer
                | RetrieveNextQuestion channel ->
                    let nQuestion = generateNextAction state.User (GUIDELINES.[state.CurrentGuideline])
                    //match nQuestion with
                    // | None -> 
                    //     let nxtIndex = state.CurrentGuideline + 1



                    return! loop state
                | KillRoadmapGenerator -> return ()

                
            }

            loop { User = iniUser; QuestionStore = []; CurrentGuideline = 0 })

        member this.Push msg = agent.Post msg
        member this.NextQuestion() = agent.PostAndReply RetrieveNextQuestion
        //member this.NextQuestion = 
