module Main
open System
open Types
open Tokenizer
open Parser
open System
open System.IO
open FSharp.Data

[<EntryPointAttribute>]
let main args =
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
    Console.ReadLine() |> ignore
    0



