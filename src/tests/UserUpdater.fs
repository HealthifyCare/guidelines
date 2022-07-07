module Tests.UserUpdater

open System
open Guidelines
open Guidelines.Questions
open Guidelines.Types
open BasicTypes
open Xunit
open Xunit.Abstractions
open Guidelines.UserUpdater

[<Trait("Category", "UnitTest")>]
type UserUpdaterTests(output: ITestOutputHelper) =
    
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
                    MedicalConditions = [{ MedicalCondition = ICD({Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"})
                                           LastMod = 637424640000000000L }]
                    RejectedMedicalConditions = [{ RejectedMedicalCondition = ICD({Code = "I10";
                                                           Description = "Essential (primary) hypertension"});
                                                           LastMod = 600851475143L};
                                                 { RejectedMedicalCondition = ICD ({ Code = "E78.5";
                                                                             Description = "Hyperlipidemia, unspecified"});
                                                                             LastMod = 600851475143L};
                                                 { RejectedMedicalCondition = MedicalCondition.Other "E08-E13 Diabetes mellitus";
                                                                   LastMod = 600851475143L};]
                    Scores = []
                    Biometrics = []
                   }
    
    let questionStore = {
            QuestionId = "yOrE8jumYSGwU1Z8I3kgieIGpvbw"
            SourceGuidelineId = 10
            Question =
                      { Id = "yOrE8jumYSGwU1Z8I3kgieIGpvbw"
                        QuestionTitle = "Family History Colorectal Cancer"
                        QuestionType = QuestionType.MultipleSelect
                        QuestionContent =
                                         { Content =
                                                    "Have any of your relatives been diagnosed with the following? Select which ones apply:"
                                           Explanation = "" }
                        AnswerType = AnswerType.MultipleSelect
                        Validation = []
                        UoMs = []
                        SelectOptions =
                                       ["Lynch syndrome or familial adenomatous polyposis";
                                        "Colorectal cancer"]
                        AnswerRecipient =
                                         { Id = "CKt548IeFD7n0YCibDbSZhWzeEhQ"
                                           SourceQuestionId =
                                                             "yOrE8jumYSGwU1Z8I3kgieIGpvbw"
                                           LastMod = 1629637616L
                                           Content = MultipleSelect []
                                           UoM = None } }
            BiometricRules =
                            [MedicalCondition(MedicalCondition.Other "Family history of Lynch Syndrome or Familial adenomatous polyposis");
                             MedicalCondition(MedicalCondition.Other "Family history of colorectal cancer")]
            LastMod = 1629637596L
        }
        
    [<Fact>]
    let ``Testing - updateMedicalCondition`` () =
        
        let user = userSeed
        let newQuestionStore = questionStore
        
        let lastMod = 1629637616L
        let selectedOptions = []
        let userReturned =  updateMedicalCondition  user selectedOptions lastMod newQuestionStore
        
        writeActual userReturned
       
        Assert.True((userReturned.RejectedMedicalConditions = [{ RejectedMedicalCondition = MedicalCondition.Other "Family history of Lynch Syndrome or Familial adenomatous polyposis"; LastMod = 1629637616L };
                                                               { RejectedMedicalCondition = MedicalCondition.Other "Family history of colorectal cancer"; LastMod = 1629637616L };
                                                               { RejectedMedicalCondition = ICD { Code = "I10"; Description = "Essential (primary) hypertension" }; LastMod = 600851475143L };
                                                               { RejectedMedicalCondition = ICD { Code = "E78.5"; Description = "Hyperlipidemia, unspecified" }; LastMod = 600851475143L };
                                                               { RejectedMedicalCondition = MedicalCondition.Other "E08-E13 Diabetes mellitus"; LastMod = 600851475143L }]))