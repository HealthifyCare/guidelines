namespace Guidelines

open System.Collections.Generic
open FSharpPlus
open Microsoft.FSharp.Reflection

module Parser =
    open Types
    open System
    open ShapeDataHelper
    open Tokenizer
    open Utils
    open FileUtils
    open TypesUtils
    
    let RecommendationImportanceDictionary = Dictionary<string, string>()
    let recommendationImportanceCases = FSharpType.GetUnionCases typeof<RecommendationImportance>
    
    for case in recommendationImportanceCases do
        RecommendationImportanceDictionary.Add(case.Name.ToLower(), case.Name)


    let parseComparator (s: string) =    
        let availableComparators = [ (">=", GreaterThanOrEqual); ("<=", LowerThanOrEqual); (">", GreaterThan); ("<", LowerThan) ]
        let foundComparator = availableComparators |> List.tryFind(fun (comparatorSymbol, _) -> s.Contains comparatorSymbol)
        match foundComparator with
        | None -> None
        | Some (comparatorSymbol, comparatorCaseIdentifier) -> 
            let [|leftVariable; rightVariable|] = s.Split(comparatorSymbol)
            let withLetters = rightVariable |> String.exists(fun c -> c |> Char.IsLetter || c = '%')
            let numValue, uom = 
                match withLetters with
                | true -> 
                    let numPart = rightVariable |> trim |> Seq.toList |> Seq.takeWhile (fun c -> not (c = ' ' || c |> Char.IsLetter || c = '%')) |> (fun chars -> String.Join("", chars))
                    let uomPart = rightVariable |> trim |> Seq.toList |> Seq.skipWhile ((fun c -> Char.IsLetter c || c = '%') >> not) |> (fun chars -> String.Join("", chars))
                    numPart |> Decimal.Parse, Some (trim uomPart)
                | false -> rightVariable |> Decimal.Parse, None

            match (trimlow leftVariable, numValue, uom) with
            | "age", age, None -> Age(comparatorCaseIdentifier, Years age) |> Some
            | "age", age, Some uom when uom.Contains("week") -> Age(comparatorCaseIdentifier, Weeks age) |> Some
            | "age", age, Some uom when uom.Contains("month") -> Age(comparatorCaseIdentifier, Months age) |> Some
            | "age", age, Some uom when uom.Contains("year") -> Age(comparatorCaseIdentifier, Years age) |> Some
            | "bmi", score, None -> Score(BMI, comparatorCaseIdentifier, score) |> Some
            | "ost score", score, None -> Score(OST, comparatorCaseIdentifier, score) |> Some
            | "orai score", score, None -> Score(ORAI, comparatorCaseIdentifier, score) |> Some
            | "osiris score", score, None -> Score(OSIRIS, comparatorCaseIdentifier, score) |> Some
            | "score score", score, None -> Score(SCORE, comparatorCaseIdentifier, score) |> Some
            | "frax", score, None -> Score(FRAX, comparatorCaseIdentifier, score) |> Some
            | biometricTypeRaw, biometricValue, biometricUoM ->
                let biometricType =
                    match biometricTypeRaw with
                    | "sbp" | "systolic blood pressure" -> BiometricType.SBP 
                    | "dbp" -> BiometricType.DBP
                    | "diastolic blood pressure" | "glycemia" -> BiometricType.DBP
                    | other -> BiometricType.Specified (other.ToUpper()) 
                
                Biometric(biometricType, comparatorCaseIdentifier, { Value = biometricValue; UoM = biometricUoM}) |> Some

    let parseSex (s: string) =
        match s |> trimlow |> fun x -> x.StartsWith "sex" with
        | true when s.Contains(EQUAL_SIGN) ->
            let sex = s.Split(EQUAL_SIGN).[1] |> trimlow
            match sex with
            | "m" -> Sex Male |> Some
            | "f" -> Sex Female |> Some
            | x -> Sex (Other x) |> Some
        | _ -> None
    
    let parseMedicalCondition (s: string) =
        // printfn "%A" s
        match s with
        | x when x.Contains(LEFT_BRACKET) && x.Contains(RIGHT_BRACKET) && x.Contains(ICD_DELIMITER) ->
            let [|code; description|] = x.Replace(LEFT_BRACKET, "").Replace(RIGHT_BRACKET, "").Split(ICD_DELIMITER)
            MedicalCondition (ICD {Code = code; Description = description |> trim}) |> Some
        | x ->
            let description = x.Replace(LEFT_BRACKET, "").Replace(RIGHT_BRACKET, "") |> trim
            MedicalCondition (MedicalCondition.Other description) |> Some

    let parseBiometricRule (s: string) =
        let parsers = seq { parseComparator; parseSex; parseMedicalCondition }
        parsers |> Seq.map (fun f -> f s) |> Seq.filter Option.isSome |> Seq.head |> Option.get
        
    let skeletonParser (xs: GuidelineShapeDataProvider.Row list) =
        let nodesNames = NODE_NAMES
        let nodesMap =
            xs
            |> List.filter (fun x -> nodesNames |> List.exists (fun node -> node = (x.Name.Trim())))
            |> List.map (fun x -> x.Id, x.Name.Trim() |> NodeType.FromString)
            |> Map.ofList
        let lines =
            xs
            |> List.filter (fun x -> x.Name.Trim() = LINE)
            |> List.map (fun x -> x.``Line Source`` |> int, x.``Line Destination`` |> int, x.``Text Area 1``)    
        let linesMap =
            lines
            |> List.groupBy (fun (s,d,branch) -> s)
            |> Map.ofList
        
        let rec makeSkeleton (node: int) =
            //printfn "Node %A" node
            let makeMultipleSkeleton xs = 
                match xs with
                | [(_,d,_)] -> makeSkeleton d
                | xs' -> xs' |> List.map (fun (_,d,_) -> makeSkeleton d) |> Multiple
            
            if not (linesMap.ContainsKey node)
            then 
                match nodesMap.[node] with
                | NodeType.Delay -> Delay (NodeIndex node)
                | NodeType.Terminator -> Terminator (NodeIndex node)
                | x -> failwith ("Should not happen " + x.ToString())
            
            else
                let currentNode =
                    linesMap.[node]
                    |> List.sortByDescending (fun (_,_,z) -> z)
                // printfn "%A -- %A" nodesMap.[node] currentNode
                match currentNode with
                | [(_,d,_);(_,d',_)] when nodesMap.[node] = NodeType.Decision -> Decision(NodeIndex node, makeSkeleton d, makeSkeleton d')
                | xs when nodesMap.[node] = NodeType.Decision -> 
                    let (yes, no) = xs |> List.partition (fun (_, _, x) -> x = "Yes")
                    let yesSkeleton = makeMultipleSkeleton yes
                    let noSkeleton = makeMultipleSkeleton no
                    Decision(NodeIndex node, yesSkeleton, noSkeleton)
                | [(_,d,_)] when nodesMap.[node] = NodeType.Process -> Process (NodeIndex node, makeSkeleton d)
                | [(_,d,_)] when nodesMap.[node] = NodeType.Delay -> Delay (NodeIndex node)
                | [(_,d,_);(_,d',_)] when nodesMap.[node] = NodeType.Process -> Process (NodeIndex node, Multiple [makeSkeleton d; makeSkeleton d'])
                | [(_,d,_);(_,d',_); (_,d'',_)] when nodesMap.[node] = NodeType.Process -> Process (NodeIndex node, Multiple [makeSkeleton d; makeSkeleton d'; makeSkeleton d''])
        
        let sources = lines |> List.map (fun (s, _, _) -> s) |> List.distinct
        let destinations = lines |> List.map (fun (_,d,_) -> d) |> List.distinct
        let origin = sources |> List.find (fun x -> destinations |> List.contains x |> not)
        makeSkeleton origin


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
        
        let detokenize token =
            match token with
            | SimpleToken tkn -> tkn
            | _ -> failwith ("not a simple token")
        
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
            | SimpleToken "|MS|"::tkn::SimpleToken "~"::xs ->
                let orRemoved = xs |> List.filter (fun token -> token <> SimpleToken "OR" && token <> Empty)
                                   |> List.map detokenize
                Any(List.collect (fun token -> [Singlet(parseBiometricRule token)]) orRemoved)
            | SimpleToken "|SS|"::tkn::SimpleToken "~"::xs ->
                let orRemoved = xs |> List.filter (fun token -> token <> SimpleToken "OR" && token <> Empty)
                                   |> List.map detokenize
                LogicalRules.Single(List.collect (fun token -> [Singlet(parseBiometricRule token)]) orRemoved)
            | _ -> failwith ("Unmatched token: " + (tokens |> string))
            
        hfun tokens
    
    let parseGrade (s: string) =
        match toTitleCase s with
        | "Grade A Recommendation" -> GradeA |> Some
        | "Grade B Recommendation" -> GradeB |> Some
        | "Grade C Recommendation" -> GradeC |> Some
        | "Grade I Recommendation" -> GradeI |> Some
        | "Grade D Recommendation" -> GradeD |> Some
        | _ -> None

    let parseRecommendationDetails (path: String) (id: String) =
        let rows = extractRows path
        let noDetails = {|
                        Title = ""
                        OneLiner = ""
                        Type = RecommendationType.NoType
                        Importance = RecommendationImportance.NoImportance
                        Description = ""
                        Why = ""
                        What = ""
                        ScreeningRisks = ""
                        ScreeningBenefits = ""
                        |}
                        
        match id with
        | "" -> noDetails
        | code -> let detailsTable =
                      rows |> List.filter (fun x -> x.Name.Trim() = TABLE && x.``Text Area 1``.Trim() = code)
                  match detailsTable with
                  | [] -> noDetails
                  | table -> {|
                             Title = table.Head.``Text Area 2``.Replace("Title:", "").Trim()
                             OneLiner = table.Head.``Text Area 3``.Replace("OneLiner:", "").Trim()
                             Type = RecommendationType.FromString(table.Head.``Text Area 5``.Replace("Type:", "").Trim())
                             Importance = RecommendationImportance.FromString(RecommendationImportanceDictionary.[table.Head.``Text Area 4``.Replace("Importance:", "").Trim().Replace(" ", "").ToLower()])
                             Description = table.Head.``Text Area 10``.Replace("Description:", "").Trim()
                             Why = table.Head.``Text Area 6``.Replace("Why:", "").Trim()
                             What = table.Head.``Text Area 7``.Replace("What:", "").Trim()
                             ScreeningRisks = table.Head.``Text Area 8``.Replace("ScreeningBenefits:", "").Trim()
                             ScreeningBenefits = table.Head.``Text Area 9``.Replace("ScreeningRisks:", "").Trim()
                             |}
    
    let parseRecommendation (grade: Grade) (text: String) (periodicity: String) (path: String) =
        let icd = parseICD text
            
        let id =
            match icd with
            | Some x -> x.Code
            | _ -> if text.Contains(RECOMMENDATION_DELIMITER) then
                       let extracted = extractSegment text LEFT_BRACKET RIGHT_BRACKET
                       extracted.Replace(LEFT_BRACKET, "").Replace(RIGHT_BRACKET, "").Split(RECOMMENDATION_DELIMITER).[0].Trim()
                   else
                       ""
        
        let period =
            match periodicity |> trimlow with
            | "1-time screening" -> OneTime
            | "periodical screening" -> Periodical
            | "repeated" -> Repeated
            | x when x.StartsWith "every" && x.EndsWith "years" -> 
                let y = x.Replace("every", "").Replace("years", "") |> int
                EveryXYears y
            | x when x.StartsWith "every" && x.EndsWith "months" -> 
                let y = x.Replace("every", "").Replace("months", "") |> int
                EveryXMonths y
            | _ -> Nothing

        let details = parseRecommendationDetails path id
        
        {
            ID = id
            Title = details.Title
            OneLiner = details.OneLiner
            Type = details.Type
            Importance = details.Importance
            Description = details.Description
            Why = details.Why
            What = details.What
            ScreeningRisks = details.ScreeningRisks
            ScreeningBenefits = details.ScreeningBenefits
            Grade = grade
            Periodicity = period
            ICD = icd
        }

    let parseRawRecommendation (r: GuidelineRecommendation, path: String) =
        let rec hfun (grade: Grade) (tokens: Token list)  =
            match tokens with
            | SimpleToken tkn::[] -> parseRecommendation grade tkn "" path |> Recommendation
            | SimpleToken tkn::Empty::[] -> parseRecommendation grade tkn "" path |> Recommendation
            | SimpleToken "Repeated"::SimpleToken tkn::Empty::[] -> parseRecommendation grade tkn "Repeated"  path|> Recommendation
            | SimpleToken "Repeated"::SimpleToken tkn::[] -> parseRecommendation grade tkn "Repeated" path |> Recommendation
            | SimpleToken tkn::SimpleToken period::[] -> parseRecommendation grade tkn period path |> Recommendation
            | SimpleToken tkn::SimpleToken period::Empty::[] -> parseRecommendation grade tkn period path |> Recommendation
            | ComposedToken tkns::[] -> hfun grade tkns
            | tkn::Empty::[] -> hfun grade [tkn]  
            | tkn::SimpleToken "AND"::xs -> 
                GuidelineRecommendation.Multiple [hfun grade [tkn]; hfun grade xs]
            | tkn::SimpleToken period::SimpleToken "AND"::xs -> 
                GuidelineRecommendation.Multiple [hfun grade [tkn; SimpleToken period]; hfun grade xs]
            | tkn::SimpleToken "OR"::xs -> 
                GuidelineRecommendation.Single [hfun grade [tkn]; hfun grade xs]
            | tkn::SimpleToken period::SimpleToken "OR"::xs -> 
                GuidelineRecommendation.Single [hfun grade [tkn; SimpleToken period]; hfun grade xs]
            | _ -> failwith ("Unmatched token: " + (tokens |> string))
        match r with
        | Raw r -> hfun (r.Grade) (r.Text |> tokenize)
        | _ -> r    
    
    let parseTerminator (grade: Grade option) (s: String) (path: String) = 
        match grade, s.Trim() with
        | None, s' when s'.ToLower() = "rejection" -> Rejection
        | Some grade, s' when s'.ToLower() = "rejection" -> RejectionWithGrade grade
        | None, text -> 
            ((Raw({ Text = text; Grade = NoGrade }), path))
            |> parseRawRecommendation
            |> GuidelineProposal
        | Some grade, text -> 
            ((Raw({ Text = text; Grade = grade }), path)) 
            |> parseRawRecommendation
            |> GuidelineProposal
    
    let guidelineParser (path: String) =
        // printf "%A" path
        let rows = extractRows path
        let dictMap = rows |> List.map (fun row -> NodeIndex row.Id, row) |> Map.ofList
        let skeleton = skeletonParser rows
        let rec internalParser (shape: ShapeData) =
            match shape with
            | Process(ni, Terminator(ni')) -> 
                let grade = parseGrade dictMap.[ni].``Text Area 1``
                parseTerminator grade dictMap.[ni'].``Text Area 1`` path
            | Terminator(ni) -> parseTerminator (Some NoGrade) dictMap.[ni].``Text Area 1`` path
            | Decision(ni, yes, no) -> 
                let decision = dictMap.[ni].``Text Area 1`` |> tokenize |> decisionParser
                SelectionRules.Decision( {| LogicalRules = decision; Branches = {| Yes = internalParser yes; No = internalParser no |} |})
            | Process(_, rest) -> internalParser rest
            | Multiple(xs) -> SelectionRules.Manifold(xs |> List.map internalParser)
            | Delay(_) -> SelectionRules.Delay
            | _ -> failwith ("Failed Shape: " + (shape |> string))
        internalParser skeleton

        