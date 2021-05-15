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

    // printf "%A" GUIDELINES
    
    let GUIDELINES_INFO =
        let genInfo path =
            let json = loadMetaJson path
            { 
                ID = json.Id;
                Name = json.Guideline;
                Link = json.GuidelineUrl;
                Description = json.GuidelineInfo;
                Multistage = json.Multistage;
                Stages = json.Stages |> Array.toList;
            }

        filePaths |> Array.map (fun x -> x.MetaInfoPath |> genInfo)        

    let rec extractRec (sr: SelectionRules) =
        let rec hfun sr =
            match sr with
            | GuidelineProposal r -> [r]
            | Rejection -> []
            | Delay -> []
            | RejectionWithGrade _ -> []
            | Decision decision -> (hfun decision.Branches.Yes) @ (hfun decision.Branches.No)
            | Manifold xs -> xs |> List.collect hfun

        sr |> hfun     

    let RECOMMENDATIONS = 
        GUIDELINES 
        |> Array.toList
        |> List.collect extractRec

    let rec extractLogicalRules (sr: SelectionRules) =
        let rec hfun sr =
            match sr with
            | GuidelineProposal r -> []
            | Rejection -> []
            | Delay -> []
            | RejectionWithGrade _ -> []
            | Decision decision -> [decision.LogicalRules] @ (hfun decision.Branches.Yes) @ (hfun decision.Branches.No)
            | Manifold xs -> xs |> List.collect hfun
        
        sr |> hfun
    
    let rec extractMedicalConditions (lr: LogicalRules) =
        let rec hfun lr =
            match lr with
            | AND (a, b) -> (hfun a) @ (hfun b) 
            | OR (a, b) -> (hfun a) @ (hfun b)
            | Any rules -> rules |> List.collect hfun
            | All rules -> rules |> List.collect hfun
            | Not rule -> hfun rule
            | Singlet rule ->
                match rule with
                | MedicalCondition mc -> [mc]
                | Age (c, am) -> []
                | Glycemia (c, bm) -> []
                | Biometric (b, c, bm) -> []
                | Sex s -> []
                | Score (st, c, sm) -> []
        
        lr |> hfun
    
    let LOGICAL_RULES =
        GUIDELINES
        |> Array.toList
        |> List.collect extractLogicalRules
    
    let MEDICAL_CONDITIONS =
        LOGICAL_RULES
        |> List.collect extractMedicalConditions
    
    [<Literal>]
    let QuestionsTemplate = DATADIR + "Questions Formulation - Single Select.tsv"
    type QuestionsData = FSharp.Data.CsvProvider<QuestionsTemplate, "\t">
    let questionsMap = 
        QuestionsData.GetSample()
        |> fun x -> x.Rows
        |> Seq.toList
        |> List.map (fun row -> row.Content, (row.Title, row.Question, row.Explanation))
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

    [<Literal>]
    let MultiSelectQuestionsTemplatePath = DATADIR + "Questions Formulation - MultiSelect - Backend.tsv"
    type MultiSelectQuestionShapeDataProvider = FSharp.Data.CsvProvider<MultiSelectQuestionsTemplatePath,"\t">
    let extractMSQRows (path: string) =
        let rows = MultiSelectQuestionShapeDataProvider.Load path |> fun x -> x.Rows
        rows |> Seq.toArray
        
    let MultiSelectQuestions_Frontend = extractMSQRows (DATADIR + "Questions Formulation - MultiSelect - Frontend.tsv")
    let MultiSelectQuestions_Backend = extractMSQRows (DATADIR + "Questions Formulation - MultiSelect - Backend.tsv")