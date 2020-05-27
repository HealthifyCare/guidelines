module Parser
open System
open FSharp.Data

open Types
open Rules
open ShapeDataHelper

[<Literal>]
let TemplatePath = DATADIR + "Skin Cancer.tsv"

type ShapeData = CsvProvider<TemplatePath>


let extractRows (path: string) : (ShapeData.Row list) =
    let rows = ShapeData.Load path |> fun x -> x.Rows
    rows |> Seq.toList    

// let terminatorParser (content: ShapeData.Row) =
//     match ((content.``Text Area 1``).Trim()) with
//     | "Rejection" -> Recommendation Rejection
//     | x -> Recommendation (Other x)

let rulesToRecommendations (rules: Rules) =
    let rec hfun (rules: Rules) =
        match rules with
        | Recommendation Rejection -> RoadmapRecommendation.Rejection   
        | MedicalConditionRule (MedicalCondition s) -> (Screening s)     
        | MedicalConditionRule (MedicalConditionICD icd) -> (ScreeningICD icd)
        | AND(rule, rules') -> Multiples [hfun rule; hfun rules']
        | OR (rule, rules') -> SelectOne [ hfun rule; hfun rules']
        | _ -> failwith ("Should not be part of recommendation: " + (rules.ToString()))

    hfun rules

let contentParser (content: ShapeData.Row) =
    let rec rulesAnd (xs: Rules list) =
        match xs with
        | [] -> failwith "Empty is not valid option"
        | [x] -> x
        | x::xs' -> AND(x, rulesAnd xs')
        
    let rec rulesOr (xs: Rules list) =
        match xs with
        | [] -> failwith "Empty is not valid option"
        | [x] -> x
        | x::xs' -> OR(x, rulesOr xs')        
    
    let rec hfun (text: string) =
        match text.Trim() with
        | x when x.ToLower() = "rejection" -> Recommendation Rejection        
        | x when x.Contains("AND") ->
            let rules =
                x.Split("AND")
                |> Array.toList
                |> List.map hfun
            rules |> rulesAnd
        | x when x.Contains("OR") ->
            let rules =
                x.Split("OR")
                |> Array.toList
                |> List.map hfun
            rules |> rulesOr
        | x when x.Contains(">=") ->                 
            let [|a; b|] = x.Split(">=")
            let bt = BiometricType.Other a |> BiometricType.AutoParse
            let bm = BiometricMeasure.AutoParse bt (BiometricMeasure.Other b)
            Comparison (GTE(bt, bm))
        | x when x.Contains("<=") ->
            let [|a; b|] = x.Split("<=")
            let bt = BiometricType.Other a |> BiometricType.AutoParse
            let bm = BiometricMeasure.AutoParse bt (BiometricMeasure.Other b)
            Comparison (LTE(bt, bm))
        | x when x.Contains("<") ->
            let [|a; b|] = x.Split("<")
            let bt = BiometricType.Other a |> BiometricType.AutoParse
            let bm = BiometricMeasure.AutoParse bt (BiometricMeasure.Other b)
            Comparison (LT(bt, bm))
        | x when x.Contains(">") ->
            let [|a; b|] = x.Split(">")
            let bt = BiometricType.Other a |> BiometricType.AutoParse
            let bm = BiometricMeasure.AutoParse bt (BiometricMeasure.Other b)
            Comparison (GT(bt, bm))
        | x when x.Contains("=") ->
            let [|a; b|] = x.Split("=")
            let bt = BiometricType.Other a |> BiometricType.AutoParse
            let bm = BiometricMeasure.AutoParse bt (BiometricMeasure.Other b)
            Comparison (EQ(bt, bm))
        | x when x.Contains("[") && x.Contains("]") && x.Contains(":") ->
            let [|code; description|] = x.Replace("[", "").Replace("]", "").Split(":")
            let codeWithDesc = CodeWithDescription(code, description.Trim())
            let medCondIcd = MedicalConditionICD codeWithDesc
            MedicalConditionRule medCondIcd
        | x when x.Contains("[") && x.Contains("]") && x.Contains(" ") ->
            let splitted = x.Replace("[", "").Replace("]", "").Split(" ")
            let code = splitted.[0].Trim()
            let description = String.Join(" ", splitted.[1..] |> Array.map (fun y -> y.Trim()))
            //let [|code; description|] = x.Replace("[", "").Replace("]", "").Split(" ")
            let codeWithDesc = CodeWithDescription(code, description.Trim())
            let medCondIcd = MedicalConditionICD codeWithDesc
            MedicalConditionRule medCondIcd        
        | x -> MedicalConditionRule(MedicalCondition (x.Trim()))
            
    match content.Name = "Terminator" with
    | false -> hfun content.``Text Area 1``
    | true -> Recommendation (rulesToRecommendations (hfun content.``Text Area 1``))
    
    
    
    
let gradeParser (content: ShapeData.Row) =
    match content.``Text Area 1``.Trim() with
    | "Grade A Recommendation" -> GradeA
    | "Grade B Recommendation" -> GradeB
    | "Grade C Recommendation" -> GradeC
    | "Grade D Recommendation" -> GradeD
    | "Grade I Recommendation" -> GradeI
    | x -> Unknown x

