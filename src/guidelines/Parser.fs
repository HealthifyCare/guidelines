namespace Guidelines

open System.Collections.Generic
open FSharpPlus
open Microsoft.FSharp.Reflection

module Parser =
    open BasicTypes
    open Types
    open System
    open ShapeDataHelper
    open Tokenizer
    open Utils
    open FileUtils
    open TypesUtils
    open Logger
    
    type Parser(path:String) =
        
        let logger = Logger.Logger("Parser")
        let RecommendationImportanceDictionary = Dictionary<string, string>()
        let RECOMMENDATION_IMPORTANCE_CASES = FSharpType.GetUnionCases typeof<RecommendationImportance>

        do
            for case in RECOMMENDATION_IMPORTANCE_CASES do
                RecommendationImportanceDictionary.Add(case.Name.ToLower(), case.Name)        
        let ROWS = extractRows path
        
        let ROWS_MAP = ROWS |> List.map (fun row -> NodeIndex row.Id, row) |> Map.ofList 
        
        let NODES =
            ROWS
            |> List.filter (fun row -> NODE_NAMES |> List.exists (fun nodeName -> nodeName = (row.Name.Trim())))
            |> List.map (fun row -> row.Id, row.Name.Trim() |> NodeType.FromString)
            |> Map.ofList
        
        let CONNECTIONS =
            ROWS
            |> List.filter (fun row -> row.Name.Trim() = LINE)
            |> List.map (fun row -> row.``Line Source`` |> int, row.``Line Destination`` |> int, row.``Text Area 1``)
            
        let DESTINATIONS =
            CONNECTIONS
            |> List.groupBy (fun (source, destination, connectionText) -> source)
            |> Map.ofList
            
        let SOURCES =
            CONNECTIONS
            |> List.groupBy (fun (source, destination, connectionText) -> destination)
            |> Map.ofList            
            
        let findRecommendationDestination initialSource =
            logger.debug("findRecommendationDestination()")
            let mutable isDestinationGradeOrInformation = true       
            let mutable currentSource = initialSource
            
            while isDestinationGradeOrInformation do
                let _, nextDestination, _ = DESTINATIONS.[currentSource].Head
                match NODES.[nextDestination] with
                | InformationNode | GradeNode ->
                    currentSource <- nextDestination
                | _ ->
                    currentSource <- nextDestination
                    isDestinationGradeOrInformation <- false
            currentSource
            
        let findRecommendationSource initialDestination =
            logger.debug("findRecommendationSource()")
            let mutable isSourceGradeOrInformation = true       
            let mutable currentDestination= initialDestination
            
            while isSourceGradeOrInformation do
                let sourcesForDestination = SOURCES.[currentDestination]
                let nonRelationConnections = sourcesForDestination |> List.filter ((function (_, _, connectionText) -> connectionText <> "OR" && connectionText <> "AND"))
                let previousSource, _, _ = nonRelationConnections.Head 
                match NODES.[previousSource] with
                | InformationNode | GradeNode ->
                    currentDestination <- previousSource
                | _ ->
                    currentDestination <- previousSource
                    isSourceGradeOrInformation <- false
            currentDestination            
            
        let extractRecommendationId text =
            logger.debug("extractRecommendationId()")
            let icd = parseICD text
            
            match icd with
            | Some x -> x.Code
            | _ -> if text.Contains(RECOMMENDATION_DELIMITER) then
                       let extracted = extractSegment text LEFT_BRACKET RIGHT_BRACKET
                       extracted.Replace(LEFT_BRACKET, "").Replace(RIGHT_BRACKET, "").Split(RECOMMENDATION_DELIMITER).[0].Trim()
                   else
                       ""            
        let extractRecommendationIdFromNode currentNodeId =
            logger.debug("extractRecommendationIdFromNode()")
            let getTokenValue (SimpleToken tokenValue) = tokenValue
            
            let currentNodeText = ROWS_MAP.[NodeIndex currentNodeId].``Text Area 1``
            let currentNodeTextTokenized = currentNodeText.Trim() |> tokenize
            currentNodeTextTokenized.Head |> getTokenValue |> extractRecommendationId            
        
        let NESTED_RELATIONS =
            CONNECTIONS
            |> List.filter (fun (_, _, connectionText) -> connectionText = "OR" || connectionText = "AND")
            |> List.map (fun (source, destination, connectionText) ->
                    match NODES.[destination] with
                    | InformationNode ->
                        {ParentId = extractRecommendationIdFromNode (findRecommendationSource destination) 
                         FirstId = extractRecommendationIdFromNode source
                         SecondId = extractRecommendationIdFromNode (findRecommendationDestination destination)
                         Relation = RecommendationRelation.FromString connectionText}
                    | _ ->
                        {ParentId = extractRecommendationIdFromNode (findRecommendationSource destination)
                         FirstId = extractRecommendationIdFromNode source
                         SecondId = extractRecommendationIdFromNode destination
                         Relation = RecommendationRelation.FromString connectionText}
                )
            |> List.distinct 
            |> List.groupBy (fun relation -> relation.ParentId)
            |> Map.ofList
            
        let numberCheck = System.Text.RegularExpressions.Regex("^[0-9]+$")
            
        let SEQUENTIAL_RELATIONS =
            CONNECTIONS
            |> List.filter (fun (_, _, connectionText) -> numberCheck.IsMatch connectionText)
            |> List.map (fun (source, destination, connectionText) ->
                    match NODES.[destination] with
                    | InformationNode | GradeNode ->
                        {ParentId = extractRecommendationIdFromNode source
                         RecommendationId = extractRecommendationIdFromNode (findRecommendationDestination destination)
                         Rank = connectionText |> int}                        
                    | _ ->
                        {ParentId = extractRecommendationIdFromNode source
                         RecommendationId = extractRecommendationIdFromNode destination
                         Rank = connectionText |> int}
                )            
            |> List.groupBy (fun relation -> relation.ParentId)
            |> Map.ofList             
                       
        member this.parseComparator (s: string) =
            logger.debug("parseComparator()")
            let availableComparators = [ (">=", GreaterThanOrEqual); ("<=", LowerThanOrEqual); (">", GreaterThan); ("<", LowerThan) ]
            let foundComparator = availableComparators |> List.tryFind(fun (comparatorSymbol, _) -> s.Contains comparatorSymbol)
            match foundComparator with
            | None -> None
            | Some (comparatorSymbol, comparatorCaseIdentifier) -> 
                let [|leftVariable; rightVariable|] = s.Split(comparatorSymbol)
                let withLetters = rightVariable |> String.exists(fun c -> c |> Char.IsLetter || c = '%')
                let numValue, uom = 
                    match withLetters with
                    | true -> 
                        let numPart = rightVariable |> trim |> Seq.toList |> Seq.takeWhile (fun c -> not (c = ' ' || c |> Char.IsLetter || c = '%')) |> (fun chars -> String.Join("", chars))
                        let uomPart = rightVariable |> trim |> Seq.toList |> Seq.skipWhile ((fun c -> Char.IsLetter c || c = '%') >> not) |> (fun chars -> String.Join("", chars))
                        numPart |> Decimal.Parse, Some (trim uomPart)
                    | false -> rightVariable |> Decimal.Parse, None

                match (trimlow leftVariable, numValue, uom) with
                | "age", age, None -> Age(comparatorCaseIdentifier, Years age) |> Some
                | "age", age, Some uom when uom.Contains("week") -> Age(comparatorCaseIdentifier, Weeks age) |> Some
                | "age", age, Some uom when uom.Contains("month") -> Age(comparatorCaseIdentifier, Months age) |> Some
                | "age", age, Some uom when uom.Contains("year") -> Age(comparatorCaseIdentifier, Years age) |> Some
                | "bmi", score, None -> Score(BMI, comparatorCaseIdentifier, score) |> Some
                | "ost score", score, None -> Score(OST, comparatorCaseIdentifier, score) |> Some
                | "orai score", score, None -> Score(ORAI, comparatorCaseIdentifier, score) |> Some
                | "osiris score", score, None -> Score(OSIRIS, comparatorCaseIdentifier, score) |> Some
                | "score score", score, None -> Score(SCORE, comparatorCaseIdentifier, score) |> Some
                | "frax", score, None -> Score(FRAX, comparatorCaseIdentifier, score) |> Some
                | biometricTypeRaw, biometricValue, biometricUoM ->
                    let biometricType = BiometricType.FromString biometricTypeRaw
                    Biometric(biometricType, comparatorCaseIdentifier, { Value = biometricValue; UoM = biometricUoM}) |> Some

        member this.parseSex (s: string) =
            logger.debug("parseSex()")
            match s |> trimlow |> fun x -> x.StartsWith "sex" with
            | true when s.Contains(EQUAL_SIGN) ->
                let sex = s.Split(EQUAL_SIGN).[1] |> trimlow
                match sex with
                | "m" -> Sex Male |> Some
                | "f" -> Sex Female |> Some
                | x -> Sex (Other x) |> Some
            | _ -> None
        
        member this.parseMedicalCondition (s: string) =
            logger.debug("parseMedicalCondition()")
            match s with
            | x when x.Contains(LEFT_BRACKET) && x.Contains(RIGHT_BRACKET) && x.Contains(ICD_DELIMITER) ->
                let [|code; description|] = x.Replace(LEFT_BRACKET, "").Replace(RIGHT_BRACKET, "").Split(ICD_DELIMITER)
                MedicalCondition (ICD {Code = code; Description = description |> firstLetterUp |> trim }) |> Some
            | x ->
                let description = x.Replace(LEFT_BRACKET, "").Replace(RIGHT_BRACKET, "") |> trim
                MedicalCondition (MedicalCondition.Other (description |> firstLetterUp |> trim)) |> Some

        member this.parseBiometricRule (s: string) =
            logger.debug("parseBiometricRule()")
            let parsers = seq { this.parseComparator; this.parseSex; this.parseMedicalCondition }
            parsers |> Seq.map (fun f -> f s) |> Seq.filter Option.isSome |> Seq.head |> Option.get
             
        member this.parseGuidelineSkeleton() =
            logger.debug("parseGuidelineSkeleton()")
            let rec makeSkeleton (currentNodeId: int) (previousNodeId: int) =
                
                let currentNode = NODES.[currentNodeId]
                
                match currentNode with
                | SingleRecommendationNode ->
                    SimpleRecommendationShape (NodeIndex currentNodeId)
                | AndRecommendationNode ->
                    AndRecommendationShape (NodeIndex currentNodeId)
                | OrRecommendationNode ->
                    OrRecommendationShape (NodeIndex currentNodeId)
                | DelayNode -> DelayShape (NodeIndex currentNodeId)
                | RejectionNode -> RejectionShape (NodeIndex currentNodeId)
                | DecisionNode | SequentialRecommendationNode | NestedRecommendationNode ->
                    let currentNodeDestinations = DESTINATIONS.[currentNodeId] |> List.sortByDescending (fun (_, _, connectionText) -> connectionText)
                    match currentNodeDestinations with
                    | [(_, firstDestination, _); (_, secondDestination, _)] when currentNode = DecisionNode ->
                        DecisionShape(NodeIndex currentNodeId, makeSkeleton firstDestination currentNodeId, makeSkeleton secondDestination currentNodeId)
                    | currentDestinations when currentNode = SequentialRecommendationNode ->
                        SequentialRecommendationShape(NodeIndex currentNodeId, currentDestinations |> List.map (fun (_, destination, _) -> makeSkeleton destination currentNodeId))
                    | allCurrentDestinations when currentNode = NestedRecommendationNode ->
                        NestedRecommendationShape(NodeIndex currentNodeId, allCurrentDestinations |> List.map (fun (_, destination, _) -> makeSkeleton destination currentNodeId))                    
                    | invalidNode ->
                        logger.error("parseGuidelineSkeleton", [invalidNode], "Invalid Intermediary Node: ")
                        failwith ("Invalid Intermediary Node: " + invalidNode.ToString())
                | InformationNode ->
                    let (_, destination, _) = DESTINATIONS.[currentNodeId].Head
                    makeSkeleton destination currentNodeId
                | GradeNode ->
                    let (_, destination, _) = DESTINATIONS.[currentNodeId].Head
                    GradeShape (NodeIndex currentNodeId, makeSkeleton destination currentNodeId)
                    
            let connectionSources = CONNECTIONS |> List.map (fun (source, _, _) -> source) |> List.distinct
            let connectionDestinations = CONNECTIONS |> List.map (fun (_, destination, _) -> destination) |> List.distinct
            let originNode = connectionSources |> List.find (fun source -> connectionDestinations |> List.contains source |> not) 
            
            makeSkeleton originNode -1


        member this.parseDecision (tokens: Token list) =
            logger.debug("parseDecision()")
            
            let detokenize token =
                match token with
                | SimpleToken tkn -> tkn
                | _ ->
                    logger.error("parseDecision", [], "not a simple token")
                    failwith ("not a simple token")
            
            let rec hfun (tokens: Token list) =
                match tokens with
                | SimpleToken tkn::[] -> Singlet(this.parseBiometricRule tkn)
                | ComposedToken tokens'::[] -> hfun tokens'
                | tkn::Empty::[] -> hfun [tkn]        
                | tkn::SimpleToken "AND"::xs -> AND(hfun [tkn], hfun xs)
                | tkn::SimpleToken "OR"::xs -> OR(hfun [tkn], hfun xs)
                | SimpleToken "NOT"::tkn::[] -> Not(hfun [tkn])
                | SimpleToken "NOT"::tkn::Empty::[] -> Not(hfun [tkn])
                | SimpleToken "NOT"::tkn::SimpleToken "AND"::xs -> AND(hfun [SimpleToken "NOT"; tkn], hfun xs)
                | SimpleToken "NOT"::tkn::SimpleToken "OR"::xs -> OR(hfun [SimpleToken "NOT"; tkn], hfun xs)
                | SimpleToken "|MS|"::tkn::SimpleToken "~"::xs ->
                    let orRemoved = xs |> List.filter (fun token -> token <> SimpleToken "OR" && token <> Empty) |> List.map detokenize
                    Any(List.collect (fun token -> [Singlet(this.parseBiometricRule token)]) orRemoved)
                | SimpleToken "|SS|"::tkn::SimpleToken "~"::xs ->
                    let orRemoved = xs |> List.filter (fun token -> token <> SimpleToken "OR" && token <> Empty) |> List.map detokenize
                    LogicalRules.Single(List.collect (fun token -> [Singlet(this.parseBiometricRule token)]) orRemoved)
                | _ ->
                    logger.error("parseDecision", [tokens], "Unmatched token: ")
                    failwith ("Unmatched token: " + (tokens |> string))
                
            hfun tokens
        
        member this.parseGrade (s: string) =
            logger.debug("parseGrade()")
            
            match s |> toTitleCase |> trim with
            | "Grade A" -> GradeA
            | "Grade B" -> GradeB
            | "Grade C" -> GradeC
            | "Grade D" -> GradeD
            | "Grade I" -> GradeI
            | "No Grade" -> NoGrade
            | unmatchedGrade ->
                logger.error("parseGrade", [unmatchedGrade], "Unmatched Grade: ")
                failwith ("Unmatched Grade: " + (unmatchedGrade |> string))

        member this.parseSingleRecommendationDetails (id: String) =
            logger.debug("parseSingleRecommendationDetails()")
            
            let noDetails = {|
                            Title = ""
                            OneLiner = ""
                            Category = RecommendationCategory.NoCategory
                            Importance = RecommendationImportance.NoImportance
                            Description = ""
                            Why = ""
                            What = ""
                            ScreeningRisks = ""
                            ScreeningBenefits = ""
                            |}
            
            match id with
            | "" -> noDetails
            | code -> let detailsTable =
                          ROWS |> List.filter (fun row -> row.Name.Trim() = TABLE && row.``Text Area 1``.Trim() = code)
                      match detailsTable with
                      | [] -> noDetails
                      | table -> {|
                                 Title = table.Head.``Text Area 2``.Replace("Title:", "").Trim()
                                 OneLiner = table.Head.``Text Area 3``.Replace("OneLiner:", "").Trim()
                                 Category = RecommendationCategory.FromString(table.Head.``Text Area 5``.Replace("Category:", "").Trim())
                                 Importance = RecommendationImportance.FromString(RecommendationImportanceDictionary.[table.Head.``Text Area 4``.Replace("Importance:", "").Trim().Replace(" ", "").ToLower()])
                                 Description = table.Head.``Text Area 10``.Replace("Description:", "").Trim()
                                 Why = table.Head.``Text Area 6``.Replace("Why:", "").Trim()
                                 What = table.Head.``Text Area 7``.Replace("What:", "").Trim()
                                 ScreeningRisks = table.Head.``Text Area 8``.Replace("ScreeningBenefits:", "").Trim()
                                 ScreeningBenefits = table.Head.``Text Area 9``.Replace("ScreeningRisks:", "").Trim()
                                 |}
                       
        member this.parseSimpleRecommendationContent (text: String) (periodicity: String) (grade: Grade): SimpleRecommendation =
            logger.debug("parseSimpleRecommendationContent()")
            
            let icd = parseICD text
            
            let id = extractRecommendationId text
            
            let period =
                match periodicity |> trimlow with
                | "1-time screening" -> OneTime
                | x when x.StartsWith "repeated -" -> Repeated (firstLetterUp (x.Replace("repeated -", "").Trim()))
                | x when x.StartsWith "every" && x.EndsWith "years" -> 
                    let y = x.Replace("every", "").Replace("years", "") |> int
                    EveryXYears y
                | x when x.StartsWith "every" && x.EndsWith "months" -> 
                    let y = x.Replace("every", "").Replace("months", "") |> int
                    EveryXMonths y
                | _ -> Nothing

            let details = this.parseSingleRecommendationDetails id
            
            {
                ID = id
                Title = details.Title
                OneLiner = details.OneLiner
                Category = details.Category
                Importance = details.Importance
                Description = details.Description
                Why = details.Why
                What = details.What
                ScreeningRisks = details.ScreeningRisks
                ScreeningBenefits = details.ScreeningBenefits
                Grade = grade
                Periodicity = period
                ICD = icd
            }
        
        member this.parseSimpleRecommendationTokens (tokens: Token list) (grade: Grade) =
            logger.debug("parseSimpleRecommendationTokens()")
            match tokens with
            | [SimpleToken tkn] 
            | SimpleToken tkn::[ Empty ] ->
                this.parseSimpleRecommendationContent tkn "" grade |> SimpleRecommendation
            | SimpleToken tkn::[SimpleToken period]
            | SimpleToken tkn::SimpleToken period::[Empty] ->
                this.parseSimpleRecommendationContent tkn period grade |> SimpleRecommendation
            | tkn::[Empty] -> this.parseSimpleRecommendationTokens [tkn] grade
            | _ ->
                logger.error("parseSimpleRecommendationTokens", [tokens], "Unmatched token")
                failwith ("Unmatched token in parseSimpleRecommendationTokens() : " + (tokens |> string))
        
        member this.parseSimpleRecommendation (recommendationContent: String) (grade: Grade) =
            logger.debug("parseSimpleRecommendation()")
            this.parseSimpleRecommendationTokens (recommendationContent.Trim() |> tokenize) grade
            
        member this.parseNonSimpleRecommendationDetails (id: String) =
            logger.debug("parseNonSimpleRecommendationDetails()")
            let noDetails = {|
                            Title = ""
                            OneLiner = ""
                            Importance = RecommendationImportance.NoImportance
                            Description = ""
                            |}
            
            match id with
            | "" -> noDetails
            | code -> let detailsTable =
                          ROWS |> List.filter (fun row -> row.Name.Trim() = TABLE && row.``Text Area 1``.Trim() = code)
                      match detailsTable with
                      | [] -> noDetails
                      | table -> {|
                                 Title = table.Head.``Text Area 2``.Replace("Title:", "").Trim()
                                 OneLiner = table.Head.``Text Area 3``.Replace("OneLiner:", "").Trim()
                                 Importance = RecommendationImportance.FromString(RecommendationImportanceDictionary.[table.Head.``Text Area 4``.Replace("Importance:", "").Trim().Replace(" ", "").ToLower()])
                                 Description = table.Head.``Text Area 5``.Replace("Description:", "").Trim()
                                 |}
                                 
        member this.parseComposedRecommendationContent (text: String) (relation: RecommendationRelation) =
            logger.debug("parseComposedRecommendationContent()")
            let id = extractRecommendationId text
            let details = this.parseNonSimpleRecommendationDetails id
            
            {
                ID = id
                Title = details.Title
                OneLiner = details.OneLiner
                Importance = details.Importance
                Description = details.Description
                Relation = relation
                RecommendationsList = []
            }
            
        member this.parseComposedRecommendationTokens (tokens: Token list) (relation: RecommendationRelation) (grade: Grade) =
            logger.debug("parseComposedRecommendationTokens()")
            match tokens with
            | SimpleToken tkn::ComposedToken tkns::[Empty] ->
                let composedRecommendationPartial = this.parseComposedRecommendationContent tkn relation
                let recommendationsList = this.parseComposedRecommendationTokens tkns relation grade
                let composedRecommendationComplete = { composedRecommendationPartial with RecommendationsList = recommendationsList }
                [ComposedRecommendation composedRecommendationComplete]
            | SimpleToken tkn::SimpleToken period::SimpleToken relationTkn::afterTokens when relationTkn = relation.ToString()  ->
                let previousTokens = [SimpleToken tkn; SimpleToken period]
                let currentRecommendation = this.parseSimpleRecommendationTokens previousTokens grade
                [currentRecommendation] @ this.parseComposedRecommendationTokens afterTokens relation grade
            | SimpleToken tkn::SimpleToken relationTkn::afterTokens when relationTkn = relation.ToString() ->
                let previousTokens = [SimpleToken tkn;]
                let currentRecommendation = this.parseSimpleRecommendationTokens previousTokens grade
                [currentRecommendation] @ this.parseComposedRecommendationTokens afterTokens relation grade
            | SimpleToken tkn::SimpleToken period::[Empty] ->
                let previousTokens = [SimpleToken tkn; SimpleToken period]
                [this.parseSimpleRecommendationTokens previousTokens grade]
            | SimpleToken tkn::[Empty] ->
                let previousTokens = [SimpleToken tkn]
                [this.parseSimpleRecommendationTokens previousTokens grade]                
            | _ ->
                logger.error("parseComposedRecommendationTokens", [tokens], "Unmatched token")
                failwith ("Unmatched token: " + (tokens |> string))                
                
        member this.parseComposedRecommendation (recommendationContent: String) (relation: RecommendationRelation) (grade: Grade) =
            logger.debug("parseComposedRecommendation()")
            let guidelineRecommendation = this.parseComposedRecommendationTokens (recommendationContent.Trim() |> tokenize) relation grade
            guidelineRecommendation.Head
            
            
        member this.parseNestedRecommendationContent (text: String) =
            logger.debug("parseNestedRecommendationContent()")
            let id = extractRecommendationId text
            let details = this.parseNonSimpleRecommendationDetails id
            
            {
                ID = id
                Title = details.Title
                OneLiner = details.OneLiner
                Importance = details.Importance
                Description = details.Description
                NestedRelations = []
                RecommendationsList = []
            }        
            
        member this.parseSequentialRecommendationContent (text: String) =
            logger.debug("parseSequentialRecommendationContent()")
            let id = extractRecommendationId text
            let details = this.parseNonSimpleRecommendationDetails id
            
            {
                ID = id
                Title = details.Title
                OneLiner = details.OneLiner
                Importance = details.Importance
                Description = details.Description
                SequentialRelations = []
                RecommendationsList = []
            }
            
        member this.parseNestedRecommendation nodeIndex destinationShapes =
            logger.debug("parseNestedRecommendation()")
            let currentNodeRow = ROWS_MAP.[nodeIndex]
            let nestedRecommendationPartial = this.parseNestedRecommendationContent currentNodeRow.``Text Area 1``
            
            let recommendations = destinationShapes |> List.map (function destinationShape -> this.parseRecommendations destinationShape)
            let recommendationsId = recommendations |>
                                        List.map (function r -> match r with
                                                                | SimpleRecommendation r  -> r.ID | ComposedRecommendation r -> r.ID | SequentialRecommendation r -> r.ID | NestedRecommendation r -> r.ID)
            
            let nestedRelations = NESTED_RELATIONS.[nestedRecommendationPartial.ID] |> List.filter (function relation -> recommendationsId |> List.contains relation.FirstId)            
            
            {nestedRecommendationPartial with NestedRelations = nestedRelations; RecommendationsList = recommendations}
            
        member this.parseSequentialRecommendation nodeIndex destinationShapes =
            logger.debug("parseSequentialRecommendation()")
            let currentNodeRow = ROWS_MAP.[nodeIndex]
            let sequentialRecommendationPartial = this.parseSequentialRecommendationContent currentNodeRow.``Text Area 1``
            let recommendations = destinationShapes |> List.map (function destinationShape -> this.parseRecommendations destinationShape)
            
            {sequentialRecommendationPartial with SequentialRelations = SEQUENTIAL_RELATIONS.[sequentialRecommendationPartial.ID]; RecommendationsList = recommendations}
            
        member this.parseRecommendations (shape: ShapeData) =
            logger.debug("parseRecommendations()")
            match shape with
            | SimpleRecommendationShape(nodeIndex) ->
                this.parseSimpleRecommendation ROWS_MAP.[nodeIndex].``Text Area 1`` NoGrade
            | OrRecommendationShape(nodeIndex) ->
                this.parseComposedRecommendation ROWS_MAP.[nodeIndex].``Text Area 1`` RecommendationRelation.OR NoGrade
            | AndRecommendationShape(nodeIndex) ->                
                this.parseComposedRecommendation ROWS_MAP.[nodeIndex].``Text Area 1`` RecommendationRelation.AND NoGrade
            | NestedRecommendationShape(nodeIndex, destinationShapes) ->
                NestedRecommendation (this.parseNestedRecommendation nodeIndex destinationShapes)
            | SequentialRecommendationShape(nodeIndex, destinationShapes) ->
                SequentialRecommendation (this.parseSequentialRecommendation nodeIndex destinationShapes)
            | GradeShape(gradeNodeIndex, SimpleRecommendationShape(recommendationNodeIndex)) ->
                let grade = this.parseGrade ROWS_MAP.[gradeNodeIndex].``Text Area 1``
                this.parseSimpleRecommendation ROWS_MAP.[recommendationNodeIndex].``Text Area 1`` grade
            | GradeShape(gradeNodeIndex, OrRecommendationShape(recommendationNodeIndex)) ->
                let grade = this.parseGrade ROWS_MAP.[gradeNodeIndex].``Text Area 1``
                this.parseComposedRecommendation ROWS_MAP.[recommendationNodeIndex].``Text Area 1`` RecommendationRelation.OR grade
            | GradeShape(gradeNodeIndex, AndRecommendationShape(recommendationNodeIndex)) ->
                let grade = this.parseGrade ROWS_MAP.[gradeNodeIndex].``Text Area 1``
                this.parseComposedRecommendation ROWS_MAP.[recommendationNodeIndex].``Text Area 1`` RecommendationRelation.AND grade              
            | _ ->
                logger.error("parseRecommendations", [shape], "Unmatched Shape")
                failwith ("Unmatched Shape in parseRecommendations(): " + (shape |> string))  
            
        member this.parseGuideline() =
            logger.debug("parseGuideline()")
            let guidelineSkeleton = this.parseGuidelineSkeleton()
            
            let rec parseSelectionRules (shape: ShapeData) =
                match shape with
                | SimpleRecommendationShape _
                | OrRecommendationShape _
                | AndRecommendationShape _ 
                | NestedRecommendationShape _
                | SequentialRecommendationShape _
                | GradeShape (_, SimpleRecommendationShape _)
                | GradeShape (_, OrRecommendationShape _)
                | GradeShape (_, AndRecommendationShape _)
                | GradeShape (_, NestedRecommendationShape _)
                | GradeShape (_, SequentialRecommendationShape _) ->
                    GuidelineProposal (this.parseRecommendations(shape))
                | GradeShape(gradeNodeIndex, RejectionShape _) ->
                    let grade = this.parseGrade ROWS_MAP.[gradeNodeIndex].``Text Area 1``
                    Rejection grade
                | RejectionShape _ ->
                    Rejection NoGrade
                | DecisionShape(nodeIndex, yesBranch, noBranch) -> 
                    let decision = ROWS_MAP.[nodeIndex].``Text Area 1`` |> tokenize |> this.parseDecision
                    SelectionRules.Decision( { LogicalRules = decision; Branches = { Yes = parseSelectionRules yesBranch; No = parseSelectionRules noBranch } })
                | DelayShape _ -> SelectionRules.Delay
                | _ ->
                    logger.error("parseGuideline", [shape], "Unmatched Shape")
                    failwith ("Unmatched Shape in parseGuideline() : " + (shape |> string))  
                
            
            parseSelectionRules guidelineSkeleton                                                                                                                                                                             