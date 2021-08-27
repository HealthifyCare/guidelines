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
        | Biometric(Specified s, comparator, biometricMeasure) ->             
            match s with
            | "weeks of gestation" ->
                    let content = "How many weeks pregnant are you?"
                    generateSpecifiedBiometricQuestionContent (Biometric(Specified s, comparator, biometricMeasure)) content questionId
            | "pack-year" ->
                    let content = "What is your smoking history expressed in pack-years?
                        The pack-year is calculated by multiplying the number of packs of cigarettes smoked per day by
                        the number of years the person has smoked. For example, 1 pack-year is equal to smoking 1 pack
                        per day for 1 year, or 2 packs per day for half a year, and so on."
                    //TODO: separate the explanation after git pull to see what the type is. 
                    generateSpecifiedBiometricQuestionContent (Biometric(Specified s, comparator, biometricMeasure)) content questionId
            | "duration of [f7.211: nicotine dependence, cigarettes, in remission]" ->
                    let content = "How many years ago did you quit smoking?"
                    generateSpecifiedBiometricQuestionContent (Biometric(Specified s, comparator, biometricMeasure)) content questionId
            | "postpartum" ->
                    let content = "How long has it been since you gave birth?"
                    generateSpecifiedBiometricQuestionContent (Biometric(Specified s, comparator, biometricMeasure)) content questionId
            | "progeny age" ->
                    let content = "How old is your youngest child?"
                    generateSpecifiedBiometricQuestionContent (Biometric(Specified s, comparator, biometricMeasure)) content questionId
            | "TUG test" ->
                    let content = "What is your TUG test score?" //TODO: add explanation of TUG test
                    generateSpecifiedBiometricQuestionContent (Biometric(Specified s, comparator, biometricMeasure)) content questionId
            | "Time passed from last Z12.5 screening" ->
                    let content = "How long has it been since your last prostate cancer screening?"
                    generateSpecifiedBiometricQuestionContent (Biometric(Specified s, comparator, biometricMeasure)) content questionId
            | "nontraumatic rib/wrist/hip fractures" ->
                    let content = "How many nontraumatic rib/wrist/hip fractures have you had?    
                                   Nontraumatic fractures are those occurring spontaneously or from modest trauma (eg, fall from a standing height)."
                    //TODO: separate the explanation after git pull to see what the type is.
                    generateSpecifiedBiometricQuestionContent (Biometric(Specified s, comparator, biometricMeasure)) content questionId
            | _ ->
                    let content = sprintf "Please indicate your most recent value for %s." s
                    generateSpecifiedBiometricQuestionContent (Biometric(Specified s, comparator, biometricMeasure)) content questionId
                            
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