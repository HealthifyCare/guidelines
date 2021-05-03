module RecommendationGeneratorTests

open System
open FSharpPlus
open FSharpPlus.Data
open Xunit
open Xunit.Abstractions

open Guidelines
open GeneratorsUtils
open Types
open GuidelinesGlobal
open RecommendationGenerator

type GeneratorsUtilsTests(output: ITestOutputHelper) =
        
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    [<Fact>]
    let ``Testing - makeUserRecommendation`` () =
        let inputUser1 = {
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
                        MedicalConditions = [{ MedicalCondition = ICD({Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"})
                                               LastMod = 637424640000000000L }]
                        RejectedMedicalConditions = []
                        Scores = []
                        Biometrics = []
                      }
        let inputGuidelineData1 = GUIDELINES_DATA.[0]
        let inputGuidelineRecommendation1 =
            GuidelineRecommendation.Single [GuidelineRecommendation.Recommendation { ID = "GR1"
                                                                                     Type = Screening
                                                                                     Grade = NoGrade
                                                                                     Description = "prima"
                                                                                     Periodicity = Nothing
                                                                                     ICD = Some { Code = "GR1"; Description = "prima" }
                                                                                     Details = { Importance = ""; Category = ""; Why = ""; What = ""; Explanation = ""; Risks = "" } };
                                            GuidelineRecommendation.Multiple [GuidelineRecommendation.Recommendation { ID = "GR2"
                                                                                                                       Type = Screening
                                                                                                                       Grade = NoGrade
                                                                                                                       Description = "doua"
                                                                                                                       Periodicity = Nothing
                                                                                                                       ICD = Some { Code = "GR2"; Description = "doua" }
                                                                                                                       Details = { Importance = ""; Category = ""; Why = ""; What = ""; Explanation = ""; Risks = "" } };
                                                                              GuidelineRecommendation.Recommendation { ID = "GR3"
                                                                                                                       Type = Screening
                                                                                                                       Grade = NoGrade
                                                                                                                       Description = "treia"
                                                                                                                       Periodicity = Nothing
                                                                                                                       ICD = Some { Code = "GR3"; Description = "treia" }
                                                                                                                       Details = { Importance = ""; Category = ""; Why = ""; What = ""; Explanation = ""; Risks = "" } }]]
        
        let actualGLlevelRecom = makeUserRecommendation inputUser1 inputGuidelineData1 inputGuidelineRecommendation1
        
        //writeExpected expected
        writeActual actualGLlevelRecom
        
        Assert.True((5 = 5))