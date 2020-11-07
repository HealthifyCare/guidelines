namespace Guidelines
module RoadmapGeneratorUtils =
    open System
    open Types
    open Parser
    open GuidelinesGlobal
    open Questions

    let getAge (d : DateTime) =
        let d' = DateTime.Now
        match d' > d with
        | true ->
            let months = 12 * (d'.Year - d.Year) + (d'.Month - d.Month)
 
            match d'.Day < d.Day with
            | true -> let days = DateTime.DaysInMonth(d.Year, d.Month) - d.Day + d'.Day
                      let years = (months - 1) / 12
                      let months' = (months - 1) - years * 12
                      Years (decimal years + decimal months / 12m + decimal days / 365m) //(years, months', days)
            | false -> let days = d'.Day - d.Day
                       let years = months / 12
                       let months' = months - years * 12
                       Years (decimal years + decimal months / 12m + decimal days / 365m) //(years, months', days)
 
        | false -> Years 0m
    
    
    let biometricRuleToQuestion qid (br: BiometricRules) =
        let rnd = Random()        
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
                        Id = Guid.NewGuid() |> string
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
                UoMs = ["mg/dL"; "mmol/L"]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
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
                AnswerType = AnswerType.SingleSelect
                Validation = [ ]
                UoMs = []
                SelectOptions = [ "Female"; "Male" ]
                AnswerRecipient = 
                    { 
                        Id = Guid.NewGuid() |> string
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
                        Id = Guid.NewGuid() |> string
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
                        Id = Guid.NewGuid() |> string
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
                        Id = Guid.NewGuid() |> string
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
                        Id = Guid.NewGuid() |> string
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
                        Id = Guid.NewGuid() |> string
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
                        Id = Guid.NewGuid() |> string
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
        let qid = Guid.NewGuid() |> string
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
                    Id = Guid.NewGuid() |> string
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
        | [] -> partitions.Rest |> List.map (fun br -> biometricRuleToQuestion (Guid.NewGuid() |> string) br)
        | [x] -> (x::partitions.Rest) |> List.map (fun br -> biometricRuleToQuestion (Guid.NewGuid() |> string) br)
        | xs -> 
            let bioQuestions = partitions.Rest |> List.map (fun br -> biometricRuleToQuestion (Guid.NewGuid() |> string) br)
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
            let userHasMc = user.MedicalConditions |> List.exists (fun usermc -> usermc.MedicalCondition = mc)
            match userHasMc with
            | true -> Some true
            | false -> 
                match user.RejectedMedicalConditions |> List.exists (fun usermc -> usermc.RejectedMedicalCondition = mc) with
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
    
    let rec checkLogicalRule (user: User) (lr: LogicalRules) =
        match lr with
        | Singlet br -> 
            match checkBiometricRule user br with
            | None -> false
            | Some x -> x
        | Not lr -> not (checkLogicalRule user lr)            
        | AND(lr1, lr2) -> 
            let eval1 = checkLogicalRule user lr1
            match eval1 with
            | false -> false
            | true -> checkLogicalRule user lr2
        | OR(lr1, lr2) ->
            let eval1 = checkLogicalRule user lr1
            match eval1 with
            | true -> true
            | false -> checkLogicalRule user lr2
        | Any lrs ->
            let evals = lrs |> List.map (checkLogicalRule user)
            let atLeastOneTrue = evals |> List.tryFind id
            match atLeastOneTrue with
            | Some _ -> true
            | None -> false
        | All lrs ->
            let evals = lrs |> List.map (checkLogicalRule user)
            evals |> List.forall id    
    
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
            | res ->
                let qid = Guid.NewGuid() |> string
                Some 
                    {| 
                        QuestionId = qid; 
                        Question = (res.NextQuestionSubject.Value) |> biometricRuleToQuestion qid;
                        BiometricRules = res.NextQuestionSubject.Value 
                    |}
        // TODO: Are all of the Decisions picked up here or is it always just the first one ??
        | Manifold sr -> sr |> List.tryPick (generateNextAction user) 
        | _ -> None

    let rec retrieveRecommendations (user: User) (selectionRules: SelectionRules) =
        match selectionRules with
        | Decision decision -> 
            match checkLogicalRule user decision.LogicalRules with
            | true -> retrieveRecommendations user decision.Branches.Yes
            | false -> retrieveRecommendations user decision.Branches.No
        | Rejection -> []
        | Delay -> []
        | RejectionWithGrade g -> []
        | GuidelineProposal r -> [r]
        | Manifold srs -> srs |> List.collect (retrieveRecommendations user)       

    let rawRecommendationToUserRecommendation (gi: GuidelineInfo) (raw: RawRecommendation) =
        {
            ScreeningId = gi.Name 
            RecommendationId = Guid.NewGuid() |> string
            Importance = "Retrieve from JSON - content related"
            Type = "From Raw - JSON content"
            Name = raw.Text
            Why = "Retrieve from JSON - content related"
            What = "Retrieve from JSON - content related"
            When = DateTime.Now
            Where = {| Longitude = -74.006058; Latitude = 40.712772 |}
            Description = raw.Text + " " + "(Enrich from JSON - content related)"
            Risks = [ "from json"; "examples: "; "bleeding"; "death"; "local pain"; "nosocomial infection"; "skin rash"; "internal bleeding" ]
        }
    
    let recommendationToUserRecommendation (gi: GuidelineInfo) (reccom: Recommendation) =
         {
            ScreeningId = gi.Name 
            RecommendationId = Guid.NewGuid() |> string
            Importance = "Retrieve from JSON - content related"
            Type = reccom.Type |> string
            Name = reccom.Description
            Why = "Retrieve from JSON - content related"
            What = "Retrieve from JSON - content related"
            When = DateTime.Now
            Where = {| Longitude = -74.006058; Latitude = 40.712772 |}
            Description = reccom.Description + " " + "(Enrich from JSON - content related)"
            Risks = [ "from json"; "examples: "; "bleeding"; "death"; "local pain"; "nosocomial infection"; "skin rash"; "internal bleeding" ]
        }
    
    let makeUserRecommendation (user: User) (gd: GuidelineData) (recom: GuidelineRecommendation) =
        match recom with
        | Recommendation r -> 
            let crec = recommendationToUserRecommendation gd.Info r
            {
                GuidelineInfo = gd.Info
                UserRecommendations = [crec]
            }
        | GuidelineRecommendation.Multiple rs ->
            let crecs = rs |> List.map (recommendationToUserRecommendation gd.Info)
            {
                GuidelineInfo = gd.Info
                UserRecommendations = crecs
            }
        | GuidelineRecommendation.Single rs ->
            let crecs = rs |> List.map (recommendationToUserRecommendation gd.Info)
            {
                GuidelineInfo = gd.Info
                UserRecommendations = crecs
            }
        | GuidelineRecommendation.Raw r -> 
            let crec = rawRecommendationToUserRecommendation gd.Info r
            {
                GuidelineInfo = gd.Info
                UserRecommendations = [crec]
            }
    
    let retrieveAllGuidelinesRecommendations (user: User) =
        let rliColapse (user: User) (gd: GuidelineData) (rcs: GuidelineRecommendation list) =
            rcs 
            |> List.map (makeUserRecommendation user gd)
            |> fun xs -> { GuidelineInfo = gd.Info; UserRecommendations = xs |> List.collect (fun x -> x.UserRecommendations) }
        
        GUIDELINES_DATA
        |> Seq.map (fun g -> {| GuidelineData = g; Recommendation = retrieveRecommendations user g.Guideline |}) 
        |> Seq.map (fun r -> rliColapse user r.GuidelineData r.Recommendation)
        |> Seq.toList

    let retrieveRoadmap (user: User) (status: RoadmapStatus) =
        {
            UserId = user.Id
            Status = status
            Recommendations = retrieveAllGuidelinesRecommendations user
        }

    let rec retrieveNextQuestion (user: User) (guidelineId: int) =
        match guidelineId with
        | _ when guidelineId >= GUIDELINES_DATA.Length -> None
        | _ -> 
            match generateNextAction user GUIDELINES_DATA.[guidelineId].Guideline with
            | None -> retrieveNextQuestion user (guidelineId + 1)
            | Some x -> Some {| QuestionContext = x; CurrentGuidelineId = guidelineId |}

    let retrieveDecimalFromAnswer (answer: Answer) =
        match answer.Content with
        | Float r -> Some (decimal r)
        | _ -> None

    let retrieveBoolFromAnswer (answer: Answer) =
        match answer.Content with
        | Bool r -> Some r
        | _ -> None
    
    let updateUserFromAnswer (user: User) (questionStore: {| QuestionId: string; Question: SimpleQuestion; BiometricRules: BiometricRules |} list) (answer: Answer) =
        let source = questionStore |> List.find (fun q -> q.QuestionId = answer.SourceQuestionId)
        match source.BiometricRules with
        | Glycemia(_, _) -> 
            let biom = {| BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = retrieveDecimalFromAnswer answer |> Option.get; UoM = answer.UoM}; LastMod = answer.LastMod |}
            { user with Biometrics = biom::(user.Biometrics) }
        | Biometric(bt, comp, bm) -> 
            let biom = {| BiometricType = bt; BiometricMeasure = {Value = retrieveDecimalFromAnswer answer |> Option.get; UoM = answer.UoM}; LastMod = answer.LastMod |}
            { user with Biometrics = biom::(user.Biometrics) }
        | MedicalCondition mc when source.Question.QuestionType = QuestionType.YesNo -> 
             match retrieveBoolFromAnswer answer with
             | Some true -> { user with MedicalConditions = {| MedicalCondition = mc; LastMod = answer.LastMod |}::user.MedicalConditions }
             | Some false -> { user with RejectedMedicalConditions = {| RejectedMedicalCondition = mc; LastMod = answer.LastMod |}::user.RejectedMedicalConditions }
             | _ -> user // should throw an error here
        | BiometricRules.Score(st, comp, sm) -> 
            let score = {|ScoreType = st; ScoreMeasure = retrieveDecimalFromAnswer answer |> Option.get; LastMod = answer.LastMod|}
            {user with Scores = score::user.Scores}
        | _ -> user     

    let updateUserFromSeed (user: User) (seed: UserSeed) =
        if user.Id = seed.Id
        then 
            {
                user with
                    LastSeedMod = seed.LastSeedMod
                    Age = seed.DateBirth |> getAge
                    Country = seed.Country
                    DateBirth = seed.DateBirth
                    Height = seed.Height
                    Weight = seed.Weight
            }
        else failwith "Cannot update user with different ID!"  
    
    
    

    