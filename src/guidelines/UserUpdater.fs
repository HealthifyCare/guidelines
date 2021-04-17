namespace Guidelines

open System
open System.Collections.Generic

module UserUpdater =
    
    open Types
    open Questions
    open TypesUtils
    
    let UserAnswerToMedicalConditionList = ["One", ""; "Two", ""]
    let UserAnswerToMedicalCondition = Dictionary<string, MedicalCondition>()
    UserAnswerToMedicalConditionList |> Seq.iter (fun (key, value) -> UserAnswerToMedicalCondition.Add(key, MedicalCondition.FromString ("Other " + value)))
    
    let retrieveDecimalFromAnswer (answer: Answer) =
        match answer.Content with
        | Float value -> Some (decimal value)
        | _ -> None

    let retrieveBoolFromAnswer (answer: Answer) =
        match answer.Content with
        | Bool value -> Some value
        | _ -> None
    
    let updateUserFromAnswer (user: User) (userQuestionsStore: QuestionStore list) (newQuestionStore: QuestionStore)=
        
        let answer = newQuestionStore.Question.AnswerRecipient
        // TODO: Implement also All Yes OR All No Answer when needed.
        let partiallyUpdatedUser =
            match newQuestionStore.BiometricRules with
            | [Glycemia _] ->
                let updatedBiometricsList = user.Biometrics |> List.filter (fun biometricStore -> biometricStore.BiometricType <> BiometricType.Glycemia)               
                let biometricStore = { BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = retrieveDecimalFromAnswer answer |> Option.get; UoM = answer.UoM}; LastMod = answer.LastMod }
                {user with Biometrics = biometricStore::(updatedBiometricsList)}

            | [Biometric(questionBiometricType, _, _)] ->
                let updatedBiometricsList = user.Biometrics |> List.filter (fun biometricStore -> biometricStore.BiometricType <> questionBiometricType)         
                let biometricStore = { BiometricType = questionBiometricType; BiometricMeasure = {Value = retrieveDecimalFromAnswer answer |> Option.get; UoM = answer.UoM}; LastMod = answer.LastMod }    
                {user with Biometrics = biometricStore::(updatedBiometricsList)}
                
            | [MedicalCondition questionMedicalCondition] when newQuestionStore.Question.QuestionType = QuestionType.YesNo ->
                 let updatedMedicalConditionsList = user.MedicalConditions |> List.filter (fun medicalConditionStore -> medicalConditionStore.MedicalCondition <> questionMedicalCondition)
                 let updatedRejectedMedicalConditionsList = user.RejectedMedicalConditions |> List.filter (fun rejectedMedicalConditionStore -> rejectedMedicalConditionStore.RejectedMedicalCondition <> questionMedicalCondition)
                 
                 match retrieveBoolFromAnswer answer with
                 | Some true -> { user with MedicalConditions = { MedicalCondition = questionMedicalCondition; LastMod = answer.LastMod }::updatedMedicalConditionsList }
                 | Some false -> { user with RejectedMedicalConditions = { RejectedMedicalCondition = questionMedicalCondition; LastMod = answer.LastMod }::updatedRejectedMedicalConditionsList }
                 | _ ->
                     failwith (sprintf "Invalid Parsing of MedicalCondition Bool: %A" questionMedicalCondition)
            
            | _ when newQuestionStore.Question.QuestionType = QuestionType.SingleSelect ->
                // 1. Transform all options in MedicalConditions
                let questionMedicalConditions = newQuestionStore.Question.SelectOptions |> List.map UserAnswerToMedicalCondition.GetValueOrDefault
                
                // 2. Delete all medical conditions that were answer options from MedicalConditions and RejectedMedicalConditions
                let updatedMedicalConditionsList = user.MedicalConditions |> List.filter (fun userMedicalConditionStore ->  not (List.contains userMedicalConditionStore.MedicalCondition questionMedicalConditions))
                let updatedRejectedMedicalConditionsList = user.RejectedMedicalConditions |> List.filter (fun userRejectedMedicalConditionStore ->  not (List.contains userRejectedMedicalConditionStore.RejectedMedicalCondition questionMedicalConditions))
                  
                match answer.Content with
                | SingleSelect singleSelectAnswer ->
                    // 3. Create selected medical condition store 
                    let selectedCondition = { MedicalCondition = UserAnswerToMedicalCondition.GetValueOrDefault(singleSelectAnswer); LastMod = answer.LastMod }

                    // 4. Create rejected medical condition stores
                    let rejectedOptions = newQuestionStore.Question.SelectOptions |> List.filter (fun option -> option <> singleSelectAnswer)
                    let rejectedConditions = rejectedOptions |> List.map (fun rejectedOption -> { RejectedMedicalCondition = UserAnswerToMedicalCondition.GetValueOrDefault(rejectedOption); LastMod = answer.LastMod })
                    
                    // 5. Update User
                    { user with MedicalConditions =  selectedCondition::updatedMedicalConditionsList; RejectedMedicalConditions = rejectedConditions @ updatedRejectedMedicalConditionsList }
                
                | _ -> failwith "Error - selected option from AnswerContent is not SingleSelect"
                
            | _ when newQuestionStore.Question.QuestionType = QuestionType.MultipleSelect ->
                
                // 1. Transform all options in MedicalConditions
                let questionMedicalConditions = newQuestionStore.Question.SelectOptions |> List.map UserAnswerToMedicalCondition.GetValueOrDefault
                
                // 2. Delete all medical conditions that were answer options from MedicalConditions and RejectedMedicalConditions
                let updatedMedicalConditionsList = user.MedicalConditions |> List.filter (fun userMedicalConditionStore ->  not (List.contains userMedicalConditionStore.MedicalCondition questionMedicalConditions))
                let updatedRejectedMedicalConditionsList = user.RejectedMedicalConditions |> List.filter (fun userRejectedMedicalConditionStore ->  not (List.contains userRejectedMedicalConditionStore.RejectedMedicalCondition questionMedicalConditions)) 

                match answer.Content with
                | MultipleSelect multipleSelectAnswer ->
                    // 3. Create selected medical conditions store
                    let selectedConditions = multipleSelectAnswer |> List.map (fun currentSelectedOption -> {MedicalCondition = UserAnswerToMedicalCondition.GetValueOrDefault currentSelectedOption; LastMod = answer.LastMod })
                    
                    // 4. Create rejected medical condition stores
                    let rejectedOptions = newQuestionStore.Question.SelectOptions |> List.filter (fun option -> multipleSelectAnswer |> (List.contains option >> not))
                    
                    let rejectedConditions = rejectedOptions |> List.map (fun rejectedOption -> { RejectedMedicalCondition = UserAnswerToMedicalCondition.GetValueOrDefault rejectedOption; LastMod = answer.LastMod })
                
                    // 5. Update User
                    { user with MedicalConditions =  selectedConditions @ updatedMedicalConditionsList; RejectedMedicalConditions = rejectedConditions @ updatedRejectedMedicalConditionsList }
                
                | _ -> failwith "Error - selected options from AnswerContent are not MultipleSelect"
                 
            | [BiometricRules.Score(scoreType, _, _)] ->
                let updatedScoresList = user.Scores |> List.filter (fun scoreStore -> scoreStore.ScoreType <> scoreType)         
                let scoreStore = {ScoreType = scoreType; ScoreMeasure = retrieveDecimalFromAnswer answer |> Option.get; LastMod = answer.LastMod}    
                {user with Scores = scoreStore::(updatedScoresList)}
            | _ ->
                failwith (sprintf "Invalid Biometric Rule in Source Question Store: %A" newQuestionStore.BiometricRules)
        
        {partiallyUpdatedUser with LastProcessedGuidelineId = newQuestionStore.SourceGuidelineId;
                                   QuestionsStore = List.sortBy (fun q -> q.QuestionId) (newQuestionStore::(userQuestionsStore))}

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


