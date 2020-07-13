#r "netstandard"
//#r @"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\3.1.5\netstandard.dll"
#r @"C:\Users\mariu\.nuget\packages\fsharp.data\3.3.3/lib/netstandard2.0/FSharp.Data.dll"



#load "FileUtils.fs"
#load "Utils.fs"
#load "Types.fs"
#load "ShapeDataHelper.fs"
#load "Tokenizer.fs"
#load "Parser.fs"
open Guidelines
open Types
open Tokenizer
open Parser
open System
open System.IO
open FSharp.Data

let csv = extractRows TemplatePath

let content =
    DATADIR
    |> Directory.EnumerateDirectories
    |> Seq.toList
    |> List.collect (Directory.EnumerateFiles >> Seq.toList)
    |> List.filter (fun file -> Path.GetExtension file = ".csv")
    |> List.map (fun file -> {| File = file |> Path.GetFileNameWithoutExtension; Rows = extractRows file |})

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

let rec extractRec (sr: SelectionRules) =
    let rec hfun sr =
        match sr with
        | GuidelineRecommendation r -> [r]
        | Rejection -> []
        | Delay -> []
        | RejectionWithGrade _ -> []
        | Decision (_, yesno) -> (hfun yesno.Yes) @ (hfun yesno.No)
        | Multiple xs -> xs |> List.collect hfun

    sr |> hfun 
    

let recs = 
    selections 
    |> List.collect extractRec
    |> List.map parseRawRecommendation
    
// questions


decisions.[0].Decisions.[7]
selections.[4]