namespace Guidelines

module GuidelinesGlobal =
    open Parser
    open Types
    open Logger

    let logger = Logger.Logger("GuidelinesGlobal")
    let filePaths = DATA_DIR |> loadPaths
    
    logger.debug("filePaths", [filePaths], "Found file paths:")
    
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
    let SpecifiedBiometricsQuestionsTemplate = DATA_DIR + "Questions Formulation - Specified Biometrics.tsv"
    
    type SpecifiedBiometricsQuestionsData = FSharp.Data.CsvProvider<SpecifiedBiometricsQuestionsTemplate, "\t">
    
    let specifiedBiometricsMap = 
        SpecifiedBiometricsQuestionsData.GetSample()
        |> fun x -> x.Rows
        |> Seq.toList
        |> List.map (fun row -> row.Content.Substring(0,1).ToUpper() + row.Content.Substring(1).ToLower(), (row.Title, row.Question, row.Explanation))
        |> Map.ofList
        
    // Section for building the Ontology Dictionary 
    let getConditionsListFromString (conditionsDescription:string) processingMethod =
        match conditionsDescription.Length with
        | length when length > 0 ->
            conditionsDescription.Split(" | ") |> List.ofArray |> List.map processingMethod
        | _ ->
            []

    let processOntologyRow (rowType:string) (rowDescription:string) (yesToAccepted:string) (yesToRejected:string) (noToAccepted:string) (noToRejected:string) = 
        match rowType with
        | "MedicalCondition" ->
            let yesToMCList = getConditionsListFromString yesToAccepted MedicalConditionStore.FromString
            let yesToRMCList = getConditionsListFromString yesToRejected RejectedMedicalConditionStore.FromString
            let noToMCList = getConditionsListFromString noToAccepted MedicalConditionStore.FromString
            let noToRMCList = getConditionsListFromString noToRejected RejectedMedicalConditionStore.FromString
            
            let conditionAsKey = MedicalCondition.FromString rowDescription
            
            conditionAsKey, (yesToMCList, yesToRMCList, noToMCList, noToRMCList)
        | _ ->
            failwith "Unsupported conditions. Currently we support only MedicalConditions."
        
    [<Literal>]
    let OntologyTemplate = DATA_DIR + "Ontology.tsv"
    
    type OntologyDataProvider = FSharp.Data.CsvProvider<OntologyTemplate, "\t">
       
    let ONTOLOGY_MAP = 
        OntologyDataProvider.Load(OntologyTemplate).Cache()
        |> fun x -> x.Rows
        |> Seq.toList
        |> List.map (fun row -> (processOntologyRow row.Type row.Description row.YesToMC row.YesToRMC row.NoToMC row.NoToRMC))
        |> Map.ofList
        
    
    // Ontology used for testing
    [<Literal>]
    let TEST_OntologyTemplate = TEST_DIR + "Test Ontology.tsv"
    
    type TEST_OntologyDataProvider = FSharp.Data.CsvProvider<TEST_OntologyTemplate, "\t">
       
    let TEST_ONTOLOGY_MAP = 
        TEST_OntologyDataProvider.Load(TEST_OntologyTemplate).Cache()
        |> fun x -> x.Rows
        |> Seq.toList
        |> List.map (fun row -> (processOntologyRow row.Type row.Description row.YesToMC row.YesToRMC row.NoToMC row.NoToRMC))
        |> Map.ofList        
    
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
    
    let getIndexAndQuestionOptions (biometricRules: BiometricRules list) =  
        
        match biometricRules with
        | [m1; m2] ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "2 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "2 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "2 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 =  MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 =  MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            
            idx, [option1; option2]
            
        | [m1; m2; m3]  ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "3 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()))            
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "3 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "3 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            
            let option1 =  MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 =  MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 =  MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
        
            idx, [option1; option2; option3]
            
        | [m1; m2; m3; m4]  ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "4 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToComparingString()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "4 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "4 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 = MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 = MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
            let option4 = MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim() |> firstLetterUp            
            
            idx, [option1; option2; option3; option4]
            
        | [m1; m2; m3; m4; m5]  ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "5 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToComparingString()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToComparingString()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "5 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "5 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
        
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 = MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 = MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
            let option4 = MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim() |> firstLetterUp
            let option5 = MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim() |> firstLetterUp
            
            idx, [option1; option2; option3; option4; option5]
            
        | [m1; m2; m3; m4; m5; m6]  ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "6 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToComparingString()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToComparingString()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToComparingString()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "6 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "6 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 = MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 = MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
            let option4 = MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim() |> firstLetterUp
            let option5 = MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim() |> firstLetterUp
            let option6 = MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim() |> firstLetterUp
            
            idx, [option1; option2; option3; option4; option5; option6]

        | [m1; m2; m3; m4; m5; m6; m7]  ->
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "7 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToComparingString()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToComparingString()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToComparingString()) &&
                                                           (row.``Option 7``.Trim().ToLower() = m7.ToComparingString()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "7 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "7 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 =  MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 =  MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 =  MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
            let option4 =  MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim() |> firstLetterUp
            let option5 =  MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim() |> firstLetterUp
            let option6 =  MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim() |> firstLetterUp
            let option7 =  MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim() |> firstLetterUp
            
            idx, [option1; option2; option3; option4; option5; option6; option7]

        | [m1; m2; m3; m4; m5; m6; m7; m8]  ->
            
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "8 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToComparingString()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToComparingString()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToComparingString()) &&
                                                           (row.``Option 7``.Trim().ToLower() = m7.ToComparingString()) &&
                                                           (row.``Option 8``.Trim().ToLower() = m8.ToComparingString()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "8 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "8 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 = MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 = MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
            let option4 = MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim() |> firstLetterUp
            let option5 = MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim() |> firstLetterUp
            let option6 = MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim() |> firstLetterUp
            let option7 = MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim() |> firstLetterUp
            let option8 = MultiSelectQuestions_Frontend.[idx].``Option 8``.Trim() |> firstLetterUp
            
            idx, [option1; option2; option3; option4; option5; option6; option7; option8]
        | [m1; m2; m3; m4; m5; m6; m7; m8; m9]  ->
            
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "9 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToComparingString()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToComparingString()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToComparingString()) &&
                                                           (row.``Option 7``.Trim().ToLower() = m7.ToComparingString()) &&
                                                           (row.``Option 8``.Trim().ToLower() = m8.ToComparingString()) &&
                                                           (row.``Option 9``.Trim().ToLower() = m9.ToComparingString()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "9 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "9 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 = MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 = MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
            let option4 = MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim() |> firstLetterUp
            let option5 = MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim() |> firstLetterUp
            let option6 = MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim() |> firstLetterUp
            let option7 = MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim() |> firstLetterUp
            let option8 = MultiSelectQuestions_Frontend.[idx].``Option 8``.Trim() |> firstLetterUp
            let option9 = MultiSelectQuestions_Frontend.[idx].``Option 9``.Trim() |> firstLetterUp
            
            idx, [option1; option2; option3; option4; option5; option6; option7; option8; option9]
        | [m1; m2; m3; m4; m5; m6; m7; m8; m9; m10]  ->
            
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "10 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToComparingString()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToComparingString()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToComparingString()) &&
                                                           (row.``Option 7``.Trim().ToLower() = m7.ToComparingString()) &&
                                                           (row.``Option 8``.Trim().ToLower() = m8.ToComparingString()) &&
                                                           (row.``Option 9``.Trim().ToLower() = m9.ToComparingString()) &&
                                                           (row.``Option 10``.Trim().ToLower() = m10.ToComparingString()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "10 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "10 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 = MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 = MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
            let option4 = MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim() |> firstLetterUp
            let option5 = MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim() |> firstLetterUp
            let option6 = MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim() |> firstLetterUp
            let option7 = MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim() |> firstLetterUp
            let option8 = MultiSelectQuestions_Frontend.[idx].``Option 8``.Trim() |> firstLetterUp
            let option9 = MultiSelectQuestions_Frontend.[idx].``Option 9``.Trim() |> firstLetterUp
            let option10 = MultiSelectQuestions_Frontend.[idx].``Option 10``.Trim() |> firstLetterUp
            
            idx, [option1; option2; option3; option4; option5; option6; option7; option8; option9; option10]            
        | [m1; m2; m3; m4; m5; m6; m7; m8; m9; m10; m11]  ->
            
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "11 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToComparingString()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToComparingString()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToComparingString()) &&
                                                           (row.``Option 7``.Trim().ToLower() = m7.ToComparingString()) &&
                                                           (row.``Option 8``.Trim().ToLower() = m8.ToComparingString()) &&
                                                           (row.``Option 9``.Trim().ToLower() = m9.ToComparingString()) &&
                                                           (row.``Option 10``.Trim().ToLower() = m10.ToComparingString()) &&
                                                           (row.``Option 11``.Trim().ToLower() = m11.ToComparingString()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "11 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "11 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 = MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 = MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
            let option4 = MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim() |> firstLetterUp
            let option5 = MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim() |> firstLetterUp
            let option6 = MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim() |> firstLetterUp
            let option7 = MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim() |> firstLetterUp
            let option8 = MultiSelectQuestions_Frontend.[idx].``Option 8``.Trim() |> firstLetterUp
            let option9 = MultiSelectQuestions_Frontend.[idx].``Option 9``.Trim() |> firstLetterUp
            let option10 = MultiSelectQuestions_Frontend.[idx].``Option 10``.Trim() |> firstLetterUp
            let option11 = MultiSelectQuestions_Frontend.[idx].``Option 11``.Trim() |> firstLetterUp
            
            idx, [option1; option2; option3; option4; option5; option6; option7; option8; option9; option10; option11]       
        | [m1; m2; m3; m4; m5; m6; m7; m8; m9; m10; m11; m12]  ->
            
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "12 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToComparingString()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToComparingString()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToComparingString()) &&
                                                           (row.``Option 7``.Trim().ToLower() = m7.ToComparingString()) &&
                                                           (row.``Option 8``.Trim().ToLower() = m8.ToComparingString()) &&
                                                           (row.``Option 9``.Trim().ToLower() = m9.ToComparingString()) &&
                                                           (row.``Option 10``.Trim().ToLower() = m10.ToComparingString()) &&
                                                           (row.``Option 11``.Trim().ToLower() = m11.ToComparingString()) &&
                                                           (row.``Option 12``.Trim().ToLower() = m12.ToComparingString()))
            
            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "12 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "12 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 = MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 = MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
            let option4 = MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim() |> firstLetterUp
            let option5 = MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim() |> firstLetterUp
            let option6 = MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim() |> firstLetterUp
            let option7 = MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim() |> firstLetterUp
            let option8 = MultiSelectQuestions_Frontend.[idx].``Option 8``.Trim() |> firstLetterUp
            let option9 = MultiSelectQuestions_Frontend.[idx].``Option 9``.Trim() |> firstLetterUp
            let option10 = MultiSelectQuestions_Frontend.[idx].``Option 10``.Trim() |> firstLetterUp
            let option11 = MultiSelectQuestions_Frontend.[idx].``Option 11``.Trim() |> firstLetterUp
            let option12 = MultiSelectQuestions_Frontend.[idx].``Option 12``.Trim() |> firstLetterUp
            
            idx, [option1; option2; option3; option4; option5; option6; option7; option8; option9; option10; option11; option12]       
        | [m1; m2; m3; m4; m5; m6; m7; m8; m9; m10; m11; m12; m13]  ->
            
            logger.debug("getIndexAndQuestionOptions()", [biometricRules], "13 Biometric Rules")
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim().ToLower() = m1.ToComparingString()) &&
                                                           (row.``Option 2``.Trim().ToLower() = m2.ToComparingString()) &&
                                                           (row.``Option 3``.Trim().ToLower() = m3.ToComparingString()) &&
                                                           (row.``Option 4``.Trim().ToLower() = m4.ToComparingString()) &&
                                                           (row.``Option 5``.Trim().ToLower() = m5.ToComparingString()) &&
                                                           (row.``Option 6``.Trim().ToLower() = m6.ToComparingString()) &&
                                                           (row.``Option 7``.Trim().ToLower() = m7.ToComparingString()) &&
                                                           (row.``Option 8``.Trim().ToLower() = m8.ToComparingString()) &&
                                                           (row.``Option 9``.Trim().ToLower() = m9.ToComparingString()) &&
                                                           (row.``Option 10``.Trim().ToLower() = m10.ToComparingString()) &&
                                                           (row.``Option 11``.Trim().ToLower() = m11.ToComparingString()) &&
                                                           (row.``Option 12``.Trim().ToLower() = m12.ToComparingString()) &&
                                                           (row.``Option 13``.Trim().ToLower() = m13.ToComparingString()))

            if idx = -1 then
                logger.error("getIndexAndQuestionOptions()", [biometricRules], "13 Biometric Rules not found in MultiSelectQuestions_Backend. List:")
                failwithf "13 Biometric Rules not found in MultiSelectQuestions_Backend. List: %A" biometricRules
            
            let option1 = MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim() |> firstLetterUp
            let option2 = MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim() |> firstLetterUp
            let option3 = MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim() |> firstLetterUp
            let option4 = MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim() |> firstLetterUp
            let option5 = MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim() |> firstLetterUp
            let option6 = MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim() |> firstLetterUp
            let option7 = MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim() |> firstLetterUp
            let option8 = MultiSelectQuestions_Frontend.[idx].``Option 8``.Trim() |> firstLetterUp
            let option9 = MultiSelectQuestions_Frontend.[idx].``Option 9``.Trim() |> firstLetterUp
            let option10 = MultiSelectQuestions_Frontend.[idx].``Option 10``.Trim() |> firstLetterUp
            let option11 = MultiSelectQuestions_Frontend.[idx].``Option 11``.Trim() |> firstLetterUp
            let option12 = MultiSelectQuestions_Frontend.[idx].``Option 12``.Trim() |> firstLetterUp
            let option13 = MultiSelectQuestions_Frontend.[idx].``Option 13``.Trim() |> firstLetterUp
            
            idx, [option1; option2; option3; option4; option5; option6; option7; option8; option9; option10; option11; option12; option13]   
        | _ ->
            logger.error("getIndexAndQuestionOptions()", [biometricRules], "Invalid Biometric Rules")
            failwith (sprintf "Invalid Biometric Rule: %A" biometricRules)
            
            