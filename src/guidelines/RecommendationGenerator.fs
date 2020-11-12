namespace Guidelines

module RecommendationGenerator =
    
    open System
    open Types
    open GuidelinesGlobal
    open RoadmapGeneratorUtils

    let rec retrieveRecommendations (user: User) (selectionRules: SelectionRules) =
        match selectionRules with
        | Decision decision -> 
            match checkLogicalRule user decision.LogicalRules with
            | true -> retrieveRecommendations user decision.Branches.Yes
            | false -> retrieveRecommendations user decision.Branches.No
        | Rejection -> []
        | Delay -> []
        | RejectionWithGrade g -> []
        | GuidelineProposal r -> [r]
        | Manifold srs -> srs |> List.collect (retrieveRecommendations user)       

    let rawRecommendationToUserRecommendation (gi: GuidelineInfo) (raw: RawRecommendation) =
        {
            ScreeningId = gi.Name 
            RecommendationId = Guid.NewGuid() |> string
            Importance = "Retrieve from JSON - content related"
            Type = "From Raw - JSON content"
            Name = raw.Text
            Why = "Retrieve from JSON - content related"
            What = "Retrieve from JSON - content related"
            When = DateTime.Now
            Where = {| Longitude = -74.006058; Latitude = 40.712772 |}
            Description = raw.Text + " " + "(Enrich from JSON - content related)"
            Risks = [ "from json"; "examples: "; "bleeding"; "death"; "local pain"; "nosocomial infection"; "skin rash"; "internal bleeding" ]
        }
    
    let recommendationToUserRecommendation (gi: GuidelineInfo) (reccom: Recommendation) =
         {
            ScreeningId = gi.Name 
            RecommendationId = Guid.NewGuid() |> string
            Importance = "Retrieve from JSON - content related"
            Type = reccom.Type |> string
            Name = reccom.Description
            Why = "Retrieve from JSON - content related"
            What = "Retrieve from JSON - content related"
            When = DateTime.Now
            Where = {| Longitude = -74.006058; Latitude = 40.712772 |}
            Description = reccom.Description + " " + "(Enrich from JSON - content related)"
            Risks = [ "from json"; "examples: "; "bleeding"; "death"; "local pain"; "nosocomial infection"; "skin rash"; "internal bleeding" ]
        }
    
    let makeUserRecommendation (user: User) (gd: GuidelineData) (recom: GuidelineRecommendation) =
        match recom with
        | Recommendation r -> 
            let crec = recommendationToUserRecommendation gd.Info r
            {
                GuidelineInfo = gd.Info
                UserRecommendations = [crec]
            }
        | GuidelineRecommendation.Multiple rs ->
            let crecs = rs |> List.map (recommendationToUserRecommendation gd.Info)
            {
                GuidelineInfo = gd.Info
                UserRecommendations = crecs
            }
        | GuidelineRecommendation.Single rs ->
            let crecs = rs |> List.map (recommendationToUserRecommendation gd.Info)
            {
                GuidelineInfo = gd.Info
                UserRecommendations = crecs
            }
        | GuidelineRecommendation.Raw r -> 
            let crec = rawRecommendationToUserRecommendation gd.Info r
            {
                GuidelineInfo = gd.Info
                UserRecommendations = [crec]
            }
    
    let retrieveAllGuidelinesRecommendations (user: User) =
        let rliColapse (user: User) (gd: GuidelineData) (rcs: GuidelineRecommendation list) =
            rcs 
            |> List.map (makeUserRecommendation user gd)
            |> fun xs -> { GuidelineInfo = gd.Info; UserRecommendations = xs |> List.collect (fun x -> x.UserRecommendations) }
        
        GUIDELINES_DATA
        |> Seq.map (fun g -> {| GuidelineData = g; Recommendation = retrieveRecommendations user g.Guideline |}) 
        |> Seq.map (fun r -> rliColapse user r.GuidelineData r.Recommendation)
        |> Seq.toList

    let retrieveRoadmap (user: User) (status: RoadmapStatus) =
        {
            UserId = user.Id
            Status = status
            Recommendations = retrieveAllGuidelinesRecommendations user
        }

