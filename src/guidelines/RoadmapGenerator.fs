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
                        LastMod = DateTime.UtcNow.Ticks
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
                        LastMod = DateTime.UtcNow.Ticks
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
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                    }
            }
        | Biometric(bt, comp, bm) when bt = BiometricType.SBP -> 
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.Numerical
                Content = "Please indicate your most recent systolic blood pressure readings."
                AnswerType = AnswerType.Integer
                Validation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 }]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                    }
            } 
        | Biometric(bt, comp, bm) when bt = BiometricType.DBP -> 
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.Numerical
                Content = "Please indicate your most recent diastolic blood pressure readings."
                AnswerType = AnswerType.Integer
                Validation = [ { UoM = "mmHg"; Min = 30.0; Max = 370.0 }]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                    }
            }
        | Biometric(Specified s, comp, bm) -> 
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.Numerical
                Content = sprintf "Please indicate your most recent value for %s." s
                AnswerType = AnswerType.Float
                Validation = [ ]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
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
                        LastMod = DateTime.UtcNow.Ticks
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
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                    }
            }
        | BiometricRules.Score(stype, comparator, scoreMeasure) ->   
            let qid = Guid.NewGuid() |> string
            {
                Id = qid
                QuestionType = QuestionType.AutoSolve
                Content = "This question is solved by the algorithm!"
                AnswerType = AnswerType.Score
                Validation = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                    }
            }  
    
    let rec partitionBiometricEntities (lr: LogicalRules) (acc: {| MC: BiometricRules list; Rest: BiometricRules list |}) =
        match lr with
        | Singlet (MedicalCondition mc) -> {| acc with MC = ((MedicalCondition mc))::acc.MC |}
        | Singlet mc -> {| acc with Rest = mc::acc.Rest |}
        | AND(a,b) -> (partitionBiometricEntities a acc) |> partitionBiometricEntities b
        | OR(a,b) -> (partitionBiometricEntities a acc) |> partitionBiometricEntities b
        | Any lrs -> lrs |> List.fold(fun state lr -> partitionBiometricEntities lr state) acc
        | All lrs -> lrs |> List.fold(fun state lr -> partitionBiometricEntities lr state) acc
        | Not lr -> partitionBiometricEntities lr acc
    
    let medConditionsToQuestion (xs: MedicalCondition list) =
        let extractText (mc: MedicalCondition) =
            match mc with
            | MedicalCondition.ICD icd -> icd.Description
            | MedicalCondition.Other s -> s
        let options = xs |> List.map extractText
        let qid = Guid.NewGuid() |> string
        {
            Id = qid
            QuestionType = QuestionType.MultipleSelect
            Content = "Please indicate which of the following applies to you."
            AnswerType = AnswerType.MultipleSelect
            Validation = [ ]
            SelectOptions = options
            AnswerRecipient = 
                { 
                    Id = Guid.NewGuid() |> string
                    SourceQuestionId = qid
                    LastMod = DateTime.UtcNow.Ticks
                    Content = NA ""
                }
            }


    let logicalRulesToQuestions (lr: LogicalRules) =
        printfn "%A" lr
        let partitions = partitionBiometricEntities lr {| MC = []; Rest = [] |}
        match partitions.MC with
        | [] -> partitions.Rest |> List.map biometricRuleToQuestion
        | [x] -> (x::partitions.Rest) |> List.map biometricRuleToQuestion
        | xs -> 
            let bioQuestions = partitions.Rest |> List.map biometricRuleToQuestion
            let medQuestion = medConditionsToQuestion (partitions.MC |> List.map (fun (MedicalCondition mc) -> mc))
            medQuestion::bioQuestions        
        
    
    let generateNextQuestion (selectionRules: SelectionRules list) =
        
        0
    
    
    type RoadmapGenerator () =
        let x = 0
    