#r "netstandard"
#r @"/home/algunion/.nuget/packages/fsharp.data/3.3.3/lib/netstandard2.0/FSharp.Data.dll"
open System
#load "FileUtils.fs"
#load "Types.fs"
#load "Rules.fs"
#load "ShapeDataHelper.fs"
#load "Parser.fs"

open System
open System.IO

open Parser

let guidelinesShapeData = 
    Directory.EnumerateFiles(DATADIR)
    |> Seq.filter(fun path -> (Path.GetExtension path) = ".tsv")
    |> Seq.map (fun path -> {| File = (Path.GetFileName path); ShapeData = (Parser.ShapeData.Load path).Rows |> Seq.toList |})
    |> Seq.toList

let skeletons = 
    guidelinesShapeData
    |> List.map (fun d -> printfn "%A" d.File; skeletonParser d.ShapeData)


let parsed =
    guidelinesShapeData
    |> List.map (fun d -> printfn "%A" d.File; {| d with Parsed = parser d.ShapeData |})

parsed |> List.length

parsed 
|> List.map extractPossibleRoadmap
|> List.concat
|> List.distinct
|> List.sort




