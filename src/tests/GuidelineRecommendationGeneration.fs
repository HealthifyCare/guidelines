module Tests.GuidelineRecommendationGeneration

open Guidelines.Types
open Xunit
open Xunit.Abstractions
open Types
open Guidelines
open GuidelinesGlobal
open GuidelineUtils
open System
open Parser
open RecommendationGenerator

[<Trait("Category", "UnitTest")>]
type AbdominalAorticAneurysm(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Abdominal Aortic Aneurysm/Abdominal Aortic Aneurysm.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - BW40ZZZ`` () =
        
        let user1 = {userSeed1 with Age = Years 70M
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Ever smoker"; LastMod = lastSeedMod}]}
        let user2 = {userSeed1 with Age = Years 70M
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "History of vascular aneurysms"; LastMod = lastSeedMod}]}
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = "BW40ZZZ"
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(reccom1)) = actualRecomms.[0].[0]
        Assert.True((reccom1.ID = expectedID))
        let (GuidelineRecommendation.Recommendation(reccom2)) = actualRecomms.[1].[0]
        Assert.True((reccom2.ID = expectedID))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 70M
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Ever smoker"; LastMod = lastSeedMod}]
                                    Sex = Female}
        let user2 = {userSeed1 with Age = Years 85M
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Ever smoker"; LastMod = lastSeedMod}]}
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expected = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = []))
        Assert.True((actualRecomms.[1] = []))
        Assert.True((actualRecomms.Length = 2))

[<Trait("Category", "UnitTest")>]
type AdultDepressionScreening(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Adult Depression Screening/Adult Depression Screening.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00052`` () =
        
        let user1 = {userSeed1 with Age = Years 70M}
        
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00052"; "Z13.31"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - GR.00053`` () =
        
        let user1 = {userSeed1 with Age = Years 30M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]
                                    }
        
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00053"; "Z13.31"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 1))
    
    [<Fact>]
    let ``Testing - GR.00054`` () =
        
        let user1 = {userSeed1 with Age = Years 30M
                                    Sex = Female}
        let user2 = userSeed1
        
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00054"; "GR.00055"; "Z13.31"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); GuidelineRecommendation.Single[Recommendation(recom2); Recommendation(recom3)]]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((recom3.ID = expectedIDs.[2]))
        let (GuidelineRecommendation.Single[Recommendation(recom21); GuidelineRecommendation.Single[Recommendation(recom22); Recommendation(recom23)]]) = actualRecomms.[1].[0]
        Assert.True((recom21.ID = expectedIDs.[0]))
        Assert.True((recom22.ID = expectedIDs.[1]))
        Assert.True((recom23.ID = expectedIDs.[2]))
        Assert.True((actualRecomms.Length = 2))
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 15M}
        
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms = [expectedIDs]))
        Assert.True((actualRecomms.Length = 1))

[<Trait("Category", "UnitTest")>]
type AsymptomaticBacteriuria(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Asymptomatic Bacteriuria/Asymptomatic Bacteriuria.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00050`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]
                                    Sex = Female}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = "GR.00050"
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(reccom1)) = actualRecomms.[0].[0]
        Assert.True((reccom1.ID = expectedID))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms

        Assert.True((actualRecomms = [expectedID]))
        Assert.True((actualRecomms.Length = 1))

[<Trait("Category", "UnitTest")>]
type BehavioralWeightLossInterventions(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Behavioral Weight Loss Interventions to Prevent Obesity-Related Morbidity and Mortality in Adults/Behavioral Weight Loss Interventions to Prevent Obesity-Related Morbidity and Mortality in Adults.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Z71.3`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "R73"; Description = "Elevated blood glucose level"}); LastMod = lastSeedMod}]
                                    Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 20; LastMod = 600851475143L}]}
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "I10"; Description = "Essential (primary) hypertension"}); LastMod = lastSeedMod}]
                                    Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 26; LastMod = 600851475143L}]}
        let user3 = {userSeed1 with Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 32; LastMod = 600851475143L}]}
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z71.3"; "Z71.82"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Multiple[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        let (GuidelineRecommendation.Multiple[Recommendation(recom21); Recommendation(recom22)]) = actualRecomms.[1].[0]
        Assert.True((recom21.ID = expectedIDs.[0]))
        Assert.True((recom22.ID = expectedIDs.[1]))
        let (GuidelineRecommendation.Multiple[Recommendation(recom31); Recommendation(recom32)]) = actualRecomms.[2].[0]
        Assert.True((recom31.ID = expectedIDs.[0]))
        Assert.True((recom32.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 3))
    
    [<Fact>]
    let ``Testing - GR.00019`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "I10"; Description = "Essential (primary) hypertension"}); LastMod = lastSeedMod}]
                                    Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 20; LastMod = 600851475143L}]}
        let user2 = {userSeed1 with Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 26; LastMod = 600851475143L}]}
        
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = "GR.00019"
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedID))
        let (GuidelineRecommendation.Recommendation(recom2)) = actualRecomms.[1].[0]
        Assert.True((recom2.ID = expectedID))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 16; LastMod = 600851475143L}]}
        let user2 = {userSeed1 with Age = Years 15M}
        
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        Assert.True((actualRecomms.Length = 2))

[<Trait("Category", "UnitTest")>]
type BreastCancer(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Breast Cancer/Breast Cancer.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Z12.31`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    Age = Years 55M}
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z80.3"; Description = "Family history of malignant neoplasm of breast"}); LastMod = lastSeedMod}]
                                    Sex = Female
                                    Age = Years 45M}
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = "Z12.31"
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(reccom1)) = actualRecomms.[0].[0]
        Assert.True((reccom1.ID = expectedID))
        let (GuidelineRecommendation.Recommendation(reccom2)) = actualRecomms.[1].[0]
        Assert.True((reccom2.ID = expectedID))
        Assert.True((actualRecomms.Length = 2))
    
    [<Fact>]
    let ``Testing - Z12.31`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    Age = Years 55M}
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z80.3"; Description = "Family history of malignant neoplasm of breast"}); LastMod = lastSeedMod}]
                                    Sex = Female
                                    Age = Years 45M}
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = "Z12.31"
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(reccom1)) = actualRecomms.[0].[0]
        Assert.True((reccom1.ID = expectedID))
        let (GuidelineRecommendation.Recommendation(reccom2)) = actualRecomms.[1].[0]
        Assert.True((reccom2.ID = expectedID))
        Assert.True((actualRecomms.Length = 2))
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Sex = Female
                                    Age = Years 30M}
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        Assert.True((actualRecomms.Length = 2))

[<Trait("Category", "UnitTest")>]
type BreastfeedingSupportingIntervention(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Breastfeeding Supporting Intervention/Breastfeeding Supporting Intervention.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00040`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    Age = Years 55M
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = "GR.00040"
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(reccom1)) = actualRecomms.[0].[0]
        Assert.True((reccom1.ID = expectedID))
        Assert.True((actualRecomms.Length = 1))
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Sex = Female
                                    Age = Years 55M}
        let user3 = {user2 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                     {MedicalCondition= ICD({Code = "P07.30"; Description = "Preterm newborn, unspecified weeks of gestation"}); LastMod = lastSeedMod}]}
                                    
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline;  encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        Assert.True((actualRecomms.[2] = expectedID))
        Assert.True((actualRecomms.Length = 3))

