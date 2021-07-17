namespace Guidelines

open System
open System.Collections.Generic
open GuidelinesGlobal
open Logger
open Types
open Questions
open TypesUtils

module UserUpdater =
    
    let logger = Logger.Logger("UserUpdater")
    
    let retrieveDecimalFromAnswer (answer: Answer) =
        logger.debug("retrieveDecimalFromAnswer()", [answer], "answer")
        match answer.Content with
        | Float value -> Some (decimal value)
        | _ -> None

    let retrieveBoolFromAnswer (answer: Answer) =
        logger.debug("retrieveBoolFromAnswer()", [answer], "answer")
        match answer.Content with
        | Bool value -> Some value
        | _ -> None
        
    let transformOptionsToMedicalConditions newQuestionStore = 
        logger.debug("transformOptionsToMedicalConditions()", [newQuestionStore])
        
        let questionIndex, _ = getIndexAndQuestionOptions newQuestionStore.BiometricRules
        logger.debug("transformOptionsToMedicalConditions()", [questionIndex], "Found Index")
        
        let frontEndQuestionRow = MultiSelectQuestions_Frontend.[questionIndex]
        let backEndQuestionRow = MultiSelectQuestions_Backend.[questionIndex]
        logger.debug("transformOptionsToMedicalConditions()", [frontEndQuestionRow, backEndQuestionRow], "Frontend and Backend Question Rows")

        let UserAnswerToMedicalConditionList = [firstLetterUpperCase(frontEndQuestionRow.``Option 1``.Replace("MedicalCondition ", "").Trim()), firstLetterUpperCase(backEndQuestionRow.``Option 1``.Replace("MedicalCondition ", "").Trim());
                                                firstLetterUpperCase(frontEndQuestionRow.``Option 2``.Replace("MedicalCondition ", "").Trim()), firstLetterUpperCase(backEndQuestionRow.``Option 2``.Replace("MedicalCondition ", "").Trim());
                                                firstLetterUpperCase(frontEndQuestionRow.``Option 3``.Replace("MedicalCondition ", "").Trim()), firstLetterUpperCase(backEndQuestionRow.``Option 3``.Replace("MedicalCondition ", "").Trim());
                                                firstLetterUpperCase(frontEndQuestionRow.``Option 4``.Replace("MedicalCondition ", "").Trim()), firstLetterUpperCase(backEndQuestionRow.``Option 4``.Replace("MedicalCondition ", "").Trim());
                                                firstLetterUpperCase(frontEndQuestionRow.``Option 5``.Replace("MedicalCondition ", "").Trim()), firstLetterUpperCase(backEndQuestionRow.``Option 5``.Replace("MedicalCondition ", "").Trim());
                                                firstLetterUpperCase(frontEndQuestionRow.``Option 6``.Replace("MedicalCondition ", "").Trim()), firstLetterUpperCase(backEndQuestionRow.``Option 6``.Replace("MedicalCondition ", "").Trim());
                                                firstLetterUpperCase(frontEndQuestionRow.``Option 7``.Replace("MedicalCondition ", "").Trim()), firstLetterUpperCase(backEndQuestionRow.``Option 7``.Replace("MedicalCondition ", "").Trim());
                                                firstLetterUpperCase(frontEndQuestionRow.``Option 8``.Replace("MedicalCondition ", "").Trim()), firstLetterUpperCase(backEndQuestionRow.``Option 8``.Replace("MedicalCondition ", "").Trim());] |> List.filter (fun (frontOption, _) -> not (frontOption = "")) 

        let UserAnswerToMedicalCondition = Dictionary<string, MedicalCondition>()
        UserAnswerToMedicalConditionList |> Seq.iter (fun (frontendValue, backendValue) -> UserAnswerToMedicalCondition.Add(frontendValue, MedicalCondition.FromString backendValue))
        
        UserAnswerToMedicalCondition
    
    let updateUserFromAnswer (user: User) (userQuestionsStore: QuestionStore list) (newQuestionStore: QuestionStore)=
        logger.debug("updateUserFromAnswer()", [user, userQuestionsStore, newQuestionStore], "user, userQuestionsStore, newQuestionStore")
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
                     logger.error("updateUserFromAnswer()", [questionMedicalCondition], "Invalid Parsing of MedicalCondition Bool")
                     failwith (sprintf "Invalid Parsing of MedicalCondition Bool: %A" questionMedicalCondition)
            
            | _ when newQuestionStore.Question.QuestionType = QuestionType.SingleSelect ->
                
                // 1. Transform all options in MedicalConditions
                let UserAnswerToMedicalCondition = transformOptionsToMedicalConditions newQuestionStore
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
                
                | _ ->
                    logger.error("updateUserFromAnswer()", [], "Error - selected option from AnswerContent is not SingleSelect")
                    failwith "Error - selected option from AnswerContent is not SingleSelect"
                
            | _ when newQuestionStore.Question.QuestionType = QuestionType.MultipleSelect ->
                logger.debug("updateUserFromAnswer()", [newQuestionStore], "QuestionType.MultipleSelect")
                // 1. Transform all options in MedicalConditions
                let UserAnswerToMedicalCondition = transformOptionsToMedicalConditions newQuestionStore
                logger.debug("updateUserFromAnswer()", [UserAnswerToMedicalCondition], "After UserAnswerToMedicalCondition Dictionary is Done")
                
                let questionMedicalConditions = newQuestionStore.Question.SelectOptions |> List.map UserAnswerToMedicalCondition.GetValueOrDefault
                logger.debug("updateUserFromAnswer()", [UserAnswerToMedicalCondition], "After questionMedicalConditions is Done")
                
                // 2. Delete all medical conditions that were answer options from MedicalConditions and RejectedMedicalConditions
                let updatedMedicalConditionsList = user.MedicalConditions |> List.filter (fun userMedicalConditionStore ->  not (List.contains userMedicalConditionStore.MedicalCondition questionMedicalConditions))
                let updatedRejectedMedicalConditionsList = user.RejectedMedicalConditions |> List.filter (fun userRejectedMedicalConditionStore ->  not (List.contains userRejectedMedicalConditionStore.RejectedMedicalCondition questionMedicalConditions)) 

                logger.debug("updateUserFromAnswer()", [updatedMedicalConditionsList, updatedRejectedMedicalConditionsList], "After Delete all medical conditions that were answer options from MedicalConditions and RejectedMedicalConditions")
                
                match answer.Content with
                | MultipleSelect multipleSelectAnswer ->
                    logger.debug("updateUserFromAnswer()", [multipleSelectAnswer], "In MultipleSelect multipleSelectAnswer")
                    // 3. Create selected medical conditions store
                    
                    let selectedConditions = multipleSelectAnswer |> List.map (fun currentSelectedOption -> {MedicalCondition = UserAnswerToMedicalCondition.GetValueOrDefault currentSelectedOption; LastMod = answer.LastMod })
                    logger.debug("updateUserFromAnswer()", [selectedConditions], "After Create selected medical conditions store")
                    
                    // 4. Create rejected medical condition stores
                    let rejectedOptions = newQuestionStore.Question.SelectOptions |> List.filter (fun option -> multipleSelectAnswer |> (List.contains option >> not))
                    let rejectedConditions = rejectedOptions |> List.map (fun rejectedOption -> { RejectedMedicalCondition = UserAnswerToMedicalCondition.GetValueOrDefault rejectedOption; LastMod = answer.LastMod })
                    logger.debug("updateUserFromAnswer()", [rejectedOptions, rejectedConditions], "After Create rejected medical condition stores")
                    
                    // 5. Update User
                    { user with MedicalConditions =  selectedConditions @ updatedMedicalConditionsList; RejectedMedicalConditions = rejectedConditions @ updatedRejectedMedicalConditionsList }
                
                | _ ->
                    logger.error("updateUserFromAnswer()", [answer.Content], "Error - selected options from AnswerContent are not MultipleSelect")
                    failwith "Error - selected options from AnswerContent are not MultipleSelect"
                 
            | [BiometricRules.Score(scoreType, _, _)] ->
                logger.debug("updateUserFromAnswer()", [scoreType], "In Score scoreType")
                let updatedScoresList = user.Scores |> List.filter (fun scoreStore -> scoreStore.ScoreType <> scoreType)         
                let scoreStore = {ScoreType = scoreType; ScoreMeasure = retrieveDecimalFromAnswer answer |> Option.get; LastMod = answer.LastMod}    
                {user with Scores = scoreStore::(updatedScoresList)}
            | _ ->
                logger.error("updateUserFromAnswer()", [newQuestionStore.BiometricRules], "Invalid Biometric Rule in Source Question Store")
                failwith (sprintf "Invalid Biometric Rule in Source Question Store: %A" newQuestionStore.BiometricRules)
        
        {partiallyUpdatedUser with LastProcessedGuidelineId = newQuestionStore.SourceGuidelineId;
                                   QuestionsStore = List.sortBy (fun q -> q.QuestionId) (newQuestionStore::(userQuestionsStore))}

    let updateUserFromUser (user: User) (updatedUser: User) =
        logger.debug("updateUserFromUser()", [user, updatedUser], "user, updatedUser")
        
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
        else
            logger.error("updateUserFromUser()", [user, updatedUser], "Cannot update user with different ID!")
            failwith "Cannot update user with different ID!"  


