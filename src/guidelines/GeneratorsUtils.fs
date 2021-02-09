namespace Guidelines

module GeneratorsUtils =
    
    open Types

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
            | Some gly -> Some (comparatorCheck comparator gly.BiometricMeasure measure) // TODO - make sure you create convertor for uoms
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
            | Some bio -> Some (comparatorCheck comp bio.BiometricMeasure measure) //TODO: also check UOM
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
            