namespace Guidelines

module TypesUtils =
    
    open System
    open Guidelines    
    open Types
    open ShapeDataHelper
    open Logger
    
    let logger = Logger.Logger("TypesUtils")
    
    let KG_TO_POUND_RATIO = Decimal(2.2046)
    let POUND_TO_KG_RATIO = Decimal(0.453592)
    
    let CM_TO_INCH = Decimal(0.393701)
    
    let CM_TO_METER_RATIO = Decimal(0.01)
    let INCH_TO_METER_RATIO = Decimal(0.0254)
    let FOOT_TO_METER_RATIO = Decimal(0.3048)
    

    let CM_TO_FOOT_RATIO = Decimal(0.0328084)
    let INCH_TO_FOOT_RATIO = Decimal(0.083333336)
    let METER_TO_FOOT_RATIO = Decimal(3.28084)
    
    let getAge' (d_now : DateTime) (d_input : DateTime) =
        match d_now > d_input with
        | true ->
            let months = 12 * (d_now.Year - d_input.Year) + (d_now.Month - d_input.Month)
            let days, years, months' =
                match d_now.Day < d_input.Day with
                | true ->
                      let days = DateTime.DaysInMonth(d_input.Year, d_input.Month) - d_input.Day + d_now.Day
                      let years = (months - 1) / 12
                      let months' = (months - 1) - years * 12
                      days, years, months'
                | false ->
                       let days = d_now.Day - d_input.Day
                       let years = months / 12
                       let months' = months - years * 12
                       days, years, months'
            Years (Math.Round (decimal years + decimal months' / 12m + decimal days / 365m, 2))
        | false -> Years 0m
        
    let getAge = getAge' getDateTimeNow
    
    let parseICD (s: string) =
        try
            match s with
            | t when t.Contains(LEFT_BRACKET) && t.Contains(RIGHT_BRACKET) ->
                match t with
                | c ->
                    if c.Contains(ICD_DELIMITER) then
                        let [|code; description|] = c.Replace(LEFT_BRACKET, "").Replace(RIGHT_BRACKET, "").Split(ICD_DELIMITER)
                        if isICD10_CM code then
                            {Code = code.ToUpper() |> trim; Description = description |> trim} |> Some
                        elif isICD10_PCS code then
                            {Code = code.ToUpper() |> trim; Description = description |> trim} |> Some
                        else
                            logger.debug("parseICD()", [c], "Could not parse ICD10")
                            None
                    else
                        logger.debug("parseICD()", [c], "Could not parse ICD10")
                        None
            | _ -> None
        with
        | ICD10ParsingError str -> printfn "\n---> Exception! %s " str; None
    
    let toLbs (biometricMeasure:BiometricMeasure) =
            match biometricMeasure.UoM with
            | Some "lbs" -> {Value = Math.Round(biometricMeasure.Value, 2); UoM = Some "lbs"}
            | Some "kg" ->
                {Value = Math.Round(biometricMeasure.Value * KG_TO_POUND_RATIO, 2); UoM = Some "lbs"}
            | Some other -> failwith (sprintf "Invalid Unit of Measurement: %s" other)
            | None -> failwith (sprintf "No Unit of Measurement")
    
    let toKg (biometricMeasure:BiometricMeasure) =
            match biometricMeasure.UoM with
            | Some "kg" -> {Value = Math.Round(biometricMeasure.Value, 2); UoM = Some "kg"}
            | Some "lbs" ->
                {Value = Math.Round(biometricMeasure.Value * POUND_TO_KG_RATIO, 2); UoM = Some "kg"}
            | Some other -> failwith (sprintf "Invalid Unit of Measurement: %s" other)
            | None -> failwith (sprintf "No Unit of Measurement")
        
    let toFeet (biometricMeasure:BiometricMeasure) =
        match biometricMeasure.UoM with
        | Some "ft" -> {Value = Math.Round(biometricMeasure.Value, 2); UoM = Some "ft"}
        | Some "m" ->
            {Value = Math.Round(biometricMeasure.Value * METER_TO_FOOT_RATIO, 2); UoM = Some "ft"}
        | Some "cm" -> {Value = Math.Round(biometricMeasure.Value * CM_TO_FOOT_RATIO, 2); UoM = Some "ft"}
        | Some "in" -> {Value = Math.Round(biometricMeasure.Value * INCH_TO_FOOT_RATIO, 2); UoM = Some "ft"}
        | Some other -> failwith (sprintf "Invalid Unit of Measurement: %s" other)
        | None -> failwith (sprintf "No Unit of Measurement")
        
    let toMeters (biometricMeasure:BiometricMeasure) =
        match biometricMeasure.UoM with
        | Some "m" -> {Value = Math.Round(biometricMeasure.Value, 2); UoM = Some "m"}
        | Some "ft" ->
            {Value = Math.Round(biometricMeasure.Value * FOOT_TO_METER_RATIO, 2); UoM = Some "m"}
        | Some "cm" -> {Value = Math.Round(biometricMeasure.Value * CM_TO_METER_RATIO, 2); UoM = Some "m"}
        | Some "in" -> {Value = Math.Round(biometricMeasure.Value * INCH_TO_METER_RATIO, 2); UoM = Some "m"}
        | Some other -> failwith (sprintf "Invalid Unit of Measurement: %s" other)
        | None -> failwith (sprintf "No Unit of Measurement")
        
    let ageToYears (age:AgeMeasure) =
        match age with
        | Years y -> Math.Round(y, 1, MidpointRounding.AwayFromZero)
        | Months m -> Math.Round(m / 12M, 1, MidpointRounding.AwayFromZero)
        | Weeks w -> Math.Round(w / 4M / 12M, 1, MidpointRounding.AwayFromZero)
        
    let ageToMonths (age:AgeMeasure) =
        match age with
        | Years y -> Math.Round(y * 12M, 1, MidpointRounding.AwayFromZero)
        | Months m -> Math.Round(m, 1, MidpointRounding.AwayFromZero)
        | Weeks w -> Math.Round (w / 4M, 1, MidpointRounding.AwayFromZero)
        
    let getFirstDigit (number:decimal) =
        Decimal.Parse (number.ToString().Substring(0, 1)) 