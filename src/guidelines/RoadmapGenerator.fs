namespace Guidelines
module RoadmapGenerator =
    open System
    open Types
    open Parser
    open GuidelinesGlobal
    open Questions

    let biometricRuleToQuestion (br: BiometricRules) =
        let rnd = Random()        
        match br with
        | Age(_, _) -> 
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.Count
                Content = "What is your age?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.Count
                Validation = [ {UoM = "years"; Min = 0.0; Max = 130.0} ]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.Now
                        Content = NA ""
                    }
            }
        | Glycemia(_, _) ->
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.Numerical
                Content = "What is your blood glucose level?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.Float
                Validation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.Now
                        Content = NA ""
                    }
            }
        | Sex _ -> 
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.SingleSelect
                Content = "What is your biological gender?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.SingleSelect
                Validation = [ ]
                SelectOptions = [ "Female"; "Male" ]
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.Now
                        Content = NA ""
                    }
            }
        | Biometric(bt, comp, bm) when bt = BiometricType.SBP -> 
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.Numerical
                Content = "Please indicate your most recent blood pressure readings."
                AnswerType = AnswerType.Integer
                Validation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 }]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.Now
                        Content = NA ""
                    }
            } 
        | Biometric(bt, comp, bm) when bt = BiometricType.DBP -> 
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.Numerical
                Content = "Please indicate your most recent blood pressure readings."
                AnswerType = AnswerType.Integer
                Validation = [ { UoM = "mmHg"; Min = 30.0; Max = 370.0 }]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.Now
                        Content = NA ""
                    }
            }
        | MedicalCondition(ICD{Code = code; Description = desc}) ->  
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.YesNo
                Content = "Is the following condition true in your case? Condition: " + desc
                AnswerType = AnswerType.Bool
                Validation = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.Now
                        Content = NA ""
                    }
            }
        | MedicalCondition(MedicalCondition.Other desc) ->  
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.YesNo
                Content = "Is the following condition true in your case? Condition: " + desc
                AnswerType = AnswerType.Bool
                Validation = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.Now
                        Content = NA ""
                    }
            }    
    
    let rec extractMedicalConditions (lr: LogicalRules) =
        match lr with
        | Singlet (MedicalCondition mc) -> [mc]
        | Singlet _ -> []
        | AND(a,b) -> extractMedicalConditions a @ extractMedicalConditions b
        | OR(a,b) -> extractMedicalConditions a @ extractMedicalConditions b
        | Any lrs -> lrs |> List.collect extractMedicalConditions
        | All lrs -> lrs |> List.collect extractMedicalConditions
        | Not lr -> extractMedicalConditions lr
    
    let logicalRulesToQuestion (lr: LogicalRules) =
        match lr with
        | Singlet br -> [(br |> biometricRuleToQuestion |> Simple)]
        
        
    
    let generateNextQuestion (selectionRules: SelectionRules list) =
        
        0
    
    
    type RoadmapGenerator () =
        let x = 0
    