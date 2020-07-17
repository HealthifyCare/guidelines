namespace Guidelines
module GuidelinesGlobal =
    open System
    open System.IO
    open Parser
    open Types

    let GUIDELINES = 
        DATADIR
        |> Directory.EnumerateDirectories
        |> Seq.toArray
        |> Array.collect (Directory.EnumerateFiles >> Seq.toArray)
        |> Array.filter (fun file -> Path.GetExtension file = ".csv")
        |> Array.map guidelineParser
        

    let rec extractRec (sr: SelectionRules) =
        let rec hfun sr =
            match sr with
            | GuidelineRecommendation r -> [r]
            | Rejection -> []
            | Delay -> []
            | RejectionWithGrade _ -> []
            | Decision decision -> (hfun decision.Branches.Yes) @ (hfun decision.Branches.No)
            | Multiple xs -> xs |> List.collect hfun

        sr |> hfun     

    let RECOMMENDATIONS = 
        GUIDELINES 
        |> Array.toList
        |> List.collect extractRec

    [<Literal>]
    let QuestionsTemplate = DATADIR + "Questions Formulation - qs.tsv"

    type QuestionsData = FSharp.Data.CsvProvider<QuestionsTemplate, "\t">
    let questionsMap = 
        QuestionsData.GetSample()
        |> fun x -> x.Rows
        |> Seq.toList
        |> List.map (fun row -> row.Content, row.Question)
        |> Map.ofList
    
    let QUESTIONS = 
        QuestionsData.GetSample()
        |> fun x -> x.Rows
        |> Seq.toList
        |> List.map (fun row -> row.Question)

    let GUIDELINES_DATA =
        let recomms = GUIDELINES |> Array.map extractRec
        0