[<Trait("Category", "UnitTest")>]
type CancerGeneticTesting(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Cancer (Genetic testing)/Cancer (Genetic testing).csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Z71.83`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z80.3"; Description = "Family history of malignant neoplasm of breast"}); LastMod = lastSeedMod}]}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = "Z71.83"
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(reccom1)) = actualRecomms.[0].[0]
        Assert.True((reccom1.ID = expectedID))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.Length = 1))

[<Trait("Category", "UnitTest")>]
type CancerTobaccoUsePrevention(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Cancer (Tobacco use prevention)/Cancer (Tobacco use prevention).csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00015`` () =
        
        let user1 = {userSeed1 with Age = Years 16M}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = "GR.00015"
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(reccom1)) = actualRecomms.[0].[0]
        Assert.True((reccom1.ID = expectedID))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Age = Years 16M
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "ever smoker"; LastMod = lastSeedMod}]}
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        Assert.True((actualRecomms.Length = 2))

[<Trait("Category", "UnitTest")>]
type CervicalCancer(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Cervical Cancer/Cervical Cancer.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00008`` () =
        
        let user1 = {userSeed1 with Age = Years 26M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Diethylstilbestrol treatment"; LastMod = lastSeedMod}]}
        let user2 = {userSeed1 with Age = Years 36M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Diethylstilbestrol treatment"; LastMod = lastSeedMod}]}
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = "GR.00008"
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(reccom1)) = actualRecomms.[0].[0]
        Assert.True((reccom1.ID = expectedID))
        let (GuidelineRecommendation.Recommendation(reccom2)) = actualRecomms.[1].[0]
        Assert.True((reccom2.ID = expectedID))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z90.710"; Description = "Acquired absence of both cervix and uterus"}); LastMod = lastSeedMod}]
                                    Sex = Female}
        let user3 = {userSeed1 with Age = Years 70M
                                    Sex = Female}
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        Assert.True((actualRecomms.[2] = expectedID))
        Assert.True((actualRecomms.Length = 3))
    
    [<Fact>]
    let ``Testing - GR.00043`` () =
        
        let user1 = {userSeed1 with Age = Years 26M
                                    Sex = Female}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = "GR.00043"
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(reccom1)) = actualRecomms.[0].[0]
        Assert.True((reccom1.ID = expectedID))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Complex`` () =
        
        let user1 = {userSeed1 with Sex = Female}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00043"; "GR.00044"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1)
                                            GuidelineRecommendation.Single[Recommendation(recom2)
                                                                           GuidelineRecommendation.Multiple[Recommendation(recom3)
                                                                                                            Recommendation(recom4)]]]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((recom3.ID = expectedIDs.[1]))
        Assert.True((recom4.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))

[<Trait("Category", "UnitTest")>]
type ChlamydiaGonorheeaScreening(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Chlamydia and Gonorheea Screening/Chlamydia and Gonorheea Screening.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00041`` () =
        
        let user1 = {userSeed1 with Age = Years 22M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Sexually active"; LastMod = lastSeedMod}]}
        let user2 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Sexually active"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "inconsistent condom use"; LastMod = lastSeedMod}
                                      ]
                                    }
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = ["GR.00041"; "GR.00042"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Multiple[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0] 
        Assert.True((recom1.ID = expectedID.[0]))
        Assert.True((recom2.ID = expectedID.[1]))
        let (GuidelineRecommendation.Multiple[Recommendation(recom3); Recommendation(recom4)]) = actualRecomms.[1].[0] 
        Assert.True((recom3.ID = expectedID.[0]))
        Assert.True((recom4.ID = expectedID.[1]))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Sex = Female}
        let user3 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Sexually active"; LastMod = lastSeedMod}
                                      ]
                                    }
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        Assert.True((actualRecomms.[2] = expectedID))

[<Trait("Category", "UnitTest")>]
type ColorectalCancerScreening(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Colorectal Cancer/Colorectal Cancer Screening.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00002`` () =
        
        let user1 = {userSeed1 with Age = Years 70M}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00002"; "GR.00003"; "GR.00004"; "GR.00005"; "GR.00006"; "GR.00007"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single
                [Recommendation(recom1)
                 GuidelineRecommendation.Single
                            [Recommendation(recom2)
                             GuidelineRecommendation.Single
                                            [Recommendation(recom3);
                                             GuidelineRecommendation.Single
                                                        [Recommendation(recom4)
                                                         GuidelineRecommendation.Single
                                                                        [Recommendation(recom5)
                                                                         Recommendation(recom6)]]]]]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((recom3.ID = expectedIDs.[2]))
        Assert.True((recom4.ID = expectedIDs.[3]))
        Assert.True((recom5.ID = expectedIDs.[4]))
        Assert.True((recom6.ID = expectedIDs.[5]))
        Assert.True((actualRecomms.Length = 1))
    
    [<Fact>]
    let ``Testing - GR.00008`` () =
        
        let user1 = {userSeed1 with Age = Years 80M}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00008"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0] 
                 
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z90.710"; Description = "Acquired absence of both cervix and uterus"}); LastMod = lastSeedMod}]}
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        
[<Trait("Category", "UnitTest")>]
type Diabetes(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Diabetes/Diabetes.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00057`` () =
        
        let user1 = {userSeed1 with Age = Years 41M
                                    Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 27; LastMod = 600851475143L}]}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00057"; "GR.00058"; "GR.00059"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single
                [Recommendation(recom1)
                 GuidelineRecommendation.Single
                            [Recommendation(recom2);
                             Recommendation(recom3)]]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((recom3.ID = expectedIDs.[2]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - GR.00056`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Hispanic"; LastMod = lastSeedMod}]}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00056"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0] 
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type DietPhysicalActivityAdultsRiskFactors(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Diet and Physical Activity for Adults with Risk Factors/Diet and Physical Activity for Adults with Risk Factors.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Z71.3`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "E88.81"; Description = "Metabolic syndrome"}); LastMod = lastSeedMod}]}

        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = ["Z71.3"; "Z71.82"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Multiple[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0] 
        Assert.True((recom1.ID = expectedID.[0]))
        Assert.True((recom2.ID = expectedID.[1]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 16M}
        let user2 = userSeed1
        let user3 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z72.0"; Description = "Tobacco use"}); LastMod = lastSeedMod}]}
                     
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        Assert.True((actualRecomms.[2] = expectedID))
        Assert.True((actualRecomms.Length = 3))
        
[<Trait("Category", "UnitTest")>]
type DietPhysicalActivityAdultsWithoutRiskFactors(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Diet and Physical Activity for Adults Without Known Risk Factors/Diet and Physical Activity for Adults Without Known Risk Factors.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Z71.3`` () =
        
        let user1 = {userSeed1 with Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 27; LastMod = 600851475143L}]}

        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = ["Z71.3"; "Z71.82"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Multiple[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0] 
        Assert.True((recom1.ID = expectedID.[0]))
        Assert.True((recom2.ID = expectedID.[1]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 29; LastMod = 600851475143L}]
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "E78.5"; Description = "Hyperlipidemia, unspecified"}); LastMod = lastSeedMod}]
                                    }
        let user2 = {userSeed1 with Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 18; LastMod = 600851475143L}]}
                     
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        Assert.True((actualRecomms.Length = 2))
        
[<Trait("Category", "UnitTest")>]
type GestationalDiabetesMellitus(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Gestational Diabetes Mellitus/Gestational Diabetes Mellitus.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Sex = Female
                                    Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 29; LastMod = 600851475143L}]
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= ICD({Code = "E10"; Description = "Type 1 diabetes mellitus"}); LastMod = lastSeedMod}]
                                    }
        let user3 = {userSeed1 with Sex = Female
                                    Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 29; LastMod = 600851475143L}]
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]
                                    }
        let user4 = {userSeed1 with Sex = Female
                                    Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 29; LastMod = 600851475143L}]
                                    Biometrics = [{BiometricType= Specified "WEEKS OF GESTATION"; BiometricMeasure = { Value = 28M; UoM = Some "weeks" }; LastMod = lastSeedMod}]
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]
                                    }
                     
        let userList = [user1; user2; user3; user4]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        Assert.True((actualRecomms.[2] = expectedID))
        Assert.True((actualRecomms.[3] = expectedID))
        Assert.True((actualRecomms.Length = 4))
        
    [<Fact>]
    let ``Testing - GR.00045`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    Age = Years 36M
                                    Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 29; LastMod = 600851475143L}]
                                    Biometrics = [{BiometricType= Specified "WEEKS OF GESTATION"; BiometricMeasure = { Value = 29M; UoM = Some "weeks" }; LastMod = lastSeedMod}]
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]
                                    }
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00045"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0] 
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Manifold`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    Age = Years 36M
                                    Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 29; LastMod = 600851475143L}]
                                    Biometrics = [{BiometricType= Specified "WEEKS OF GESTATION"; BiometricMeasure = { Value = 26M; UoM = Some "weeks" }; LastMod = lastSeedMod}]
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]
                                    }
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00048"; "GR.00045"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0] 
        Assert.True((recom1.ID = expectedIDs.[0]))
        let (GuidelineRecommendation.Recommendation(recom2)) = actualRecomms.[0].[1]
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 1))
        Assert.True((actualRecomms.[0].Length = 2))
        
[<Trait("Category", "UnitTest")>]
type HBP(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/HBP/HBP.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00026 1 year`` () =
        
        let user1 = {userSeed1 with Age = Years 70M
                                    Biometrics= [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = Decimal 125; UoM = Some "mmHg"}; LastMod = lastSeedMod}]}
        let user2 = {userSeed1 with Biometrics= [{BiometricType = BiometricType.DBP; BiometricMeasure = {Value = Decimal 89; UoM = Some "mmHg"}; LastMod = lastSeedMod}
                                                 {BiometricType = BiometricType.SBP; BiometricMeasure = {Value = Decimal 125; UoM = Some "mmHg"}; LastMod = lastSeedMod}]}
        
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00026"; "GR.00027"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        let (GuidelineRecommendation.Single[Recommendation(recom3); Recommendation(recom4)]) = actualRecomms.[1].[0]
        Assert.True((recom3.ID = expectedIDs.[0]))
        Assert.True((recom4.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - GR.00026 3 years`` () =
        
        let user1 = {userSeed1 with Biometrics= [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = Decimal 125; UoM = Some "mmHg"}; LastMod = lastSeedMod}]}
        
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00026"; "GR.00027"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 70M}
        let user2 = userSeed1
        let user3 = {userSeed1 with Age = Years 16M}
        
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.[2] = expectedIDs))
        Assert.True((actualRecomms.Length = 3))
        
[<Trait("Category", "UnitTest")>]
type HepatitisB(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Hepatitis B Screening/Hepatitis B Screening.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 12M}
        let user2 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]
                                    }
        let user3 = userSeed1
        
        let user4 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "born in the USA"; LastMod = lastSeedMod}]}
                     
        let userList = [user1; user2; user3; user4]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedID = []
        
        writeActual actualRecomms
        
        Assert.True((actualRecomms.[0] = expectedID))
        Assert.True((actualRecomms.[1] = expectedID))
        Assert.True((actualRecomms.[2] = expectedID))
        Assert.True((actualRecomms.[3] = expectedID))
        Assert.True((actualRecomms.Length = 4))
        
    [<Fact>]
    let ``Testing - Manifold`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z92.25"; Description = "Personal history of immunosuppression therapy"}); LastMod = lastSeedMod}]}
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "born in the USA"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "parents born in country with hepatitis B prevalence greater than or equal to 8%"; LastMod = lastSeedMod}
                                                         ]}
        let user3 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "born in country with hepatitis B prevalence greater than or equal to 2%"; LastMod = lastSeedMod}
                                                         ]}
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00049"; "GR.00014"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        let (GuidelineRecommendation.Recommendation(recom2)) = actualRecomms.[0].[1]
        Assert.True((recom2.ID = expectedIDs.[1]))
        let (GuidelineRecommendation.Recommendation(recom3)) = actualRecomms.[1].[0]
        Assert.True((recom3.ID = expectedIDs.[0]))
        let (GuidelineRecommendation.Recommendation(recom4)) = actualRecomms.[1].[1]
        Assert.True((recom4.ID = expectedIDs.[1]))
        let (GuidelineRecommendation.Recommendation(recom5)) = actualRecomms.[2].[0]
        Assert.True((recom5.ID = expectedIDs.[0]))
        let (GuidelineRecommendation.Recommendation(recom6)) = actualRecomms.[2].[1]
        Assert.True((recom6.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 3))
        Assert.True((actualRecomms.[0].Length = 2))
        Assert.True((actualRecomms.[1].Length = 2))
        Assert.True((actualRecomms.[2].Length = 2))
        
