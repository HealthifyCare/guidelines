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

    let comparatorCheck (comparator: Comparator) x y =
        match comparator with
        | GreaterThan -> x > y
        | LowerThan -> x < y
        | EqualTo -> x = y
        | GreaterThanOrEqual -> x >= y
        | LowerThanOrEqual -> x <= y

    
    let checkBiometricRule (user: User) (br: BiometricRules) =
        match br with
        | Age(comparator, measure) -> Some (comparatorCheck comparator user.Age measure)
        | Glycemia(comparator, measure) ->
            let userGlycemia = user.Biometrics |> List.tryFind (fun x -> x.BiometricType = BiometricType.Glycemia)
            match userGlycemia with
            | None -> None
            | Some gly -> Some (comparatorCheck comparator gly.BiometricMeasure measure) // to do - make sure you create convertor for uoms
        | Sex measure -> Some (user.Sex = measure)
        | MedicalCondition mc -> 
            let userHasMc = user.MedicalConditions |> List.exists (fun usermc -> usermc = mc)
            match userHasMc with
            | true -> Some true
            | false -> 
                match user.RejectedMedicalConditions |> List.exists (fun usermc -> usermc = mc) with
                | true -> Some false
                | false -> None
        | Biometric(bt, comp, measure) -> 
            let userBiom = user.Biometrics |> List.tryFind (fun x -> x.BiometricType = bt)
            match userBiom with
            | None -> None
            | Some bio -> Some (comparatorCheck comp bio.BiometricMeasure measure)
        | BiometricRules.Score(st, comp, measure) ->
            let userScore = user.Scores |> List.tryFind (fun x -> x.ScoreType = st)
            match userScore with
            | None -> None
            | Some score -> Some(comparatorCheck comp score.ScoreMeasure measure)
    
    let rec generateNextQuestion (user: User) (lr: LogicalRules) =
        let questions = lr |> logicalRulesToQuestions   
        match lr with
        | Singlet br ->
            match checkBiometricRule user br with
            | None -> {| NextQuestionSubject = Some br; Eval = None |}
            | Some b -> {| NextQuestionSubject = None; Eval = Some b |}
        | Not lr -> 
            let eval = generateNextQuestion user lr
            match eval with
            | r when r.Eval.IsSome -> {| r with Eval = Some (not r.Eval.Value) |}
            | _ -> eval
        | AND(lr1, lr2) -> 
            let eval1 = generateNextQuestion user lr1
            match eval1 with
            | r when r.Eval.IsSome && not r.Eval.Value -> r
            | r when r.Eval.IsSome -> generateNextQuestion user lr2
            | r -> r
        | OR(lr1, lr2) ->   
            let eval1 = generateNextQuestion user lr1
            match eval1 with
            | r when r.Eval.IsNone -> r
            | r when r.Eval.IsSome && r.Eval.Value -> r
            | r -> generateNextQuestion user lr2 
        | Any lrs -> 
            let evals = lrs |> List.map (generateNextQuestion user)
            let atLeastOneTrue = evals |> List.tryFind (fun r -> r.Eval.IsSome && r.Eval.Value)
            match atLeastOneTrue with
            | Some v -> v
            | None -> 
                let atLeastOneQ = evals |> List.tryFind (fun r -> r.NextQuestionSubject.IsSome)
                match atLeastOneQ with
                | Some q -> q
                | None -> evals.[0]
        | All lrs -> 
            let evals = lrs |> List.map (generateNextQuestion user)
            let alltrue = evals |> List.forall (fun r -> r.Eval.IsSome && r.Eval.Value)
            if alltrue 
            then evals.[0]
            else 
                match evals |> List.tryFind (fun r -> r.NextQuestionSubject.IsSome) with
                | Some q -> q
                | None -> {| evals.[0] with Eval = Some false |}
        
    
    let rec generateNextAction (user: User) (selectionRules: SelectionRules) =
        match selectionRules with
        | Decision decision -> 
            match generateNextQuestion user decision.LogicalRules with
            | res when res.Eval.IsSome && res.Eval.Value -> generateNextAction user decision.Branches.Yes
            | res when res.Eval.IsSome && not res.Eval.Value -> generateNextAction user decision.Branches.No
            | res -> (res.NextQuestionSubject.Value) |> biometricRuleToQuestion |> Some
        | Multiple sr -> sr |> List.tryPick (generateNextAction user)
        | _ -> None

    
                

        
    
    
    type RoadmapGenerator () =
        let x = 0
    