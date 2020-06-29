namespace Guidelines

module RandomEntityGenerator =
    open System
    open Types

    let generateRandomValidBirthDate () =
        let iniTick = DateTime(1940, 1, 1).Ticks |> float
        let nowTick = DateTime.Now.Ticks |> float
        let rnd = Random()
        (rnd.NextDouble() * (nowTick - iniTick)) + iniTick |> int64 |> DateTime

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
            Where = {| Longitue = -74.006058; Latitude = 40.712772 |}
            Description = "Long Description - the text user will see" 
            Risks = [ risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)] ] |> List.distinct
    }

    let generateRealisticRecommendation offset =
        let rnd = Random()
        let risks = [| "bleeding"; "death"; "local pain"; "nosocomial infection"; "skin rash"; "internal bleeding" |]
        let importance = [| "life-saving"; "well-being"; "personal-choice"  |]
        let testType = [| "screening"; "test"; "genetic"; "behavior" |]
        let screeningDate = DateTime.Now.AddMonths(offset)
        {
            ScreeningId = Guid.NewGuid() |> string
            RecommendationId = Guid.NewGuid() |> string
            Importance = "life-saving"//importance.[rnd.Next(importance.Length)]
            Type = "screening" //testType.[rnd.Next(testType.Length)]
            Name = "Screening Name"
            Why = "TBD"
            What = "TBD"
            When = screeningDate
            Where = {| Longitue = -74.006058; Latitude = 40.712772 |}
            Description = "Long Description - the text user will see" 
            Risks = [ risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)]; risks.[rnd.Next(risks.Length)] ] |> List.distinct
    }

    let generateRandomRoadmap () =
        let rnd = Random()
        let roadmap = 
            [ for i in 0 .. rnd.Next(5, 12) -> generateRandomRecommendation() ]
            |> List.sortBy (fun x -> x.When)
        {
            UserId = Guid.NewGuid() |> string
            UserRecommendations = roadmap
        }
