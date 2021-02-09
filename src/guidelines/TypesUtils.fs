namespace Guidelines

module TypesUtils =
    
    open System
    open Guidelines    
    open Types
    open ShapeDataHelper
    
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
                            raise (ICD10ParsingError(sprintf "Could not parse ICD10: %A" c))
                    else
                        raise (ICD10ParsingError(sprintf "Could not parse ICD10: %A" c))
            | _ -> None
        with
        | ICD10ParsingError str -> printfn "\n---> Exception! %s " str; None 