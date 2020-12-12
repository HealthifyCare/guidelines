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
        Assert.True((actual.[0].AnswerType = AnswerType.Count))
        Assert.True((actual.[0].Validation = [ {UoM = "years"; Min = 0.0; Max = 130.0} ]))
        Assert.True((actual.[0].UoMs = [ "years" ]))
        Assert.True((actual.[0].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[1].Id = inputQid))
        Assert.True((actual.[1].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[1].AnswerType = AnswerType.Float))
        Assert.True((actual.[1].Validation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]))
        Assert.True((actual.[1].UoMs = ["mg/dL"; "mmol/L"]))
        Assert.True((actual.[1].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[2].Id = inputQid))
        Assert.True((actual.[2].QuestionType = QuestionType.SingleSelect))
        Assert.True((actual.[2].AnswerType = AnswerType.SingleSelect))
        Assert.True((actual.[2].SelectOptions = [ "Female"; "Male" ]))
        Assert.True((actual.[2].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[3].Id = inputQid))
        Assert.True((actual.[3].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[3].AnswerType = AnswerType.Integer))
        Assert.True((actual.[3].Validation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 } ]))
        Assert.True((actual.[3].UoMs = ["mmHg"]))
        Assert.True((actual.[3].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[4].Id = inputQid))
        Assert.True((actual.[4].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[4].AnswerType = AnswerType.Integer))
        Assert.True((actual.[4].Validation = [ { UoM = "mmHg"; Min = 30.0; Max = 370.0 } ]))
        Assert.True((actual.[4].UoMs = ["mmHg"]))
        Assert.True((actual.[4].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[5].Id = inputQid))
        Assert.True((actual.[5].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[5].AnswerType = AnswerType.Float))
        Assert.True((actual.[5].UoMs = ["mm"]))
        Assert.True((actual.[5].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[6].Id = inputQid))
        Assert.True((actual.[6].QuestionType = QuestionType.YesNo))
        Assert.True((actual.[6].AnswerType = AnswerType.Bool))
        Assert.True((actual.[6].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[7].Id = inputQid))
        Assert.True((actual.[7].QuestionType = QuestionType.YesNo))
        Assert.True((actual.[7].AnswerType = AnswerType.Bool))
        Assert.True((actual.[7].AnswerRecipient.SourceQuestionId = inputQid))
        
        Assert.True((actual.[8].Id = inputQid))
        Assert.True((actual.[8].QuestionType = QuestionType.AutoSolve))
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

