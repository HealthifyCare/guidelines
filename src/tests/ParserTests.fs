module ParserTests

open Xunit
open Xunit.Abstractions

open Guidelines
open Types
open Parser
open ShapeDataHelper
open Tokenizer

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
    let ``Testing - parseICD`` () =
        
        (* This was Marius' implementation - for now we maintain it here *)
        
        let parseICD_old (s: string) =
            match s with
            | x when x.Contains("[") && x.Contains("]") && x.Contains(":") ->
                let [|code; description|] = x.Replace("[", "").Replace("]", "").Split(":")
                {Code = code.ToUpper() |> trim; Description = description |> trim} |> Some
            | _ -> None
       
        let inputICD = [
                        "[Z17: Description Text Here]";
                        "[D04.5: Description Text Here]";
                        "[G42:Description Text Here]";
                        "[  C17.2   :   Description Text Here    ]";
                        "[ F99 :Description Text Here ]";
                        "[Z17.21: Description Text Here]";
                        "[Z17.21 Description Text Here]";
                        "[Z7: Description Text Here]";
                        "[Z: Description Text Here]";
                        "[777: Description Text Here]";
                        "[zZz: Description Text Here]";
                        "[z89: Description Text Here]";
                        "[z89..234 Description Text Here]";
                        "[Z17.6.2.34 Description Text Here]";
                        "[Z178 Test Description Here]";
                        "[Z178.98 Description Text Here]";
                        ]
        
        let expectedICD = [{Code = "Z17"; Description = "Description Text Here"} |> Some;
                            {Code = "D04.5"; Description = "Description Text Here"} |> Some;
                            {Code = "G42"; Description = "Description Text Here"} |> Some;
                            {Code = "C17.2"; Description = "Description Text Here"} |> Some;
                            {Code = "F99"; Description = "Description Text Here"} |> Some;
                            {Code = "Z17.21"; Description = "Description Text Here"} |> Some;
                            None;
                            {Code = "Z7"; Description = "Description Text Here"} |> Some;
                            {Code = "Z"; Description = "Description Text Here"} |> Some;
                            {Code = "777"; Description = "Description Text Here"} |> Some;
                            {Code = "ZZZ"; Description = "Description Text Here"} |> Some;
                            {Code = "Z89"; Description = "Description Text Here"} |> Some;
                            None; None; None; None;]
        
        let beforeICD = inputICD |> List.map(fun codeToken -> parseICD_old codeToken)
        let actualICD = inputICD |> List.map(fun codeToken -> parseICD codeToken)
        
        writeActual actualICD
        writeActual beforeICD
        writeExpected expectedICD
        
        Assert.True((expectedICD = actualICD))
        Assert.True((beforeICD = actualICD))
        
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
            ]
        
        let expectedBiometricRules = [
            Age (GreaterThanOrEqual, Years 18M)
            MedicalCondition(ICD { Code = "R03.0"; Description = "Elevated blood-pressure reading, without diagnosis of hypertension" })
            Biometric(Specified "systolic blood pressure", GreaterThanOrEqual, { Value = 130M; UoM = Some "mmHg" })
            ]
        
        let actualBiometricRules = inputStrings |> List.map(fun string -> parseBiometricRule string)
        
        writeActual actualBiometricRules
        
        Assert.True((actualBiometricRules = expectedBiometricRules))
        
    [<Fact>]
    let ``Testing - skeletonParser`` () =
       //guideline from path = __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Asymptomatic Bacteriuria\Asymptomatic Bacteriuria.csv"
       let inputRows = [ShapeDataProvider.Row(1, "Page", "", System.Nullable(), "", "", System.Nullable(), System.Nullable(), "", "", "Page 1", "", "", "", "", "", "");
                        ShapeDataProvider.Row(2, "Decision", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","[Z33.1:Pregnant state, incidental]", "", "", "", "", "", "");
                        ShapeDataProvider.Row(3, "Process", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Grade D Recommendation", "", "", "", "", "", "");
                        ShapeDataProvider.Row(4, "Process", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Asymptomatic bacteriuria screening", "", "", "", "", "", "");
                        ShapeDataProvider.Row(5, "Process", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Grade B Recommendation", "", "", "", "", "", "");
                        ShapeDataProvider.Row(6, "Terminator", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Urine culture", "", "", "", "", "", "");
                        ShapeDataProvider.Row(7, "Terminator", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Rejection", "", "", "", "", "", "");
                        ShapeDataProvider.Row(8, "Text", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Asymoptomatic Bacteuria", "", "", "", "", "", "");
                        ShapeDataProvider.Row(9, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Prevalence and Importance During pregnancy, physiologic changes that affect the urinary tract increase the risk of asymptomatic bacteriuria and symptomatic urinary tract infections, including pyelonephritis (a urinary tract infection in which one or both kidneys become infected).7Pyelonephritis is one of the most common nonobstetric reasons for hospitalization in pregnant women.8Pyelonephritis is associated with perinatal complications including septicemia, respiratory distress, low birth weight, and spontaneous preterm birth.", "", "", "", "", "", "");
                        ShapeDataProvider.Row(10, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Benefits of Screening Screening for and treatment of asymptomatic bacteriuria in pregnant persons has moderate net benefit in reducing perinatal complications.", "", "", "", "", "", "");
                        ShapeDataProvider.Row(11, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Disease Risk Factors The risk of developing asymptomatic bacteriuria varies by age, sex, and pregnancy status.6Because of the location and length of the female urethra, women are predisposed to infections of the urinary tract, including asymptomatic bacteriuria.5Physiologic changes in both pregnant and older women increase the risk of asymptomatic bacteriuria and a urinary tract infection.", "", "", "", "", "", "");
                        ShapeDataProvider.Row(12, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Screening Methods and Treatment Screening for asymptomatic bacteriuria during pregnancy is done with a urine culture at 12 to 16 weeks of gestation or at the first prenatal visit. Urine culture is currently recommended for screening in pregnancy and is the established method for diagnosis. Pregnant persons with asymptomatic bacteriuria usually receive antibiotic therapy, based on urine culture results and follow-up monitoring. The choice of antibacterial regimen for treatment of asymptomatic bacteriuria during pregnancy is based on safety in pregnancy and patterns of antimicrobial resistance in the particular setting.", "", "", "", "", "", "");
                        ShapeDataProvider.Row(13, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Prevalence and Importance Asymptomatic bacteriuria occurs when the urinary tract is colonized with significant amounts of pathogenic bacteria, primarily from the gastrointestinal tract, in the absence of symptoms or signs of a urinary tract infection. The most common pathogen isEscherichia coli, although other bacteria such asKlebsiella,Proteus mirabilis, and group B streptococcus can be involved", "", "", "", "", "", "");
                        ShapeDataProvider.Row(14, "Line", "", System.Nullable(1), "", "", System.Nullable(2), System.Nullable(5), "None", "Arrow", "Yes", "", "", "", "", "", "");
                        ShapeDataProvider.Row(15, "Line", "", System.Nullable(1), "", "", System.Nullable(2), System.Nullable(3), "None", "Arrow", "No", "", "", "", "", "", "");
                        ShapeDataProvider.Row(16, "Line", "", System.Nullable(1), "", "", System.Nullable(5), System.Nullable(4), "None", "Arrow", "", "", "", "", "", "", "");
                        ShapeDataProvider.Row(17, "Line", "", System.Nullable(1), "", "", System.Nullable(4), System.Nullable(6), "None", "Arrow", "", "", "", "", "", "", "");
                        ShapeDataProvider.Row(18, "Line", "", System.Nullable(1), "", "", System.Nullable(3), System.Nullable(7), "None", "Arrow", "", "", "", "", "", "", "")]

       let expectedSkeleton = Decision(NodeIndex 2, Process (NodeIndex 5, Process (NodeIndex 4, Terminator (NodeIndex 6))), Process (NodeIndex 3, Terminator (NodeIndex 7)))
       
       let actualSkeleton = skeletonParser inputRows
       
       writeActual actualSkeleton
       writeExpected expectedSkeleton
       
       Assert.True((actualSkeleton = expectedSkeleton))
       
    [<Fact>]
    let ``Testing - decisionParser`` () =
        let rows = [ShapeDataProvider.Row(1, "Page", "", System.Nullable(), "", "", System.Nullable(), System.Nullable(), "", "", "Page 1", "", "", "", "", "", "");
                    ShapeDataProvider.Row(2, "Decision", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","[Z33.1:Pregnant state, incidental]", "", "", "", "", "", "");
                    ShapeDataProvider.Row(3, "Process", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Grade D Recommendation", "", "", "", "", "", "");
                    ShapeDataProvider.Row(4, "Process", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Asymptomatic bacteriuria screening", "", "", "", "", "", "");
                    ShapeDataProvider.Row(5, "Process", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Grade B Recommendation", "", "", "", "", "", "");
                    ShapeDataProvider.Row(6, "Terminator", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Urine culture", "", "", "", "", "", "");
                    ShapeDataProvider.Row(7, "Terminator", "Flowchart Shapes", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Rejection", "", "", "", "", "", "");
                    ShapeDataProvider.Row(8, "Text", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Asymoptomatic Bacteuria", "", "", "", "", "", "");
                    ShapeDataProvider.Row(9, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Prevalence and Importance During pregnancy, physiologic changes that affect the urinary tract increase the risk of asymptomatic bacteriuria and symptomatic urinary tract infections, including pyelonephritis (a urinary tract infection in which one or both kidneys become infected).7Pyelonephritis is one of the most common nonobstetric reasons for hospitalization in pregnant women.8Pyelonephritis is associated with perinatal complications including septicemia, respiratory distress, low birth weight, and spontaneous preterm birth.", "", "", "", "", "", "");
                    ShapeDataProvider.Row(10, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Benefits of Screening Screening for and treatment of asymptomatic bacteriuria in pregnant persons has moderate net benefit in reducing perinatal complications.", "", "", "", "", "", "");
                    ShapeDataProvider.Row(11, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Disease Risk Factors The risk of developing asymptomatic bacteriuria varies by age, sex, and pregnancy status.6Because of the location and length of the female urethra, women are predisposed to infections of the urinary tract, including asymptomatic bacteriuria.5Physiologic changes in both pregnant and older women increase the risk of asymptomatic bacteriuria and a urinary tract infection.", "", "", "", "", "", "");
                    ShapeDataProvider.Row(12, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Screening Methods and Treatment Screening for asymptomatic bacteriuria during pregnancy is done with a urine culture at 12 to 16 weeks of gestation or at the first prenatal visit. Urine culture is currently recommended for screening in pregnancy and is the established method for diagnosis. Pregnant persons with asymptomatic bacteriuria usually receive antibiotic therapy, based on urine culture results and follow-up monitoring. The choice of antibacterial regimen for treatment of asymptomatic bacteriuria during pregnancy is based on safety in pregnancy and patterns of antimicrobial resistance in the particular setting.", "", "", "", "", "", "");
                    ShapeDataProvider.Row(13, "Sticky Note", "Standard", System.Nullable(1), "", "", System.Nullable(), System.Nullable(), "", "","Prevalence and Importance Asymptomatic bacteriuria occurs when the urinary tract is colonized with significant amounts of pathogenic bacteria, primarily from the gastrointestinal tract, in the absence of symptoms or signs of a urinary tract infection. The most common pathogen isEscherichia coli, although other bacteria such asKlebsiella,Proteus mirabilis, and group B streptococcus can be involved", "", "", "", "", "", "");
                    ShapeDataProvider.Row(14, "Line", "", System.Nullable(1), "", "", System.Nullable(2), System.Nullable(5), "None", "Arrow", "Yes", "", "", "", "", "", "");
                    ShapeDataProvider.Row(15, "Line", "", System.Nullable(1), "", "", System.Nullable(2), System.Nullable(3), "None", "Arrow", "No", "", "", "", "", "", "");
                    ShapeDataProvider.Row(16, "Line", "", System.Nullable(1), "", "", System.Nullable(5), System.Nullable(4), "None", "Arrow", "", "", "", "", "", "", "");
                    ShapeDataProvider.Row(17, "Line", "", System.Nullable(1), "", "", System.Nullable(4), System.Nullable(6), "None", "Arrow", "", "", "", "", "", "", "");
                    ShapeDataProvider.Row(18, "Line", "", System.Nullable(1), "", "", System.Nullable(3), System.Nullable(7), "None", "Arrow", "", "", "", "", "", "", "")]
        
        let dictMap = rows |> List.map (fun row -> NodeIndex row.Id, row) |> Map.ofList
        
        let (Decision(ni, yes, no)) = Decision(NodeIndex 2, Process(NodeIndex 5, Process(NodeIndex 4, Terminator(NodeIndex 6))), Process(NodeIndex 3, Terminator(NodeIndex 7)))
        
        let actualParsedDecision = dictMap.[ni].``Text Area 1`` |> tokenize |> decisionParser        
        let expectedParsedDecision = Singlet (MedicalCondition (ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
        
        writeActual actualParsedDecision
        writeExpected expectedParsedDecision
        
        Assert.True((actualParsedDecision = expectedParsedDecision))
        
    [<Fact>]
    let ``Testing - parseRecommendation`` () =
        let inputGrade = GradeB
        let inputText = "[GR.00050: Urine culture]"
        let inputPeriodicity = "every 2 years"
        let inputPath = __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Asymptomatic Bacteriuria\Asymptomatic Bacteriuria.csv"
        
        let actualParsedRecommendation = parseRecommendation inputGrade inputText inputPeriodicity inputPath 
        
        let expectedParsedRecommendation =  { ID = "GR.00050"; Type = Screening; Grade = GradeB
                                              Description = "Urine culture"; Periodicity = EveryXYears 2; ICD = None
                                              Details = { Importance = ""
                                                          Category = ""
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
        let inputPath = __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Asymptomatic Bacteriuria\Asymptomatic Bacteriuria.csv"
        let inputPaths = [inputPath; inputPath; inputPath; inputPath]
        
        let expectedParsedTerminator = [GuidelineProposal (Recommendation { ID = "GR.00050"; Type = Screening; Grade = GradeA
                                                                            Description = "Urine culture"
                                                                            Periodicity = Nothing; ICD = None
                                                                            Details = { Importance = ""
                                                                                        Category = ""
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
                                                                                        Category = ""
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
        let inputRecommendations: GuidelineRecommendation = Raw({ Text = "[GR.00050: Urine culture]"; Grade = NoGrade })
        let inputPath = __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Asymptomatic Bacteriuria\Asymptomatic Bacteriuria.csv"
        
        let actualParsedRecommendation = parseRawRecommendation (inputRecommendations, inputPath)
        
        let expectedParsedRecommendation = Recommendation  { ID = "GR.00050"; Type = Screening; Grade = NoGrade
                                                             Description = "Urine culture"
                                                             Periodicity = Nothing; ICD = None
                                                             Details = { Importance = ""
                                                                         Category = ""
                                                                         Why = ""
                                                                         What = ""
                                                                         Explanation = ""
                                                                         Risks = "" } }
        writeActual actualParsedRecommendation
        writeExpected expectedParsedRecommendation
        
        Assert.True((actualParsedRecommendation = expectedParsedRecommendation))
        
    [<Fact>]
    let ``Testing - guidelineParser`` () =
        let inputPath = __SOURCE_DIRECTORY__ + @"\..\guidelines\data\Asymptomatic Bacteriuria\Asymptomatic Bacteriuria.csv"
        //let inputPath = __SOURCE_DIRECTORY__ + @"\..\..\..\HBP-Experiments\HBP-Experiments.csv"
        
        let actualParsedGuideline = guidelineParser inputPath
        
        let expectedParsedGuideline = SelectionRules.Decision {| Branches = {| No = RejectionWithGrade GradeD;
                                                                Yes = GuidelineProposal(Recommendation { ID = "GR.00050"
                                                                                                         Type = Screening
                                                                                                         Grade = NoGrade
                                                                                                         Description = "Urine culture"
                                                                                                         Periodicity = Nothing
                                                                                                         ICD = None
                                                                                                         Details = { Importance = ""
                                                                                                                     Category = ""
                                                                                                                     Why = ""
                                                                                                                     What = ""
                                                                                                                     Explanation = ""
                                                                                                                     Risks = "" } }) |};
                                                     LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
                                                   |}
        writeActual actualParsedGuideline
        writeExpected expectedParsedGuideline
        
        Assert.True((expectedParsedGuideline = actualParsedGuideline))
        