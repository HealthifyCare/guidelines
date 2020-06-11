#r "netstandard"
#r @"/home/algunion/.nuget/packages/fsharp.data/3.3.3/lib/netstandard2.0/FSharp.Data.dll"


#load "FileUtils.fs"
#load "Utils.fs"
#load "Types.fs"
#load "ShapeDataHelper.fs"
#load "Parser.fs"



open Types
open Parser
open System
open System.IO
extractRows TemplatePath

let decisions = 
    DATADIR
    |> Directory.EnumerateDirectories
    |> Seq.toList
    |> List.collect (Directory.EnumerateFiles >> Seq.toList)
    |> List.filter (fun file -> Path.GetExtension file = ".csv")
    |> List.collect extractRows
    |> List.filter (fun row -> row.Name = "Decision")
    |> List.map ((fun row -> row.``Text Area 1``) >> tokenize)

for e in decisions do
    printfn "%A" e

let token = "012345"

token.IndexOf("4")
token.[..4]
token.[7..]

tokenize "NOT Hepatitis B vaccinated as infant AND  parents born in country with hepatitis B prevalence >=8%"
tokenize "Age >= 18 AND NOT Symptoms of tuberculosis"


