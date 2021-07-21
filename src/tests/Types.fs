module Tests.Types

open Guidelines
open System
open FSharpPlus
open FSharpPlus.Data
open Xunit
open Xunit.Abstractions

open Questions
open Types

[<Trait("Category", "UnitTest")>]
type TypesStringConversionTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    [<Fact>]
    let ``Testing - ICD.ToString`` () =
        
        let firstInput = {Code = "Z83.3"; Description = "Family history of diabetes mellitus"}
        let secondInput = {Code = "Z12.2"; Description = "Existing Medical Condition 2"}
        
        let firstExpected = "Z83.3 Family history of diabetes mellitus"
        let secondExpected = "Z12.2 Existing Medical Condition 2"
        
        let firstActual = firstInput.ToString()
        let secondActual = secondInput.ToString()
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        
    [<Fact>]
    let ``Testing - ICD.FromString`` () =
        
        let firstInput = "Z83.3 Family history of diabetes mellitus"
        let secondInput = "z12.2 Existing Medical Condition 2"
        
        let firstExpected = {Code = "Z83.3"; Description = "Family history of diabetes mellitus"}
        let secondExpected = {Code = "Z12.2"; Description = "Existing Medical Condition 2"}
        
        let firstActual = ICD.FromString firstInput
        let secondActual = ICD.FromString secondInput
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        
    
    [<Fact>]
    let ``Testing - RecommendationType.ToString`` () =
        
        let inputs = [RecommendationCategory.Screening; RecommendationCategory.Behavior; RecommendationCategory.Treatment; RecommendationCategory.Test; RecommendationCategory.Genetic]
        
        let expected = ["Screening"; "Behavior"; "Treatment"; "Test"; "Genetic"]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - RecommendationType.FromString`` () =
        
        let inputs = ["Screening"; "Behavior"; "Treatment"; "Test"; "Genetic"]
        
        let expected = [RecommendationCategory.Screening; RecommendationCategory.Behavior; RecommendationCategory.Treatment; RecommendationCategory.Test; RecommendationCategory.Genetic]
        let actuals = inputs |> List.map (fun s -> RecommendationCategory.FromString s)

        writeExpected expected
        writeActual actuals
        
        Assert.True((expected = actuals))
        
        
    [<Fact>]
    let ``Testing - Grade.ToString`` () =
        
        let inputs = [GradeA; GradeB; GradeC; GradeD; GradeI; NoGrade]
        
        let expected = ["Grade A"; "Grade B"; "Grade C"; "Grade D"; "Grade I"; "No Grade"]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - Grade.FromString`` () =
        
        let inputs = ["Grade A"; "Grade B"; "Grade C"; "Grade D"; "Grade I"; "No Grade"]
        
        let expected = [GradeA; GradeB; GradeC; GradeD; GradeI; NoGrade]
        let actuals = inputs |> List.map (fun s -> Grade.FromString s)
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - Periodicity.ToString`` () =
        
        let inputs = [Nothing; OneTime; Repeated ("AB"); EveryXYears 2;]
        
        let expected = ["NA"; "OneTime"; "Repeated - AB"; "Every 2 Years"]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - Periodicity.FromString`` () =
        
        let inputs = ["NA"; "OneTime"; "Repeated - AB"; "Every 2 Years"]
        
        let expected = [Nothing; OneTime; Repeated("AB"); EveryXYears 2;]
        let actuals = inputs |> List.map (fun s -> Periodicity.FromString s)
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - Comparator.ToString`` () =
        
        let inputs = [GreaterThan; LowerThan; LowerThanOrEqual; GreaterThanOrEqual; EqualTo;]
        
        let expected = [">"; "<"; "<="; ">="; "="]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - Comparator.FromString`` () =
        
        let inputs = [">"; "<"; "<="; ">="; "="]
        
        let expected = [GreaterThan; LowerThan; LowerThanOrEqual; GreaterThanOrEqual; EqualTo;]
        let actuals = inputs |> List.map (fun s -> Comparator.FromString s)
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
    
    [<Fact>]
    let ``Testing - MedicalCondition.ToString`` () =
        
        let firstInput = ICD({Code = "Z83.3"; Description = "Family history of diabetes mellitus"})
        let secondInput = ICD({Code = "Z12.2"; Description = "Existing Medical Condition 2"})
        let thirdInput = MedicalCondition.Other("African")
        
        let firstExpected = "ICD Z83.3 Family history of diabetes mellitus"
        let secondExpected = "ICD Z12.2 Existing Medical Condition 2"
        let thirdExpected = "Other African"
        
        let firstActual = firstInput.ToString()
        let secondActual = secondInput.ToString()
        let thirdActual = thirdInput.ToString()
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual
        
        writeExpected thirdExpected
        writeActual thirdActual        
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        Assert.Equal(thirdExpected, thirdActual)
        
    [<Fact>]
    let ``Testing - MedicalCondition.FromString`` () =
        
        let firstInput = "ICD Z83.3 Family history of diabetes mellitus"
        let secondInput = "ICD Z12.2 Existing Medical Condition 2"
        let thirdInput= "Other African"
        
        let firstExpected = ICD({Code = "Z83.3"; Description = "Family history of diabetes mellitus"})
        let secondExpected = ICD({Code = "Z12.2"; Description = "Existing Medical Condition 2"})
        let thirdExpected = MedicalCondition.Other("African")
        
        let firstActual = MedicalCondition.FromString firstInput
        let secondActual = MedicalCondition.FromString secondInput
        let thirdActual = MedicalCondition.FromString thirdInput
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual
        
        writeExpected thirdExpected
        writeActual thirdActual                
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        Assert.Equal(thirdExpected, thirdActual)
        
    [<Fact>]
    let ``Testing - MedicalCondition.Equal`` () =
        
        let md0 = ICD({Code = "z83.3"; Description = "first text"})
        let md1 = ICD({Code = "Z83.3"; Description = "First text"})
        let md2 = ICD({Code = "Z83.3"; Description = "first text"})
        let md3 = ICD({Code = "Z83.4"; Description = "First text"})
        let md4 = ICD({Code = "Z93.4"; Description = "first text"})
        
        
        let md5 = MedicalCondition.Other "First text"
        let md6 = MedicalCondition.Other "Second text"
        let md7 = MedicalCondition.Other "first text"
        
        Assert.Equal(md0, md1)
        Assert.Equal(md1, md2)
        Assert.NotEqual(md2, md3)
        Assert.NotEqual(md1, md4)
        Assert.NotEqual(md1, md3)
  
        Assert.NotEqual(md1, md5)
        Assert.NotEqual(md4, md5)

        Assert.NotEqual(md5, md4)
        Assert.NotEqual(md5, md6)
        Assert.Equal(md5, md7)
        
        
    [<Fact>]
    let ``Testing - MedicalCondition.CompareTo`` () =
        
        let md0 = ICD({Code = "z83.3"; Description = "first text"})
        let md1 = ICD({Code = "Z83.3"; Description = "First text"})
        let md2 = ICD({Code = "Z83.3"; Description = "first text"})
        let md3 = ICD({Code = "Z83.4"; Description = "First text"})
        let md4 = ICD({Code = "Z93.4"; Description = "first text"})
        
        
        let md5 = MedicalCondition.Other "First text"
        let md6 = MedicalCondition.Other "Second text"
        let md7 = MedicalCondition.Other "first text"

        let expectedMdList = [md5; md7; md6; md0; md1; md2; md3; md4]
                
        let inputMdList = [md2; md0; md1; md4; md3; md5; md6; md7]
        let actualMdList = inputMdList |> List.sort

        writeExpected expectedMdList
        writeActual actualMdList
        
        Assert.True((actualMdList = expectedMdList))        
        
    [<Fact>]
    let ``Testing - ScoreType.ToString`` () =
        
        let firstInput = BMI
        let secondInput = ScoreType.Other "OtherScore"
        
        let firstExpected = "BMI"
        let secondExpected = "OtherScore"
        
        let firstActual = firstInput.ToString()
        let secondActual = secondInput.ToString()
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual        
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        
    [<Fact>]
    let ``Testing - ScoreType.FromString`` () =
        
        let firstExpected = BMI
        let secondExpected = ScoreType.Other "OtherScore"
        
        let firstInput = "BMI"
        let secondInput = "OtherScore"
        
        let firstActual = ScoreType.FromString firstInput
        let secondActual = ScoreType.FromString secondInput
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual        
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        
    [<Fact>]
    let ``Testing - ScoreType.Equal`` () =
        
        let st1 = BMI
        let st2 = OST
        let st3 = ORAI
        let st4 = OSIRIS
        let st5 = SCORE
        let st6 = FRAX
        let st7 = ScoreType.Other "Other"
        let st8 = ScoreType.Other "other"
        let st9 = ScoreType.Other "Score"
        let st10 = BMI
        
        Assert.Equal(st1, st10)
        Assert.Equal(st2, st2)
        Assert.Equal(st7, st8)
        Assert.Equal(st7, st7)
        Assert.NotEqual(st1, st2)
        Assert.NotEqual(st2, st3)
        Assert.NotEqual(st3, st4)
        Assert.NotEqual(st4, st5)
        Assert.NotEqual(st5, st6)
        Assert.NotEqual(st6, st7)
        Assert.NotEqual(st7, st9)
        Assert.NotEqual(st8, st9)

        
    [<Fact>]
    let ``Testing - ScoreType.CompareTo`` () =
        
        let st1 = BMI
        let st2 = OST
        let st3 = ORAI
        let st4 = OSIRIS
        let st5 = SCORE
        let st6 = FRAX
        let st7 = ScoreType.Other "Other"
        let st8 = ScoreType.Other "other"
        let st9 = ScoreType.Other "Score"
        let st10 = BMI

        let expectedStList = [st1; st10; st6; st3; st4; st2; st8; st7; st9; st5; ]
                
        let inputStList = [st1; st2; st3; st4; st5; st6; st8; st7; st10; st9;]
        let actualStList = inputStList |> List.sort

        writeExpected expectedStList
        writeActual actualStList
        
        Assert.True((actualStList = expectedStList))             
        
        
    [<Fact>]
    let ``Testing - BiometricType.ToString`` () =
        
        let inputs = [SBP; DBP; BiometricType.Glycemia; Specified "Specified";]
        
        let expected = ["SBP"; "DBP"; "Glycemia"; "Specified"]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - BiometricType.FromString`` () =
        
        let inputs = ["SBP"; "DBP"; "Glycemia"; "Specified"]
        
        let expected = [SBP; DBP; BiometricType.Glycemia; Specified "Specified";]
        let actuals = inputs |> List.map (fun s -> BiometricType.FromString s)
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - BiometricType.Equal`` () =
        
        let bt1 = SBP
        let bt2 = DBP
        let bt3 = BiometricType.Glycemia
        let bt4 = Specified "Specified"
        let bt5 = Specified "specified"
        let bt6 = Specified "Another"
        
        Assert.Equal(bt1, bt1)
        Assert.Equal(bt2, bt2)
        Assert.Equal(bt4, bt5)
        Assert.Equal(bt3, bt3)
        Assert.NotEqual(bt1, bt2)
        Assert.NotEqual(bt2, bt3)
        Assert.NotEqual(bt1, bt3)
        Assert.NotEqual(bt1, bt4)
        Assert.NotEqual(bt1, bt5)
        Assert.NotEqual(bt1, bt6)
        Assert.NotEqual(bt4, bt6)
        Assert.NotEqual(bt5, bt6)
        
    [<Fact>]
    let ``Testing - BiometricType.CompareTo`` () =
        
        let bt1 = SBP
        let bt2 = DBP
        let bt3 = BiometricType.Glycemia
        let bt4 = Specified "Specified"
        let bt5 = Specified "specified"
        let bt6 = Specified "Another"

        let expectedBtList = [bt6; bt2; bt3; bt1; bt4; bt5]
                
        let inputBtList = [bt1; bt2; bt3; bt4; bt5; bt6]
        let actualBtList = inputBtList |> List.sort

        writeExpected expectedBtList
        writeActual actualBtList
        
        Assert.True((actualBtList = expectedBtList))                
        
    [<Fact>]
    let ``Testing - BiometricMeasure.ToString`` () =
        
        let firstInput = {Value = 23M; UoM = Some "kg"}
        let secondInput = {Value = 22.4M; UoM = None}
        
        let firstExpected = "23 kg"
        let secondExpected = "22.4"
        
        let firstActual = firstInput.ToString()
        let secondActual = secondInput.ToString()
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual        
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        
    [<Fact>]
    let ``Testing - BiometricMeasure.FromString`` () =
        
        let firstExpected = {Value = 23M; UoM = Some "kg"}
        let secondExpected = {Value = 22.4M; UoM = None}
        
        let firstInput = "23 kg"
        let secondInput = "22.4"
        
        let firstActual = BiometricMeasure.FromString firstInput
        let secondActual = BiometricMeasure.FromString secondInput
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual        
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        
    [<Fact>]
    let ``Testing - AgeMeasure.ToString`` () =
        
        let inputs = [Years(Decimal(22.0)); Months(Decimal(240.0)); Weeks(Decimal(1000.0))]
        
        let expected = ["22 Years"; "240 Months"; "1000 Weeks";]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - AgeMeasure.FromString`` () =
        
        let expected = [Years(Decimal(22.0)); Months(Decimal(240.0)); Weeks(Decimal(1000.0))]
        
        let inputs = ["22 Years"; "240 Months"; "1000 Weeks";]
        
        let actuals = inputs |> List.map (fun s -> AgeMeasure.FromString s)
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - SexMeasure.ToString`` () =
        
        let inputs = [Female; Male; Other "Other"]
        
        let expected = ["Female"; "Male"; "Other";]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - SexMeasure.FromString`` () =
        
        let inputs = ["Female"; "Male"; "Other";]
        
        let expected = [Female; Male; Other "Other"]
        
        let actuals = inputs |> List.map (fun s -> SexMeasure.FromString s)
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - BiometricRules.ToString`` () =
        
        let ageInput = Age(GreaterThan, Years (Decimal(5.0)))
        let glycemiaFirstInput = Glycemia(GreaterThanOrEqual, {Value = Decimal(10.0); UoM = Some "mmHg"})
        let glycemiaSecondInput = Glycemia(LowerThanOrEqual, {Value = Decimal(50.0); UoM = None})
        let biometricFirstInput = Biometric(SBP, LowerThan, {Value = Decimal(127); UoM = Some "mmHg"})
        let biometricSecondInput = Biometric(DBP, LowerThan, {Value = Decimal(330); UoM = Some "mmHg"})
        let biometricThirdInput = Biometric(BiometricType.Glycemia, LowerThan, {Value = Decimal(127); UoM = Some "mmHg"})
        let biometricFourthInput = Biometric(BiometricType.Specified("SPECIFIED"), LowerThan, {Value = Decimal(127); UoM = None})
        let biometricFifthInput = Biometric(BiometricType.Specified("TWO WORDS"), LowerThan, {Value = Decimal(127); UoM = Some "mmHg"})
        let biometricSixthInput = Biometric(BiometricType.Specified("THREE NAME WORDS"), LowerThan, {Value = Decimal(127); UoM = None})
        let sexInput = BiometricRules.Sex(Female)
        let medicalConditionFirstInput = MedicalCondition(ICD({Code = "Z10"; Description = "description"}))
        let medicalConditionSecondInput = MedicalCondition(MedicalCondition.Other "Medical Condition")
        let scoreRuleFirstInput = BiometricRules.Score(BMI, GreaterThanOrEqual, Decimal 2.3)
        let scoreRuleSecondInput = BiometricRules.Score(ScoreType.Other("OtherScoreType"), EqualTo, Decimal 2.3)
        let scoreRuleThirdInput = BiometricRules.Score(ScoreType.Other("Other Score Type"), EqualTo, Decimal 2.3)
        let scoreRuleFourthInput = BiometricRules.Score(ScoreType.Other("Other Score Type Second"), EqualTo, Decimal 2.3)
        
        let expectedAge = "Age > 5 Years"
        let expectedGlycemiaFirst = "Glycemia >= 10 mmHg"
        let expectedGlycemiaSecond = "Glycemia <= 50"
        let expectedBiometricFirst = "Biometric SBP < 127 mmHg"
        let expectedBiometricSecond = "Biometric DBP < 330 mmHg"
        let expectedBiometricThird = "Biometric Glycemia < 127 mmHg"
        let expectedBiometricFourth = "Biometric SPECIFIED < 127"
        let expectedBiometricFifth = "Biometric TWO WORDS < 127 mmHg"
        let expectedBiometricSixth = "Biometric THREE NAME WORDS < 127"
        let expectedSex = "Sex Female"
        let expectedMedicalConditionFirst = "MedicalCondition ICD Z10 Description"
        let expectedMedicalConditionSecond = "MedicalCondition Other Medical Condition"
        let expectedScoreRuleFirst = "Score BMI >= 2.3"
        let expectedScoreRuleSecond = "Score OtherScoreType = 2.3"
        let expectedScoreRuleThird = "Score Other Score Type = 2.3"
        let expectedScoreRuleFourth = "Score Other Score Type Second = 2.3"
        
        let actualAge = ageInput.ToString()
        let actualGlycemiaFirst = glycemiaFirstInput.ToString()
        let actualGlycemiaSecond = glycemiaSecondInput.ToString()
        let actualBiometricFirst = biometricFirstInput.ToString()
        let actualBiometricSecond = biometricSecondInput.ToString()
        let actualBiometricThird = biometricThirdInput.ToString()
        let actualBiometricFourth = biometricFourthInput.ToString()
        let actualBiometricFifth = biometricFifthInput.ToString()
        let actualBiometricSixth = biometricSixthInput.ToString()
        let actualSex = sexInput.ToString()
        let actualMedicalConditionFirst = medicalConditionFirstInput.ToString()
        let actualMedicalConditionSecond = medicalConditionSecondInput.ToString()
        let actualScoreRuleFirst = scoreRuleFirstInput.ToString()
        let actualScoreRuleSecond = scoreRuleSecondInput.ToString()
        let actualScoreRuleThird = scoreRuleThirdInput.ToString()
        let actualScoreRuleFourth = scoreRuleFourthInput.ToString()
        
        let expected = [expectedAge; expectedGlycemiaFirst; expectedGlycemiaSecond; expectedBiometricFirst; expectedBiometricSecond;expectedBiometricThird
                        expectedBiometricFourth; expectedBiometricFifth; expectedBiometricSixth; expectedSex; expectedMedicalConditionFirst; expectedMedicalConditionSecond; expectedScoreRuleFirst; expectedScoreRuleSecond; expectedScoreRuleThird; expectedScoreRuleFourth]
          
        let actuals = [actualAge; actualGlycemiaFirst; actualGlycemiaSecond; actualBiometricFirst; actualBiometricSecond;actualBiometricThird;
                        actualBiometricFourth; actualBiometricFifth; actualBiometricSixth; actualSex; actualMedicalConditionFirst; actualMedicalConditionSecond; actualScoreRuleFirst; actualScoreRuleSecond; actualScoreRuleThird; actualScoreRuleFourth]

        expected |> List.iter writeExpected
        actuals |> List.iter writeActual
        
        Assert.True((expected = actuals))
        
        
    [<Fact>]
    let ``Testing - BiometricRules.FromString`` () =
        
        let expectedAge = Age(GreaterThan, Years (Decimal(5.0)))
        let expectedGlycemiaFirst = Glycemia(GreaterThanOrEqual, {Value = Decimal(10.0); UoM = Some "mmHg"})
        let expectedGlycemiaSecond = Glycemia(LowerThanOrEqual, {Value = Decimal(50.0); UoM = None})
        let expectedBiometricFirst = Biometric(SBP, LowerThan, {Value = Decimal(127); UoM = Some "mmHg"})
        let expectedBiometricSecond = Biometric(DBP, LowerThan, {Value = Decimal(330); UoM = Some "mmHg"})
        let expectedBiometricThird = Biometric(BiometricType.Glycemia, LowerThan, {Value = Decimal(127); UoM = Some "mmHg"})
        let expectedBiometricFourth = Biometric(BiometricType.Specified("SPECIFIED"), LowerThan, {Value = Decimal(127); UoM = None})
        let expectedBiometricFifth = Biometric(BiometricType.Specified("TWO WORDS"), LowerThan, {Value = Decimal(127); UoM = Some "mmHg"})
        let expectedBiometricSixth = Biometric(BiometricType.Specified("THREE NAME WORDS"), LowerThan, {Value = Decimal(127); UoM = None})
        let expectedSex = BiometricRules.Sex(Female)
        let expectedMedicalConditionFirst = MedicalCondition(ICD({Code = "Z10"; Description = "description"}))
        let expectedMedicalConditionSecond = MedicalCondition(MedicalCondition.Other "Medical Condition")
        let expectedScoreRuleFirst = BiometricRules.Score(BMI, GreaterThanOrEqual, Decimal 2.3)
        let expectedScoreRuleSecond = BiometricRules.Score(ScoreType.Other("OtherScoreType"), EqualTo, Decimal 2.3)
        let expectedScoreRuleThird = BiometricRules.Score(ScoreType.Other("Other Score Type"), EqualTo, Decimal 2.3)
        let expectedScoreRuleFourth = BiometricRules.Score(ScoreType.Other("Other Score Type Second"), EqualTo, Decimal 2.3)
        
        let inputAge = "Age > 5 Years"
        let inputGlycemiaFirst = "Glycemia >= 10 mmHg"
        let inputGlycemiaSecond = "Glycemia <= 50"
        let inputBiometricFirst = "Biometric SBP < 127 mmHg"
        let inputBiometricSecond = "Biometric DBP < 330 mmHg"
        let inputBiometricThird = "Biometric Glycemia < 127 mmHg"
        let inputBiometricFourth = "Biometric SPECIFIED < 127"
        let inputBiometricFifth = "Biometric TWO WORDS < 127 mmHg"
        let inputBiometricSixth = "Biometric THREE NAME WORDS < 127"
        let inputSex = "Sex Female"
        let inputMedicalConditionFirst = "MedicalCondition ICD Z10 description"
        let inputMedicalConditionSecond = "MedicalCondition Other Medical Condition"
        let inputScoreRuleFirst = "Score BMI >= 2.3"
        let inputScoreRuleSecond = "Score OtherScoreType = 2.3"
        let inputScoreRuleThird = "Score Other Score Type = 2.3"
        let inputScoreRuleFourth = "Score Other Score Type Second = 2.3"
        
        let actualAge = BiometricRules.FromString inputAge
        let actualGlycemiaFirst = BiometricRules.FromString inputGlycemiaFirst
        let actualGlycemiaSecond = BiometricRules.FromString inputGlycemiaSecond
        let actualBiometricFirst = BiometricRules.FromString inputBiometricFirst
        let actualBiometricSecond = BiometricRules.FromString inputBiometricSecond
        let actualBiometricThird = BiometricRules.FromString inputBiometricThird
        let actualBiometricFourth = BiometricRules.FromString inputBiometricFourth
        let actualBiometricFifth = BiometricRules.FromString inputBiometricFifth
        let actualBiometricSixth = BiometricRules.FromString inputBiometricSixth
        let actualSex = BiometricRules.FromString inputSex
        let actualMedicalConditionFirst = BiometricRules.FromString inputMedicalConditionFirst
        let actualMedicalConditionSecond =  BiometricRules.FromString inputMedicalConditionSecond
        let actualScoreRuleFirst = BiometricRules.FromString inputScoreRuleFirst
        let actualScoreRuleSecond = BiometricRules.FromString inputScoreRuleSecond
        let actualScoreRuleThird = BiometricRules.FromString inputScoreRuleThird
        let actualScoreRuleFourth = BiometricRules.FromString inputScoreRuleFourth
        
        let expected = [expectedAge; expectedGlycemiaFirst; expectedGlycemiaSecond; expectedBiometricFirst; expectedBiometricSecond;expectedBiometricThird
                        expectedBiometricFourth; expectedBiometricFifth; expectedBiometricSixth; expectedSex; expectedMedicalConditionFirst; expectedMedicalConditionSecond; expectedScoreRuleFirst; expectedScoreRuleSecond; expectedScoreRuleThird; expectedScoreRuleFourth]
          
        let actuals = [actualAge; actualGlycemiaFirst; actualGlycemiaSecond; actualBiometricFirst; actualBiometricSecond;actualBiometricThird;
                        actualBiometricFourth; actualBiometricFifth; actualBiometricSixth; actualSex; actualMedicalConditionFirst; actualMedicalConditionSecond; actualScoreRuleFirst; actualScoreRuleSecond; actualScoreRuleThird; actualScoreRuleFourth]

        expected |> List.iter writeExpected
        actuals |> List.iter writeActual
        
        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - RoadmapStatus.ToString`` () =
        
        let inputs = [Complete; Incomplete]
        
        let expected = ["Complete"; "Incomplete"]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - RoadmapStatus.FromString`` () =
        
        let expected = [Complete; Incomplete]
        
        let inputs = ["Complete"; "Incomplete"]
        
        let actuals = inputs |> List.map (fun s -> RoadmapStatus.FromString s)
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))        
        
    [<Fact>]
    let ``Testing - AnswerContent.ToString`` () =
        
        let inputs = [NA ""; Bool true; Bool false; Float 4.3; Count 3; SingleSelect "Value"; MultipleSelect ["First Value"; "Second Value"; "Value3"]]
        
        let expected = ["NA "; "Bool True"; "Bool False"; "Float 4.3"; "Count 3"; "SingleSelect Value"; "MultipleSelect  | First Value | Second Value | Value3 | "]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - AnswerContent.FromString`` () =
        
        let expected = [NA ""; Bool true; Bool false; Float 4.3; Count 3; SingleSelect "Value"; MultipleSelect ["First Value"; "Second Value"; "Value3"]]
        
        let inputs = ["NA "; "Bool True"; "Bool False"; "Float 4.3"; "Count 3"; "SingleSelect Value"; "MultipleSelect  | First Value | Second Value | Value3 | "]
        
        let actuals = inputs |> List.map (fun s -> AnswerContent.FromString s )
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - QuestionType.ToString`` () =
        
        let inputs = [YesNo; Numerical; QuestionType.Count; QuestionType.SingleSelect; QuestionType.MultipleSelect; QuestionType.Complex; AutoSolve ]
        
        let expected = ["YesNo"; "Numerical"; "Count"; "SingleSelect"; "MultipleSelect"; "Complex"; "AutoSolve"]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - QuestionType.FromString`` () =
        
        let inputs = ["YesNo"; "Numerical"; "Count"; "SingleSelect"; "MultipleSelect"; "Complex"; "AutoSolve"]
        let expected = [YesNo; Numerical; QuestionType.Count; QuestionType.SingleSelect; QuestionType.MultipleSelect; QuestionType.Complex; AutoSolve ]
        
        let actuals = inputs |> List.map (fun s -> QuestionType.FromString s )
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - AnswerType.ToString`` () =
        
        let inputs = [AnswerType.Float; AnswerType.Count; AnswerType.Bool; AnswerType.Integer; AnswerType.SingleSelect; AnswerType.MultipleSelect; AnswerType.Score ]
        
        let expected = ["Float"; "Count"; "Bool"; "Integer"; "SingleSelect"; "MultipleSelect"; "Score"]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - AnswerType.FromString`` () =
        
        let inputs = ["Float"; "Count"; "Bool"; "Integer"; "SingleSelect"; "MultipleSelect"; "Score";]
        let expected = [AnswerType.Float; AnswerType.Count; AnswerType.Bool; AnswerType.Integer; AnswerType.SingleSelect; AnswerType.MultipleSelect; AnswerType.Score ]
        
        let actuals = inputs |> List.map (fun s -> AnswerType.FromString s )
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))        