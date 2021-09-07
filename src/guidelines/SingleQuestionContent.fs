namespace Guidelines
open Logger

module SingleQuestionContent =
    
    open Types
    open Questions
    open System
    open RandomEntityGenerator
    open GuidelinesGlobal
    
    let logger = Logger.Logger("SingleQuestionContent")
    
    let getQuestionTitleICD (icd: string) (description: string) =
        logger.debug("getQuestionTitleICD", [icd, description], "icd, description")
        let found = questionsMap.TryFind (icd.ToLower() + " " + description.ToLower())
        match found with
        | Some (title, _, _) -> toTitleCase title
        | None -> toTitleCase description
    
    let getQuestionTitleOther (description: string) =
        logger.debug("getQuestionTitleOther", [description], "description")
        let found = questionsMap.TryFind (description.ToLower())
        match found with
        | Some (title, _, _) -> toTitleCase title
        | None -> toTitleCase description
        
    let getQuestionTitleSpecifiedBiometric (biometric: string) =
        logger.debug("getQuestionTitleSpecifiedBiometric", [biometric], "Biometric")
        let found = specifiedBiometricsMap.TryFind (biometric)
        match found with
        | Some (title, _, _) -> toTitleCase title
        | None -> toTitleCase biometric
        
    let getContentMedicalConditionICD (icd: string) (description: string) =
        logger.debug("getContentMedicalConditionICD", [icd, description], "description, icd")
        let found = questionsMap.TryFind (icd.ToLower() + " " + description.ToLower())
        match found with
        | Some (_, content, explanation) -> {Content = content; Explanation = explanation}
        | None -> {Content = "Does the following apply to you: " + description; Explanation = ""}
    
    let getContentMedicalConditionOther (description: string) =
        logger.debug("getContentMedicalConditionOther", [description], "description")
        let found = questionsMap.TryFind (description.ToLower())
        match found with
        | Some (_, content, explanation) -> {Content = content; Explanation = explanation}
        | None -> {Content = "Does the following apply to you: " + description; Explanation = ""}
        
    let getContentSpecifiedBiometric (biometric: string) =
        logger.debug("getContentSpecifiedBiometric", [biometric], "Biometric")
        let found = specifiedBiometricsMap.TryFind (biometric)
        match found with
        | Some (_, content, explanation) -> {Content = content; Explanation = explanation}
        | None -> {Content = sprintf "Please indicate your most recent value for %s." biometric; Explanation = ""}
        
    let generateSpecifiedBiometricQuestionContent (Biometric(Specified biometric, comparator, measure)) content qID =
        logger.debug("generateSpecifiedBiometricQuestionContent", [biometric, measure], "biometric, measure")
        {
            Id = qID
            QuestionTitle = toTitleCase (biometric)
            QuestionType = QuestionType.Numerical
            QuestionContent = {Content = content; Explanation = ""}
            AnswerType = AnswerType.Float
            UoMs = if measure.UoM.IsSome then [measure.UoM.Value] else []
            Validation = [ ]
            SelectOptions = []
            AnswerRecipient = 
                { 
                    Id = generateRandomID() |> string
                    SourceQuestionId = qID
                    LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                    Content = NA ""
                    UoM = if measure.UoM.IsSome then Some measure.UoM.Value else None
                }
        }
        
        
    let biometricRuleToSingleQuestion questionId biometricRules =
        logger.debug("biometricRuleToSingleQuestion", [questionId, biometricRules], "questionId, biometricRules")
        match biometricRules with
        | Age _ ->             
            {
                Id = questionId
                QuestionTitle = "Current Age"
                QuestionType = QuestionType.Count
                QuestionContent = {Content = "How old are you?"; Explanation = ""} //QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.Count
                Validation = [ {UoM = "years"; Min = 0.0; Max = 130.0} ]
                UoMs = [ "years" ]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = Some "years"
                    }
            }
        | Glycemia _ ->            
            {
                Id = questionId
                QuestionTitle = "Blood Glucose Level"
                QuestionType = QuestionType.Numerical
                QuestionContent = {Content = "What is your blood glucose level?"; Explanation = ""}//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.Float
                Validation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]
                UoMs = ["mg/dL"; "mmol/L"]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | Sex _ ->             
            {
                Id = questionId
                QuestionTitle = "Sex At Birth"
                QuestionType = QuestionType.SingleSelect
                QuestionContent = {Content = "What was your sex at birth?"; Explanation = ""}//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.SingleSelect
                Validation = [ ]
                UoMs = []
                SelectOptions = [ "Female"; "Male" ] //Nici Babylon nu are alte optiuni
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | Biometric(biometricType, _, _) when biometricType = BiometricType.SBP ->             
            {
                Id = questionId
                QuestionTitle = "Systolic Blood Pressure"
                QuestionType = QuestionType.Numerical
                QuestionContent = {Content = "Please indicate your most recent value for systolic blood pressure readings."; Explanation = ""}
                AnswerType = AnswerType.Float
                Validation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 }]
                UoMs = ["mmHg"]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = Some "mmHg"
                    }
            } 
        | Biometric(biometricType, _, _) when biometricType = BiometricType.DBP ->             
            {
                Id = questionId
                QuestionTitle = "Diastolic Blood Pressure"
                QuestionType = QuestionType.Numerical
                QuestionContent = {Content = "Please indicate your most recent value for diastolic blood pressure readings."; Explanation = ""}
                AnswerType = AnswerType.Float
                Validation = [ { UoM = "mmHg"; Min = 30.0; Max = 370.0 }]
                UoMs = ["mmHg"]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = Some "mmHg"
                    }
            }
        | Biometric(Specified biometric, comparator, biometricMeasure) ->             
            logger.debug("generateSpecifiedBiometricQuestionContent", [biometric, biometricMeasure], "biometric, measure")
            {
                Id = questionId
                QuestionTitle = getQuestionTitleSpecifiedBiometric biometric
                QuestionType = QuestionType.Numerical
                QuestionContent = getContentSpecifiedBiometric biometric
                AnswerType = AnswerType.Float
                UoMs = if biometricMeasure.UoM.IsSome then [biometricMeasure.UoM.Value] else []
                Validation = [ ]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = if biometricMeasure.UoM.IsSome then Some biometricMeasure.UoM.Value else None
                    }
            }
                            
        | MedicalCondition(ICD{Code = code; Description = desc}) ->            
            {
                Id = questionId
                QuestionTitle = getQuestionTitleICD code desc
                QuestionType = QuestionType.YesNo
                QuestionContent = getContentMedicalConditionICD code desc
                AnswerType = AnswerType.Bool
                Validation = []
                UoMs = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | MedicalCondition(MedicalCondition.Other description) ->             
            {
                Id = questionId
                QuestionTitle = getQuestionTitleOther description
                QuestionType = QuestionType.YesNo
                QuestionContent = getContentMedicalConditionOther description
                AnswerType = AnswerType.Bool
                Validation = []
                UoMs = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | BiometricRules.Score _ ->            
            {
                Id = questionId
                QuestionTitle = "Auto Solve Question"
                QuestionType = QuestionType.AutoSolve
                QuestionContent = {Content = "This question is solved by the algorithm!"; Explanation = ""}
                AnswerType = AnswerType.Score
                Validation = []
                UoMs = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | _ ->
            logger.error("biometricRuleToSingleQuestion", [questionId, biometricRules], "Invalid Biometric Rule")
            failwith (sprintf "Invalid Biometric Rule: %A" biometricRules)