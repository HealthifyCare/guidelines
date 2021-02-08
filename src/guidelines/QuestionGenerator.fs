namespace Guidelines

module QuestionGenerator =
    
    open System
    open Types
    open GuidelinesGlobal
    open Questions
    open GeneratorsUtils
    open RandomEntityGenerator

    let biometricRuleToQuestion qid (br: BiometricRules) =
        //TODO: Edit the formulation of the questions
        match br with
        | Age(_, _) ->             
            {
                Id = qid
                QuestionType = QuestionType.Count
                Content = "What is your age?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.Count
                Validation = [ {UoM = "years"; Min = 0.0; Max = 130.0} ]
                UoMs = [ "years" ]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                        UoM = None
                    }
            }
        | Glycemia(_, _) ->            
            {
                Id = qid
                QuestionType = QuestionType.Numerical
                Content = "What is your blood glucose level?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.Float
                Validation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]
                UoMs = ["mg/dL"; "mmol/L"] //TODO: check if these are all possible UoMs
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                        UoM = None
                    }
            }
        | Sex _ ->             
            {
                Id = qid
                QuestionType = QuestionType.SingleSelect
                Content = "What is your biological gender?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                //Cred ca asta se cheama 'sex at birth' ce vrem noi aici
                AnswerType = AnswerType.SingleSelect
                Validation = [ ]
                UoMs = []
                SelectOptions = [ "Female"; "Male" ] //TODO: consideram Intersex prea putini sa dam si optiunea aia?
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                        UoM = None
                    }
            }
        | Biometric(bt, comp, bm) when bt = BiometricType.SBP ->             
            {
                Id = qid
                QuestionType = QuestionType.Numerical
                Content = "Please indicate your most recent systolic blood pressure readings."
                AnswerType = AnswerType.Integer
                Validation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 }]
                UoMs = ["mmHg"]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                        UoM = None
                    }
            } 
        | Biometric(bt, comp, bm) when bt = BiometricType.DBP ->             
            {
                Id = qid
                QuestionType = QuestionType.Numerical
                Content = "Please indicate your most recent diastolic blood pressure readings."
                AnswerType = AnswerType.Integer
                Validation = [ { UoM = "mmHg"; Min = 30.0; Max = 370.0 }]
                UoMs = ["mmHg"]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                        UoM = None
                    }
            }
        | Biometric(Specified s, comp, bm) ->             
            {
                Id = qid
                QuestionType = QuestionType.Numerical
                Content = sprintf "Please indicate your most recent value for %s." s
                AnswerType = AnswerType.Float
                UoMs = if bm.UoM.IsSome then [bm.UoM.Value] else []
                Validation = [ ]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                        UoM = None
                    }
            }
        | MedicalCondition(ICD{Code = code; Description = desc}) ->            
            {
                Id = qid
                QuestionType = QuestionType.YesNo
                Content = "Is the following condition true in your case? Condition: " + desc
                AnswerType = AnswerType.Bool
                Validation = []
                UoMs = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                        UoM = None
                    }
            }
        | MedicalCondition(MedicalCondition.Other desc) ->             
            {
                Id = qid
                QuestionType = QuestionType.YesNo
                Content = "Is the following condition true in your case? Condition: " + desc
                AnswerType = AnswerType.Bool
                Validation = []
                UoMs = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                        UoM = None
                    }
            }
        | BiometricRules.Score(stype, comparator, scoreMeasure) ->            
            {
                Id = qid
                QuestionType = QuestionType.AutoSolve
                Content = "This question is solved by the algorithm!"
                AnswerType = AnswerType.Score
                Validation = []
                UoMs = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = qid
                        LastMod = DateTime.UtcNow.Ticks
                        Content = NA ""
                        UoM = None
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
        let qid = generateRandomID() |> string
        {
            Id = qid
            QuestionType = QuestionType.MultipleSelect
            Content = "Please indicate which of the following applies to you."
            AnswerType = AnswerType.MultipleSelect
            Validation = [ ]
            UoMs = []
            SelectOptions = options
            AnswerRecipient = 
                { 
                    Id = generateRandomID() |> string
                    SourceQuestionId = qid
                    LastMod = DateTime.UtcNow.Ticks
                    Content = NA ""
                    UoM = None
                }
            }

    let logicalRulesToQuestions (lr: LogicalRules) =
        printfn "%A" lr
        let partitions = partitionBiometricEntities lr {| MC = []; Rest = [] |}
        match partitions.MC with
        | [] -> partitions.Rest |> List.map (fun br -> biometricRuleToQuestion (generateRandomID() |> string) br)
        | [x] -> (x::partitions.Rest) |> List.map (fun br -> biometricRuleToQuestion (generateRandomID() |> string) br)
        | xs -> 
            let bioQuestions = partitions.Rest |> List.map (fun br -> biometricRuleToQuestion (generateRandomID() |> string) br)
            let medQuestion = medConditionsToQuestion (partitions.MC |> List.map (fun (MedicalCondition mc) -> mc))
            medQuestion::bioQuestions 

    let rec generateNextQuestion (user: User) (lr: LogicalRules) =
        // TODO: Check why is this line here?
        // let questions = lr |> logicalRulesToQuestions   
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
            //Aici, daca stii ca unele reguli nu corespund (gen sexul), totusi pui intrebare daca una dintre reguli se
            //refera la ceva ce nu stii despre user (gen intrebi despre o biometrica pentru care nu are valoare).
            //Dar la AND case mai sus, daca stii ca e fals pe o regula, nu mai pui intrebare, chiar daca pentru cealalta
            //regula nu ai valoare la user. Nu stiu daca vrem sa fie consistent. Las asa deocamdata.
            let evals = lrs |> List.map (generateNextQuestion user)
            let alltrue = evals |> List.forall (fun r -> r.Eval.IsSome && r.Eval.Value)
            if alltrue 
            then evals.[0]
            else 
                match evals |> List.tryFind (fun r -> r.NextQuestionSubject.IsSome) with
                | Some q -> q
                | None -> {| evals.[0] with Eval = Some false |}
         
    let rec generateNextAction (guidelineId: int) (user: User) (selectionRules: SelectionRules) =
        match selectionRules with
        | Decision decision -> 
            match generateNextQuestion user decision.LogicalRules with
            | res when res.Eval.IsSome && res.Eval.Value -> generateNextAction guidelineId user decision.Branches.Yes 
            | res when res.Eval.IsSome && not res.Eval.Value -> generateNextAction guidelineId user decision.Branches.No 
            | res ->
                let qid = generateRandomID() |> string
                Some 
                    {   QuestionId = qid
                        SourceGuidelineId = guidelineId
                        Question = (res.NextQuestionSubject.Value) |> biometricRuleToQuestion qid;
                        BiometricRules = res.NextQuestionSubject.Value
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                    }
        // TODO: Are all of the Decisions picked up here or is it always just the first one ??
        //Only first one - I think the plan is for the other decisions to be picket up in the next Qs
        | Manifold sr -> sr |> List.tryPick (generateNextAction guidelineId user)
        | _ -> None

    let rec retrieveNextQuestion (user: User) (guidelineId: int) =
        match guidelineId with
        | _ when guidelineId >= GUIDELINES_DATA.Length -> None
        | _ -> 
            match generateNextAction guidelineId user GUIDELINES_DATA.[guidelineId].Guideline with
            | None -> retrieveNextQuestion user (guidelineId + 1)
            | Some questionStore -> Some {| QuestionContext = questionStore; CurrentGuidelineId = guidelineId |}

