module Parser
open FSharp.Data

open Types
open Rules
open ShapeDataHelper

type ShapeData = CsvProvider<"data/Skin Cancer.tsv">


let extractRows (path: string) : (ShapeData.Row list) =
    let rows = ShapeData.Load path |> fun x -> x.Rows
    rows |> Seq.toList    

let terminatorParser (content: ShapeData.Row) =
    match ((content.``Text Area 1``).Trim()) with
    | "Rejection" -> Recommendation Rejection
    | x -> Recommendation (Recommendation.Other x)
    
let decisionParser (content: ShapeData.Row) =
    let rec rulesAnd (xs: Rules list) =
        match xs with
        | [] -> failwith "Empty is not valid option"
        | [x] -> x
        | x::xs' -> AND(x, rulesAnd xs')
        
    let rec rulesOr (xs: Rules list) =
        match xs with
        | [] -> failwith "Empty is not valid option"
        | [x] -> x
        | x::xs' -> OR(x, rulesAnd xs')        
    
    let rec hfun (text: string) =
        match text.Trim() with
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
            Comparison (GTE(BiometricType.Other a, BiometricMeasure.Other b))
        | x when x.Contains("<=") ->
            let [|a; b|] = x.Split("<=")
            Comparison (LTE(BiometricType.Other a, BiometricMeasure.Other b))
        | x when x.Contains("<") ->
            let [|a; b|] = x.Split("<")
            Comparison (LT(BiometricType.Other a, BiometricMeasure.Other b))
        | x when x.Contains(">") ->
            let [|a; b|] = x.Split(">")
            Comparison (GT(BiometricType.Other a, BiometricMeasure.Other b))
        | x when x.Contains("[") && x.Contains("]") ->
            let [|code; description|] = x.Replace("[", "").Replace("]", "").Split(":")
            let codeWithDesc = CodeWithDescription(code, description)
            let medCondIcd = MedicalConditionICD codeWithDesc
            MedicalConditionRule medCondIcd
        | x -> MedicalConditionRule(MedicalCondition x)
            
                
    hfun content.``Text Area 1``
    
let gradeParser (content: ShapeData.Row) =
    match content.``Text Area 1``.Trim() with
    | "Grade A Recommendation" -> GradeA
    | "Grade B Recommendation" -> GradeB
    | "Grade C Recommendation" -> GradeC
    | "Grade D Recommendation" -> GradeD
    | "Grade I Recommendation" -> GradeI
    | x -> Unknown x

let skeletonParser (xs: ShapeData.Row list) =
    let nodesNames = ["Terminator"; "Decision"; "Process" ]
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
        if not (linesMap.ContainsKey node)
        then (Terminator (NodeIndex node))
        else
            let currentNode =
                linesMap.[node]
                |> List.sortByDescending (fun (_,_,z) -> z)
            match currentNode with
            | [(_,d,_);(_,d',_)] when nodesMap.[node] = NodeType.Decision -> Decision(NodeIndex node, makeSkeleton d, makeSkeleton d')
            | [(_,d,_)] when nodesMap.[node] = NodeType.Process -> Process (NodeIndex node, makeSkeleton d)
    
    let sources = lines |> List.map (fun (s, _, _) -> s) |> List.distinct
    let destinations = lines |> List.map (fun (_,d,_) -> d) |> List.distinct
    let origin = sources |> List.find (fun x -> destinations |> List.contains x |> not)
    makeSkeleton origin



let parser (xs: ShapeData.Row list) =
    let rec extractNodes (xs: ShapeData.Row list) (decisions: Map<int, Rules>) (terminators: Map<int, Rules>) (grades: Map<int, Grade>) =
        match xs with
        | [] -> {| Decisions = decisions; Terminators = terminators; Grades = grades; Lines = []  |}
        | x::_ when x.Name = "Line" -> {| Decisions = decisions; Terminators = terminators; Grades = grades; Lines = xs  |}
        | x::xs' when x.Name = "Terminator" -> extractNodes xs' decisions (terminators |> Map.add x.Id (terminatorParser x)) grades
        | x::xs' when x.Name = "Decision" -> extractNodes xs' (decisions |> Map.add x.Id (decisionParser x)) terminators grades
        | x::xs' when x.Name = "Process" -> extractNodes xs' decisions terminators (grades |> Map.add x.Id (gradeParser x))
    let rec buildRules (sourceId: int option) (destId: int option) (xs: ShapeData.Row list) (nodes: {| Decisions: Map<int, Rules>; Terminators: Map<int, Rules>; Grades: Map<int, Grade>; Lines: ShapeData.Row list  |}) =
        match xs, sourceId, destId with
        | [], _, _ -> failwith "Should always exit from terminal/grade"
        | x::xs', None, None when x.``Text Area 1``.ToLower() = "yes" ->
            let source = x.``Line Source`` |> int
            let destination = x.``Line Destination`` |> int
            let condition = nodes.Decisions.[source]
            let yesBranch = buildRules (Some destination) None xs nodes
            let noBranch = condition
            IfElse(condition, yesBranch, noBranch)            
            
   
    0
    



