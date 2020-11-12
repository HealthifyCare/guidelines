namespace Guidelines

module RandomEntityGenerator =
    open System
    open Types

    let generateRandomValidBirthDate () =
        let iniTick = DateTime(1940, 1, 1).Ticks |> float
        let nowTick = DateTime.Now.Ticks |> float
        let rnd = Random()
        (rnd.NextDouble() * (nowTick - iniTick)) + iniTick |> int64 |> DateTime
        
    let generateRandomUserID () =
        let size = 28
        let rnd = Random()
        let chars = Array.concat([[|'a' .. 'z'|];[|'A' .. 'Z'|];[|'0' .. '9'|]])
        let sz = Array.length chars in
        String(Array.init size (fun _ -> chars.[rnd.Next sz]))

    let generateFutureScreeningDate () =
        let iniTick = DateTime.Now.Ticks |> float
        let futureTick = DateTime.Now.Add(TimeSpan.FromDays(365.0)).Ticks |> float
        let rnd = Random()
        (rnd.NextDouble() * (futureTick - iniTick)) + iniTick |> int64 |> DateTime

    let generateRandomRecommendation () =
        let rnd = Random()
        let risks = [| "bleeding"; "death"; "local pain"; "nosocomial infection"; "skin rash"; "internal bleeding" |]
        let importance = [| "life-saving"; "well-being"; "personal-choice"  |]
        let testType = [| "screening"; "test"; "genetic"; "behavior" |]
        let screeningDate = generateFutureScreeningDate()
        {
            ScreeningId = Guid.NewGuid() |> string
            RecommendationId = Guid.NewGuid() |> string
            Importance = importance.[rnd.Next(importance.Length)]
            Type = testType.[rnd.Next(testType.Length)]
            Name = "Screening Name"
            Why = "TBD"
            What = "TBD"
            When = screeningDate
            Where = {| Longitude = -74.006058; Latitude = 40.712772 |}
            Description = "Long Description - the text user will see" 
            Risks = [ risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)] ] |> List.distinct
    }

    let recommendationToUserRecommendation screeningId screeningDate risks (recomm: Recommendation) =        
        {
            ScreeningId = screeningId
            RecommendationId = Guid.NewGuid() |> string
            Importance = "life-saving"//importance.[rnd.Next(importance.Length)]
            Type = recomm.Type |> string //testType.[rnd.Next(testType.Length)]
            Name = recomm.Description
            Why = "TBD"
            What = "TBD"
            When = screeningDate
            Where = {| Longitude = -74.006058; Latitude = 40.712772 |}
            Description = "Long Description - the text user will see" 
            Risks = risks
        }

    let generateUserSeed () : UserSeed =
        {
            Id = generateRandomUserID()
            DateBirth = generateRandomValidBirthDate()
            Country = "US"
            Sex = Male
            Weight = { UoM = Some "kg"; Value = 70M }
            Height = { UoM = Some "cm"; Value = 180M}
            LastSeedMod = DateTime.Now.Ticks
        }
    
    
    // let generateRealisticRecommendation offset =
    //     let rnd = Random()
    //     let risks = [| "bleeding"; "death"; "local pain"; "nosocomial infection"; "skin rash"; "internal bleeding" |]
    //     let importance = [| "life-saving"; "well-being"; "personal-choice"  |]
    //     let testType = [| "screening"; "test"; "genetic"; "behavior" |]
    //     let screeningDate = DateTime.Now.AddMonths(offset)
    //     let recomm = GUIDELINES_DATA.[rnd.Next(0, GUIDELINES_DATA.Length)]
    //     let screeningId = Guid.NewGuid() |> string
    //     match recomm with
    //     | r when r. Recommendation r -> 
    //         let rsks = [ risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)] ] |> List.distinct
    //         [ recommendationToUserRecommendation screeningId screeningDate rsks r ]
    //     | GuidelineRecommendation.Multiple rs ->
    //         let getrsks () = [ risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)] ] |> List.distinct
    //         [ for r in rs -> recommendationToUserRecommendation screeningId screeningDate (getrsks()) r]
    //     | GuidelineRecommendation.Single rs ->
    //         let getrsks () = [ risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)] ] |> List.distinct
    //         [ for r in rs -> recommendationToUserRecommendation screeningId screeningDate (getrsks()) r]
    //     | _ -> []
    // let generateRealisticRoadmap () =
    //     let rnd = Random()
    //     let offsets = 
    //         [ for _ in 2 .. 12 -> rnd.Next(1, 13) ] 
    //         |> List.distinct
    //         |> List.sort
    //     let roadmap = [ for offset in offsets -> generateRealisticRecommendation offset] |> List.concat
    //     {
    //         UserId = Guid.NewGuid() |> string
    //         UserRecommendations = roadmap
    //         Status = Complete
    //     }
    
    // let generateRandomRoadmap () =
    //     let rnd = Random()
    //     let roadmap = 
    //         [ for i in 0 .. rnd.Next(5, 12) -> generateRandomRecommendation() ]
    //         |> List.sortBy (fun x -> x.When)
    //     {
    //         UserId = Guid.NewGuid() |> string
    //         UserRecommendations = roadmap
    //         Status = Complete
    //     }
