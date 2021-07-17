namespace Guidelines

open Logger

module GeneratorsUtils =
    
    open Types
    
    let logger = Logger.Logger("GeneratorsUtils")

    let compareValues (comparator: Comparator) x y =
        logger.debug("compareValues", [comparator], "comparator")
        match comparator with
        | GreaterThan -> x > y
        | LowerThan -> x < y
        | EqualTo -> x = y
        | GreaterThanOrEqual -> x >= y
        | LowerThanOrEqual -> x <= y
        
    let compareBiometricRule (user: User) (biometricRules: BiometricRules) =
        logger.debug("compareBiometricRule", [user, biometricRules], "biometricRules")
        match biometricRules with
        | Age(comparator, ageMeasure) -> Some (compareValues comparator user.Age ageMeasure)
        | Glycemia(comparator, biometricMeasure) ->
            let glycemiaOption = user.Biometrics |> List.tryFind (fun biometricStore -> biometricStore.BiometricType = BiometricType.Glycemia)
            match glycemiaOption with
            | None -> None
            | Some biometricStore -> Some (compareValues comparator biometricStore.BiometricMeasure biometricMeasure) // TODO - make sure you create convertor for uoms
        | Sex sexMeasure -> Some (user.Sex = sexMeasure)
        | MedicalCondition medicalCondition -> 
            let medicalConditionOption = user.MedicalConditions |> List.exists (fun medicalConditionStore -> medicalConditionStore.MedicalCondition = medicalCondition)
            match medicalConditionOption with
            | true -> Some true
            | false -> 
                match user.RejectedMedicalConditions |> List.exists (fun rejectedMedicalConditionStore -> rejectedMedicalConditionStore.RejectedMedicalCondition = medicalCondition) with
                | true -> Some false
                | false -> None
        | Biometric(biometricType, comparator, biometricMeasure) -> 
            let biometricStoreOption = user.Biometrics |> List.tryFind (fun x -> x.BiometricType = biometricType)
            match biometricStoreOption with
            | None -> None
            | Some biometricStore -> Some (compareValues comparator biometricStore.BiometricMeasure biometricMeasure) //TODO: also check UOM
        | BiometricRules.Score(scoreType, comparator, scoreMeasure) ->
            let scoreStoreOption = user.Scores |> List.tryFind (fun x -> x.ScoreType = scoreType)
            match scoreStoreOption with
            | None -> None
            | Some scoreStore -> Some(compareValues comparator scoreStore.ScoreMeasure scoreMeasure)
    
    let rec compareLogicalRule (user: User) (logicalRules: LogicalRules) =
        logger.debug("compareLogicalRule", [user, logicalRules], "user, logicalRules")
        match logicalRules with
        | Singlet biometricRules -> 
            match compareBiometricRule user biometricRules with
            | None -> false
            | Some comparisonValue -> comparisonValue
        | Not logicalRules -> not (compareLogicalRule user logicalRules)            
        | AND(firstLogicalRules, secondLogicalRules) -> 
            let comparisonValue = compareLogicalRule user firstLogicalRules
            match comparisonValue with
            | false -> false
            | true -> compareLogicalRule user secondLogicalRules
        | OR(firstLogicalRules, secondLogicalRules) ->
            let comparisonValue = compareLogicalRule user firstLogicalRules
            match comparisonValue with
            | true -> true
            | false -> compareLogicalRule user secondLogicalRules
        | Any logicalRulesList ->
            let comparisonValueList = logicalRulesList |> List.map (compareLogicalRule user)
            let atLeastOneTrue = comparisonValueList |> List.tryFind id
            match atLeastOneTrue with
            | Some _ -> true
            | None -> false
        | All logicalRulesList ->
            let comparisonValuesList = logicalRulesList |> List.map (compareLogicalRule user)
            comparisonValuesList |> List.forall id
            