[<Trait("Category", "UnitTest")>]
type HIV(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/HIV/HIV.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00028`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= ICD({Code = "O80-O82"; Description = "Encounter for delivery"}); LastMod = lastSeedMod}]
                                    }
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00028"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0] 
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - GR.00029`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]
                                    }
        let user2 = userSeed1
        let user3 = {userSeed1 with Age = Years 66M
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "F19.10"; Description = "Injection drug user"}); LastMod = lastSeedMod}]
                                    }
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00029"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0] 
        Assert.True((recom1.ID = expectedIDs.[0]))
        let (GuidelineRecommendation.Recommendation(recom2)) = actualRecomms.[1].[0] 
        Assert.True((recom2.ID = expectedIDs.[0]))
        let (GuidelineRecommendation.Recommendation(recom3)) = actualRecomms.[2].[0] 
        Assert.True((recom3.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 3))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 66M}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type IntimatePartnerViolence(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Intimate Partner Violence, Elder Abuse, and Abuse of Vulnerable Adults/Intimate Partner Violence, Elder Abuse, and Abuse of Vulnerable Adults.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - GR.00021`` () =
        
        let user1 = {userSeed1 with Sex = Female}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00021"; "GR.00022"; "GR.00023"; "GR.00024"; "GR.00025"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single
                [Recommendation(recom1)
                 GuidelineRecommendation.Single
                            [Recommendation(recom2)
                             GuidelineRecommendation.Single
                                            [Recommendation(recom3);
                                             GuidelineRecommendation.Single
                                                        [Recommendation(recom4);
                                                         Recommendation(recom5)]]]]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((recom3.ID = expectedIDs.[2]))
        Assert.True((recom4.ID = expectedIDs.[3]))
        Assert.True((recom5.ID = expectedIDs.[4]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z73.6"; Description = "Limitation of activities due to disability"}); LastMod = lastSeedMod}]}
        let user2 = userSeed1
        let user3 = {userSeed1 with Sex = Female; Age = Years 50M}
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.[2] = expectedIDs))
        Assert.True((actualRecomms.Length = 3))
        
[<Trait("Category", "UnitTest")>]
type LungCancerScreening(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Lung Cancer Screening/Lung Cancer Screening.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Age = Years 55M
                                    Biometrics = [{BiometricType= Specified "PACK-YEAR"; BiometricMeasure = { Value = Decimal 15; UoM = None }; LastMod = lastSeedMod}]}
        let user3 = {userSeed1 with Age = Years 55M
                                    Biometrics = [{BiometricType= Specified "PACK-YEAR"; BiometricMeasure = { Value = Decimal 21; UoM = None }; LastMod = lastSeedMod}]
                                    }
                                    
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.[2] = expectedIDs))
        Assert.True((actualRecomms.Length = 3))
        
    [<Fact>]
    let ``Testing - GR.00035`` () =
        
        let user1 ={userSeed1 with Age = Years 55M
                                   Biometrics = [{BiometricType= Specified "PACK-YEAR"; BiometricMeasure = { Value = Decimal 21; UoM = None }; LastMod = lastSeedMod}]
                                   MedicalConditions = [{MedicalCondition= ICD({Code = "F17.21"; Description = "Nicotine dependence, cigarettes"}); LastMod = lastSeedMod}]
                                   }
                                    
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00035"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0] 
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type ObesityYouth(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Obesity in Children and Adolescents/Obesity in Children and Adolescents.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Age = Years 16M}
                                    
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - GR.00035`` () =
        
        let user1 ={userSeed1 with Age = Years 16M
                                   MedicalConditions = [{MedicalCondition= ICD({Code = "E66.9"; Description = "Obesity, unspecified"}); LastMod = lastSeedMod}]
                                   }
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z71.82"; "Z71.3"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Multiple[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type OsteoporosisScreening (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Osteoporosis Screening/Osteoporosis Screening .csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Age = Years 60M
                                    Sex = Female}
        let user3 = {userSeed1 with Age = Years 60M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "N95.1"; Description = "Menopausal and female climacteric states"}); LastMod = lastSeedMod}]}
        let user4 = {userSeed1 with Age = Years 60M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "N95.1"; Description = "Menopausal and female climacteric states"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= ICD({Code = "F10.10"; Description = "Alcohol abuse, uncomplicated"}); LastMod = lastSeedMod}]}                            
        let userList = [user1; user2; user3; user4]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.[2] = expectedIDs))
        Assert.True((actualRecomms.[3] = expectedIDs))
        Assert.True((actualRecomms.Length = 4))
        
    [<Fact>]
    let ``Testing - GR.00032`` () =
        
        let user1 = {userSeed1 with Age = Years 60M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "N95.1"; Description = "Menopausal and female climacteric states"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= ICD({Code = "F10.10"; Description = "Alcohol abuse, uncomplicated"}); LastMod = lastSeedMod}]
                                    Scores = [{ScoreType= ORAI; ScoreMeasure= 10M; LastMod = lastSeedMod}]}
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00032"; "GR.00033"; "GR.00034"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); GuidelineRecommendation.Single[Recommendation(recom2); Recommendation(recom3)]]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((recom3.ID = expectedIDs.[2]))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type PerinatalDepression (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Perinatal Depression/Perinatal Depression.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Age = Years 60M
                                    Sex = Female}
        let user3 = {userSeed1 with Age = Years 60M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= ICD({Code = "F33"; Description = "Major depressive disorder, recurrent"}); LastMod = lastSeedMod}
                                                         ]}
        let user4 = {userSeed1 with Age = Years 60M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                         ]}                            
        let userList = [user1; user2; user3; user4]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.[2] = expectedIDs))
        Assert.True((actualRecomms.[3] = expectedIDs))
        Assert.True((actualRecomms.Length = 4))
        
    [<Fact>]
    let ``Testing - GZ58ZZZ`` () =
        
        let user1 = {userSeed1 with Age = Years 18M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                         ]}            
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GZ58ZZZ"; "GZ53ZZZ"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 1))

