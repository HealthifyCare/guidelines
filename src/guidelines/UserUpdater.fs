namespace Guidelines

open System
open System.Collections.Generic
open GuidelinesGlobal
open Logger
open Types
open Questions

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
        
    let processQuestionOptions (options: MultiSelectQuestionShapeDataProvider.Row) =
        logger.debug("processQuestionOptions()", [], "options")
        try
            [options.``Option 1``
             options.``Option 2``
             options.``Option 3``
             options.``Option 4``
             options.``Option 5``
             options.``Option 6``
             options.``Option 7``
             options.``Option 8``;] |> List.map (function option -> option.Replace("MedicalCondition ", "").Trim() |> firstLetterUp)
        with
        | :? Exception as e ->
            logger.error("processQuestionOptions()", [e], "Error parsing from frontEndQuestionRow OR backEndQuestionRow:")
            failwithf "%A" e.Message            
    
    let createMedicalConditionsMapping userAnswerToMedicalConditionList =
        logger.debug("createMedicalConditionsMapping()", [], "userAnswerToMedicalConditionList")
        
        let UserAnswerToMedicalCondition = Dictionary<string, MedicalCondition>()
        userAnswerToMedicalConditionList |> Seq.iter (fun (frontOption, backOption) -> UserAnswerToMedicalCondition.Add(frontOption, MedicalCondition.FromString backOption))
        
        UserAnswerToMedicalCondition

    let transformOptionsToMedicalConditions newQuestionStore = 
        logger.debug("transformOptionsToMedicalConditions()", [])
        
        let questionIndex, _ = getIndexAndQuestionOptions newQuestionStore.BiometricRules
       
        let frontEndQuestionOptions = processQuestionOptions MultiSelectQuestions_Frontend.[questionIndex]
        let backEndQuestionOptions = processQuestionOptions MultiSelectQuestions_Backend.[questionIndex]
        
        let UserAnswerToMedicalConditionList = (List.zip frontEndQuestionOptions backEndQuestionOptions) |> List.filter (fun (frontOption, _) -> not (frontOption = "")) 
        
        let UserAnswerToMedicalCondition = UserAnswerToMedicalConditionList |> createMedicalConditionsMapping 
        
        (function (option:string) -> UserAnswerToMedicalCondition.GetValueOrDefault (option.Trim() |> firstLetterUp))
        
    let updateGlycemia user answer =
        logger.debug("updateGlycemia()")
        let updatedBiometricsList = user.Biometrics |> List.filter (fun biometricStore -> biometricStore.BiometricType <> BiometricType.Glycemia)               
        let biometricStore = { BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = retrieveDecimalFromAnswer answer |> Option.get; UoM = answer.UoM}; LastMod = answer.LastMod }
        {user with Biometrics = biometricStore::(updatedBiometricsList)}
    
    let updateBiometric user answer questionBiometricType =
        logger.debug("updateBiometric()")
        let updatedBiometricsList = user.Biometrics |> List.filter (fun biometricStore -> biometricStore.BiometricType <> questionBiometricType)         
        let biometricStore = { BiometricType = questionBiometricType; BiometricMeasure = {Value = retrieveDecimalFromAnswer answer |> Option.get; UoM = answer.UoM}; LastMod = answer.LastMod }    
        {user with Biometrics = biometricStore::(updatedBiometricsList)}
            
    let updateYesNoMedicalCondition user answer questionMedicalCondition =
         logger.debug("updateYesNoMedicalCondition()")
         let updatedMedicalConditionsList = user.MedicalConditions |> List.filter (fun medicalConditionStore -> medicalConditionStore.MedicalCondition <> questionMedicalCondition)
         let updatedRejectedMedicalConditionsList = user.RejectedMedicalConditions |> List.filter (fun rejectedMedicalConditionStore -> rejectedMedicalConditionStore.RejectedMedicalCondition <> questionMedicalCondition)
         
         match retrieveBoolFromAnswer answer with
         | Some true -> { user with MedicalConditions = { MedicalCondition = questionMedicalCondition; LastMod = answer.LastMod }::updatedMedicalConditionsList }
         | Some false -> { user with RejectedMedicalConditions = { RejectedMedicalCondition = questionMedicalCondition; LastMod = answer.LastMod }::updatedRejectedMedicalConditionsList }
         | _ ->
             logger.error("updateYesNoMedicalCondition()", [], "Invalid Parsing of MedicalCondition Bool")
             failwith (sprintf "Invalid Parsing of MedicalCondition Bool: %A" questionMedicalCondition)
      
    let updateMedicalCondition user selectedOptions lastMod newQuestionStore =
        logger.debug(sprintf "updateMedicalCondition() - newQuestionStore: %A" newQuestionStore)
        logger.debug(sprintf "updateMedicalCondition() - selectedOptions: %A" selectedOptions)
        let processedSelectedOptions = selectedOptions |> List.map (fun (option: string) -> option.Trim() |> firstLetterUp)
        
        // 1. Transform all options in MedicalConditions
        let UserAnswerToMedicalCondition = transformOptionsToMedicalConditions newQuestionStore
        let questionMedicalConditions = newQuestionStore.Question.SelectOptions |> List.map UserAnswerToMedicalCondition
        
        // 2. Delete from MedicalConditions and RejectedMedicalConditions all medical conditions that were answer options 
        let updatedMedicalConditionsList = user.MedicalConditions |> List.filter (fun userMedicalConditionStore ->  not (List.contains userMedicalConditionStore.MedicalCondition questionMedicalConditions))
        let updatedRejectedMedicalConditionsList = user.RejectedMedicalConditions |> List.filter (fun userRejectedMedicalConditionStore ->  not (List.contains userRejectedMedicalConditionStore.RejectedMedicalCondition questionMedicalConditions))
        
        // 3. Create selected medical condition store
        let selectedConditions = processedSelectedOptions |> List.map (fun currentSelectedOption -> {MedicalCondition = UserAnswerToMedicalCondition currentSelectedOption; LastMod = lastMod }) 
        
        // 4. Create rejected medical condition stores
        let rejectedOptions = newQuestionStore.Question.SelectOptions |> List.filter (fun option -> processedSelectedOptions |> (List.contains (option.Trim() |> firstLetterUp) >> not))
        let rejectedConditions = rejectedOptions |> List.map (fun rejectedOption -> { RejectedMedicalCondition = UserAnswerToMedicalCondition rejectedOption; LastMod = lastMod })
        
        // 5. Update User
        { user with MedicalConditions =  selectedConditions @ updatedMedicalConditionsList; RejectedMedicalConditions = rejectedConditions @ updatedRejectedMedicalConditionsList }
        
    let updateSingleSelectMedicalCondition user (answer: Answer) newQuestionStore =
        logger.debug("updateSingleSelectMedicalCondition()")
        match answer.Content with
        | SingleSelect singleSelectAnswer ->
           updateMedicalCondition user [singleSelectAnswer] answer.LastMod newQuestionStore
        | _ ->
            logger.error("updateUserFromAnswer()", [], "Error - selected option from AnswerContent is not SingleSelect")
            failwith "Error - selected option from AnswerContent is not SingleSelect"
            
    let updateMultipleSelectMedicalCondition user (answer: Answer) newQuestionStore =
        logger.debug("updateMultipleSelectMedicalCondition()")
        match answer.Content with
        | MultipleSelect multipleSelectAnswer ->
            updateMedicalCondition user multipleSelectAnswer answer.LastMod newQuestionStore
        | _ ->
            logger.error("updateMultipleSelectMedicalCondition()", [answer.Content], "Error - selected options from AnswerContent are not MultipleSelect")
            failwith "Error - selected options from AnswerContent are not MultipleSelect"
                
    let updateScore user answer scoreType =
        logger.debug("updateScore()")
        let updatedScoresList = user.Scores |> List.filter (fun scoreStore -> scoreStore.ScoreType <> scoreType)         
        let scoreStore = {ScoreType = scoreType; ScoreMeasure = retrieveDecimalFromAnswer answer |> Option.get; LastMod = answer.LastMod}    
        {user with Scores = scoreStore::(updatedScoresList)}
        
    let updateUserFromAnswer (user: User) (userQuestionsStore: QuestionStore list) (newQuestionStore: QuestionStore)=
        logger.debug("updateUserFromAnswer()")
        // TODO: Implement also All Yes OR All No Answer when needed.
        let partiallyUpdatedUser =
            match newQuestionStore.BiometricRules with
            | [Glycemia _] ->
                updateGlycemia user newQuestionStore.Question.AnswerRecipient
            | [Biometric(questionBiometricType, _, _)] ->
                updateBiometric user newQuestionStore.Question.AnswerRecipient questionBiometricType
            | [MedicalCondition questionMedicalCondition] when newQuestionStore.Question.QuestionType = QuestionType.YesNo ->
                updateYesNoMedicalCondition user newQuestionStore.Question.AnswerRecipient questionMedicalCondition
            | _ when newQuestionStore.Question.QuestionType = QuestionType.SingleSelect ->
                updateSingleSelectMedicalCondition user newQuestionStore.Question.AnswerRecipient newQuestionStore
            | _ when newQuestionStore.Question.QuestionType = QuestionType.MultipleSelect ->
                updateMultipleSelectMedicalCondition user newQuestionStore.Question.AnswerRecipient newQuestionStore
            | [BiometricRules.Score(scoreType, _, _)] ->
                updateScore user newQuestionStore.Question.AnswerRecipient scoreType
            | _ ->
                logger.error("updateUserFromAnswer()", [newQuestionStore.BiometricRules], "Invalid Biometric Rule in Source Question Store")
                failwith (sprintf "Invalid Biometric Rule in Source Question Store: %A" newQuestionStore.BiometricRules)
        
        {partiallyUpdatedUser with LastProcessedGuidelineId = newQuestionStore.SourceGuidelineId;
                                   QuestionsStore = List.sortBy (fun q -> q.QuestionId) (newQuestionStore::(userQuestionsStore))}

