namespace Guidelines

open System.IO

module RoadmapGenerator =
    
    open System
    open Types
    open GuidelinesGlobal
    open GeneratorsUtils
    open Fleece.Newtonsoft
    
    type RoadmapGenerator(user: User) =
               
        member this.makeUserRecommendationForGuideline (guidelineInfo: GuidelineInfo) (guidelineRecommendation: GuidelineRecommendation) = 
            match guidelineRecommendation with
            | GuidelineRecommendation.SimpleRecommendation simpleRecommendation ->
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
                
            | _ -> failwith ("Invalid GuidelineRecommendation")

        member this.makeUserRecommendationsForGuideline (guidelineInfo: GuidelineInfo) (validGuidelineRecommendations: GuidelineRecommendation list) =
            
            let userRecommendations = validGuidelineRecommendations |> List.map (this.makeUserRecommendationForGuideline guidelineInfo)
            
            { GuidelineInfo = guidelineInfo
              UserRecommendations = userRecommendations }
                
        member this.getValidRecommendationsForGuideline (selectionRules: SelectionRules) =
            match selectionRules with
            | Decision decision -> 
                match compareLogicalRule user decision.LogicalRules with
                | true -> this.getValidRecommendationsForGuideline decision.Branches.Yes
                | false -> this.getValidRecommendationsForGuideline decision.Branches.No
            | Rejection _ -> []
            | Delay -> []
            | GuidelineProposal r -> [r]
            
        member this.getGenericRecommendationsForGuideline (selectionRules: SelectionRules) =
            match selectionRules with
            | Decision decision -> 
                (this.getGenericRecommendationsForGuideline decision.Branches.Yes) @ (this.getGenericRecommendationsForGuideline decision.Branches.No)
            | Rejection _ -> []
            | Delay -> []
            | GuidelineProposal r -> [r]                
        
        member this.retrieveUserValidGuidelinesRecommendations =
            GUIDELINES_DATA
            |> Seq.map (fun guidelineData -> {| GuidelineInfo = guidelineData.Info; ValidRecommendations = guidelineData.Guideline |> this.getValidRecommendationsForGuideline  |}) 
            |> Seq.map (fun guidelineAndRecommendations -> this.makeUserRecommendationsForGuideline guidelineAndRecommendations.GuidelineInfo guidelineAndRecommendations.ValidRecommendations)
            |> Seq.toList
            
        member this.retrieveGenericGuidelinesRecommendations =
            GUIDELINES_DATA
            |> Seq.map (fun guidelineData -> {| GuidelineInfo = guidelineData.Info; ValidRecommendations = guidelineData.Guideline |> this.getGenericRecommendationsForGuideline |> List.distinct  |}) 
            |> Seq.map (fun guidelineAndRecommendations -> this.makeUserRecommendationsForGuideline guidelineAndRecommendations.GuidelineInfo guidelineAndRecommendations.ValidRecommendations)
            |> Seq.toList            

        member this.makeOutputPath fileName =
            match getOS with
            | Windows -> __SOURCE_DIRECTORY__ + sprintf @"\..\guidelines\data\output\%s" fileName 
            | OSX | Linux-> __SOURCE_DIRECTORY__ + sprintf @"/../guidelines/data/output/%s" fileName          
        
        member this.retrieveUserRoadmap =
            let roadmap = {
                UserId = user.Id
                Status = user.RoadmapStatus
                Recommendations = this.retrieveUserValidGuidelinesRecommendations
            }
            
//            File.WriteAllText(this.makeOutputPath "William - Encoding.fs", sprintf "%A" roadmap)
//            File.WriteAllText(this.makeOutputPath "William - Json.json", sprintf "%A" ((toJson roadmap).ToString()) )
            roadmap
            
        member this.retrieveGenericRoadmap =
            let roadmap = {
                UserId = user.Id
                Status = user.RoadmapStatus
                Recommendations = this.retrieveGenericGuidelinesRecommendations
            }
            
//            File.WriteAllText(this.makeOutputPath "Generic - Encoding.fs", sprintf "%A" roadmap)
//            File.WriteAllText(this.makeOutputPath "Generic - Json.json", sprintf "%A" ((toJson roadmap).ToString()) )
            
            roadmap            
            
            