[<Trait("Category", "UnitTest")>]
type Preeclampsia (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Preeclampsia/Preeclampsia.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
                         
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - GR.00016`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]
                                    Biometrics= [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = Decimal 125; UoM = Some "mmHg"}; LastMod = lastSeedMod}]
                                    }
                                    
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00016"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type PreventionDentalCaries (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Prevention of Dental Caries/Prevention of Dental Caries.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Have kids"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "water supply deficient in fluoride"; LastMod = lastSeedMod}]
                                    Biometrics = [{BiometricType= Specified "PROGENY AGE"; BiometricMeasure = { Value = 0.1M; UoM = Some "years" }; LastMod = lastSeedMod}]
                                    }
                         
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - GR.00020`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Have kids"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "primary tooth eruption"; LastMod = lastSeedMod}]
                                    Biometrics = [{BiometricType= Specified "PROGENY AGE"; BiometricMeasure = { Value = 4M; UoM = Some "years" }; LastMod = lastSeedMod}]
                                    }
                         
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00020"]
        
        writeActual actualRecomms
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Z29.3`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Have kids"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "water supply deficient in fluoride"; LastMod = lastSeedMod}]
                                    Biometrics = [{BiometricType= Specified "PROGENY AGE"; BiometricMeasure = { Value = 4M; UoM = Some "years" }; LastMod = lastSeedMod}]
                                    }
                         
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z29.3"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Z29.3 Multiple`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Have kids"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "water supply deficient in fluoride"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "primary tooth eruption"; LastMod = lastSeedMod}]
                                    Biometrics = [{BiometricType= Specified "PROGENY AGE"; BiometricMeasure = { Value = 4M; UoM = Some "years" }; LastMod = lastSeedMod}]
                                    }
                         
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z29.3"; "GR.00020"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Multiple[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type PreventionFallsCommunityDwellingOlderAdults (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Prevention of Falls in Community-dwelling Older Adults/Prevention of Falls in Community-dwelling Older Adults.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Age = Years 66M
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "E55.9"; Description = "Vitamin D deficiency, unspecified"}); LastMod = lastSeedMod}]}
        let user3 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "community-dwelling"; LastMod = lastSeedMod}]
                                    Age = Years 66M
                                    }
                         
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.[2] = expectedIDs))
        Assert.True((actualRecomms.Length = 3))
        
    [<Fact>]
    let ``Testing - GR.00037`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "community-dwelling"; LastMod = lastSeedMod}
                                                         {MedicalCondition= ICD({Code = "Z91.81"; Description = "History of falling"}); LastMod = lastSeedMod}]
                                    Age = Years 66M
                                    }
                         
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00037"; "GR.00038"; "GR.00036"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Multiple[Recommendation(recom1);
                                              GuidelineRecommendation.Single[Recommendation(recom2);
                                                                             Recommendation(recom3)]]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((recom3.ID = expectedIDs.[2]))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type ProstateCancer (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Prostate Cancer/Prostate Cancer.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Sex = Female}
        let user2 = {userSeed1 with Age = Years 66M}
                         
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - GR.00020`` () =
        
        let user1 = {userSeed1 with Age = Years 66M
                                    Biometrics = [{BiometricType= Specified ("Time passed from last Z12.5 screening".ToUpper()); BiometricMeasure = { Value = 2M; UoM = Some "years" }; LastMod = lastSeedMod}]
                                    }
                         
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z12.5"]
        
        writeActual actualRecomms
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type RhDIncompatibility (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Rh(D) Incompatibility/Rh(D) incompatibility (v2).csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "first prenatal visit done"; LastMod = lastSeedMod}
                                                         ]}
        let user3 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z67.91"; Description = "Unspecified blood type, Rh negative"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "first prenatal visit done"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "unsensitized"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "Rh(D) negative biological father"; LastMod = lastSeedMod}
                                                         ]}
        let user4 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z67.91"; Description = "Unspecified blood type, Rh negative"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "first prenatal visit done"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "unsensitized"; LastMod = lastSeedMod}]
                                    Biometrics = [{BiometricType= Specified ("weeks of gestation".ToUpper()); BiometricMeasure = { Value = 20M; UoM = Some "weeks" }; LastMod = lastSeedMod}]
                                    }
                         
        let userList = [user1; user2; user3; user4]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.[2] = expectedIDs))
        Assert.True((actualRecomms.[3] = expectedIDs))
        Assert.True((actualRecomms.Length = 4))
        
    [<Fact>]
    let ``Testing - Z01.83`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]}
                         
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z01.83"; "O36.01"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Multiple[Recommendation(recom1);
                                              Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - O36.01`` () =
        
        let user1 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z67.91"; Description = "Unspecified blood type, Rh negative"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "first prenatal visit done"; LastMod = lastSeedMod}
                                                         {MedicalCondition= MedicalCondition.Other "unsensitized"; LastMod = lastSeedMod}]
                                    Biometrics = [{BiometricType= Specified ("weeks of gestation".ToUpper()); BiometricMeasure = { Value = 24M; UoM = Some "weeks" }; LastMod = lastSeedMod}]
                                    }
                         
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["O36.01"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type ScreeningDepressionChildrenAdolescents (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Screening for Depression in Children and Adolescents/Screening for Depression in Children and Adolescents.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1
        let user2 = {userSeed1 with Age = Years 11M}
        let user3 = {userSeed1 with Age = Years 13M}
                         
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.[2] = expectedIDs))
        Assert.True((actualRecomms.Length = 3))
        
    [<Fact>]
    let ``Testing - GR.00046`` () =
        
        let user1 = {userSeed1 with Age = Years 16M
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Poor academic performance"; LastMod = lastSeedMod}]}
                         
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00046"; "GR.00047"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1);
                                            Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type ScreeningHepatitisCAdolescentsAdults (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Screening for Hepatitis C Virus Infection in Adolescents and Adults/Screening for Hepatitis C Virus Infection in Adolescents and Adults.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 16M}
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "K76.9"; Description = "Liver disease, unspecified"}); LastMod = lastSeedMod}]}
                         
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - Z11.59 One Time`` () =
        
        let user1 = userSeed1
                         
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z11.59"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - Z11.59 Periodical`` () =
        
        let user1 ={userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "F19.10"; Description = "Injection drug user"}); LastMod = lastSeedMod}]}
        let user2 ={userSeed1 with Age = Years 16M
                                   MedicalConditions = [{MedicalCondition= ICD({Code = "F19.10"; Description = "Injection drug user"}); LastMod = lastSeedMod}]}
                         
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z11.59"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        let (GuidelineRecommendation.Recommendation(recom2)) = actualRecomms.[1].[0]
        Assert.True((recom2.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 2))
        
