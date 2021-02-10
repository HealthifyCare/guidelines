module QuestionGeneratorTests

open System
open Guidelines.Questions
open Xunit
open Xunit.Abstractions

open Guidelines
open Types
open QuestionGenerator
open RandomEntityGenerator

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
                                                   Biometric(Specified "other", LowerThan, {Value = Decimal 120; UoM = Some "mm"});
                                                   MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}));
                                                   MedicalCondition (MedicalCondition.Other("Encounter for screening for malignant neoplasm of cervix"));
                                                   BiometricRules.Score(BMI, LowerThan, Decimal 18)]
        
        let inputQid = generateRandomID()
        
        let biometricRuleToQuestion' = biometricRuleToQuestion inputQid
        let actual = inputBiometricRules |> List.map biometricRuleToQuestion'
        
        writeActual actual
        
        Assert.True((actual.[0].Id = inputQid))
        Assert.True((actual.[0].QuestionType = QuestionType.Count))
        Assert.True((actual.[0].Content = "How old are you?"))
        Assert.True((actual.[0].AnswerType = AnswerType.Count))
        Assert.True((actual.[0].Validation = [ {UoM = "years"; Min = 0.0; Max = 130.0} ]))
        Assert.True((actual.[0].UoMs = [ "years" ]))
        Assert.True((actual.[0].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[1].Id = inputQid))
        Assert.True((actual.[1].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[1].Content = "What is your blood glucose level?"))
        Assert.True((actual.[1].AnswerType = AnswerType.Float))
        Assert.True((actual.[1].Validation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]))
        Assert.True((actual.[1].UoMs = ["mg/dL"; "mmol/L"]))
        Assert.True((actual.[1].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[2].Id = inputQid))
        Assert.True((actual.[2].QuestionType = QuestionType.SingleSelect))
        Assert.True((actual.[2].Content = "What was your sex at birth?"))
        Assert.True((actual.[2].AnswerType = AnswerType.SingleSelect))
        Assert.True((actual.[2].SelectOptions = [ "Female"; "Male" ]))
        Assert.True((actual.[2].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[3].Id = inputQid))
        Assert.True((actual.[3].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[3].AnswerType = AnswerType.Integer))
        Assert.True((actual.[3].Content = "Please indicate your most recent systolic blood pressure readings."))
        Assert.True((actual.[3].Validation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 } ]))
        Assert.True((actual.[3].UoMs = ["mmHg"]))
        Assert.True((actual.[3].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[4].Id = inputQid))
        Assert.True((actual.[4].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[4].Content = "Please indicate your most recent diastolic blood pressure readings."))
        Assert.True((actual.[4].AnswerType = AnswerType.Integer))
        Assert.True((actual.[4].Validation = [ { UoM = "mmHg"; Min = 30.0; Max = 370.0 } ]))
        Assert.True((actual.[4].UoMs = ["mmHg"]))
        Assert.True((actual.[4].AnswerRecipient.SourceQuestionId = inputQid))
        
        let (Biometric (biometricType, _, _)) = inputBiometricRules.[5]
        Assert.True((actual.[5].Id = inputQid))
        Assert.True((actual.[5].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[5].Content = sprintf "Please indicate your most recent value for %s." (biometricType.ToString())))
        Assert.True((actual.[5].AnswerType = AnswerType.Float))
        Assert.True((actual.[5].UoMs = ["mm"]))
        Assert.True((actual.[5].AnswerRecipient.SourceQuestionId = inputQid))
        
        let (BiometricRules.MedicalCondition(ICD{Code = code; Description = desc})) = inputBiometricRules.[6]
        Assert.True((actual.[6].Id = inputQid))
        Assert.True((actual.[6].QuestionType = QuestionType.YesNo))
        Assert.True((actual.[6].Content = "Is the following condition true in your case? Condition: " + desc))
        Assert.True((actual.[6].AnswerType = AnswerType.Bool))
        Assert.True((actual.[6].AnswerRecipient.SourceQuestionId = inputQid))
        
        let(BiometricRules.MedicalCondition(MedicalCondition.Other(desc7))) = inputBiometricRules.[7]
        Assert.True((actual.[7].Id = inputQid))
        Assert.True((actual.[7].QuestionType = QuestionType.YesNo))
        Assert.True((actual.[7].Content = "Is the following condition true in your case? Condition: " + desc7))
        Assert.True((actual.[7].AnswerType = AnswerType.Bool))
        Assert.True((actual.[7].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[8].Id = inputQid))
        Assert.True((actual.[8].QuestionType = QuestionType.AutoSolve))
        Assert.True((actual.[8].Content = "This question is solved by the algorithm!"))
        Assert.True((actual.[8].AnswerType = AnswerType.Score))
        Assert.True((actual.[8].AnswerRecipient.SourceQuestionId = inputQid))
        
    [<Fact>]
        let ``Testing - partitionBiometricEntities`` () =
            
            let inputLogicalRules: LogicalRules list = [
              Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"})));
              Singlet(MedicalCondition (MedicalCondition.Other("Encounter for screening for malignant neoplasm of cervix")));
              Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}));
              AND(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(Sex (Female)));
              OR(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))));
              OR(AND(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(Sex (Female))), Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))));
              Any[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Female)); Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"})))];
              All[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Female)); Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"})))];
              Not(Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))))]

            let actual =  List.map2 partitionBiometricEntities inputLogicalRules [{| MC = [MedicalCondition (ICD({ Code = "Z11.1"; Description = "blabla"}))];
                               Rest = [MedicalCondition (ICD({ Code = "Z22.2"; Description = "barbar"}))] |};
                           {| MC = [MedicalCondition (ICD({ Code = "Z11.1"; Description = "blabla"}))];
                              Rest = [MedicalCondition (ICD({ Code = "Z22.2"; Description = "barbar"}))] |};
                           {| MC = [MedicalCondition (ICD({ Code = "Z11.1"; Description = "blabla"}))];
                              Rest = [MedicalCondition (ICD({ Code = "Z22.2"; Description = "barbar"}))] |};
                           {| MC = [MedicalCondition (ICD({ Code = "Z11.1"; Description = "blabla"}))];
                              Rest = [MedicalCondition (ICD({ Code = "Z22.2"; Description = "barbar"}))] |};
                           {| MC = []; Rest = [] |};
                           {| MC = []; Rest = [] |};
                           {| MC = []; Rest = [] |};
                           {| MC = []; Rest = [] |};
                           {| MC = []; Rest = [] |}]
            
            writeActual actual
            
            Assert.True((actual.[0].MC = [MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz" })); MedicalCondition (ICD ({ Code = "Z11.1"; Description = "blabla" }))]))
            Assert.True((actual.[0].Rest = [MedicalCondition (ICD ({ Code = "Z22.2"; Description = "barbar" }))]))
            
            Assert.True((actual.[1].MC = [MedicalCondition (MedicalCondition.Other("Encounter for screening for malignant neoplasm of cervix")); MedicalCondition (ICD ({ Code = "Z11.1"; Description = "blabla" }))]))
            Assert.True((actual.[1].Rest = [MedicalCondition (ICD ({ Code = "Z22.2"; Description = "barbar" }))]))
            
            Assert.True((actual.[2].MC = [MedicalCondition (ICD ({ Code = "Z11.1"; Description = "blabla" }))]))
            Assert.True((actual.[2].Rest = [Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}); MedicalCondition (ICD ({ Code = "Z22.2"; Description = "barbar" }))]))
            
            Assert.True((actual.[3].MC = [MedicalCondition (ICD ({ Code = "Z11.1"; Description = "blabla" }))]))
            Assert.True((actual.[3].Rest = [Sex(Female); Age(LowerThanOrEqual, Years 100M); MedicalCondition (ICD ({ Code = "Z22.2"; Description = "barbar" }))]))
            
            Assert.True((actual.[4].MC = [MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz" }))]))
            Assert.True((actual.[4].Rest = [Age(LowerThanOrEqual, Years 100M)]))
            
            Assert.True((actual.[5].MC = [MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz" }))]))
            Assert.True((actual.[5].Rest = [Sex(Female); Age(LowerThanOrEqual, Years 100M)]))
            
            Assert.True((actual.[6].MC = [MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz" }))]))
            Assert.True((actual.[6].Rest = [Sex(Female); Age(LowerThanOrEqual, Years 50M)]))
            
            Assert.True((actual.[7].MC = [MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz" }))]))
            Assert.True((actual.[7].Rest = [Sex(Female); Age(LowerThanOrEqual, Years 50M)]))
            
            Assert.True((actual.[8].MC = [MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz" }))]))
            Assert.True((actual.[8].Rest = []))
        
    [<Fact>]
        let ``Testing - medConditionsToQuestion`` () =
            let conditions: MedicalCondition list = [MedicalCondition.ICD({ Code = "Z11.1"; Description = "blabla" });
                                                     MedicalCondition.Other("Encounter for screening for malignant neoplasm of cervix")]
            
            let actual = medConditionsToQuestion (conditions: MedicalCondition list)
            
            Assert.True((actual.QuestionType = QuestionType.MultipleSelect))
            Assert.True((actual.Content = "Have you ever been diagnosed with any of the following health problems?"))
            Assert.True((actual.AnswerType = AnswerType.MultipleSelect))
            Assert.True((actual.SelectOptions = ["blabla"; "Encounter for screening for malignant neoplasm of cervix"]))
            
    [<Fact>]
        let ``Testing - logicalRulesToQuestions`` () =
            let rules = [OR(AND(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(Sex (Female))), Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))));
                         Not(Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))));
                         Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})) ]
            
            let actual = List.map logicalRulesToQuestions rules
            
            Assert.True((actual.[0].[0].QuestionType = QuestionType.YesNo))
            Assert.True((actual.[0].[0].Content = "Is the following condition true in your case? Condition: bazbaz"))
            Assert.True((actual.[0].[0].AnswerType = AnswerType.Bool))
            
            Assert.True((actual.[0].[1].QuestionType = QuestionType.SingleSelect))
            Assert.True((actual.[0].[1].Content = "What was your sex at birth?"))
            Assert.True((actual.[0].[1].AnswerType = AnswerType.SingleSelect))
            Assert.True((actual.[0].[1].SelectOptions = [ "Female"; "Male" ]))
            
            Assert.True((actual.[0].[2].QuestionType = QuestionType.Count))
            Assert.True((actual.[0].[2].Content = "How old are you?"))
            Assert.True((actual.[0].[2].AnswerType = AnswerType.Count))
            Assert.True((actual.[0].[2].Validation = [ {UoM = "years"; Min = 0.0; Max = 130.0} ]))
            Assert.True((actual.[0].[2].UoMs = [ "years" ]))
            
            Assert.True((actual.[1].[0].QuestionType = QuestionType.YesNo))
            Assert.True((actual.[1].[0].Content = "Is the following condition true in your case? Condition: bazbaz"))
            Assert.True((actual.[1].[0].AnswerType = AnswerType.Bool))
            
            Assert.True((actual.[2].[0].QuestionType = QuestionType.Numerical))
            Assert.True((actual.[2].[0].AnswerType = AnswerType.Integer))
            Assert.True((actual.[2].[0].Content = "Please indicate your most recent systolic blood pressure readings."))
            Assert.True((actual.[2].[0].Validation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 } ]))
            Assert.True((actual.[2].[0].UoMs = ["mmHg"]))
    
    [<Fact>]
        let ``Testing - generateNextQuestion`` () =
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
            
            let rules = [Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}))
                         Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}))
                         Not(Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})))
                         Not(Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})))
                         AND(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(Sex (Female)))
                         AND(Singlet(Age (LowerThanOrEqual, Years 100M)), AND((Singlet(Sex (Female))),
                             Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}))))
                         OR(AND(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(Sex (Female))),
                             Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})))
                         Any[Singlet(Age (LowerThanOrEqual, Years 10M))
                             Singlet(Sex (Female))
                             Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"})))]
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
            
            let actual = List.map2 generateNextQuestion users rules
            
            Assert.True((actual.[0] = {|Eval = None
                                        NextQuestionSubject = Some (BiometricRules.Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}))|}))
            Assert.True((actual.[1] = {|Eval = Some true; NextQuestionSubject = None|}))
            Assert.True((actual.[2] = {|Eval = None
                                        NextQuestionSubject = Some (BiometricRules.Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}))|}))
            Assert.True((actual.[3] = {|Eval = Some false; NextQuestionSubject = None|}))
            Assert.True((actual.[4] = {|Eval = Some false; NextQuestionSubject = None|}))
            Assert.True((actual.[5] = {|Eval = Some false; NextQuestionSubject = None|}))
            Assert.True((actual.[6] = {|Eval = None
                                        NextQuestionSubject = Some (BiometricRules.Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}))|}))
            Assert.True((actual.[7] = {|Eval = None
                                        NextQuestionSubject = Some (MedicalCondition(ICD {Code = "B00.1"; Description = "bazbaz"}))|}))
            Assert.True((actual.[8] = {|Eval = Some false; NextQuestionSubject = None|}))
            Assert.True((actual.[9] = {|Eval = Some true; NextQuestionSubject = None|}))
            Assert.True((actual.[10] = {|Eval = Some true; NextQuestionSubject = None|}))
            Assert.True((actual.[11] = {|Eval = Some true; NextQuestionSubject = None|}))
            Assert.True((actual.[12] = {|Eval = Some false; NextQuestionSubject = None|}))
            Assert.True((actual.[13] = {|Eval = None;
                                        NextQuestionSubject = Some (BiometricRules.Biometric(SBP, GreaterThanOrEqual, {Value = Decimal 120; UoM = Some "mmHg"}))|}))
            Assert.True((actual.[14] = {|Eval = None;
                                        NextQuestionSubject = Some (BiometricRules.Biometric(SBP, GreaterThanOrEqual, {Value = Decimal 120; UoM = Some "mmHg"}))|}))
            
        [<Fact>]
        let ``Testing - generateNextAction`` () =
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
                                                        Importance = ""; Category = ""; Why = ""; What = ""; Explanation = ""; Risks = ""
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
                                         Decision {| Branches = {| No = GuidelineProposal(Single [{ ID = ""; Type = Behavior;
                                                                                                    Grade = NoGrade;
                                                                                                    Description = "Nicotine Replacement";
                                                                                                    Periodicity = Nothing;
                                                                                                    ICD = Some { Code = "HZ80"; Description = "Nicotine Replacement" }
                                                                                                    Details = {
                                                                                                        Importance = ""; Category = ""; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                    }}]);
                                                                    Yes = RejectionWithGrade NoGrade |};
                                                     LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
                                                   |}
                                         Decision {| Branches = {| No = GuidelineProposal(Single [{ ID = ""; Type = Behavior;
                                                                                                    Grade = NoGrade;
                                                                                                    Description = "Nicotine Replacement";
                                                                                                    Periodicity = Nothing;
                                                                                                    ICD = Some { Code = "HZ80"; Description = "Nicotine Replacement" }
                                                                                                    Details = {
                                                                                                        Importance = ""; Category = ""; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                    }}]);
                                                                    Yes = RejectionWithGrade NoGrade |};
                                                     LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z00.1"; Description = "Made up ICD for testing" }))
                                                   |}]
            
            let sourceGuidelineIds = [0; 0; 0; 0]
            let inputUsers = [user1; user1; user1; user1]
            let inputSelectionRules = [selectionRule1; selectionRule2; selectionRule3; selectionRule4]
            
            let actualAction = List.map3 generateNextAction sourceGuidelineIds inputUsers inputSelectionRules
            
            writeActual actualAction
            
            Assert.True((actualAction.[0] = None))
            Assert.True((actualAction.[1] = None))
            
            let(Some record) = actualAction.[2]
            Assert.True((record.BiometricRules = Biometric (SBP, LowerThan, { Value = 120M; UoM = Some "mmHg" })))
            Assert.True((record.Question.QuestionType = Numerical))
            Assert.True((record.Question.Content = "Please indicate your most recent systolic blood pressure readings."))
            Assert.True((record.Question.AnswerType = Integer))
            Assert.True((record.Question.Validation = [{ UoM = "mmHg"; Min = 58.0; Max = 370.0 }]))
            Assert.True((record.Question.UoMs = ["mmHg"]))
            Assert.True((record.Question.Id = record.Question.AnswerRecipient.SourceQuestionId))
            
            let(Some record) = actualAction.[3]
            Assert.True((record.BiometricRules = MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })))
            Assert.True((record.Question.QuestionType = YesNo))
            Assert.True((record.Question.Content = "Is the following condition true in your case? Condition: Pregnant state, incidental"))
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
                        Biometrics = [{ BiometricType = Specified "systolic blood pressure"; BiometricMeasure = {Value = Decimal 100; UoM = Some "mmHg"}; LastMod = 600851475143L}]
                      }
            let user3 = {user2 with Biometrics = [{ BiometricType = Specified "systolic blood pressure"; BiometricMeasure = {Value = Decimal 150; UoM = Some "mmHg"}; LastMod = 600851475143L }]}
            
            let inputUsers = [user1; user1; user2; user3]
            let inputIds = [500; 15; 15; 15]
            
            let actualAction = List.map2 retrieveNextQuestion inputUsers inputIds
            
            writeActual actualAction
            
            Assert.True((actualAction.[0] = None))
            
            let (Some record) = actualAction.[1]
            Assert.True((record.CurrentGuidelineId = inputIds.[1]))
            Assert.True((record.QuestionContext.BiometricRules =
                Biometric(Specified "systolic blood pressure", GreaterThanOrEqual, { Value = 130M; UoM = Some "mmHg" })))
            //TODO check why the above biometric is not parsed as SBP type, but as Specified "systolic blood pressure"
            //This makes the program ask about systolic blod pressure even if it knows user's SBP
            Assert.True((record.QuestionContext.Question.QuestionType = Numerical))
            Assert.True((record.QuestionContext.Question.Content = "Please indicate your most recent value for systolic blood pressure."))
            Assert.True((record.QuestionContext.Question.AnswerType = AnswerType.Float))
            Assert.True((record.QuestionContext.Question.UoMs = ["mmHg"]))
            Assert.True((record.QuestionContext.Question.AnswerRecipient.SourceQuestionId = record.QuestionContext.Question.Id))
            
            let (Some record1) = actualAction.[2]
            Assert.True((record1.CurrentGuidelineId = inputIds.[2]))
            Assert.True((record1.QuestionContext.BiometricRules =
                Biometric(Specified "diastolic blood pressure", GreaterThanOrEqual, { Value = 85M; UoM = Some "mmHg" })))
            Assert.True((record1.QuestionContext.Question.QuestionType = Numerical))
            Assert.True((record1.QuestionContext.Question.Content = "Please indicate your most recent value for diastolic blood pressure."))
            Assert.True((record1.QuestionContext.Question.AnswerType = AnswerType.Float))
            Assert.True((record1.QuestionContext.Question.UoMs = ["mmHg"]))
            Assert.True((record1.QuestionContext.Question.AnswerRecipient.SourceQuestionId = record1.QuestionContext.Question.Id))
            
            let (Some record2) = actualAction.[3]
            Assert.True((record2.CurrentGuidelineId = inputIds.[3]))
            Assert.True((record2.QuestionContext.BiometricRules =
                MedicalCondition(ICD{Code = "R03.0"; Description = "Elevated blood-presure reading, without diagnosis of hypertension"})))
            Assert.True((record2.QuestionContext.Question.QuestionType = YesNo))
            Assert.True((record2.QuestionContext.Question.Content = "Is the following condition true in your case? Condition: Elevated blood-presure reading, without diagnosis of hypertension"))
            Assert.True((record2.QuestionContext.Question.AnswerType = AnswerType.Bool))
            Assert.True((record2.QuestionContext.Question.UoMs = []))
            Assert.True((record2.QuestionContext.Question.AnswerRecipient.SourceQuestionId = record2.QuestionContext.Question.Id))