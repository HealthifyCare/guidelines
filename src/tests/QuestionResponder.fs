module Tests.QuestionResponder

open System
open System.IO
open FSharpPlus.Internals
open Guidelines.Parser
open Guidelines.Questions
open Guidelines.Types
open Xunit
open Xunit.Abstractions
open Fleece.Newtonsoft
open Guidelines

[<Trait("Category", "UnitTest")>]
type QuestionResponderTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let userSeed: User = {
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
    
    let questionStore = {
            QuestionId = "Q1"
            SourceGuidelineId = 5
            Question = {
                Id = "Some Question ID"
                QuestionTitle = "Some Question Title"
                QuestionType = QuestionType.AutoSolve
                QuestionContent = {Content = "Are you obese?"; Explanation = "Obesity in adults is BMI>30"}
                AnswerType = AnswerType.SingleSelect
                Validation =[]
                UoMs = []
                SelectOptions = []
                AnswerRecipient = {
                    Id = "Answer ID"
                    SourceQuestionId = "Some Question ID"
                    LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                    Content = AnswerContent.SingleSelect "Ce ar tb sa fie asta?"
                    UoM = None
                }
            }
            BiometricRules = [BiometricRules.MedicalCondition (MedicalCondition.ICD { Code="E66.9"; Description = "Obesity, unspecified"})]
            LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        }
        
    [<Fact>]
    let ``Testing - Obesity`` () =
        
        let user1 = userSeed
        let user2 = {userSeed with Age = Years 3M
                                   Weight = {
                                                Value = Decimal 40
                                                UoM = Some "kg"
                                            }
                                   Height = {
                                                Value = Decimal 1
                                                UoM = Some "m"
                                            }}
        
        let userList = [user1; user2]
        let questionStoreList = [questionStore; questionStore]
        
        let questionResponderObj = QuestionResponder.QuestionResponder()
        
        let response = List.map2 questionResponderObj.respondToQuestion userList questionStoreList
        
        writeActual response
        
        let answer1 = response.[0].Question
        Assert.Equal(answer1.AnswerRecipient.Content, Bool false)
        let answer2 = response.[1].Question
        Assert.Equal(answer2.AnswerRecipient.Content, Bool true)
        
    [<Fact>]
    let ``Testing - BMI`` () =
        
        let user1 = userSeed
        let questionStore1 = {questionStore with BiometricRules = [BiometricRules.Score(BMI, LowerThan, Decimal 18)]
                                                 Question = {
                                                        Id = "Some Question ID"
                                                        QuestionTitle = "Some Question Title"
                                                        QuestionType = QuestionType.AutoSolve
                                                        QuestionContent = {Content = "What is your BMI?"; Explanation = "BMI is a ratio between..."}
                                                        AnswerType = AnswerType.Float
                                                        Validation =[]
                                                        UoMs = []
                                                        SelectOptions = []
                                                        AnswerRecipient = {
                                                            Id = "Answer ID"
                                                            SourceQuestionId = "Some Question ID"
                                                            LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                                                            Content = AnswerContent.SingleSelect "Ce ar tb sa fie asta?"
                                                            UoM = None
                                                        }
                                                 }
                              }
        
        let userList = [user1]
        let questionStoreList = [questionStore1]
        
        let questionResponderObj = QuestionResponder.QuestionResponder()
        
        let response = List.map2 questionResponderObj.respondToQuestion userList questionStoreList
        
        writeActual response
        
        let answer1 = response.[0].Question
        Assert.Equal(answer1.AnswerRecipient.Content, Float 26.8)
        
    [<Fact>]
        let ``Testing - OST`` () =
            
            let user1 = userSeed
            let questionStore1 = {questionStore with BiometricRules = [BiometricRules.Score(OST, LowerThan, Decimal 18)]
                                                     Question = {
                                                        Id = "Some Question ID"
                                                        QuestionTitle = "Some Question Title"
                                                        QuestionType = QuestionType.AutoSolve
                                                        QuestionContent = {Content = "What is your OST score?"; Explanation = "OST is ..."}
                                                        AnswerType = AnswerType.Float
                                                        Validation =[]
                                                        UoMs = []
                                                        SelectOptions = []
                                                        AnswerRecipient = {
                                                            Id = "Answer ID"
                                                            SourceQuestionId = "Some Question ID"
                                                            LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                                                            Content = AnswerContent.SingleSelect "Ce ar tb sa fie asta?"
                                                            UoM = None
                                                        }
                                                 }}
            
            let userList = [user1]
            let questionStoreList = [questionStore1]
            
            let questionResponderObj = QuestionResponder.QuestionResponder()
            
            let response = List.map2 questionResponderObj.respondToQuestion userList questionStoreList
            
            writeActual response
            
            let answer1 = response.[0].Question
            Assert.Equal(answer1.AnswerRecipient.Content, Float 13.0)
            
    [<Fact>]
        let ``Testing - SCORE`` () =
            
            let user1 = {userSeed with Biometrics = [{BiometricType = Specified "Nontraumatic rib/wrist/hip fractures"; BiometricMeasure = {Value = Decimal 2; UoM = None}; LastMod = 637424640000000000L}]}
            let user2 = {userSeed with Biometrics = [{BiometricType = Specified "Nontraumatic rib/wrist/hip fractures"; BiometricMeasure = {Value = Decimal 2; UoM = None}; LastMod = 637424640000000000L}]
                                       MedicalConditions = [{MedicalCondition= MedicalCondition.Other "Black"; LastMod = 637424640000000000L}
                                                            {MedicalCondition= ICD({Code = "M06.9"; Description = "Rheumatoid arthritis, unspecified"}); LastMod = 637424640000000000L}
                                                            {MedicalCondition= ICD({Code = "Z79.890"; Description = "Ever estrogen use"}); LastMod = 637424640000000000L}]}
            
            let questionStore1 = {questionStore with BiometricRules = [BiometricRules.Score(SCORE, LowerThan, Decimal 18)]
                                                     Question = {
                                                        Id = "Some Question ID"
                                                        QuestionTitle = "Some Question Title"
                                                        QuestionType = QuestionType.AutoSolve
                                                        QuestionContent = {Content = "What is your SCORE score?"; Explanation = "SCORE is ..."}
                                                        AnswerType = AnswerType.Float
                                                        Validation =[]
                                                        UoMs = []
                                                        SelectOptions = []
                                                        AnswerRecipient = {
                                                            Id = "Answer ID"
                                                            SourceQuestionId = "Some Question ID"
                                                            LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                                                            Content = AnswerContent.SingleSelect "Ce ar tb sa fie asta?"
                                                            UoM = None
                                                        }
                                                 }}
            
            let userList = [user1; user2]
            let questionStoreList = [questionStore1; questionStore1]
            
            let questionResponderObj = QuestionResponder.QuestionResponder()
            
            let response = List.map2 questionResponderObj.respondToQuestion userList questionStoreList
            
            writeActual response
            
            let answer1 = response.[0].Question
            Assert.Equal(answer1.AnswerRecipient.Content, Float 1.0)
            let answer2 = response.[1].Question
            Assert.Equal(answer2.AnswerRecipient.Content, Float -1.0)
            
    [<Fact>]
        let ``Testing - ORAI`` () =
            
            let user1 = userSeed 
            let user2 = {userSeed with MedicalConditions = [{MedicalCondition= ICD({Code = "Z79.890"; Description = "Current estrogen use"}); LastMod = 637424640000000000L}]}
            
            let questionStore1 = {questionStore with BiometricRules = [BiometricRules.Score(ORAI, LowerThan, Decimal 18)]
                                                     Question = {
                                                        Id = "Some Question ID"
                                                        QuestionTitle = "Some Question Title"
                                                        QuestionType = QuestionType.AutoSolve
                                                        QuestionContent = {Content = "What is your ORAI score?"; Explanation = "ORAI is ..."}
                                                        AnswerType = AnswerType.Float
                                                        Validation =[]
                                                        UoMs = []
                                                        SelectOptions = []
                                                        AnswerRecipient = {
                                                            Id = "Answer ID"
                                                            SourceQuestionId = "Some Question ID"
                                                            LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                                                            Content = AnswerContent.SingleSelect "Ce ar tb sa fie asta?"
                                                            UoM = None
                                                        }
                                                 }}
            
            let userList = [user1; user2]
            let questionStoreList = [questionStore1; questionStore1]
            
            let questionResponderObj = QuestionResponder.QuestionResponder()
            
            let response = List.map2 questionResponderObj.respondToQuestion userList questionStoreList
            
            writeActual response
            
            let answer1 = response.[0].Question
            Assert.Equal(answer1.AnswerRecipient.Content, Float 2.0)
            let answer2 = response.[1].Question
            Assert.Equal(answer2.AnswerRecipient.Content, Float 0.0)
            
    [<Fact>]
        let ``Testing - OSIRIS`` () =
            
            let user1 = userSeed 
            let user2 = {userSeed with MedicalConditions = [{MedicalCondition= ICD({Code = "Z79.890"; Description = "Current estrogen use"}); LastMod = 637424640000000000L}]}
            
            let questionStore1 = {questionStore with BiometricRules = [BiometricRules.Score(OSIRIS, LowerThan, Decimal 18)]
                                                     Question = {
                                                        Id = "Some Question ID"
                                                        QuestionTitle = "Some Question Title"
                                                        QuestionType = QuestionType.AutoSolve
                                                        QuestionContent = {Content = "What is your OSIRIS score?"; Explanation = "OSIRIS is ..."}
                                                        AnswerType = AnswerType.Float
                                                        Validation =[]
                                                        UoMs = []
                                                        SelectOptions = []
                                                        AnswerRecipient = {
                                                            Id = "Answer ID"
                                                            SourceQuestionId = "Some Question ID"
                                                            LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                                                            Content = AnswerContent.SingleSelect "Ce ar tb sa fie asta?"
                                                            UoM = None
                                                        }
                                                 }}
            
            let userList = [user1; user2]
            let questionStoreList = [questionStore1; questionStore1]
            
            let questionResponderObj = QuestionResponder.QuestionResponder()
            
            let response = List.map2 questionResponderObj.respondToQuestion userList questionStoreList
            
            writeActual response
            
            let answer1 = response.[0].Question
            Assert.Equal(answer1.AnswerRecipient.Content, Float 13.2)
            let answer2 = response.[1].Question
            Assert.Equal(answer2.AnswerRecipient.Content, Float 15.2)