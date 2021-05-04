module Tests.Parser

open Xunit
open Xunit.Abstractions

open Guidelines
open Types
open Parser
open ShapeDataHelper
open Tokenizer

[<Trait("Category", "UnitTest")>]
type ParserTests(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual result was %A" result)
    let writeExpected result = output.WriteLine (sprintf "Expected result was %A" result)
    
    [<Fact>]
    let ``Testing - parseGrade`` () =
                
        let inputGrades = ["Grade A Recommendation";
        "Grade B recommendation";
        "Grade c Recommendation";
        "grade I Recommendation";
        "grade d recommendation";
        "grade f recommendation";
        "Grade L Recommendation"]
        
        let expectedGrades = [Some (GradeA);
                            Some (GradeB);
                            Some (GradeC);
                            Some (GradeI);
                            Some (GradeD);
                            None;
                            None]
        
        let actualGrades = inputGrades |> List.map(fun g -> parseGrade g)
        
        writeActual actualGrades
        
        Assert.True((expectedGrades = actualGrades));

    [<Fact>]
    let ``Testing - parseSex`` () =
       
        let inputGenders = ["Sex = M";
                            "Sex=M";
                            "sex = m";
                            "Sex = F";
                            "sex = f";
                            "sex=f";
                            "Sex = C";
                            "Sex = ";
                            "= M";
                            "x= M";]
        
        let expectedGenders = [Some (Sex Male);
                                Some (Sex Male);
                                Some (Sex Male);
                                Some (Sex Female);
                                Some (Sex Female);
                                Some (Sex Female);
                                Some (Sex (Other("c")));
                                Some (Sex (Other("")));
                                None;
                                None;]
        
        let actualGenders = inputGenders |> List.map(fun g -> parseSex g)
        
        writeActual actualGenders
        
        Assert.True((expectedGenders = actualGenders))
        
    [<Fact>]
    let ``Testing - isICD10_CM`` () =
        let inputCodes = [
            "Z17";
            "C19.2";
            "S20.34";
            "F49.341"
            "R16.AD12";
            "FC9.3412";
            "GZ58ZZZ";
            "A32."; "AA2."; "AAA."
            "G43.F"; "G83.F2"; "L14.2F"; "999"; "D333"; "11"; "D"; "3"; "23A.2F"; "GR.00001";  
        ]
        
        let expectedValidCodes = [
            true; true; true; true; true; false; false; false; false; false
            true; true; true; false; false; false; false; false; false; false;
        ]
        
        let actualValidCodes = inputCodes |> List.map(fun code -> isICD10_CM code)
        
        writeActual actualValidCodes
        
        Assert.True((expectedValidCodes = actualValidCodes))
        
    [<Fact>]
    let ``Testing - isICD10_PCS`` () =
        let inputCodes = [
            "A23FK89";
            "Z19";
            "Z2034";
            "F49341";
            "GZ58ZZZ";
            "G43"; "G4"; "G"; "9"; "333"; "11"; "A23FI89"; "A23FKO"; "GR.00051";  
        ]
        
        let expectedValidCodes = [
            true; true; true; true; true; true; true;
            true; true; true; true; false; false; false;
        ]
        
        let actualValidCodes = inputCodes |> List.map(fun code -> isICD10_PCS code)
        
        writeActual actualValidCodes
        
        Assert.True((expectedValidCodes = actualValidCodes))
        
    [<Fact>]
    let ``Testing - parseMedicalCondition`` () =
        let inputStrings = [
            "High Blood Pressure"
            "[Z17.21: Description of medical condition]"
            ]
        
        let expectedMedicalConditions = [
            Some (MedicalCondition (MedicalCondition.Other "High Blood Pressure"));
            Some (MedicalCondition (ICD { Code = "Z17.21"; Description = "Description of medical condition" }))
            ]
        
        let actualMedicalConditions = inputStrings |> List.map(fun code -> parseMedicalCondition code)
        
        writeActual actualMedicalConditions
        
        Assert.True((actualMedicalConditions = expectedMedicalConditions))
        
    [<Fact>]
    let ``Testing - parseBiometricRule`` () =
        let inputStrings = [
            "age >= 18"
            "[R03.0: Elevated blood-pressure reading, without diagnosis of hypertension]"
            "Systolic blood pressure >= 130 mmHg"
            "BMI >= 25"
            ]
        
        let expectedBiometricRules = [
            Age (GreaterThanOrEqual, Years 18M)
            MedicalCondition(ICD { Code = "R03.0"; Description = "Elevated blood-pressure reading, without diagnosis of hypertension" })
            Biometric(SBP, GreaterThanOrEqual, { Value = 130M; UoM = Some "mmHg" })
            Score (BMI, GreaterThanOrEqual, 25M)
            ]
        
        let actualBiometricRules = inputStrings |> List.map(fun string -> parseBiometricRule string)
        
        writeActual actualBiometricRules
        writeExpected expectedBiometricRules
        
        Assert.True((actualBiometricRules = expectedBiometricRules))
        
    [<Fact>]
    let ``Testing - skeletonParser`` () =
       //guideline from path = __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Asymptomatic Bacteriuria\Asymptomatic Bacteriuria.csv"
       let inputRows = [GuidelineShapeDataProvider.Row(1, "Page", "", System.Nullable(), "", "", System.Nullable(), System.Nullable(), "", "", "Page 1", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(2, "Decision", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","[Z33.1:Pregnant state, incidental]", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(3, "Process", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Grade D Recommendation", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(4, "Process", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Asymptomatic bacteriuria screening", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(5, "Process", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Grade B Recommendation", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(6, "Terminator", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Urine culture", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(7, "Terminator", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Rejection", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(8, "Text", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Asymoptomatic Bacteuria", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(9, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Prevalence and Importance During pregnancy, physiologic changes that affect the urinary tract increase the risk of asymptomatic bacteriuria and symptomatic urinary tract infections, including pyelonephritis (a urinary tract infection in which one or both kidneys become infected).7Pyelonephritis is one of the most common nonobstetric reasons for hospitalization in pregnant women.8Pyelonephritis is associated with perinatal complications including septicemia, respiratory distress, low birth weight, and spontaneous preterm birth.", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(10, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Benefits of Screening Screening for and treatment of asymptomatic bacteriuria in pregnant persons has moderate net benefit in reducing perinatal complications.", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(11, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Disease Risk Factors The risk of developing asymptomatic bacteriuria varies by age, sex, and pregnancy status.6Because of the location and length of the female urethra, women are predisposed to infections of the urinary tract, including asymptomatic bacteriuria.5Physiologic changes in both pregnant and older women increase the risk of asymptomatic bacteriuria and a urinary tract infection.", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(12, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Screening Methods and Treatment Screening for asymptomatic bacteriuria during pregnancy is done with a urine culture at 12 to 16 weeks of gestation or at the first prenatal visit. Urine culture is currently recommended for screening in pregnancy and is the established method for diagnosis. Pregnant persons with asymptomatic bacteriuria usually receive antibiotic therapy, based on urine culture results and follow-up monitoring. The choice of antibacterial regimen for treatment of asymptomatic bacteriuria during pregnancy is based on safety in pregnancy and patterns of antimicrobial resistance in the particular setting.", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(13, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Prevalence and Importance Asymptomatic bacteriuria occurs when the urinary tract is colonized with significant amounts of pathogenic bacteria, primarily from the gastrointestinal tract, in the absence of symptoms or signs of a urinary tract infection. The most common pathogen isEscherichia coli, although other bacteria such asKlebsiella,Proteus mirabilis, and group B streptococcus can be involved", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(14, "Line", "", System.Nullable(1), "", "", System.Nullable(2), System.Nullable(5), "None", "Arrow", "Yes", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(15, "Line", "", System.Nullable(1), "", "", System.Nullable(2), System.Nullable(3), "None", "Arrow", "No", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(16, "Line", "", System.Nullable(1), "", "", System.Nullable(5), System.Nullable(4), "None", "Arrow", "", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(17, "Line", "", System.Nullable(1), "", "", System.Nullable(4), System.Nullable(6), "None", "Arrow", "", "", "", "", "", "", "");
                        GuidelineShapeDataProvider.Row(18, "Line", "", System.Nullable(1), "", "", System.Nullable(3), System.Nullable(7), "None", "Arrow", "", "", "", "", "", "", "")]

       let expectedSkeleton = Decision(NodeIndex 2, Process (NodeIndex 5, Process (NodeIndex 4, Terminator (NodeIndex 6))), Process (NodeIndex 3, Terminator (NodeIndex 7)))
       
       let actualSkeleton = skeletonParser inputRows
       
       writeActual actualSkeleton
       writeExpected expectedSkeleton
       
       Assert.True((actualSkeleton = expectedSkeleton))
       
    [<Fact>]
    let ``Testing - decisionParser`` () =
        
        let inputStrings = ["[Z33.1:Pregnant state, incidental]"
                            "{|MS| - 001 - Medical history for AAA ~ [History of vascular aneurysms] OR [I25.10: Atherosclerotic heart disease of native coronary artery without angina pectoris] OR [I67.9: Cerebrovascular disease, unspecified]} "
                            "{|SS| - 001 - Medical history for AAA ~ [History of vascular aneurysms] OR [I25.10: Atherosclerotic heart disease of native coronary artery without angina pectoris] OR [I67.9: Cerebrovascular disease, unspecified]} OR [Family history abdominal aortic aneurysm in a first-degree relative]"
                            ]
        
        let actualParsedDecision = inputStrings |> List.map tokenize |> List.map decisionParser        
        let expectedParsedDecision = [Singlet (MedicalCondition (ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }));
                                      Any [Singlet (MedicalCondition (MedicalCondition.Other "History of vascular aneurysms"));
                                           Singlet(MedicalCondition(ICD {Code = "I25.10"; Description = "Atherosclerotic heart disease of native coronary artery without angina pectoris" }));
                                           Singlet (MedicalCondition (ICD { Code = "I67.9"; Description = "Cerebrovascular disease, unspecified" }))];
                                      OR(LogicalRules.Single [Singlet (MedicalCondition (MedicalCondition.Other "History of vascular aneurysms"));
                                           Singlet(MedicalCondition(ICD {Code = "I25.10"; Description = "Atherosclerotic heart disease of native coronary artery without angina pectoris" }));
                                           Singlet (MedicalCondition (ICD { Code = "I67.9"; Description = "Cerebrovascular disease, unspecified" }))],
                                        Singlet (MedicalCondition (MedicalCondition.Other "Family history abdominal aortic aneurysm in a first-degree relative")))
                                      ]
        
        writeActual actualParsedDecision
        writeExpected expectedParsedDecision
        
        Assert.True((actualParsedDecision = expectedParsedDecision))
        
    [<Fact>]
    let ``Testing - parseRecommendation`` () =
        let inputGrade = GradeB
        let inputText = "[GR.00050: Urine culture]"
        let inputPeriodicity = "every 2 years"
        
        let inputPath =
            match getOS with
            | Windows -> __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Asymptomatic Bacteriuria\Asymptomatic Bacteriuria.csv"
            | OSX -> __SOURCE_DIRECTORY__ + @"/../guidelines/data/Asymptomatic Bacteriuria/Asymptomatic Bacteriuria.csv"
            | Linux -> __SOURCE_DIRECTORY__ + @"/../guidelines/data/Asymptomatic Bacteriuria/Asymptomatic Bacteriuria.csv"        
        
        let actualParsedRecommendation = parseRecommendation inputGrade inputText inputPeriodicity inputPath 
        
        let expectedParsedRecommendation =  { ID = "GR.00050"; Type = Screening; Grade = GradeB
                                              Description = "Urine culture"; Periodicity = EveryXYears 2; ICD = None
                                              Details = { Importance = ""
                                                          Category = RecommendationCategory.NoCategory
                                                          Why = ""
                                                          What = ""
                                                          Explanation = ""
                                                          Risks = "" } }
        
        writeActual actualParsedRecommendation
        writeExpected expectedParsedRecommendation
        
        Assert.True((actualParsedRecommendation = expectedParsedRecommendation))

    [<Fact>]
    let ``Testing - parseTerminator`` () =
        let inputGrades = [Some GradeA; None; Some GradeB; None]
        let inputString = ["[GR.00050: Urine culture]"; "Rejection"; "Rejection"; "Urine culture"]
        
        let inputPath =
            match getOS with
            | Windows -> __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Asymptomatic Bacteriuria\Asymptomatic Bacteriuria.csv"
            | OSX -> __SOURCE_DIRECTORY__ + @"/../guidelines/data/Asymptomatic Bacteriuria/Asymptomatic Bacteriuria.csv"
            | Linux -> __SOURCE_DIRECTORY__ + @"/../guidelines/data/Asymptomatic Bacteriuria/Asymptomatic Bacteriuria.csv"
            
        let inputPaths = [inputPath; inputPath; inputPath; inputPath]
        
        let expectedParsedTerminator = [GuidelineProposal (Recommendation { ID = "GR.00050"; Type = Screening; Grade = GradeA
                                                                            Description = "Urine culture"
                                                                            Periodicity = Nothing; ICD = None
                                                                            Details = { Importance = ""
                                                                                        Category = RecommendationCategory.NoCategory
                                                                                        Why = ""
                                                                                        What = ""
                                                                                        Explanation = ""
                                                                                        Risks = "" } })
                                        Rejection
                                        RejectionWithGrade GradeB
                                        GuidelineProposal (Recommendation { ID = ""; Type = Screening; Grade = NoGrade
                                                                            Description = "Urine culture"
                                                                            Periodicity = Nothing; ICD = None
                                                                            Details = { Importance = ""
                                                                                        Category = RecommendationCategory.NoCategory
                                                                                        Why = ""
                                                                                        What = ""
                                                                                        Explanation = ""
                                                                                        Risks = "" } })
                                        ]
        
        let actualParsedTerminator = List.map3 parseTerminator inputGrades inputString inputPaths
        
        writeActual actualParsedTerminator
        writeExpected expectedParsedTerminator
        
        Assert.True((actualParsedTerminator = expectedParsedTerminator))

    [<Fact>]
    let ``Testing - parseRawRecommendation`` () =
        let inputRecommendations: GuidelineRecommendation list = [Raw({ Text = "[GR.00050: Urine culture]"; Grade = NoGrade });
                                                                  Raw({ Text = "[GR1: prima] OR ([GR2: doua] AND [GR3: treia])"; Grade = NoGrade })
                                                                  Raw({ Text = "[GR1: prima] every 2 years OR [GR2: doua] every 5 years"; Grade = NoGrade })
                                                                  Raw({ Text = "[GR1: prima] every 2 years OR ([GR2: doua] every 5 years AND [GR3: treia] every 5 years)"; Grade = GradeB })
                                                                  Raw({ Text = "[GR.00060: VDRL test] every 3 months OR [GR.00061: RPR test] every 3 months"; Grade = GradeA })]
        
        let inputPath =
            match getOS with
            | Windows -> __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Asymptomatic Bacteriuria\Asymptomatic Bacteriuria.csv"
            | OSX -> __SOURCE_DIRECTORY__ + @"/../guidelines/data/Asymptomatic Bacteriuria/Asymptomatic Bacteriuria.csv"
            | Linux -> __SOURCE_DIRECTORY__ + @"/../guidelines/data/Asymptomatic Bacteriuria/Asymptomatic Bacteriuria.csv"
        
        let inputPaths = [inputPath; inputPath; inputPath; inputPath; inputPath]
        
        let inputTuples = Seq.zip inputRecommendations inputPaths |> List.ofSeq
        
        let actualParsedRecommendations = List.map parseRawRecommendation inputTuples
        
        let expectedParsedRecommendations =
            [GuidelineRecommendation.Recommendation  { ID = "GR.00050"; Type = Screening; Grade = NoGrade
                                                       Description = "Urine culture"
                                                       Periodicity = Nothing; ICD = None
                                                       Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } };
             GuidelineRecommendation.Single [GuidelineRecommendation.Recommendation { ID = "GR1"
                                                                                      Type = Screening
                                                                                      Grade = NoGrade
                                                                                      Description = "prima"
                                                                                      Periodicity = Nothing
                                                                                      ICD = Some { Code = "GR1"; Description = "prima" }
                                                                                      Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } };
                                             GuidelineRecommendation.Multiple [GuidelineRecommendation.Recommendation { ID = "GR2"
                                                                                                                        Type = Screening
                                                                                                                        Grade = NoGrade
                                                                                                                        Description = "doua"
                                                                                                                        Periodicity = Nothing
                                                                                                                        ICD = Some { Code = "GR2"; Description = "doua" }
                                                                                                                        Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } };
                                                                               GuidelineRecommendation.Recommendation { ID = "GR3"
                                                                                                                        Type = Screening
                                                                                                                        Grade = NoGrade
                                                                                                                        Description = "treia"
                                                                                                                        Periodicity = Nothing
                                                                                                                        ICD = Some { Code = "GR3"; Description = "treia" }
                                                                                                                        Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } }]]
             GuidelineRecommendation.Single [Recommendation { ID = "GR1"
                                                              Type = Screening
                                                              Grade = NoGrade
                                                              Description = "prima"
                                                              Periodicity = EveryXYears 2
                                                              ICD = Some { Code = "GR1"; Description = "prima" }
                                                              Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } };
                                             Recommendation { ID = "GR2"
                                                              Type = Screening
                                                              Grade = NoGrade
                                                              Description = "doua"
                                                              Periodicity = EveryXYears 5
                                                              ICD = Some { Code = "GR2"; Description = "doua" }
                                                              Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } }];
             GuidelineRecommendation.Single [Recommendation { ID = "GR1"
                                                              Type = Screening
                                                              Grade = GradeB
                                                              Description = "prima"
                                                              Periodicity = EveryXYears 2
                                                              ICD = Some { Code = "GR1"; Description = "prima" }
                                                              Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } };
                                             GuidelineRecommendation.Multiple [Recommendation { ID = "GR2"
                                                                                                Type = Screening
                                                                                                Grade = GradeB
                                                                                                Description = "doua"
                                                                                                Periodicity = EveryXYears 5
                                                                                                ICD = Some { Code = "GR2"; Description = "doua" }
                                                                                                Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } };
                                                                               Recommendation { ID = "GR3"
                                                                                                Type = Screening
                                                                                                Grade = GradeB
                                                                                                Description = "treia"
                                                                                                Periodicity = EveryXYears 5
                                                                                                ICD = Some { Code = "GR3"; Description = "treia" }
                                                                                                Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } }]];
             GuidelineRecommendation.Single [GuidelineRecommendation.Recommendation(
                                                              { ID = "GR.00060"; Type = Screening; Grade = GradeA
                                                                Description = "VDRL test"; Periodicity = EveryXMonths 3; ICD = None
                                                                Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } });
                                                             GuidelineRecommendation.Recommendation(
                                                               { ID = "GR.00061"; Type = Screening; Grade = GradeA
                                                                 Description = "RPR test"; Periodicity = EveryXMonths 3; ICD = None
                                                                 Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } })]]
     
        writeActual actualParsedRecommendations
        writeExpected expectedParsedRecommendations
        
        Assert.True((actualParsedRecommendations = expectedParsedRecommendations))
        
    [<Fact>]
    let ``Testing - guidelineParser`` () =
        
        let inputPath =
            match getOS with
            | Windows -> __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Asymptomatic Bacteriuria\Asymptomatic Bacteriuria.csv"
            | OSX -> __SOURCE_DIRECTORY__ + @"/../guidelines/data/Asymptomatic Bacteriuria/Asymptomatic Bacteriuria.csv"
            | Linux -> __SOURCE_DIRECTORY__ + @"/../guidelines/data/Asymptomatic Bacteriuria/Asymptomatic Bacteriuria.csv"
        
        printf "%s" __SOURCE_DIRECTORY__
        
        let actualParsedGuideline = guidelineParser inputPath
        
        let expectedParsedGuideline = SelectionRules.Decision {| Branches = {| No = RejectionWithGrade GradeD;
                                                                Yes = GuidelineProposal(Recommendation { ID = "GR.00050"
                                                                                                         Type = Screening
                                                                                                         Grade = GradeB
                                                                                                         Description = "Urine culture for Asymptomatic Bacteriuria screening"
                                                                                                         Periodicity = Nothing
                                                                                                         ICD = None
                                                                                                         Details = { Importance = ""
                                                                                                                     Category = RecommendationCategory.NoCategory
                                                                                                                     Why = ""
                                                                                                                     What = ""
                                                                                                                     Explanation = ""
                                                                                                                     Risks = "" } }) |};
                                                     LogicalRules = AND(Singlet (Sex Female),
                                                                        Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })))
                                                   |}
        writeActual actualParsedGuideline
        writeExpected expectedParsedGuideline
        
        Assert.True((expectedParsedGuideline = actualParsedGuideline))
        