module Parser
open Types
open System
open System.Text
open ShapeDataHelper
open FSharp.Data
open Tokenizer

[<Literal>]
let TemplatePath = DATADIR + "Rh(D) incompatibility (v2).csv"

type ShapeData = FSharp.Data.CsvProvider<TemplatePath>

let extractRows (path: string) : (ShapeData.Row list) =
    let rows = ShapeData.Load path |> fun x -> x.Rows
    rows |> Seq.toList

let parseComparator (s: string) =
    printfn "%A" s
    let comps = [ (">=", GreaterThanOrEqual); ("<=", LowerThanOrEqual); (">", GreaterThan); ("<", LowerThan) ]
    let comp = comps |> List.tryFind(fun (c, t) -> s.Contains c)
    match comp with
    | None -> None
    | Some (c,t) -> 
        let [|a;b|] = s.Split(c)
        let withLetters = b |> String.exists(fun c -> c |> Char.IsLetter || c = '%')
        let numValue, uom = 
            match withLetters with
            | true -> 
                let numPart = b |> trim |> Seq.toList |> Seq.takeWhile (fun c -> not (c = ' ' || c |> Char.IsLetter || c = '%')) |> (fun chars -> String.Join("", chars))
                printfn "%A" numPart
                let uomPart = b |> trim |> Seq.toList |> Seq.skipWhile ((fun c -> Char.IsLetter c || c = '%') >> not) |> (fun chars -> String.Join("", chars))
                numPart |> Decimal.Parse, Some (trim uomPart)
            | false -> b |> Decimal.Parse, None

        match (trimlow a, numValue, uom) with
        | "age", age, None -> Age(t, Years age) |> Some
        | "age", age, Some uom when uom.Contains("week") -> Age(t, Weeks age) |> Some
        | "age", age, Some uom when uom.Contains("month") -> Age(t, Months age) |> Some
        | "bmi", score, None -> Score(BMI, t, score) |> Some
        | s, numValue, uom -> Biometric(Specified s, t, { Value = numValue; UoM = uom}) |> Some

let parseSex (s: string) =
    match s |> trimlow |> fun x -> x.StartsWith "sex" with
    | true when s.Contains("=") ->
        let sex = s.Split("=").[1] |> trimlow
        match sex with
        | "m" -> Sex Male |> Some
        | "f" -> Sex Female |> Some
        | x -> Sex (Other x) |> Some
    | _ -> None

let parseMedicalCondition (s: string) =
    match s with
    | x when x.Contains("[") && x.Contains("]") && x.Contains(":") ->
        let [|code; description|] = x.Replace("[", "").Replace("]", "").Split(":")
        MedicalCondition (ICD {Code = code; Description = description |> trim}) |> Some
    | x ->
        let description = x.Replace("[", "").Replace("]", "") |> trim
        MedicalCondition (MedicalCondition.Other description) |> Some

let parseBiometricRule (s: string) =
    let parsers = seq { parseComparator; parseSex; parseMedicalCondition }
    parsers |> Seq.map (fun f -> f s) |> Seq.filter Option.isSome |> Seq.head |> Option.get
    

let decisionParser (tokens: Token list) =
    let rec rulesAnd (xs: LogicalRules list) =
        match xs with
        | [] -> failwith "Empty is not valid option"
        | [x] -> x
        | [x; y] -> AND(x, y)
        | _ -> All xs
        
    let rec rulesOr (xs: LogicalRules list) =
        match xs with
        | [] -> failwith "Empty is not valid option"
        | [x] -> x
        | [x; y] -> OR(x, y)
        | _ -> Any xs
    
    let rec hfun (tokens: Token list) =
        match tokens with
        | SimpleToken tkn::[] -> Singlet(parseBiometricRule tkn)
        | ComposedToken tokens'::[] -> hfun tokens'
        | tkn::Empty::[] -> hfun [tkn]        
        | tkn::SimpleToken "AND"::xs -> AND(hfun [tkn], hfun xs)
        | tkn::SimpleToken "OR"::xs -> OR(hfun [tkn], hfun xs)
        | SimpleToken "NOT"::tkn::[] -> Not(hfun [tkn])
        | SimpleToken "NOT"::tkn::Empty::[] -> Not(hfun [tkn])
        | SimpleToken "NOT"::tkn::SimpleToken "AND"::xs -> AND(hfun [SimpleToken "NOT"; tkn], hfun xs)
        | SimpleToken "NOT"::tkn::SimpleToken "OR"::xs -> OR(hfun [SimpleToken "NOT"; tkn], hfun xs)
        | _ -> failwith ("Unmatched token: " + (tokens |> string))
        
    hfun tokens