let skeletonParser (xs: ShapeData.Row list) =
    let nodesNames = ["Terminator"; "Decision"; "Process"; "Delay" ]
    let nodesMap =
        xs
        |> List.filter (fun x -> nodesNames |> List.exists (fun node -> node = (x.Name.Trim())))
        |> List.map (fun x -> x.Id, x.Name.Trim() |> NodeType.FromString)
        |> Map.ofList
    let lines =
        xs
        |> List.filter (fun x -> x.Name.Trim() = "Line")
        |> List.map (fun x -> x.``Line Source`` |> int, x.``Line Destination`` |> int, x.``Text Area 1``)    
    let linesMap =
        lines
        |> List.groupBy (fun (s,d,branch) -> s)
        |> Map.ofList
    let rec makeSkeleton (node: int) =
        //printfn "Node %A" node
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
            //printfn "%A -- %A" nodesMap.[node] currentNode
            match currentNode with
            | [(_,d,_);(_,d',_)] when nodesMap.[node] = NodeType.Decision -> Decision(NodeIndex node, makeSkeleton d, makeSkeleton d')
            | [(_,d,_)] when nodesMap.[node] = NodeType.Process -> Process (NodeIndex node, makeSkeleton d)
            | [(_,d,_)] when nodesMap.[node] = NodeType.Delay -> Delay (NodeIndex node)
            | [(_,d,_);(_,d',_)] when nodesMap.[node] = NodeType.Process -> Process (NodeIndex node, Multiple [makeSkeleton d; makeSkeleton d'])
    
    let sources = lines |> List.map (fun (s, _, _) -> s) |> List.distinct
    let destinations = lines |> List.map (fun (_,d,_) -> d) |> List.distinct
    let origin = sources |> List.find (fun x -> destinations |> List.contains x |> not)
    makeSkeleton origin



let parser (xs: ShapeData.Row list) =
    let rec extractNodes (xs: ShapeData.Row list) (decisions: Map<int, Rules>) (terminators: Map<int, Rules>) (delays: Map<int, int>) (grades: Map<int, Grade>) =
        //printfn "\n%A\n" xs
        match xs with
        | [] -> {| Decisions = decisions; Terminators = terminators; Delays = delays; Grades = grades; Lines = []  |}
        | x::_ when x.Name = "Line" -> {| Decisions = decisions; Terminators = terminators; Delays = delays; Grades = grades; Lines = xs  |}
        | x::xs' when x.Name = "Terminator" -> extractNodes xs' decisions (terminators |> Map.add x.Id (contentParser x)) delays grades
        | x::xs' when x.Name = "Delay" -> extractNodes xs' decisions terminators (delays |> Map.add x.Id (x.Id)) grades
        | x::xs' when x.Name = "Decision" -> extractNodes xs' (decisions |> Map.add x.Id (contentParser x)) terminators delays grades
        | x::xs' when x.Name = "Process" -> extractNodes xs' decisions terminators delays (grades |> Map.add x.Id (gradeParser x))
        | _::xs' -> extractNodes xs' decisions terminators delays grades
        | _ -> failwith "Check the matching logic..."
    let skeleton = skeletonParser xs   
    let nodesData = extractNodes xs Map.empty Map.empty Map.empty Map.empty
    let rec parseBySkeleton (shapeData: ShapeDataHelper.ShapeData) =
        printfn "%A" shapeData
        match shapeData with
        | Terminator (NodeIndex i) -> nodesData.Terminators.[i]
        | Multiple [ Terminator (NodeIndex i); Terminator (NodeIndex ii)] -> Rules.Multiple [nodesData.Terminators.[i]] //Rules.Multiple [nodesData.Terminators.[i]; nodesData.Terminators.[ii]]
        | Delay (NodeIndex i) -> Recommendation RoadmapRecommendation.Delay
        | Process (NodeIndex i, shapeData') -> parseBySkeleton shapeData'
        | Decision(NodeIndex i, yes, no) -> IfElse(nodesData.Decisions.[i], parseBySkeleton yes, parseBySkeleton no)           
            
   
    parseBySkeleton skeleton

let extractPossibleRoadmap (rules: Rules) =
    let recs = new ResizeArray<RoadmapRecommendation>()
    let rec hfun (rules: Rules) =
        match rules with
        | Recommendation r -> recs.Add r
        | AND(r1, r2) -> hfun r1; hfun r2
        | OR(r1, r2) -> hfun r1; hfun r2
        | NOT _ -> ()
        | MedicalConditionRule _ -> ()
        | Comparison _ -> ()
        | IfElse (_, r1, r2) -> hfun r1; hfun r2
        | PositiveRecommendationResult r -> recs.Add r
        | NegativeRecommendationResult r -> recs.Add r
        | Rules.Multiple xs -> xs |> List.iter hfun
    hfun rules
    //printfn "%A" recs
    recs |> Seq.toList
    



