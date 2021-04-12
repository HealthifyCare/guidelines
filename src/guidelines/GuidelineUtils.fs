namespace Guidelines

module GuidelineUtils =
    
    open System
    open Guidelines    
    open Types
    open Deedle
    open TypesUtils
    
    let calculateBMI (weight:BiometricMeasure) (height:BiometricMeasure) =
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
        let ageInMonths = match age with
            | Years y -> y * 12M
            | Months m -> m
            | Weeks w -> w / 4M
        
        match ageInMonths with
        | _ when ageInMonths >= (2M * 12M) && ageInMonths <= (20M * 12M) ->
            let dataPath =
                match sex with
                | Male ->    
                    DATADIR + "US Weight Status - BMI Percentiles (2 to 20 years) - Male.csv"
                | Female ->
                    DATADIR + "US Weight Status - BMI Percentiles (2 to 20 years) - Female.csv"
                | _ -> failwith "User Sex does not match."
                    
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
                


