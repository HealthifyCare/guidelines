module Parser
open Types
open System
open System.Text
open ShapeDataHelper

open FSharp.Data

type Token =
    | SimpleToken of string
    | ComposedToken of Token list
    | Empty

let rec extractMatching (x: string) (left: char) (right: char) =    
    let rec hfun cpos matches =
        if cpos = x.Length then failwith ("EOS - matching failed: " + x)
        match x.[cpos] with
        | c when c = left -> hfun (cpos + 1) (matches + 1)
        | c when c = right && matches = 1 -> cpos
        | c when c = right -> hfun (cpos + 1) (matches - 1)
        | _ -> hfun (cpos + 1) matches
    let endIndex = hfun 0 0
    {|Token = x.[..endIndex] |> trim; Rest = x.[endIndex + 1..] |> trim|}

let extract (s: string)(endStr: string) =
    let endIndex = s.IndexOf(endStr)
    let token = s.[..endIndex]
    let rest = s.[endIndex + 1 ..]
    {|Token = token |> trim; Rest = rest |> trim|}

let extractToNextToken (s: String) =
    let validPredefined = ["NOT"; "AND"; "OR"]
    let nextTokensIndex = 
        validPredefined 
        |> List.map (fun token -> s.IndexOf token)
        |> List.filter (fun i -> i > 0)        
    match nextTokensIndex with
    | [] -> {|Token = s; Rest = "" |}
    | xs ->
        let i = xs |> List.min
        {| Token = s.[..i-1] |> trim; Rest = s.[i..] |> trim |}

let rec tokenize (s: string) =
    match s |> trim with
    | "" -> [Empty]
    | x when x.StartsWith("NOT") -> (SimpleToken "NOT")::(tokenize x.[3..])
    | x when x.StartsWith("[") ->
        let extracted = extractMatching x '[' ']'
        (SimpleToken extracted.Token)::(tokenize extracted.Rest)
    | x when x.StartsWith("(") ->
        let extracted = extractMatching x '(' ')'
        ComposedToken (tokenize extracted.Token.WithDroppedExtremes)::(tokenize extracted.Rest)
    | x when x.StartsWith("AND") -> (SimpleToken "AND")::(tokenize x.[3..])
    | x when x.StartsWith("OR") -> (SimpleToken "OR")::(tokenize x.[2..])
    | x ->
        let simpleTextNextToken = extractToNextToken x
        (SimpleToken simpleTextNextToken.Token)::(tokenize simpleTextNextToken.Rest)



[<Literal>]
let TemplatePath = DATADIR + "Rh(D) incompatibility (v2).csv"

type ShapeData = CsvProvider<TemplatePath>

let extractRows (path: string) : (ShapeData.Row list) =
    let rows = ShapeData.Load path |> fun x -> x.Rows
    rows |> Seq.toList



let parseComparator (s: string) =
    let comps = [ (">=", GreaterThanOrEqual); ("<=", LowerThanOrEqual); (">", GreaterThan); ("<", LowerThan) ]
    let comp = comps |> List.tryFind(fun (c, t) -> s.Contains c)
    match comp with
    | None -> None
    | Some (c,t) -> 
        let [|a;b|] = s.Split(c)
        let withLetters = b |> String.exists(fun c -> c |> Char.IsLetter)
        let numValue, uom = 
            match withLetters with
            | true -> 
                let numPart = s |> Seq.toList |> Seq.takeWhile (fun c -> not (c = ' ' || c |> Char.IsLetter)) |> (fun chars -> String.Join("", chars))
                let uomPart = s |> Seq.toList |> Seq.skipWhile (Char.IsLetter >> not) |> (fun chars -> String.Join("", chars))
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
    | true ->
        let sex = s.Split("=").[1] |> trimlow
        match sex with
        | "m" -> Sex Male |> Some
        | "f" -> Sex Female |> Some
        | x -> Sex (Other x) |> Some
    | false -> None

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
    

let logicalParser (content: ShapeData.Row) =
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
    
    let rec hfun (text: string) =
        match text |> trim with              
        
        | x when x.Contains("AND") ->            
            x.Split("AND")
            |> Array.toList
            |> List.map hfun
            |> rulesAnd
        | x when x.Contains("OR") ->            
            x.Split("OR")
            |> Array.toList
            |> List.map hfun
            |> rulesOr
            
        
    hfun (content.``Text Area 1``)        
            

    



