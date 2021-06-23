namespace Guidelines

module RecommendationGenerator =
    
    open System
    open Types
    open GuidelinesGlobal
    open GeneratorsUtils

    let rec retrieveRecommendations (user: User) (selectionRules: SelectionRules) =
        match selectionRules with
        | Decision decision -> 
            match compareLogicalRule user decision.LogicalRules with
            | true -> retrieveRecommendations user decision.Branches.Yes
            | false -> retrieveRecommendations user decision.Branches.No
        | Rejection -> []
        | Delay -> []
        | RejectionWithGrade g -> []
        | GuidelineProposal r -> [r]
        | Manifold srs -> srs |> List.collect (retrieveRecommendations user)       

//    TODO: At the moment not used - see whether it has any use in the future
//    let rawRecommendationToUserRecommendation (gi: GuidelineInfo) (raw: RawRecommendation) =
//        {
//            ScreeningId = gi.Name 
//            RecommendationId = Guid.NewGuid() |> string
//            Importance = "Retrieve from JSON - content related"
//            Type = "From Raw - JSON content"
//            Name = raw.Text
//            Why = "Retrieve from JSON - content related"
//            What = "Retrieve from JSON - content related"
//            When = DateTime.Now
//            Where = {| Longitude = -74.006058; Latitude = 40.712772 |}
//            Description = raw.Text + " " + "(Enrich from JSON - content related)"
//            Risks = [ "from json"; "examples: "; "bleeding"; "death"; "local pain"; "nosocomial infection"; "skin rash"; "internal bleeding" ]
//        }
    
    let recommendationToUserRecommendation (gi: GuidelineInfo) (recommendation: Recommendation) =
         {
            ScreeningId = gi.ID
            RecommendationId = recommendation.ID
            Title = recommendation.Description
            OneLiner = recommendation.OneLiner
            Type = recommendation.Type
            Importance = recommendation.Importance
            Description = recommendation.OneLiner
            Why = recommendation.Why
            What = recommendation.What
            When = DateTime.Now
            Where = { Longitude = -74.006058; Latitude = 40.712772 }
            ScreeningRisks = recommendation.ScreeningRisks
            ScreeningBenefits = recommendation.ScreeningBenefits
            Periodicity = recommendation.Periodicity
        }
         
    //TODO make unit test for the below function
    let makeUserRecommendation (user: User) (guidelineData: GuidelineData) (guidelineRecommendation: GuidelineRecommendation) =
        let rec hfun recommendation = 
            match recommendation with
            | GuidelineRecommendation.Recommendation recom -> 
                let userRecommendation = recommendationToUserRecommendation guidelineData.Info recom
                [userRecommendation]
            | GuidelineRecommendation.Multiple guidelineRecoms ->
                let userRecommendations = guidelineRecoms |> List.collect hfun
                userRecommendations
            | GuidelineRecommendation.Single guidelineRecoms -> 
                let userRecommendations = guidelineRecoms |> List.collect hfun
                userRecommendations

        let userRecoms = hfun guidelineRecommendation
        {
            GuidelineInfo = guidelineData.Info
            UserRecommendations = userRecoms
        }
        
// Asta era un case in functia de mai sus (inainte sa o modific) si noi l-am scos pt ca nu era folosit, ca nu venea
// niciodata un RawRecommendation
//        | GuidelineRecommendation.Raw r -> 
//            let crec = rawRecommendationToUserRecommendation gd.Info r
//            {
//                GuidelineInfo = gd.Info
//                UserRecommendations = [crec]
//            }
    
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
        