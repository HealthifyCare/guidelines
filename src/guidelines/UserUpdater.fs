namespace Guidelines

module UserUpdater =
    
    open Types
    open Questions
    open RoadmapGeneratorUtils
    
    let retrieveDecimalFromAnswer (answer: Answer) =
        match answer.Content with
        | Float r -> Some (decimal r)
        | _ -> None

    let retrieveBoolFromAnswer (answer: Answer) =
        match answer.Content with
        | Bool r -> Some r
        | _ -> None
    
    let updateUserFromAnswer (user: User) (questionStore: {| QuestionId: string; Question: SimpleQuestion; BiometricRules: BiometricRules |} list) (answer: Answer) =
        let source = questionStore |> List.find (fun q -> q.QuestionId = answer.SourceQuestionId)
        match source.BiometricRules with
        | Glycemia(_, _) -> 
            let biom = {| BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = retrieveDecimalFromAnswer answer |> Option.get; UoM = answer.UoM}; LastMod = answer.LastMod |}
            { user with Biometrics = biom::(user.Biometrics) }
        | Biometric(bt, comp, bm) -> 
            let biom = {| BiometricType = bt; BiometricMeasure = {Value = retrieveDecimalFromAnswer answer |> Option.get; UoM = answer.UoM}; LastMod = answer.LastMod |}
            { user with Biometrics = biom::(user.Biometrics) }
        | MedicalCondition mc when source.Question.QuestionType = QuestionType.YesNo -> 
             match retrieveBoolFromAnswer answer with
             | Some true -> { user with MedicalConditions = {| MedicalCondition = mc; LastMod = answer.LastMod |}::user.MedicalConditions }
             | Some false -> { user with RejectedMedicalConditions = {| RejectedMedicalCondition = mc; LastMod = answer.LastMod |}::user.RejectedMedicalConditions }
             | _ -> user // should throw an error here
        | BiometricRules.Score(st, comp, sm) -> 
            let score = {|ScoreType = st; ScoreMeasure = retrieveDecimalFromAnswer answer |> Option.get; LastMod = answer.LastMod|}
            {user with Scores = score::user.Scores}
        | _ -> user     

    let updateUserFromSeed (user: User) (seed: UserSeed) =
        if user.Id = seed.Id
        then 
            {
                user with
                    LastSeedMod = seed.LastSeedMod
                    Age = seed.DateBirth |> getAge
                    Country = seed.Country
                    DateBirth = seed.DateBirth
                    Height = seed.Height
                    Weight = seed.Weight
            }
        else failwith "Cannot update user with different ID!"  


