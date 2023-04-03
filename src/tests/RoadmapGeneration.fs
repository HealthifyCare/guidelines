module Tests.RoadmapGeneration

open System
open Guidelines
open Guidelines.Questions
open Guidelines.Types
open BasicTypes
open Microsoft.FSharp.Data.UnitSystems.SI.UnitNames
open Xunit
open Xunit.Abstractions
open Guidelines.RoadmapGenerator
open UserDataExtender

[<Trait("Category", "UnitTest")>]
type RoadmapGenerationTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let userSeed: User = {
                    Id = "user1"
                    DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                    Country = "Romania"
                    Age = Years 34M
                    SexAtBirth = Male
                    State = "State"
                    EthnicBackground = "EthnicBackground"
                    Education = "Education"
                    Occupation = "Occupation"
                    Nationality = "Nationality"
                    SexualOrientation = "SexualOrientation"
                    RelationshipStatus = "RelationshipStatus"
                    Children = 3
                    Phone = 123123123 |> int64
                    Email = "Email"
                    RegistrationCompleted = false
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
                    Scores = [{ScoreType = BMI; ScoreMeasure = 26.8M; LastMod = 1680526074L; }]
                    Biometrics = []
                   }
    
    let extractIDs (userLevelRec: GuidelineUserRecommendation) =
       let rec hfun userLevelRec = 
           match userLevelRec with
           | ComposedUserRecommendation composed -> composed.RecommendationId :: List.concat (composed.RecommendationsList |> List.map hfun)
           | SequentialUserRecommendation sequential -> sequential.RecommendationId :: List.concat (sequential.RecommendationsList |> List.map hfun)
           | NestedUserRecommendation nested -> nested.RecommendationId :: List.concat (nested.RecommendationsList |> List.map hfun)
           | SimpleUserRecommendation simple -> [simple.RecommendationId]
       hfun userLevelRec
    
    let extractUserRecommendationIDs (roadmap: Roadmap) =
        match roadmap.Recommendations with
        | [] -> []
        | listOfGLlevelRecs -> listOfGLlevelRecs
                               |> List.map (fun item -> item.UserRecommendations)
                               |> List.concat
                               |> List.collect extractIDs
    let checkIfStringInList (myString: string) (myList: string list) =
        List.exists (fun item -> item = myString) myList
        
    [<Fact>]
    let ``Testing - Roadmap 1`` () =
        
        let user = userSeed
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        let expectedIDs = ["OR.00001"; "R.00054"; "R.00055"; "R.00019"; "AR.00006"; "Z71.3"; "Z71.82"; "R.00029"; "Z11.59"]
        
        writeActual recommendationIDs
        writeExpected expectedIDs
       
        Assert.True((recommendationIDs = expectedIDs))
        
    [<Fact>]
    let ``Testing - Abdominal Aortic Aneurysm`` () =
        
        let user = {userSeed with Age = Years 70M
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "I10"; Description = "Essential (primary) hypertension"}); LastMod = 637424640000000000L}]
                                  } 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "BW40ZZZ" recommendationIDs))
        
    [<Fact>]
    let ``Adult Depression Screening`` () =
        
        let user = {userSeed with Age = Years 70M
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "I10"; Description = "Essential (primary) hypertension"}); LastMod = 637424640000000000L}]
                                  } 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00052" recommendationIDs))
        
    [<Fact>]
    let ``Asymptomatic Bacteriuria`` () =
        
        let user = {userSeed with Age = Years 25M
                                  SexAtBirth = Female
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = 637424640000000000L}]
                                  } 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00050" recommendationIDs))
        
    [<Fact>]
    let ``Behavioral Weight Loss Interventions to Prevent Obesity-Related Morbidity and Mortality in Adults`` () =
        
        let user = {userSeed with Age = Years 25M
                                  SexAtBirth = Female
                                  Scores = [{ScoreType = BMI; ScoreMeasure = 31.8M; LastMod = 1680526074L; }]
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = 637424640000000000L}]
                                  } 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00059" recommendationIDs))
        
    [<Fact>]
    let ``Breast Cancer`` () =
        
        let user = {userSeed with Age = Years 60M
                                  SexAtBirth = Female
                                  } 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "Z12.31" recommendationIDs))
        
    [<Fact>]
    let ``Breastfeeding Supporting Intervention`` () =
        
        let user = {userSeed with Age = Years 30M
                                  SexAtBirth = Female
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = 637424640000000000L}]
                                  } 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00040" recommendationIDs))
        
    [<Fact>]
    let ``Cancer (Genetic testing)`` () =
        
        let user = {userSeed with Age = Years 30M
                                  SexAtBirth = Female
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "Z85.44"; Description = "Personal history of malignant neoplasm of other female genital organs"}); LastMod = 637424640000000000L}]
                                  } 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "Z71.83" recommendationIDs))
        
    [<Fact>]
    let ``Cancer (Tobacco use prevention)`` () =
        
        let user = {userSeed with Age = Years 15M} 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00015" recommendationIDs))
        
    [<Fact>]
    let ``Cervical Cancer`` () =
        
        let user = {userSeed with Age = Years 25M
                                  SexAtBirth = Female
                                  } 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00043" recommendationIDs))
        
    [<Fact>]
    let ``Chlamydia and Gonorheea Screening`` () =
        
        let user = {userSeed with Age = Years 22M
                                  SexAtBirth = Female
                                  MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Sexually active"; LastMod = 637424640000000000L}]
                                  } 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00041" recommendationIDs))
        
    [<Fact>]
    let ``Colorectal Cancer Screening`` () =
        
        let user = {userSeed with Age = Years 60M} 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "OR.00002" recommendationIDs))
        
    [<Fact>]
    let ``Diabetes`` () =
        
        let user = {userSeed with Age = Years 50M} 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "OR.00003" recommendationIDs))
        
    [<Fact>]
    let ``Diet and Physical Activity for Adults with Risk Factors`` () =
        
        let user = {userSeed with MedicalConditions = [{MedicalCondition= ICD({Code = "I10"; Description = "Essential (primary) hypertension"}); LastMod = 637424640000000000L}]}
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "AR.00005" recommendationIDs))
        
    [<Fact>]
    let ``Diet and Physical Activity for Adults Without Known Risk Factors`` () =
        
        let user = userSeed
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "AR.00006" recommendationIDs))
        
    [<Fact>]
    let ``Gestational Diabetes Mellitus`` () =
        
        let user = {userSeed with Age = Years 36M
                                  SexAtBirth = Female
                                  Biometrics = [{BiometricType = Specified "weeks of gestation"; BiometricMeasure = {Value = Decimal 30; UoM = None}; LastMod = 637424640000000000L}]
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = 637424640000000000L}]
                                  } 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00045" recommendationIDs))
        
    [<Fact>]
    let ``HBP`` () =
        
        let user = {userSeed with Biometrics = [{BiometricType = SBP; BiometricMeasure = {Value = Decimal 125; UoM = Some "mmHg"}; LastMod = 637424640000000000L}]} 
        
        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "OR.00004" recommendationIDs))
        
    [<Fact>]
    let ``Hepatitis B Screening`` () =
        
        let user = {userSeed with MedicalConditions = [{MedicalCondition= ICD({Code = "F19.10"; Description = "Injection drug user"}); LastMod = 637424640000000000L}]} 

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "SR.00003" recommendationIDs))
        
    [<Fact>]
    let ``HIV`` () =
        
        let user = {userSeed with SexAtBirth = Female
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = 637424640000000000L}
                                                       {MedicalCondition= MedicalCondition.Other "Unaware of HIV status"; LastMod = 637424640000000000L}]
                                  }

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00028" recommendationIDs))
        
    [<Fact>]
    let ``Intimate Partner Violence, Elder Abuse, and Abuse of Vulnerable Adults`` () =
        
        let user = {userSeed with SexAtBirth = Female}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "OR.00006" recommendationIDs))
        
    [<Fact>]
    let ``Lung Cancer Screening`` () =
        
        let user = {userSeed with Age = Years 60M
                                  Biometrics = [{BiometricType = Specified "Pack-year"; BiometricMeasure = {Value = Decimal 30; UoM = None}; LastMod = 637424640000000000L}]
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "F17.200"; Description = "Nicotine dependence, unspecified, uncomplicated"}); LastMod = 637424640000000000L}]
                                                       }

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00035" recommendationIDs))
        
    [<Fact>]
    let ``Obesity in Children and Adolescents`` () =
        
        let user = {userSeed with Age = Years 17M
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "E66.9"; Description = "Obesity, unspecified"}); LastMod = 637424640000000000L}]
                                                       }

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00051" recommendationIDs))
        
    [<Fact>]
    let ``Osteoporosis Screening`` () =
        
        let user = {userSeed with SexAtBirth = Female
                                  Age = Years 66M}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "OR.00007" recommendationIDs))
        
    [<Fact>]
    let ``Perinatal Depression`` () =
        
        let user = {userSeed with SexAtBirth = Female
                                  Age = Years 18M
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = 637424640000000000L}]}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "OR.00008" recommendationIDs))
        
    [<Fact>]
    let ``Preeclampsia`` () =
        
        let user = {userSeed with SexAtBirth = Female
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = 637424640000000000L}]}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00016" recommendationIDs))
        
    [<Fact>]
    let ``Prevention of Dental Caries`` () =
        
        let user = {userSeed with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Have kids"; LastMod = 637424640000000000L}
                                                       {MedicalCondition= MedicalCondition.Other "Have kids between 0.5 and 5"; LastMod = 637424640000000000L}
                                                       {MedicalCondition= MedicalCondition.Other "water supply deficient in fluoride"; LastMod = 637424640000000000L}
                                                       {MedicalCondition= MedicalCondition.Other "primary tooth eruption"; LastMod = 637424640000000000L}]}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "AR.00007" recommendationIDs))
        
    [<Fact>]
    let ``Prevention of Falls in Community-dwelling Older Adults`` () =
        
        let user = {userSeed with Age = Years 66M
                                  MedicalConditions = [{MedicalCondition= MedicalCondition.Other "community-dwelling"; LastMod = 637424640000000000L}
                                                       {MedicalCondition= ICD({Code = "Z91.81"; Description = "History of falling"}); LastMod = 637424640000000000L}]}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "NR.00002" recommendationIDs))
        
    [<Fact>]
    let ``Prostate Cancer`` () =
        
        let user = {userSeed with Age = Years 66M
                                  Biometrics = [{BiometricType = Specified "Time passed from last Z12.5 screening"; BiometricMeasure = {Value = Decimal 3; UoM = Some "Years"}; LastMod = 637424640000000000L}]}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "Z12.5" recommendationIDs))
        
    [<Fact>]
    let ``Rh(D) incompatibility`` () =
        
        let user = {userSeed with SexAtBirth = Female
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"}); LastMod = 637424640000000000L}
                                                       {MedicalCondition= MedicalCondition.Other "first prenatal visit done"; LastMod = 637424640000000000L}
                                                       {MedicalCondition= ICD({Code = "Z67.91"; Description = "Unspecified blood type, Rh negative"}); LastMod = 637424640000000000L}
                                                       {MedicalCondition= MedicalCondition.Other "unsensitized"; LastMod = 637424640000000000L}]
                                  Biometrics = [{BiometricType = Specified "weeks of gestation"; BiometricMeasure = {Value = Decimal 26; UoM = Some "weeks"}; LastMod = 637424640000000000L}]}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "O36.01" recommendationIDs))
        
    [<Fact>]
    let ``Screening for Depression in Children and Adolescents`` () =
        
        let user = {userSeed with SexAtBirth = Female
                                  Age = Years 15M}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "OR.00009" recommendationIDs))
        
    [<Fact>]
    let ``Rh(D) incompatibility`` () =
        
        let user = {userSeed with MedicalConditions = [{MedicalCondition= ICD({Code = "F19.10"; Description = "Injection drug user"}); LastMod = 637424640000000000L}]}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "Z11.59" recommendationIDs))
        
    [<Fact>]
    let ``Sexually Transmited Disease`` () =
        
        let user = {userSeed with Age = Years 15M
                                  MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Sexually active"; LastMod = 637424640000000000L}]}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "Z70" recommendationIDs))
        
    [<Fact>]
    let ``Skin Cancer`` () =
        
        let user = {userSeed with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Fair skin type"; LastMod = 637424640000000000L}]}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "R.00001" recommendationIDs))
        
    [<Fact>]
    let ``Syphilis`` () =
        
        let user = {userSeed with Age = Years 20M}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "SR.00002" recommendationIDs))
        
    [<Fact>]
    let ``Tobacco Smoking Cessation`` () =
        
        let user = {userSeed with Age = Years 20M
                                  MedicalConditions = [{MedicalCondition= ICD({Code = "Z72.0"; Description = "Tobacco use"}); LastMod = 637424640000000000L}]
                                  }

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "NR.00003" recommendationIDs))
        
    [<Fact>]
    let ``Tuberculosis Screening`` () =
        
        let user = {userSeed with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "has lived in high risk TB congregate settings"; LastMod = 637424640000000000L}]
                                  }

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "OR.00011" recommendationIDs))
        
    [<Fact>]
    let ``Unhealthy Alcohol Use`` () =
        
        let user = {userSeed with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Ever drink"; LastMod = 637424640000000000L}]}

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "OR.00012" recommendationIDs))
        
    [<Fact>]
    let ``Vision in Children Ages 6 Months to 5 Years`` () =
        
        let user = {userSeed with MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Have kids"; LastMod = 637424640000000000L}
                                                       {MedicalCondition= MedicalCondition.Other "Have kids between 3 and 5"; LastMod = 637424640000000000L}]
                                  }

        let roadmapGenerated =  RoadmapGenerator(user).retrieveUserRoadmap
        
        let recommendationIDs = extractUserRecommendationIDs roadmapGenerated
        
        writeActual recommendationIDs
       
        Assert.True((checkIfStringInList "AR.00009" recommendationIDs))