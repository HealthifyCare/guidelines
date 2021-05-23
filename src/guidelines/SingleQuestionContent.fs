namespace Guidelines

module SingleQuestionContent =
    
    open Types
    open Questions
    open System
    open RandomEntityGenerator
    open GuidelinesGlobal
    
    let contentMedicalConditionICD icd description =
        let found = questionsMap.TryFind (icd + " " + description)
        match found with
        | Some x -> questionsMap.[icd + " " + description]
        | None -> "Does the following apply to you: " + description
    
    let contentMedicalConditionOther description =
        let found = questionsMap.TryFind (description)
        match found with
        | Some x -> questionsMap.[description]
        | None -> "Does the following apply to you: " + description
        
    let generateSpecifiedBiometricQuestionContent (Biometric(Specified biometric, comparator, measure)) content qID =
        {
            Id = qID
            QuestionType = QuestionType.Numerical
            Content = content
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
                    UoM = None
                }
        }
        
        
    let biometricRuleToSingleQuestion questionId (biometricRules: BiometricRules) =
        match biometricRules with
        | Age _ ->             
            {
                Id = questionId
                QuestionType = QuestionType.Count
                Content = "How old are you?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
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
                        UoM = None
                    }
            }
        | Glycemia _ ->            
            {
                Id = questionId
                QuestionType = QuestionType.Numerical
                Content = "What is your blood glucose level?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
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
                QuestionType = QuestionType.SingleSelect
                Content = "What was your sex at birth?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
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
                QuestionType = QuestionType.Numerical
                Content = "Please indicate your most recent value for systolic blood pressure readings."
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
                        UoM = None
                    }
            } 
        | Biometric(biometricType, _, _) when biometricType = BiometricType.DBP ->             
            {
                Id = questionId
                QuestionType = QuestionType.Numerical
                Content = "Please indicate your most recent value for diastolic blood pressure readings."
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
                        UoM = None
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
                QuestionType = QuestionType.YesNo
                Content = contentMedicalConditionICD code desc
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
                QuestionType = QuestionType.YesNo
                Content = contentMedicalConditionOther description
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
                QuestionType = QuestionType.AutoSolve
                Content = "This question is solved by the algorithm!"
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
            failwith (sprintf "Invalid Biometric Rule: %A" biometricRules)