[<Trait("Category", "UnitTest")>]
type STD (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Sexually Transmited Disease/Sexually Transmited Disease.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 16M}
        let user2 = userSeed1
                         
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - Z70`` () =
        
        let user1 = {userSeed1 with Age = Years 16M
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Sexually active"; LastMod = lastSeedMod}]}
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "transactional sex"; LastMod = lastSeedMod}]}
                         
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z70"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        let (GuidelineRecommendation.Recommendation(recom2)) = actualRecomms.[1].[0]
        Assert.True((recom2.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 2))
        
[<Trait("Category", "UnitTest")>]
type SkinCancer (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Skin Cancer/Skin Cancer.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 0.2M}
        let user2 = userSeed1
                         
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - GR.00001`` () =
        
        let user1 = {userSeed1 with Age = Years 23M}
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "increased number of nevi"; LastMod = lastSeedMod}]}
                         
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00001"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        let (GuidelineRecommendation.Recommendation(recom2)) = actualRecomms.[1].[0]
        Assert.True((recom2.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 2))
        
[<Trait("Category", "UnitTest")>]
type Syphilis (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Syphilis/Syphilis.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 9M}
        let user2 = {userSeed1 with Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}]}
        let user3 = userSeed1
        let userList = [user1; user2; user3]
        let guidelineList = [encodedGuideline; encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.[2] = expectedIDs))
        Assert.True((actualRecomms.Length = 3))
        
    [<Fact>]
    let ``Testing - GR.00060 3 months`` () =
        
        let user1 = {userSeed1 with Age = Years 23M
                                    MedicalConditions = [{MedicalCondition= MedicalCondition.Other "man who has sex with men"; LastMod = lastSeedMod}]}
        
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00060"; "GR.00061"; "GR.00017"; "GR.00018"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        let (GuidelineRecommendation.Single[Recommendation(recom3); Recommendation(recom4)]) = actualRecomms.[0].[1]
        Assert.True((recom3.ID = expectedIDs.[2]))
        Assert.True((recom4.ID = expectedIDs.[3]))
        Assert.True((actualRecomms.Length = 1))
        Assert.True((actualRecomms.[0].Length = 2))
        
    [<Fact>]
    let ``Testing - GR.00060 yearly`` () =
        
        let user1 = {userSeed1 with Age = Years 23M}
        
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00060"; "GR.00061"; "GR.00017"; "GR.00018"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        let (GuidelineRecommendation.Single[Recommendation(recom3); Recommendation(recom4)]) = actualRecomms.[0].[1]
        Assert.True((recom3.ID = expectedIDs.[2]))
        Assert.True((recom4.ID = expectedIDs.[3]))
        Assert.True((actualRecomms.Length = 1))
        Assert.True((actualRecomms.[0].Length = 2))
        
