#r "netstandard"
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

let extractTextFromRaw (x: Recommendation) =
    match x with 
    | Raw x -> x.Text
    | _ -> "Rejection"

let rec extractRec (sr: SelectionRules) =
    let rec hfun sr =
        match sr with
        | Recommendation r -> [r]
        | Rejection -> []
        | Delay -> []
        | RejectionWithGrade _ -> []
        | Decision (_, yesno) -> (hfun yesno.Yes) @ (hfun yesno.No)
        | Multiple xs -> xs |> List.collect hfun

    sr 
    |> hfun 
    |> List.map extractTextFromRaw
    |> List.filter (fun x -> x <> "Rejection" && x <> "rejection")
    |> List.distinct

let recs = 
    selections 
    |> List.collect extractRec
    |> List.map tokenize
    
//File.WriteAllLines(DATADIR + "recomm.txt", recs)
    


// let add x y = x + y
// let square x = x * x
// let do_twice f x = f (f x)
// printfn "%A" (do_twice square 5)

// let r vs ct cd vc : float = (vs + ct + cd) / vc
// let delta vs1 vs2 vc1 vc2 = ((vs1 / vc1) - (vs2 / vc2)) * 0.05

// let vs1 = 1_000_000.0
// let vs2 = 2_000_000.0
// let ct1 = 100_000.0
// let ct2 = 200_000.0
// let vc1 = 700_000.0
// let vc2 = 1_800_000.0
// let cd1 = 55_000.0
// let cd2 = 110_000.0

// let r1 = r vs1 ct1 cd1 vc1
// let r2 = r vs2 ct2 cd2 vc2

// let dta = delta vs2 vs1 vc2 vc1
// r1 / r2
// (r2 + dta) / r1