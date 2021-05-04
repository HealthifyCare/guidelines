namespace Guidelines

module MultipleQuestionContent =
    
    open Types
    open Questions
    open System
    open RandomEntityGenerator
    open QuestionContent
    
    
    let biometricRuleToMultipleQuestion questionId (biometricRules: BiometricRules list) =
        match biometricRules with
        | [MedicalCondition m1; MedicalCondition m2; MedicalCondition m3;] ->
            {
                Id = questionId
                QuestionType = QuestionType.Count
                Content = "How old are you?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.Count
                Validation = [ {UoM = "years"; Min = 0.0; Max = 130.0} ]
                UoMs = [ "years" ]
                SelectOptions = [""; ""; "";]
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
            