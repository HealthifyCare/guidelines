namespace Guidelines
module RoadmapGenerator =
    open System
    open Types
    open Questions
    open RoadmapGeneratorUtils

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
    }
    
    
    type RoadmapGenerator(seed: UserSeed) =
        let x = 0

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
                | KillRoadmapGenerator -> return ()

                
            }

            loop iniUser)

        member this.Push msg = agent.Post msg
        member this.NextQuestion() = agent.PostAndReply RetrieveNextQuestion
        //member this.NextQuestion = 
