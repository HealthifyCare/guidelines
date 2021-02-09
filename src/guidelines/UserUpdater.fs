namespace Guidelines

open System

module UserUpdater =
    
    open Types
    open Questions
    open TypesUtils
    
    let retrieveDecimalFromAnswer (answer: Answer) =
        match answer.Content with
        | Float r -> Some (decimal r)
        | _ -> None

    let retrieveBoolFromAnswer (answer: Answer) =
        match answer.Content with
        | Bool r -> Some r
        | _ -> None
    
    let updateUserFromAnswer (user: User) (questionsStore: QuestionStore list) (source: QuestionStore)=
        
        let answer = source.Question.AnswerRecipient
        let partiallyUpdatedUser =
            match source.BiometricRules with
            | Glycemia(_, _) -> 
                let biom = { BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = retrieveDecimalFromAnswer answer |> Option.get; UoM = answer.UoM}; LastMod = answer.LastMod }
                { user with Biometrics = biom::(user.Biometrics) }
            | Biometric(bt, comp, bm) -> 
                let biom = { BiometricType = bt; BiometricMeasure = {Value = retrieveDecimalFromAnswer answer |> Option.get; UoM = answer.UoM}; LastMod = answer.LastMod }
                { user with Biometrics = biom::(user.Biometrics) }
            | MedicalCondition mc when source.Question.QuestionType = QuestionType.YesNo -> 
                 match retrieveBoolFromAnswer answer with
                 | Some true -> { user with MedicalConditions = { MedicalCondition = mc; LastMod = answer.LastMod }::user.MedicalConditions }
                 | Some false -> { user with RejectedMedicalConditions = { RejectedMedicalCondition = mc; LastMod = answer.LastMod }::user.RejectedMedicalConditions }
                 | _ ->
                     failwith (sprintf "Invalid Parsing of MedicalCondition Bool: %A" mc)
            | BiometricRules.Score(st, comp, sm) -> 
                let score = {ScoreType = st; ScoreMeasure = retrieveDecimalFromAnswer answer |> Option.get; LastMod = answer.LastMod}
                {user with Scores = score::user.Scores}
            | _ ->
                failwith (sprintf "Invalid Biometric Rule in Source Question Store: %A" source.BiometricRules)
        
        {partiallyUpdatedUser with LastProcessedGuidelineId = source.SourceGuidelineId;
                                   QuestionsStore = List.sortBy (fun q -> q.QuestionId) (source::(questionsStore))}

    let updateUserFromUser (user: User) (updatedUser: User) =
        if user.Id = updatedUser.Id
        then 
            {
                user with
                    DateBirth = updatedUser.DateBirth
                    Country = updatedUser.Country
                    Age = updatedUser.DateBirth |> getAge
                    Sex = updatedUser.Sex
                    Height = updatedUser.Height
                    Weight = updatedUser.Weight
                    LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                    RoadmapStatus = updatedUser.RoadmapStatus
                    LastProcessedGuidelineId = updatedUser.LastProcessedGuidelineId
                    QuestionsStore = updatedUser.QuestionsStore
                    MedicalConditions = updatedUser.MedicalConditions
                    RejectedMedicalConditions = updatedUser.RejectedMedicalConditions
                    Scores = updatedUser.Scores
                    Biometrics =  updatedUser.Biometrics 
            }
        else failwith "Cannot update user with different ID!"  