[<Trait("Category", "UnitTest")>]
type TobaccoSmokingCessation (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Tobacco Smoking Cessation/Tobacco Smoking Cessation (Unique).csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with Age = Years 9M}
        let user2 = userSeed1

        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - Z71.6 Complex`` () =
        
        let user1 = {userSeed1 with Age = Years 23M
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "F17.21"; Description = "Nicotine dependence, cigarettes"}); LastMod = lastSeedMod}]}
        let user2 = {userSeed1 with Age = Years 23M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "F17.21"; Description = "Nicotine dependence, cigarettes"}); LastMod = lastSeedMod}]}
        
        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z71.6"; "HZ80"; "HZ87"; "GR.00012"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Multiple[Recommendation(recom1)
                                              GuidelineRecommendation.Single[Recommendation(recom2)
                                                                             GuidelineRecommendation.Single[Recommendation(recom3); Recommendation(recom4)]]]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((recom3.ID = expectedIDs.[2]))
        Assert.True((recom4.ID = expectedIDs.[3]))
        let (GuidelineRecommendation.Multiple[Recommendation(recom5)
                                              GuidelineRecommendation.Single[Recommendation(recom6)
                                                                             GuidelineRecommendation.Single[Recommendation(recom7); Recommendation(recom8)]]]) = actualRecomms.[1].[0]
        Assert.True((recom5.ID = expectedIDs.[0]))
        Assert.True((recom6.ID = expectedIDs.[1]))
        Assert.True((recom7.ID = expectedIDs.[2]))
        Assert.True((recom8.ID = expectedIDs.[3]))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - Z71.6 Simple`` () =
        
        let user1 = {userSeed1 with Age = Years 23M
                                    Sex = Female
                                    MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = lastSeedMod}
                                                         {MedicalCondition= ICD({Code = "F17.21"; Description = "Nicotine dependence, cigarettes"}); LastMod = lastSeedMod}]}
        
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["Z71.6"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Recommendation(recom1)) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((actualRecomms.Length = 1))
        
