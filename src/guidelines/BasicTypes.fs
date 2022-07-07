namespace Guidelines

module BasicTypes =
    
    open System
    open Fleece.Newtonsoft
    open Logger
    open FSharpPlus
    open Fleece.Newtonsoft.Operators

    let logger = Logger.Logger("BasicTypes")
    
    type AgeMeasure =
        | Years of decimal
        | Months of decimal
        | Weeks of decimal
    with
        override this.ToString() =
            match this with
            | Years y -> string y + " Years"
            | Months m -> string m + " Months"
            | Weeks w -> string w + " Weeks"
            
        static member FromString (s: string) =
            match toTitleCase s with
            | _ when s.EndsWith("Years") -> Years (Decimal.Parse(s.Replace("Years", "")))
            | _ when s.EndsWith("Months") -> Months (Decimal.Parse(s.Replace("Months", "")))
            | _ when s.EndsWith("Weeks") -> Weeks (Decimal.Parse(s.Replace("Weeks", "")))
            | _ ->
                logger.error("AgeMeasure.FromString()", [s], "Invalid AgeMeasure:")
                failwith (sprintf "Invalid AgeMeasure: %s" s)
        
        static member ToJson t =
            JString (t.ToString())
        
        static member OfJson j =
            match j with
            | JString s -> Ok (AgeMeasure.FromString s)
            | _ ->
                logger.error("AgeMeasure.OfJson()", [j], "Jstring expected in AgeMeasure:")
                Error (Uncategorized (sprintf "Jstring expected in: %A" j))
                
    type ICD = {
        Code: string
        Description: string
    } with
    
        override this.ToString() =  
            this.Code + " " + (this.Description |> firstLetterUp)
            
        static member FromString (s: string) =
            let tokens = (s |> trim).Split(" ")
            {Code = tokens.[0].ToUpper() |> trim ; Description = s.Replace(tokens.[0], "") |> firstLetterUp |> trim }
            
        static member JsonObjCodec =
            fun cd desc -> {
                Code = cd
                Description = desc                
            }
            <!> jreq "Code" (Some << fun x -> x.Code)
            <*> jreq "Description" (Some << fun x -> x.Description |> firstLetterUp)
            
    type BiometricMeasure = {
        Value: decimal
        UoM: string option
    } with
    
        override this.ToString() =
            match this.UoM with
            | Some uom -> this.Value.ToString() + " " + this.UoM.Value
            | None -> this.Value.ToString()
        
        static member FromString (s:string) =
            let tokens = s.Split(" ")
            
            match tokens.Length with
            | 2 -> {Value = Decimal.Parse(tokens.[0]); UoM = Some tokens.[1]}
            | 1 -> {Value = Decimal.Parse(tokens.[0]); UoM = None}
            | _ ->
                logger.error("BiometricMeasure.FromString()", [s], "Invalid BiometricMeasure:")
                failwith (sprintf "Invalid BiometricMeasure: %s" s)
            
        static member JsonObjCodec =
            fun va uom -> {
                Value = va
                UoM = if uom = "NA" then None else Some uom
            }
            <!> jreq "Value" (Some << fun bm -> bm.Value)
            <*> jreq "UoM" (Some << fun bm -> if bm.UoM |> Option.isNone then "NA" else bm.UoM |> Option.get)            
