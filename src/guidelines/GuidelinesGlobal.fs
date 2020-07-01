namespace Guidelines
module GuidelinesGlobal =
    open System
    open System.IO
    open Parser
    open Types

    let GUIDELINES = 
        DATADIR
        |> Directory.EnumerateDirectories
        |> Seq.toList
        |> List.collect (Directory.EnumerateFiles >> Seq.toList)
        |> List.filter (fun file -> Path.GetExtension file = ".csv")
        |> List.map guidelineParser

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

    let RECOMMENDATIONS = 
        GUIDELINES 
        |> List.collect extractRec

