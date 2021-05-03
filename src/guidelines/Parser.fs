namespace Guidelines
module Parser =
    open Types
    open System
    open ShapeDataHelper
    open Tokenizer
    open Utils
    open FileUtils
    open TypesUtils

    let parseComparator (s: string) =    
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
                    let uomPart = b |> trim |> Seq.toList |> Seq.skipWhile ((fun c -> Char.IsLetter c || c = '%') >> not) |> (fun chars -> String.Join("", chars))
                    numPart |> Decimal.Parse, Some (trim uomPart)
                | false -> b |> Decimal.Parse, None

            match (trimlow a, numValue, uom) with
            | "age", age, None -> Age(t, Years age) |> Some
            | "age", age, Some uom when uom.Contains("week") -> Age(t, Weeks age) |> Some
            | "age", age, Some uom when uom.Contains("month") -> Age(t, Months age) |> Some
            | "age", age, Some uom when uom.Contains("year") -> Age(t, Years age) |> Some
            | "bmi", score, None -> Score(BMI, t, score) |> Some
            | s, numValue, uom -> Biometric(Specified s, t, { Value = numValue; UoM = uom}) |> Some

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
        
    let skeletonParser (xs: ShapeDataProvider.Row list) =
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
        let noDetails = {
                        Importance = ""
                        Category = ""
                        Why = ""
                        What = ""
                        Explanation = ""
                        Risks = ""
                        }
        match id with
        | "" -> noDetails
        | code -> let detailsTable =
                      rows |> List.filter (fun x -> x.Name.Trim() = TABLE && x.``Text Area 1``.Trim() = code)
                  match detailsTable with
                  | [] -> noDetails
                  | table -> {
                             Importance = table.Head.``Text Area 2``.Replace("Importance:", "").Trim()
                             Category = table.Head.``Text Area 3``.Replace("Category:", "").Trim()
                             Why = table.Head.``Text Area 4``.Replace("Why:", "").Trim()
                             What = table.Head.``Text Area 5``.Replace("What:", "").Trim()
                             Explanation = table.Head.``Text Area 6``.Replace("Explanation:", "").Trim()
                             Risks = table.Head.``Text Area 7``.Replace("Risks:", "").Trim()
                             }
    
    let parseRecommendation (grade: Grade) (text: String) (periodicity: String) (path: String) =
        let icd = parseICD text
        let description =
            match icd with
            | Some x -> x.Description
            | _ -> if text.Contains(RECOMMENDATION_DELIMITER) then
                       text.Replace(LEFT_BRACKET, "").Replace(RIGHT_BRACKET, "").Split(RECOMMENDATION_DELIMITER).[1].Trim()
                   else
                       text.WithoutSquareBrackets
            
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

        let recommendationType =
            match description |> trimlow with
            | x when x.Contains("counseling") -> Behavior
            | x when x.Contains("intervention") -> Behavior
            | x when x.Contains("screening") -> Screening
            | x when x.Contains("psychotherapy") -> Treatment
            | x when x.Contains("administration") -> Treatment
            | x when x.Contains("topical fluoride varnish") -> Treatment
            | x when x.Contains("pharmacotherapy") -> Treatment
            | x when x.Contains("collaborative") && x.Contains("care") -> Treatment
            | x when x.Contains("electronic nicotine delivery systems") -> Behavior
            | x when x.Contains("treatment") -> Treatment
            | x when x.Contains("bupropion") -> Treatment
            | x when x.Contains("nicotine replacement") -> Behavior
            | _ -> Screening

        let details = parseRecommendationDetails path id
        {
            ID = id
            Type = recommendationType
            Grade = grade
            Description = description
            Periodicity = period
            ICD = icd
            Details = details
        }

//    let parseRawRecommendation (r: GuidelineRecommendation, path: String) =
//        let rec hfun (grade: Grade) (tokens: Token list)  =
//            match tokens with
//            | SimpleToken tkn::[] -> parseRecommendation grade tkn "" path |> Recommendation
//            | SimpleToken tkn::Empty::[] -> parseRecommendation grade tkn "" path |> Recommendation
//            | SimpleToken "Repeated"::SimpleToken tkn::Empty::[] -> parseRecommendation grade tkn "Repeated"  path|> Recommendation
//            | SimpleToken "Repeated"::SimpleToken tkn::[] -> parseRecommendation grade tkn "Repeated" path |> Recommendation
//            | SimpleToken tkn::SimpleToken period::[] -> parseRecommendation grade tkn period path |> Recommendation
//            | SimpleToken tkn::SimpleToken period::Empty::[] -> parseRecommendation grade tkn period path |> Recommendation
//            | tkns when tkns |> List.contains (SimpleToken "AND") -> 
//                let splitted = tkns |> splitListAtElement (SimpleToken "AND")
//                let parsed = splitted |> List.map (hfun grade >> (fun (Recommendation r) -> r))
//                GuidelineRecommendation.Multiple parsed
//            | tkns when tkns |> List.contains (SimpleToken "OR") -> 
//                let splitted = tkns |> splitListAtElement (SimpleToken "OR")
//                let parsed = splitted |> List.map (hfun grade >> (fun (Recommendation r) -> r))
//                GuidelineRecommendation.Single parsed
//        match r with
//        | Raw r -> hfun (r.Grade) (r.Text |> tokenize)
//        | _ -> r    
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

        