module Tests.QuestionGenerator

open System
open Guidelines.Questions
open Xunit
open Xunit.Abstractions

open Guidelines
open Types
open QuestionGenerator
open RandomEntityGenerator
open SingleQuestionContent

[<Trait("Category", "UnitTest")>]
type QuestionGeneratorTests(output: ITestOutputHelper) =
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    [<Fact>]
    let ``Testing - biometricRuleToQuestion`` () =
        let inputBiometricRules: BiometricRules list = [Age (GreaterThanOrEqual, Years 50M);
                                                   Glycemia(GreaterThan, { Value = Decimal 50; UoM = Some "mg/dl" });
                                                   Sex (Male);
                                                   Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"});
                                                   Biometric(DBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"});
                                                   Biometric(Specified "OTHER", LowerThan, {Value = Decimal 120; UoM = Some "mm"});
                                                   MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}));
                                                   MedicalCondition (MedicalCondition.Other("Encounter for screening for malignant neoplasm of cervix"));
                                                   BiometricRules.Score(BMI, LowerThan, Decimal 18)]
        
        let inputQid = generateRandomID()
        
        let biometricRuleToQuestion' = biometricRuleToSingleQuestion inputQid
        let actual = inputBiometricRules |> List.map biometricRuleToQuestion'
        
        writeActual actual
        
        Assert.True((actual.[0].Id = inputQid))
        Assert.True((actual.[0].QuestionType = QuestionType.Count))
        Assert.True((actual.[0].QuestionContent = {Content = "How old are you?"; Explanation = ""}))
        Assert.True((actual.[0].AnswerType = AnswerType.Count))
        Assert.True((actual.[0].Validation = [ {UoM = "years"; Min = 0.0; Max = 130.0} ]))
        Assert.True((actual.[0].UoMs = [ "years" ]))
        Assert.True((actual.[0].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[1].Id = inputQid))
        Assert.True((actual.[1].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[1].QuestionContent = {Content = "What is your blood glucose level?"; Explanation = ""}))
        Assert.True((actual.[1].AnswerType = AnswerType.Float))
        Assert.True((actual.[1].Validation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]))
        Assert.True((actual.[1].UoMs = ["mg/dL"; "mmol/L"]))
        Assert.True((actual.[1].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[2].Id = inputQid))
        Assert.True((actual.[2].QuestionType = QuestionType.SingleSelect))
        Assert.True((actual.[2].QuestionContent = {Content = "What was your sex at birth?"; Explanation = ""}))
        Assert.True((actual.[2].AnswerType = AnswerType.SingleSelect))
        Assert.True((actual.[2].SelectOptions = [ "Female"; "Male" ]))
        Assert.True((actual.[2].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[3].Id = inputQid))
        Assert.True((actual.[3].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[3].AnswerType = AnswerType.Float))
        Assert.True((actual.[3].QuestionContent = {Content = "Please indicate your most recent value for systolic blood pressure readings."; Explanation = ""}))
        Assert.True((actual.[3].Validation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 } ]))
        Assert.True((actual.[3].UoMs = ["mmHg"]))
        Assert.True((actual.[3].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[4].Id = inputQid))
        Assert.True((actual.[4].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[4].QuestionContent = {Content = "Please indicate your most recent value for diastolic blood pressure readings."; Explanation = ""}))
        Assert.True((actual.[4].AnswerType = AnswerType.Float))
        Assert.True((actual.[4].Validation = [ { UoM = "mmHg"; Min = 30.0; Max = 370.0 } ]))
        Assert.True((actual.[4].UoMs = ["mmHg"]))
        Assert.True((actual.[4].AnswerRecipient.SourceQuestionId = inputQid))
        
        let (Biometric (biometricType, _, _)) = inputBiometricRules.[5]
        Assert.True((actual.[5].Id = inputQid))
        Assert.True((actual.[5].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[5].QuestionContent = {Content = sprintf "Please indicate your most recent value for %s." (biometricType.ToString()); Explanation = ""}))
        Assert.True((actual.[5].AnswerType = AnswerType.Float))
        Assert.True((actual.[5].UoMs = ["mm"]))
        Assert.True((actual.[5].AnswerRecipient.SourceQuestionId = inputQid))
        
        let (BiometricRules.MedicalCondition(ICD{Code = code; Description = desc})) = inputBiometricRules.[6]
        Assert.True((actual.[6].Id = inputQid))
        Assert.True((actual.[6].QuestionType = QuestionType.YesNo))
        Assert.True((actual.[6].QuestionContent = {Content = "Is the following condition true in your case? Condition: " + desc; Explanation = ""}))
        Assert.True((actual.[6].AnswerType = AnswerType.Bool))
        Assert.True((actual.[6].AnswerRecipient.SourceQuestionId = inputQid))
        
        let(BiometricRules.MedicalCondition(MedicalCondition.Other(desc7))) = inputBiometricRules.[7]
        Assert.True((actual.[7].Id = inputQid))
        Assert.True((actual.[7].QuestionType = QuestionType.YesNo))
        Assert.True((actual.[7].QuestionContent = {Content = "Is the following condition true in your case? Condition: " + desc7; Explanation = ""}))
        Assert.True((actual.[7].AnswerType = AnswerType.Bool))
        Assert.True((actual.[7].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[8].Id = inputQid))
        Assert.True((actual.[8].QuestionType = QuestionType.AutoSolve))
        Assert.True((actual.[8].QuestionContent = {Content = "This question is solved by the algorithm!"; Explanation = ""}))
        Assert.True((actual.[8].AnswerType = AnswerType.Score))
        Assert.True((actual.[8].AnswerRecipient.SourceQuestionId = inputQid))
    
    [<Fact>]
        let ``Testing - getNextQuestionTopicOrAnswer`` () =
            let user1 = {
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
                                                   LastMod = 637424640000000000L}]
                            RejectedMedicalConditions = []
                            Scores = []
                            Biometrics = []
                          }
            let user2 = {
                            Id = "user2"
                            Age = Years 34M
                            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
                            Country = "Romania"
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
                                                   LastMod = 637424640000000000L}]
                            RejectedMedicalConditions = []
                            Scores = []
                            Biometrics = [{ BiometricType = SBP; BiometricMeasure = {Value = Decimal 100; UoM = Some "mmHg"}; LastMod = 600851475143L}]
                          }
            let users = [user1; user2; user1; user2; user1; user1; user1; user1; user2; user2; user1; user2; user2
                         user1; user1]
            
            let rules = [Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}));
                         Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}));
                         Not(Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})));
                         Not(Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})));
                         AND(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(Sex (Female)));
                         AND(Singlet(Age (LowerThanOrEqual, Years 100M)), AND((Singlet(Sex (Female))),
                             Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}))));
                         OR(AND(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(Sex (Female))),
                             Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})));
                         Any[Singlet(Age (LowerThanOrEqual, Years 10M))
                             Singlet(Sex (Female))
                             Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"})))];
                         Any[Singlet(Age (LowerThanOrEqual, Years 10M))
                             Singlet(Sex (Female))
                             Singlet(Biometric(SBP, GreaterThanOrEqual, {Value = Decimal 120; UoM = Some "mmHg"}))]
                         Any[Singlet(Age (LowerThanOrEqual, Years 100M))
                             Singlet(Sex (Male))
                             Singlet(Biometric(SBP, GreaterThanOrEqual, {Value = Decimal 120; UoM = Some "mmHg"}))]
                         Any[Singlet(Age (LowerThanOrEqual, Years 100M))
                             Singlet(Sex (Male))
                             Singlet(Biometric(SBP, GreaterThanOrEqual, {Value = Decimal 120; UoM = Some "mmHg"}))]
                         All[Singlet(Age (LowerThanOrEqual, Years 100M))
                             Singlet(Sex (Male))
                             Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}))]
                         All[Singlet(Age (LowerThanOrEqual, Years 100M))
                             Singlet(Sex (Male))
                             Singlet(Biometric(SBP, GreaterThanOrEqual, {Value = Decimal 120; UoM = Some "mmHg"}))]
                         All[Singlet(Age (LowerThanOrEqual, Years 100M))
                             Singlet(Sex (Male))
                             Singlet(Biometric(SBP, GreaterThanOrEqual, {Value = Decimal 120; UoM = Some "mmHg"}))]
                         All[Singlet(Age (LowerThanOrEqual, Years 10M))
                             Singlet(Sex (Female))
                             Singlet(Biometric(SBP, GreaterThanOrEqual, {Value = Decimal 120; UoM = Some "mmHg"}))]]
            
            let actual = List.map2 getNextQuestionTopicOrAnswer users rules
            
            let expected1 = { NextQuestionAnswer = None;
                                         NextQuestionTopic = Some ([BiometricRules.Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})]) }
            
            let expected2 = { NextQuestionAnswer = Some false; NextQuestionTopic = None }         
            
            let expected3 = { NextQuestionAnswer = Some true; NextQuestionTopic = None }
            
            let expected4 = { NextQuestionAnswer = None;
                                        NextQuestionTopic = Some ([Age (LowerThanOrEqual, Years 10M); Sex (Female); MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))]) }
            
            let expected5 = { NextQuestionAnswer = None;
                                        NextQuestionTopic = Some ( [Age (LowerThanOrEqual, Years 100M); Sex Male; Biometric (SBP, GreaterThanOrEqual, { Value = 120M; UoM = Some "mmHg" })]) }
            
            let expected6 = { NextQuestionAnswer = None;
                            NextQuestionTopic = Some ([Age (LowerThanOrEqual, Years 10M); Sex (Female); MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))]) }
            
            let expected7 = { NextQuestionAnswer = None;
                            NextQuestionTopic = Some ( [Age (LowerThanOrEqual, Years 10M); Sex Female; Biometric (SBP, GreaterThanOrEqual, { Value = 120M; UoM = Some "mmHg" })]) }
            
            let expected = [expected1; expected3; expected1; expected2; expected2; expected2; expected1; expected6; expected2; expected3; expected3; expected3; expected5; expected5; expected7]
            
            writeActual actual
            writeExpected expected
            
            Assert.True((actual.[0] = expected.[0]))
            Assert.True((actual.[1] = expected.[1]))
            Assert.True((actual.[2] = expected.[2]))
            Assert.True((actual.[3] = expected.[3]))
            Assert.True((actual.[4] = expected.[4]))
            Assert.True((actual.[5] = expected.[5]))
            Assert.True((actual.[6] = expected.[6]))
            Assert.True((actual.[7] = expected.[7]))
            Assert.True((actual.[8] = expected.[8]))
            Assert.True((actual.[9] = expected.[9]))
            Assert.True((actual.[10] = expected.[10]))
            Assert.True((actual.[11] = expected.[11]))
            Assert.True((actual.[12] = expected.[12]))
            Assert.True((actual.[13] = expected.[13]))
            Assert.True((actual.[14] = expected.[14]))
            
        [<Fact>]
        let ``Testing - getNextQuestionStore`` () =
            let user1 = {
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
                                                   LastMod = 637424640000000000L}]
                            RejectedMedicalConditions = []
                            Scores = []
                            Biometrics = []
                          }
            
            let recommendation1 = Recommendation ({ ID = ""; Type = Treatment
                                                    Grade = NoGrade; Description = "topical fluoride varnish"
                                                    Periodicity = Nothing; ICD = None
                                                    Details = {
                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                    }})
            let selectionRule1 = Decision ({| LogicalRules = Singlet(Age (GreaterThanOrEqual, Years 5M));
                                              Branches = {| No = RejectionWithGrade(NoGrade);
                                                            Yes = GuidelineProposal(recommendation1)|}|})
            let selectionRule2 = Decision ({| LogicalRules = Singlet(Age (LowerThanOrEqual, Years 5M));
                                              Branches = {| No = RejectionWithGrade(NoGrade);
                                                            Yes = GuidelineProposal(recommendation1)|}|})
            let selectionRule3 = Decision ({| LogicalRules = Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}));
                                              Branches = {| No = RejectionWithGrade(NoGrade);
                                                            Yes = GuidelineProposal(recommendation1)|}|})
            let selectionRule4 = Manifold [
                                         Decision {| Branches = {| No = GuidelineProposal(Recommendation { ID = ""; Type = Behavior;
                                                                                                           Grade = NoGrade;
                                                                                                           Description = "Nicotine Replacement";
                                                                                                           Periodicity = Nothing;
                                                                                                           ICD = Some { Code = "HZ80"; Description = "Nicotine Replacement" };
                                                                                                           Details = {
                                                                                                               Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                           }});
                                                                    Yes = RejectionWithGrade NoGrade |};
                                                     LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
                                                   |}
                                         Decision {| Branches = {| No = GuidelineProposal(Recommendation { ID = ""; Type = Behavior;
                                                                                                           Grade = NoGrade;
                                                                                                           Description = "Nicotine Replacement";
                                                                                                           Periodicity = Nothing;
                                                                                                           ICD = Some { Code = "HZ80"; Description = "Nicotine Replacement" };
                                                                                                           Details = {
                                                                                                               Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                           }});
                                                                    Yes = RejectionWithGrade NoGrade |};
                                                     LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z00.1"; Description = "Made up ICD for testing" }))
                                                   |}]
            
            let sourceGuidelineIds = [0; 0; 0; 0]
            let inputUsers = [user1; user1; user1; user1]
            let inputSelectionRules = [selectionRule1; selectionRule2; selectionRule3; selectionRule4]
            
            let actualAction = List.map3 getNextQuestionStore sourceGuidelineIds inputUsers inputSelectionRules
            
            writeActual actualAction
            
            Assert.True((actualAction.[0] = None))
            Assert.True((actualAction.[1] = None))
            
            let(Some record) = actualAction.[2]
            Assert.True((record.BiometricRules = [Biometric (SBP, LowerThan, { Value = 120M; UoM = Some "mmHg" })]))
            Assert.True((record.Question.QuestionType = Numerical))
            Assert.True((record.Question.QuestionContent = {Content = "Please indicate your most recent value for systolic blood pressure readings."; Explanation = ""}))
            Assert.True((record.Question.AnswerType = AnswerType.Float))
            Assert.True((record.Question.Validation = [{ UoM = "mmHg"; Min = 58.0; Max = 370.0 }]))
            Assert.True((record.Question.UoMs = ["mmHg"]))
            Assert.True((record.Question.Id = record.Question.AnswerRecipient.SourceQuestionId))
            
            let(Some record) = actualAction.[3]
            Assert.True((record.BiometricRules = [MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })]))
            Assert.True((record.Question.QuestionType = YesNo))
            Assert.True((record.Question.QuestionContent = {Content = "Is the following condition true in your case? Condition: Pregnant state, incidental"; Explanation = ""}))
            Assert.True((record.Question.AnswerType = AnswerType.Bool))
            Assert.True((record.Question.Validation = []))
            Assert.True((record.Question.UoMs = []))
            Assert.True((record.Question.Id = record.Question.AnswerRecipient.SourceQuestionId))
            
        [<Fact>]
        let ``Testing - retrieveNextQuestion`` () =
            let user1 = {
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
            let user2 = {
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
                        Biometrics = [{ BiometricType = SBP; BiometricMeasure = {Value = Decimal 100; UoM = Some "mmHg"}; LastMod = 600851475143L}]
                      }
            let user3 = {user2 with Biometrics = [{ BiometricType = SBP; BiometricMeasure = {Value = Decimal 150; UoM = Some "mmHg"}; LastMod = 600851475143L }]}
            
            let inputUsers = [user1; user1; user2; user3]
            let inputIds = [500; 15; 15; 17]
            
            let actualNextQuestionStoreContext = List.map2 getNextQuestionStoreContext inputUsers inputIds
            
            writeActual actualNextQuestionStoreContext
            
            Assert.True((actualNextQuestionStoreContext.[0] = None))
            
            let (Some record) = actualNextQuestionStoreContext.[1]
            Assert.True((record.CurrentGuidelineId = inputIds.[1]))
            Assert.True((record.NextQuestionStore.BiometricRules =
                [Biometric(SBP, GreaterThanOrEqual, { Value = 130M; UoM = Some "mmHg" })]))
            //This makes the program ask about systolic blod pressure even if it knows user's SBP
            Assert.True((record.NextQuestionStore.Question.QuestionType = Numerical))
            Assert.True((record.NextQuestionStore.Question.QuestionContent = {Content = "Please indicate your most recent value for systolic blood pressure readings."; Explanation = ""}))
            Assert.True((record.NextQuestionStore.Question.AnswerType = AnswerType.Float))
            Assert.True((record.NextQuestionStore.Question.UoMs = ["mmHg"]))
            Assert.True((record.NextQuestionStore.Question.AnswerRecipient.SourceQuestionId = record.NextQuestionStore.Question.Id))
            
            let (Some record1) = actualNextQuestionStoreContext.[2]
            Assert.True((record1.CurrentGuidelineId = inputIds.[2]))
            Assert.True((record1.NextQuestionStore.BiometricRules =
                [Biometric(DBP, GreaterThanOrEqual, { Value = 85M; UoM = Some "mmHg" })]))
            Assert.True((record1.NextQuestionStore.Question.QuestionType = Numerical))
            Assert.True((record1.NextQuestionStore.Question.QuestionContent = {Content = "Please indicate your most recent value for diastolic blood pressure readings."; Explanation = ""}))
            Assert.True((record1.NextQuestionStore.Question.AnswerType = AnswerType.Float))
            Assert.True((record1.NextQuestionStore.Question.UoMs = ["mmHg"]))
            Assert.True((record1.NextQuestionStore.Question.AnswerRecipient.SourceQuestionId = record1.NextQuestionStore.Question.Id))
            
            let (Some record2) = actualNextQuestionStoreContext.[3]
            Assert.True((record2.CurrentGuidelineId = inputIds.[3]))
            Assert.True((record2.NextQuestionStore.BiometricRules =
                [MedicalCondition(ICD {Code = "B20"; Description = "Human immunodeficiency virus (HIV) disease"})]))
            Assert.True((record2.NextQuestionStore.Question.QuestionType = YesNo))
            Assert.True((record2.NextQuestionStore.Question.QuestionContent = {Content = "Is the following condition true in your case? Condition: Human immunodeficiency virus (HIV) disease"; Explanation = ""}))
            Assert.True((record2.NextQuestionStore.Question.AnswerType = AnswerType.Bool))
            Assert.True((record2.NextQuestionStore.Question.UoMs = []))
            Assert.True((record2.NextQuestionStore.Question.AnswerRecipient.SourceQuestionId = record2.NextQuestionStore.Question.Id))