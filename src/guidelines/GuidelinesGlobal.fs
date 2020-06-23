namespace Guidelines
module GuidelinesGlobal =
    open System
    open System.IO
    open Parser


    let GUIDELINES = 
        DATADIR
        |> Directory.EnumerateDirectories
        |> Seq.toList
        |> List.collect (Directory.EnumerateFiles >> Seq.toList)
        |> List.filter (fun file -> Path.GetExtension file = ".csv")
        |> List.map guidelineParser

