namespace Guidelines

[<AutoOpen>]
module FileUtils =
    open System
    open System.IO

    [<Literal>]
    let DATADIR = __SOURCE_DIRECTORY__ + @"/data/"

    [<Literal>]
    let TemplatePath = DATADIR + "Rh(D) incompatibility (v2).csv"

    [<Literal>]
    let MetaPath = DATADIR + "meta.json"

    

    type MetaDataProvider = FSharp.Data.JsonProvider<MetaPath>

    

    type ShapeDataProvider = FSharp.Data.CsvProvider<TemplatePath>

    let extractRows (path: string) : (ShapeDataProvider.Row list) =
        let rows = ShapeDataProvider.Load path |> fun x -> x.Rows
        rows |> Seq.toList

    let loadMetaJson (path: string) =
        MetaDataProvider.Load path

    let extractPaths (files: string []) =
        let json = files |> Array.find (fun x -> x.EndsWith ".json")
        let csv = files |> Array.find (fun x -> x.EndsWith ".csv")
        {|
            GuidelinePath = csv
            MetaInfoPath = json
        |}
    
    
    let loadPaths dir =
        dir
        |> Directory.EnumerateDirectories
        |> Seq.toArray
        |> Array.sort
        |> Array.map (Directory.GetFiles >> extractPaths)