[<Trait("Category", "UnitTest")>]
type TuberculosisScreening (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Tuberculosis Screening/Tuberculosis Screening.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Symptoms of tuberculosis"; LastMod = lastSeedMod}]}
        let user2 = userSeed1

        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - GR.00030`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Born in country with increased TB prevalence or has lived in country with increased TB prevalence"; LastMod = lastSeedMod}]}
        let user2 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "has lived in high risk TB congregate settings"; LastMod = lastSeedMod}]}

        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00030"; "GR.00031"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        let (GuidelineRecommendation.Single[Recommendation(recom3); Recommendation(recom4)]) = actualRecomms.[1].[0]
        Assert.True((recom3.ID = expectedIDs.[0]))
        Assert.True((recom4.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 2))
        
[<Trait("Category", "UnitTest")>]
type UnhealthyAlcoholUse (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Unhealthy Alcohol Use/Unhealthy Alcohol Use.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= ICD({Code = "Z71.4"; Description = "Alcohol abuse counseling and surveillance"}); LastMod = lastSeedMod}]}
        let user2 = {userSeed1 with Age = Years 17M}

        let userList = [user1; user2]
        let guidelineList = [encodedGuideline; encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.[1] = expectedIDs))
        Assert.True((actualRecomms.Length = 2))
        
    [<Fact>]
    let ``Testing - GR.00062`` () =
        
        let user1 = userSeed1

        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00062"; "GR.00063"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Single[Recommendation(recom1); Recommendation(recom2)]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((actualRecomms.Length = 1))
        Assert.True((actualRecomms.[0].Length = 1))
        
[<Trait("Category", "UnitTest")>]
type VisionChildrenAges6MonthsTo5Years (output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was: %A \n" result)
    let writeExpected result = output.WriteLine (sprintf "Expected was: %A \n" result)
    let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
    let userSeed1: User = {
                             Id = "user1"
                             DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                             Country = "Romania"
                             Age = Years 34M
                             Sex = Male
                             Weight = {
                                 Value = Decimal 100
                                 UoM = Some "kg"
                             }
                             Height = {
                                 Value = Decimal 1.93
                                 UoM = Some "m"
                             }
                             LastMod = 600851475143L
                             RoadmapStatus = Complete
                             LastProcessedGuidelineId = 0
                             QuestionsStore = []
                             MedicalConditions = []
                             RejectedMedicalConditions = []
                             Scores = []
                             Biometrics = []
                            }
    
    let guidelinePath = DATADIR + "/Vision in Children Ages 6 Months to 5 Years/Vision in Children Ages 6 Months to 5 Years.csv"
    let encodedGuideline = guidelineParser guidelinePath
    
    [<Fact>]
    let ``Testing - Rejection`` () =
        
        let user1 = userSeed1

        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = []
        
        writeActual actualRecomms
         
        Assert.True((actualRecomms.[0] = expectedIDs))
        Assert.True((actualRecomms.Length = 1))
        
    [<Fact>]
    let ``Testing - GR.00009`` () =
        
        let user1 = {userSeed1 with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Have children between 3 and 5"; LastMod = lastSeedMod}]}
        
        let userList = [user1]
        let guidelineList = [encodedGuideline]
        
        let actualRecomms = List.map2 retrieveRecommendations userList guidelineList
        let expectedIDs = ["GR.00009"; "GR.00010"; "GR.00011"]
        
        writeActual actualRecomms
        
        let (GuidelineRecommendation.Multiple[Recommendation(recom1)
                                              GuidelineRecommendation.Multiple[Recommendation(recom2)
                                                                               Recommendation(recom3)]]) = actualRecomms.[0].[0]
        Assert.True((recom1.ID = expectedIDs.[0]))
        Assert.True((recom2.ID = expectedIDs.[1]))
        Assert.True((recom3.ID = expectedIDs.[2]))
        Assert.True((actualRecomms.Length = 1))