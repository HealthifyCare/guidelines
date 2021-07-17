namespace Guidelines

module GuidelinesGlobal =
    open Parser
    open Types
    open Logger

    let logger = Logger.Logger("GuidelinesGlobal")
    let filePaths = DATA_DIR |> loadPaths
    
    if filePaths.Length = 0 then
        logger.error("filePaths", [filePaths], "Could not find DATA in directory:")
        failwithf "Could not find DATA in directory %A" filePaths
    
    let GUIDELINES = 
        filePaths
        |> Array.map (fun x -> Parser(x.GuidelinePath).parseGuideline())
    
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

    let rec extractRecommendations (sr: SelectionRules) =
        let rec hfun sr =
            match sr with
            | GuidelineProposal r -> [r]
            | Rejection _ -> []
            | Delay -> []
            | Decision decision -> (hfun decision.Branches.Yes) @ (hfun decision.Branches.No)

        sr |> hfun     

    let RECOMMENDATIONS = 
        GUIDELINES 
        |> Array.toList
        |> List.collect extractRecommendations

    let rec extractLogicalRules (sr: SelectionRules) =
        let rec hfun sr =
            match sr with
            | GuidelineProposal r -> []
            | Rejection _ -> []
            | Delay -> []
            | Decision decision -> [decision.LogicalRules] @ (hfun decision.Branches.Yes) @ (hfun decision.Branches.No)
        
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
    let QuestionsTemplate = DATA_DIR + "Questions Formulation - Single Select.tsv"
    type QuestionsData = FSharp.Data.CsvProvider<QuestionsTemplate, "\t">
    let questionsMap = 
        QuestionsData.GetSample()
        |> fun x -> x.Rows
        |> Seq.toList
        |> List.map (fun row -> row.Content.ToLower(), (row.Title, row.Question, row.Explanation))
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
            PotentialRecommendations = sr |> extractRecommendations
        }
        
        Array.map2 makeGuidelineData GUIDELINES GUIDELINES_INFO    

    [<Literal>]
    let MultiSelectQuestionsTemplatePath = DATA_DIR + "Questions Formulation - MultiSelect - Backend.tsv"
    type MultiSelectQuestionShapeDataProvider = FSharp.Data.CsvProvider<MultiSelectQuestionsTemplatePath,"\t">
    let extractMSQRows (path: string) =
        let rows = MultiSelectQuestionShapeDataProvider.Load path |> fun x -> x.Rows
        rows |> Seq.toArray
        
    let MultiSelectQuestions_Frontend = extractMSQRows (DATA_DIR + "Questions Formulation - MultiSelect - Frontend.tsv")
    let MultiSelectQuestions_Backend = extractMSQRows (DATA_DIR + "Questions Formulation - MultiSelect - Backend.tsv")
    
    let getIndexAndQuestionOptions(biometricRules: BiometricRules list) =  
        
        match biometricRules with
        | [m1; m2] ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "2 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToString().ToLower()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToString().ToLower()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "2 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "2 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim()
            let option2 = MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
            
            idx, [option1; option2]
            
        | [m1; m2; m3]  ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "3 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToString().ToLower()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToString().ToLower()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToString().ToLower()))            
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "3 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "3 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim()
            let option2 =  MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
            let option3 =  MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim()
        
            idx, [option1; option2; option3]
            
        | [m1; m2; m3; m4]  ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "4 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToString().ToLower()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToString().ToLower()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToString().ToLower()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToString().ToLower()))
            
            logger.debug("getIndexAndQuestionOptions()", [idx], "Found Index")
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "4 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "4 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim()
            let option2 =  MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
            let option3 =  MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim()
            let option4 =  MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim()            
            
            idx, [option1; option2; option3; option4]
            
        | [m1; m2; m3; m4; m5]  ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "5 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToString().ToLower()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToString().ToLower()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToString().ToLower()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToString().ToLower()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToString().ToLower()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "5 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "5 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim()
            let option2 =  MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
            let option3 =  MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim()
            let option4 =  MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim()
            let option5 =  MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim()
            
            idx, [option1; option2; option3; option4; option5]
            
        | [m1; m2; m3; m4; m5; m6]  ->
            
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "6 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToString().ToLower()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToString().ToLower()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToString().ToLower()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToString().ToLower()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToString().ToLower()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToString().ToLower()))
            
            logger.debug("getIndexAndQuestionOptions()", [idx], "idx")
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "6 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "6 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim()
            let option2 =  MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
            let option3 =  MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim()
            let option4 =  MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim()
            let option5 =  MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim()
            let option6 =  MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim()
            
            idx, [option1; option2; option3; option4; option5; option6]

        | [m1; m2; m3; m4; m5; m6; m7]  ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "7 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToString().ToLower()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToString().ToLower()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToString().ToLower()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToString().ToLower()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToString().ToLower()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToString().ToLower()) &&
                                                           (row.``Option 7``.Trim().ToLower() = m7.ToString().ToLower()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "7 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "7 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim()
            let option2 =  MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
            let option3 =  MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim()
            let option4 =  MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim()
            let option5 =  MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim()
            let option6 =  MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim()
            let option7 =  MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim()
            
            idx, [option1; option2; option3; option4; option5; option6; option7]

        | [m1; m2; m3; m4; m5; m6; m7; m8]  ->
            
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "8 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToString().ToLower()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToString().ToLower()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToString().ToLower()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToString().ToLower()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToString().ToLower()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToString().ToLower()) &&
                                                           (row.``Option 7``.Trim().ToLower() = m7.ToString().ToLower()) &&
                                                           (row.``Option 8``.Trim().ToLower() = m8.ToString().ToLower()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "8 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "8 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim()
            let option2 =  MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
            let option3 =  MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim()
            let option4 =  MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim()
            let option5 =  MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim()
            let option6 =  MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim()
            let option7 =  MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim()
            let option8 =  MultiSelectQuestions_Frontend.[idx].``Option 8``.Trim()
            
            idx, [option1; option2; option3; option4; option5; option6; option7; option8]
        | _ ->
            logger.error("getIndexAndQuestionOptions()", [biometricRules], "Invalid Biometric Rules")
            failwith (sprintf "Invalid Biometric Rule: %A" biometricRules)
            
            