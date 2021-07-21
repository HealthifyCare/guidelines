namespace Guidelines

open Logger

module GuidelineUtils =
    
    open System
    open Guidelines    
    open Types
    open Deedle
    open TypesUtils
    
    let logger = Logger.Logger("GuidelineUtils")
    
    let calculateBMI (weight:BiometricMeasure) (height:BiometricMeasure) =
        logger.debug("calculateBMI()")
        
        let weight = toKg weight
        let height = toMeters height
        
        Math.Round((weight.Value / height.Value / height.Value), 1)
        
    (* Body mass index measurement is the recommended screening test for obesity.
       Body mass index percentile is plotted on growth charts, such as those developed by the CDC,
       which are based on US-specific, population-based norms for children 2 years and older.
       Obesity is defined as an age- and sex-specific BMI in the 95th percentile or greater.
       
       https://www.cdc.gov/growthcharts/cdc_charts.htm
       https://www.uspreventiveservicestaskforce.org/uspstf/document/RecommendationStatementFinal/obesity-in-children-and-adolescents-screening
       https://www.cdc.gov/growthcharts/html_charts/bmiagerev.htm
    *)
    let assessWeightStatus (userBMI:Decimal) (age:AgeMeasure) (sex:SexMeasure) =
        logger.debug("assessWeightStatus()")
        
        let ageInMonths = ageToMonths age
        
        match ageToMonths with
        | _ when ageInMonths >= (2M * 12M) && ageInMonths <= (20M * 12M) ->
            let dataPath =
                match sex with
                | Male ->    
                    DATA_DIR + "US Weight Status - BMI Percentiles (2 to 20 years) - Male.csv"
                | Female ->
                    DATA_DIR + "US Weight Status - BMI Percentiles (2 to 20 years) - Female.csv"
                | _ ->
                    logger.error("ageToMonths", [], "User Sex does not match.")
                    failwith "User Sex does not match."
                    
            let childrenPercentiles = Frame.ReadCsv(dataPath).IndexRows<decimal>("Age (in months)")
            let matchingRow = childrenPercentiles |> Frame.lookupRow ageInMonths Lookup.ExactOrSmaller
            
            let p95 = matchingRow.["95th Percentile BMI Value"]
            let p85 = matchingRow.["85th Percentile BMI Value"]
            let p5 = matchingRow.["5th Percentile BMI Value"]
            
            match userBMI with
            | bmi when bmi < p5 -> UnderWeight
            | bmi when bmi >= p5 && bmi < p85 -> NormalWeight
            | bmi when bmi >= p85 && bmi < p95 -> OverWeight
            | bmi when bmi >= p95 -> Obese
            
        | _ ->
            match userBMI with
            | bmi when bmi < 18.5M -> UnderWeight
            | bmi when bmi >= 18.5M && bmi <= 24.9M -> NormalWeight
            | bmi when bmi >= 25M && bmi <= 29.9M -> OverWeight
            | bmi when bmi >= 30M -> Obese
    
    (*
    Development and validation of a simple questionnaire to facilitate identification of women likely
    to have low bone density. (SCORE)
    
    Lydick E, Cook K, Turpin J, Melton M, Stine R, Byrnes C.; 1998
    
    Threshold: totalScore >= 6
    *)
    let simpleCalculatedOsteoporosisRiskEstimation (age:AgeMeasure)
                                                   (weight:BiometricMeasure)
                                                   (isNotBlack:bool) //Other "Black"
                                                   (hasRheumatoidArthritis:bool) //M06.9: Rheumatoid arthritis, unspecified
                                                   (neverReceivedEstrogen:bool) //Z79.890 Ever estrogen use
                                                   (numberOfNonTraumaticFracturesAfter45:int) = //Biometric Specified "nontraumatic rib/wrist/hip fractures"
        logger.debug("simpleCalculatedOsteoporosisRiskEstimation()")
            
        let notBlackScore = if isNotBlack then 5 else 0
        let rheumatoidArthritisScore = if hasRheumatoidArthritis then 4 else 0
        let historyOfFracturesScore = Math.Min(numberOfNonTraumaticFracturesAfter45 * 4, 12)
        let ageScore = int(3M * getFirstDigit (ageToYears age))
        let estrogenScore = if neverReceivedEstrogen then 1 else 0
        let weightScore = int(-1M * (toKg weight).Value / 10M) 
        
        let totalScore = notBlackScore + rheumatoidArthritisScore + historyOfFracturesScore + ageScore
                         + estrogenScore + weightScore
                         
        totalScore
    (*
    Development and validation of the Osteoporosis Risk Assessment Instrument to facilitate selection
    of women for bone densitometry. (ORAI)
    
    Suzanne M. Cadarette, Susan B. Jaglal, Nancy Kreiger,
    Warren J. McIsaac, Gerarda A. Darlington, Jack V. Tu.
    
    Threshold: totalScore >= 9
    *)
    let osteoporosisRiskAssessmentInstrument (age:AgeMeasure)
                                             (weight:BiometricMeasure)
                                             (noCurrentEstrogenUse:bool) = //Z79.890: Current estrogen use
        logger.debug("osteoporosisRiskAssessmentInstrument()")
        
        let ageInYears = ageToYears age
        let ageScore =
            match ageInYears with
            | _ when ageInYears >= 75M -> 15
            | _ when ageInYears >= 65M && ageInYears <= 74M -> 9
            | _ when ageInYears >= 55M && ageInYears <= 64M -> 5
            | _ when ageInYears <= 54M -> 0
            
        let weightInKg = toKg weight
        
        let weightScore =
            match weightInKg with
            | _ when ageInYears < 60M -> 9
            | _ when ageInYears >= 60M && ageInYears <= 69M -> 3
            | _ when ageInYears >= 70M -> 0

        let estrogenScore = if noCurrentEstrogenUse then 2 else 0
        
        let totalScore = ageScore + weightScore + estrogenScore
                 
        totalScore
        
    (*
    
    Development and assessment of the Osteoporosis Index of Risk (OSIRIS) to facilitate
    selection of women for bone densitometry.
    
    Sedrine WB, Chevallier T, Zegels B, et al.
    
    Threshold: totalScore < 1
    
    *)
    let osteoporosisIndexOfRisk (age:AgeMeasure)
                                (weight:BiometricMeasure)
                                (currentEstrogenUse:bool)
                                (priorLowImpactFracture:bool)= //Other "prior low-impact fracture"
        logger.debug("osteoporosisIndexOfRisk()")
        
        let ageInYears = ageToYears age
        let weightInKg = toKg weight

        let ageScore = ageInYears * -0.2M
        let weightScore = weightInKg.Value * 0.2M
        let estrogenScore = if currentEstrogenUse then 2M else 0M
        let priorLowImpactFracture = if priorLowImpactFracture then -2M else 0M
        
        let totalScore = ageScore + weightScore + estrogenScore + priorLowImpactFracture
                 
        totalScore            
        
        
    (*
    
    A Simple Tool to Identify Asian Women at Increased Risk of Osteoporosis (OST)
    
    L. K. H. Koh, W. Ben Sedrine, T. P. Torralba, A. Kung, S. Fujiwara, S. P. Chan, Q. R. Huang,
    R. Rajatanavin, K. S. Tsai, H. M. Park and J. Y. Reginster
    
    Threshold: totalScore < 2
    *)
    let osteoporosisSelfAssessmentTool (age:AgeMeasure)
                                (weight:BiometricMeasure) =
        logger.debug("osteoporosisSelfAssessmentTool()")
        
        let ageInYears = ageToYears age
        let weightInKg = toKg weight
        
        int((weightInKg.Value - ageInYears) * 0.2M)


