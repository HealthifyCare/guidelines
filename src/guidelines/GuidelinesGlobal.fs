namespace Guidelines
module GuidelinesGlobal =
    open System
    open System.IO
    open Parser
    open Types

    let filePaths = DATADIR |> loadPaths
    
    
    let GUIDELINES = 
        filePaths
        |> Array.map (fun x -> guidelineParser x.GuidelinePath)

    // TODO: translate each guideline in a UnitTest
    // printf "%A" GUIDELINES
    
    let GUIDELINES_INFO =
        let genInfo path =
            let json = loadMetaJson path
            { 
                Name = json.Guideline; 
                Link = json.GuidelineUrl; 
                Description = json.GuidelineInfo; 
                Multistage = json.Multistage 
                Stages = json.Stages |> Array.toList
            }

        filePaths |> Array.map (fun x -> x.MetaInfoPath |> genInfo)        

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
        let makeGuidelineData (sr: SelectionRules) (info: GuidelineInfo) = {
            Info = info
            Guideline = sr
            PotentialRecommendations = sr |> extractRec
        }
        
        Array.map2 makeGuidelineData GUIDELINES GUIDELINES_INFO    

