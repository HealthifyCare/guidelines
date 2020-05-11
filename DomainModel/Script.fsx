
#r "netstandard"
#r @"/home/algunion/.nuget/packages/fsharp.data/3.3.3/lib/netstandard2.0/FSharp.Data.dll"
open System
#load "Types.fs"
#load "Rules.fs"
#load "ShapeDataHelper.fs"
#load "Parser.fs"

open Parser


let testData = Parser.ShapeData.GetSample().Rows |> Seq.toList

let skeleton = skeletonParser testData

let guideline = parser testData

guideline |> string
