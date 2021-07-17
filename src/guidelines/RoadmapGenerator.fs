namespace Guidelines

open System.IO

module RoadmapGenerator =
    
    open System
    open Types
    open GuidelinesGlobal
    open GeneratorsUtils
    open Fleece.Newtonsoft
    open Logger
    
    type RoadmapGenerator(user: User) =
        let logger = Logger.Logger("RoadmapGenerator")
               
        member this.makeUserRecommendationForGuideline (guidelineInfo: GuidelineInfo) (guidelineRecommendation: GuidelineRecommendation) = 
            match guidelineRecommendation with
            | GuidelineRecommendation.SimpleRecommendation simpleRecommendation ->
                logger.debug("makeUserRecommendationForGuideline", [simpleRecommendation], "simpleRecommendation")
                GuidelineUserRecommendation.SimpleUserRecommendation  {
                                            ScreeningId = guidelineInfo.ID
                                            RecommendationId = simpleRecommendation.ID
                                            Type = RecommendationType.Simple
                                            Title = simpleRecommendation.Title
                                            OneLiner = simpleRecommendation.OneLiner
                                            Category = simpleRecommendation.Category
                                            Importance = simpleRecommendation.Importance
                                            Description = simpleRecommendation.Description
                                            Why = simpleRecommendation.Why
                                            What = simpleRecommendation.What
                                            When = DateTime.Now
                                            Where = { Longitude = -74.006058; Latitude = 40.712772 }
                                            ScreeningRisks = simpleRecommendation.ScreeningRisks
                                            ScreeningBenefits = simpleRecommendation.ScreeningBenefits
                                            Grade = simpleRecommendation.Grade
                                            Periodicity = simpleRecommendation.Periodicity
                                        }
                
            | GuidelineRecommendation.ComposedRecommendation composedRecommendation ->
                logger.debug("makeUserRecommendationForGuideline", [composedRecommendation], "composedRecommendation")
                let composedRecommendationType =
                    match composedRecommendation.Relation with
                    | RecommendationRelation.AND ->
                        RecommendationType.And
                    | RecommendationRelation.OR ->
                        RecommendationType.Or
                        
                GuidelineUserRecommendation.ComposedUserRecommendation {
                                                ScreeningId = guidelineInfo.ID
                                                RecommendationId = composedRecommendation.ID
                                                Type = composedRecommendationType
                                                Importance = composedRecommendation.Importance
                                                Title = composedRecommendation.Title
                                                OneLiner = composedRecommendation.OneLiner
                                                Description = composedRecommendation.Description
                                                When = DateTime.Now
                                                Relation = composedRecommendation.Relation
                                                RecommendationsList = composedRecommendation.RecommendationsList |> List.map (this.makeUserRecommendationForGuideline guidelineInfo)  
                                            }
                
            | GuidelineRecommendation.NestedRecommendation nestedRecommendation ->
                logger.debug("makeUserRecommendationForGuideline", [nestedRecommendation], "nestedRecommendation")
                GuidelineUserRecommendation.NestedUserRecommendation {
                                                ScreeningId = guidelineInfo.ID
                                                RecommendationId = nestedRecommendation.ID
                                                Type = RecommendationType.Nested
                                                Importance = nestedRecommendation.Importance
                                                Title = nestedRecommendation.Title
                                                OneLiner = nestedRecommendation.OneLiner
                                                Description = nestedRecommendation.Description
                                                When = DateTime.Now
                                                NestedRelations = nestedRecommendation.NestedRelations
                                                RecommendationsList = nestedRecommendation.RecommendationsList |> List.map (this.makeUserRecommendationForGuideline guidelineInfo)  
                                            }
                
            | GuidelineRecommendation.SequentialRecommendation sequentialRecommendation ->
                logger.debug("makeUserRecommendationForGuideline", [sequentialRecommendation], "sequentialRecommendation")
                GuidelineUserRecommendation.SequentialUserRecommendation {
                                                ScreeningId = guidelineInfo.ID
                                                RecommendationId = sequentialRecommendation.ID
                                                Type = RecommendationType.Sequential
                                                Importance = sequentialRecommendation.Importance
                                                Title = sequentialRecommendation.Title
                                                OneLiner = sequentialRecommendation.OneLiner
                                                Description = sequentialRecommendation.Description
                                                When = DateTime.Now
                                                SequentialRelations = sequentialRecommendation.SequentialRelations
                                                RecommendationsList = sequentialRecommendation.RecommendationsList |> List.map (this.makeUserRecommendationForGuideline guidelineInfo)  
                                            }
                
            | _ ->
                logger.error("makeUserRecommendationForGuideline", [], "Invalid GuidelineRecommendation")
                failwith ("Invalid GuidelineRecommendation")

        member this.makeUserRecommendationsForGuideline (guidelineInfo: GuidelineInfo) (validGuidelineRecommendations: GuidelineRecommendation list) =
            logger.debug("makeUserRecommendationsForGuideline", [guidelineInfo, validGuidelineRecommendations], "guidelineInfo, validGuidelineRecommendations")
            let userRecommendations = validGuidelineRecommendations |> List.map (this.makeUserRecommendationForGuideline guidelineInfo)
            logger.debug("makeUserRecommendationsForGuideline", [userRecommendations], "userRecommendations")
            
            { GuidelineInfo = guidelineInfo
              UserRecommendations = userRecommendations }
                
        member this.getValidRecommendationsForGuideline (selectionRules: SelectionRules) =
            logger.debug("getValidRecommendationsForGuideline", [selectionRules], "selectionRules")
            match selectionRules with
            | Decision decision -> 
                match compareLogicalRule user decision.LogicalRules with
                | true -> this.getValidRecommendationsForGuideline decision.Branches.Yes
                | false -> this.getValidRecommendationsForGuideline decision.Branches.No
            | Rejection _ -> []
            | Delay -> []
            | GuidelineProposal r ->
                logger.debug("getValidRecommendationsForGuideline", [r], "recommendation")
                [r]
            
        member this.getGenericRecommendationsForGuideline (selectionRules: SelectionRules) =
            logger.debug("getGenericRecommendationsForGuideline", [selectionRules], "selectionRules")
            match selectionRules with
            | Decision decision -> 
                (this.getGenericRecommendationsForGuideline decision.Branches.Yes) @ (this.getGenericRecommendationsForGuideline decision.Branches.No)
            | Rejection _ -> []
            | Delay -> []
            | GuidelineProposal r ->
                logger.debug("getGenericRecommendationsForGuideline", [r], "recommendation")
                [r]                
        
        member this.retrieveUserValidGuidelinesRecommendations =
            logger.debug("retrieveUserValidGuidelinesRecommendations")
            GUIDELINES_DATA
            |> Seq.map (fun guidelineData -> {| GuidelineInfo = guidelineData.Info; ValidRecommendations = guidelineData.Guideline |> this.getValidRecommendationsForGuideline  |}) 
            |> Seq.map (fun guidelineAndRecommendations -> this.makeUserRecommendationsForGuideline guidelineAndRecommendations.GuidelineInfo guidelineAndRecommendations.ValidRecommendations)
            |> Seq.toList
            
        member this.retrieveGenericGuidelinesRecommendations =
            logger.debug("retrieveGenericGuidelinesRecommendations")
            GUIDELINES_DATA
            |> Seq.map (fun guidelineData ->
                {| GuidelineInfo = guidelineData.Info; ValidRecommendations = guidelineData.Guideline |> this.getGenericRecommendationsForGuideline |> List.distinct  |}) 
            |> Seq.map (fun guidelineAndRecommendations -> this.makeUserRecommendationsForGuideline guidelineAndRecommendations.GuidelineInfo guidelineAndRecommendations.ValidRecommendations)
            |> Seq.toList            

        member this.makeOutputPath fileName =
            match getOS with
            | Windows -> __SOURCE_DIRECTORY__ + sprintf @"\..\guidelines\data\output\%s" fileName 
            | OSX | Linux-> __SOURCE_DIRECTORY__ + sprintf @"/../guidelines/data/output/%s" fileName          
        
        member this.retrieveUserRoadmap =
            logger.debug("retrieveUserRoadmap")
            let roadmap = {
                UserId = user.Id
                Status = user.RoadmapStatus
                Recommendations = this.retrieveUserValidGuidelinesRecommendations
            }
            logger.debug("retrieveUserRoadmap", [roadmap], "roadmap")
            
//            File.WriteAllText(this.makeOutputPath "William - Encoding.fs", sprintf "%A" roadmap)
//            File.WriteAllText(this.makeOutputPath "William - Json.json", sprintf "%A" ((toJson roadmap).ToString()) )
            roadmap
            
        member this.retrieveGenericRoadmap =
            logger.debug("retrieveGenericRoadmap")
            let roadmap = {
                UserId = user.Id
                Status = user.RoadmapStatus
                Recommendations = this.retrieveGenericGuidelinesRecommendations
            }
            
            logger.debug("retrieveGenericRoadmap", [roadmap], "roadmap")
//            File.WriteAllText(this.makeOutputPath "Generic - Encoding.fs", sprintf "%A" roadmap)
//            File.WriteAllText(this.makeOutputPath "Generic - Json.json", sprintf "%A" ((toJson roadmap).ToString()) )
            
            roadmap            
            
            