#r "netstandard"
//#r @"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\3.1.6\netstandard.dll"
#r @"C:\Users\mariu\.nuget\packages\fsharp.data\3.3.3/lib/netstandard2.0/FSharp.Data.dll"
#r @"C:\Users\mariu\.nuget\packages\newtonsoft.json\12.0.3\lib\netstandard2.0\Newtonsoft.Json.dll"
#r @"C:\Users\mariu\.nuget\packages\fsharpplus\1.1.1/lib/netstandard2.0/FSharpPlus.dll"
#r @"C:\Users\mariu\.nuget\packages\fleece.newtonsoftjson\0.8.0\lib\netstandard2.0\Fleece.NewtonsoftJson.dll"


#load "FileUtils.fs"
#load "Utils.fs"
#load "Types.fs"
#load "ShapeDataHelper.fs"
#load "Tokenizer.fs"
#load "Parser.fs"
#load "GuidelinesGlobal.fs"
#load "Questions.fs"
#load "RoadmapGeneratorUtils.fs"
#load "RoadmapGenerator.fs"
open Guidelines
open Types
open Tokenizer
open Parser
open System
open System.IO
open FSharp.Data
open HttpResponseHeaders
open RoadmapGenerator
open Questions
open GuidelinesGlobal

open FSharpPlus
open Newtonsoft.Json
open Fleece.Newtonsoft
open Fleece.Newtonsoft.Operators

let csv = extractRows TemplatePath

let content =
    DATADIR
    |> Directory.EnumerateDirectories
    |> Seq.toList
    |> List.collect (Directory.EnumerateFiles >> Seq.toList)
    |> List.filter (fun file -> Path.GetExtension file = ".csv")
    |> List.map(fun file -> {| File = file |> Path.GetFileNameWithoutExtension; Rows = extractRows file |})

let skeletons =
    content
    |> List.map (fun x -> printfn "%A" x.File; {|x with Skeleton = x.Rows |> skeletonParser |})

let decisions = 
    DATADIR
    |> Directory.EnumerateDirectories
    |> Seq.toList
    |> List.collect (Directory.EnumerateFiles >> Seq.toList)
    |> List.filter (fun file -> Path.GetExtension file = ".csv")
    |> List.map (fun file -> {| Path = file; Rows = (extractRows file) |> List.filter (fun row -> row.Name = "Decision") |> List.map ((fun row -> row.``Text Area 1``) >> tokenize) |})
    |> List.map (fun x -> {| x with Decisions = x.Rows |> List.map decisionParser |})

for e in decisions do
    printfn "%A" e.Path
    for tokens in e.Rows do
        decisionParser tokens |> printfn "%A"

skeletons |> List.map (fun sk -> sk.Skeleton)

let selections = 
    DATADIR
    |> Directory.EnumerateDirectories
    |> Seq.toList
    |> List.collect (Directory.EnumerateFiles >> Seq.toList)
    |> List.filter (fun file -> Path.GetExtension file = ".csv")
    |> List.map guidelineParser

let extractTextFromRaw (x: GuidelineRecommendation) =
    match x with 
    | Raw x -> x.Text
    | _ -> "Rejection"

// let rec extractRec (sr: SelectionRules) =
//     let rec hfun sr =
//         match sr with
//         | GuidelineRecommendation r -> [r]
//         | Rejection -> []
//         | Delay -> []
//         | RejectionWithGrade _ -> []
//         | Decision (_, yesno) -> (hfun yesno.Yes) @ (hfun yesno.No)
//         | Multiple xs -> xs |> List.collect hfun

//     sr |> hfun 
    

// let recs = 
//     selections 
//     |> List.collect extractRec
//     |> List.map parseRawRecommendation
    
// questions

// let mcds = 
//     decisions 
//     |> List.collect (fun x -> x.Decisions |> List.map logicalRulesToQuestions)
//     |> List.filter (List.isEmpty >> not)
//     |> List.sortByDescending (fun li -> li |> List.length)
//     |> List.concat
//     |> toJson
//     |> string

// File.WriteAllText("questions.json", mcds)

// let liparsed : SimpleQuestion list ParseResult =  parseJson mcds

// let res =
//     match liparsed with
//     | Result.Ok r -> r |> Some
//     | _ -> None

// let r = Result.get liparsed

// r |> List.groupBy (fun q -> q.QuestionType)


    

// mcds.Length

// mcds.[0]

// let s = "test"
// sprintf "Please indicate your most recent value for %s." s

// Years 10m < Years 20m
// Years 10m > Months 20m

// { Value = 10m; UoM = Some "mg/dl"} > { Value = 10m; UoM = Some "zg/dl"}

let paths = loadPaths DATADIR

GUIDELINES_DATA


open System

let rnd = Random()

let makeAorB () = if rnd.NextDouble() > 0.5 then "A" else "B"

let makeRndPredPair () =
    let nextRandom = makeAorB ()
    Console.WriteLine("Enter your guess:")
    let userGuess = Console.ReadLine()
    (nextRandom, userGuess)

let sample = [for i in 1 .. 10 -> makeRndPredPair() ]