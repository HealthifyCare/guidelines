namespace Guidelines

[<AutoOpen>]
module FileUtils =
    open System.IO
    open System

    [<Literal>]
    let DATADIR = __SOURCE_DIRECTORY__ + @"/data/"

    [<Literal>]
    let GuidelineTemplatePath = DATADIR + "Rh(D) incompatibility (v2).csv"
    
    [<Literal>]
    let MultiSelectQuestionsTemplatePath = DATADIR + "MSQ_back.tsv"

    [<Literal>]
    let GuidelineMetaPath = DATADIR + "meta.json"

    type GuidelineMetaDataProvider = FSharp.Data.JsonProvider<GuidelineMetaPath>

    type GuidelineShapeDataProvider = FSharp.Data.CsvProvider<GuidelineTemplatePath>
   
    let extractRows (path: string) : (GuidelineShapeDataProvider.Row list) =
        let rows = GuidelineShapeDataProvider.Load path |> fun x -> x.Rows
        rows |> Seq.toList

    let loadMetaJson (path: string) =
        GuidelineMetaDataProvider.Load path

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