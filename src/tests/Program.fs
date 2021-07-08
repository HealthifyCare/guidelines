open System.IO
open Fleece.Newtonsoft
open Guidelines
open Parser
open Tokenizer

module Program =
(* TESTING extractRows *)
//        let inputPath =
//            match getOS with
//            | Windows -> __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Guideline Template\Guideline Template.csv"
//            | OSX | Linux-> __SOURCE_DIRECTORY__ + @"/../guidelines/data/Guideline Template/Guideline Template.csv"

//        let guidelineSkeleton = Parser(inputPath).parseGuidelineSkeleton
//        printf "guidelineSkeleton %A" guidelineSkeleton
//
//        (* TESTING extractMatching *)
//        let extractMatchingResult = extractMatching "[OR.00004]\n([R.00020: R20] every 1 years OR [R.00021: R21] every 1 years)" '[' ']'
//        printf "extractMatchingResult %A" extractMatchingResult
//
////        (* TESTING parseSingleRecommendation*)
//        let recommendation = Parser(inputPath).parseSingleRecommendation "[R.00012: R12] every 3 years"
//        printf "recommendation %A" recommendation
//        
////        (* TESTING parseOrRecommendation*)        
//        let orRecommendation = Parser(inputPath).parseComposedRecommendation "[OR.00001: OR1] ([R.00002: R2] every 3 years OR [R.00003: R3 ] OR [R.00004: R4] OR [R.00005: R5] every 3 years)" RecommendationRelation.OR
//        printf "orRecommendation %A" orRecommendation
////        
//        (* TESTING parseAndRecommendation*)        
//        let andRecommendation = Parser(inputPath).parseComposedRecommendation "[OR.00001: OR1] ([R.00002: R2] every 3 years AND [R.00003: R3 ] AND [R.00004: R4] AND [R.00005: R5] every 3 years)" RecommendationRelation.AND
//        printf "andRecommendation %A" andRecommendation        
////

//        let nestedInputShape = NestedRecommendationShape (NodeIndex 129, [SingleRecommendationShape (NodeIndex 130); OrRecommendationShape (NodeIndex 131)])
//        let parser = Parser(inputPath)
//        parser.parseGuidelineSkeleton |> ignore
//        let nestedRecommendation = parser.parseNestedRecommendation nestedInputShape
//        printf "nestedRecommendation %A" nestedRecommendation
//        
//        let parsedSkeleton = Parser(inputPath).parseGuidelineSkeleton
//        printf "parsedSkeleton %A" parsedSkeleton
//        fprintf (buildWriter "GT - Skeleton.json") "parsedSkeleton %A" parsedSkeleton
//        
//        let actualParsedGuideline = Parser(inputPath).parseGuideline()
//        printf "actualParsedGuideline %A" actualParsedGuideline
//        fprintf (buildWriter "GT - Encoding.json") "actualParsedGuideline %A" actualParsedGuideline
//
//        printf "actualParsedGuidelineJSON %A" ((toJson actualParsedGuideline).ToString())
//        fprintf (buildWriter "GT - Json.json") "actualParsedGuidelineJSON %A" ((toJson actualParsedGuideline).ToString())

        let makeGuidelinePath fileName =
            match getOS with
            | Windows -> __SOURCE_DIRECTORY__ + sprintf @"\..\guidelines\data\%s\%s.csv" fileName fileName
            | OSX | Linux-> __SOURCE_DIRECTORY__ + sprintf @"/../guidelines/data/%s/%s.csv" fileName fileName                
        
        let makeOutputPath fileName dir =
            match getOS with
            | Windows -> __SOURCE_DIRECTORY__ + sprintf @"\..\guidelines\data\%s\%s" dir fileName 
            | OSX | Linux-> __SOURCE_DIRECTORY__ + sprintf @"/../guidelines/data/%s/%s" dir fileName    

        let writeEncodingToFile fileName dir encoding =
            File.WriteAllText(makeOutputPath fileName dir, sprintf "%A" encoding)
            
        let buildAndSaveGuideline fileName dir=
            let guidelinePath = makeGuidelinePath fileName
            
            let parsedGuidelineSkeleton = Parser(guidelinePath).parseGuidelineSkeleton()
            let parsedGuideline = Parser(guidelinePath).parseGuideline()
            let parsedGuidelineJson = ((toJson parsedGuideline).ToString())
            
            printf "parsedGuidelineSkeleton \n %A" parsedGuidelineSkeleton
            printf "parsedGuideline \n %A" parsedGuideline
            printf "parsedGuidelineJson \n %A" parsedGuidelineJson
            
            writeEncodingToFile (sprintf "%s - Encoding.fs" fileName) dir parsedGuideline
            writeEncodingToFile (sprintf "%s - Skeleton.fs" fileName) dir parsedGuidelineSkeleton
            writeEncodingToFile (sprintf "%s - Json.json" fileName) dir parsedGuidelineJson
        
//        testGuideline "Abdominal Aortic Aneurysm"
        
        let testNewGuideline fileName dir =
            buildAndSaveGuideline fileName dir
            
            let previousGuidelinePath = makeOutputPath fileName "TestOutput"
            let currentGuidelinePath = makeOutputPath fileName dir
            let previousGuideline = cleanSpace (File.ReadAllText(previousGuidelinePath))
            let currentGuideline = cleanSpace (File.ReadAllText(currentGuidelinePath))
            
            currentGuideline, previousGuideline
        
        
        testNewGuideline "Screening for Hepatitis C Virus Infection in Adolescents and Adults" "TestOutputV2"


//        let myString = "[AR.00007: Title] //([Z29.3: Encounter for prophylactic fluoride administration] AND [R.00020: topical fluoride varnish]  Repeated: Periodically, according to the schedule recommended by your care provider. AND [R.00100: topical fluoride varnish] Repeated: Periodically, according to the schedule recommended by your care provider.)"
//        
//        let result = tokenize myString
//        printf "%A" result