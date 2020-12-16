module Tests

open System
open System.Collections.Generic
open Guidelines.Questions
open Xunit
open Xunit.Abstractions

open Guidelines
open Types
open Parser
open RoadmapGeneratorUtils
open QuestionGenerator
open RandomEntityGenerator
open Xunit.Sdk

type ParserTests(output: ITestOutputHelper) =
    let write result = output.WriteLine (sprintf "Result was %A" result)
    
    [<Fact>]
    let ``Testing parseGrade`` () =
                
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
        
        write actualGrades
        
        Assert.True((expectedGrades = actualGrades));

    [<Fact>]
    let ``Testing parseSex`` () =
       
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
        
        write actualGenders
        
        Assert.True((expectedGenders = actualGenders))
        
    [<Fact>]
    let ``Testing isICD10_CM`` () =
        let inputCodes = [
            "Z17";
            "C19.2";
            "S20.34";
            "F49.341"
            "R16.AD12";
            "FC9.3412";
            "GZ58ZZZ";
            "A32."; "AA2."; "AAA."
            "G43.F"; "G83.F2"; "L14.2F"; "999"; "D333"; "11"; "D"; "3"; "23A.2F";  
        ]
        
        let expectedValidCodes = [
            true; true; true; true; true; false; false; false; false; false
            true; true; true; false; false; false; false; false; false;
        ]
        
        let actualValidCodes = inputCodes |> List.map(fun code -> isICD10_CM code)
        
        write actualValidCodes
        
        Assert.True((expectedValidCodes = actualValidCodes))
        
    [<Fact>]
    let ``Testing isICD10_PCS`` () =
        let inputCodes = [
            "A23FK89";
            "Z19";
            "Z2034";
            "F49341";
            "GZ58ZZZ";
            "G43"; "G4"; "G"; "9"; "333"; "11"; "A23FI89"; "A23FKO";  
        ]
        
        let expectedValidCodes = [
            true; true; true; true; true; true; true;
            true; true; true; true; false; false;
        ]
        
        let actualValidCodes = inputCodes |> List.map(fun code -> isICD10_PCS code)
        
        write actualValidCodes
        
        Assert.True((expectedValidCodes = actualValidCodes))
        
    [<Fact>]
    let ``Testing parseICD`` () =
        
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
        
        write actualICD
        write beforeICD
        
        Assert.True((expectedICD = actualICD))
        Assert.True((beforeICD = actualICD))
        
type GuidelinesEncodingTests(output: ITestOutputHelper) =
    let write path guideline = output.WriteLine (sprintf "Testing Guideline: %s \n Encoding: \n %A \n" path guideline)
    
    let guidelinesLoader index =
        (DATADIR |> loadPaths).[index].GuidelinePath
        
    [<Fact>]
    let ``Testing - Lung Cancer Screening.csv`` () =
        // TODO: Warnings
        let logicalRules3 = OR(
                                Singlet(MedicalCondition(MedicalCondition.Other("F17.21 Nicotine dependence, cigarettes"))),
                                Singlet(Biometric(
                                                  Specified ("[[f7.211: nicotine dependence, cigarettes, in remission] and duration  of [f7.211: nicotine dependence, cigarettes, in remission]"),
                                                  LowerThanOrEqual,
                                                  { Value = 15M; UoM = Some "years]" }
                                                  )
                                )
                            )
        let logicalRules2 = Singlet(Biometric(Specified("pack-year"), GreaterThanOrEqual, { Value = 30M; UoM = None }))
        
        let logicalRules1 = AND(Singlet (Age (GreaterThanOrEqual, Years 55M)), Singlet (Age (LowerThanOrEqual, Years 80M)))
        let guidelineRecommendation = GuidelineProposal(
                                        Recommendation { Type = Screening
                                                         Grade = NoGrade
                                                         Description = "LDCT"
                                                         Periodicity = Nothing
                                                         ICD = None }
                                        )
        
        // TODO: "years]"
        let expectedGuideline = Decision ({|
            Branches = {| No = RejectionWithGrade(NoGrade);
                          Yes = Decision ({|
                                Branches = {| No = RejectionWithGrade(NoGrade);
                                            Yes = Decision ({|
                                                Branches = {| No = RejectionWithGrade(NoGrade);
                                                              Yes = guidelineRecommendation
                                                              |};
                                                LogicalRules = logicalRules3|}
                                                )
                                            |};
                                LogicalRules = logicalRules2 |})
                          |};
            LogicalRules = logicalRules1 |})
        
        let guidelinePath = guidelinesLoader 19
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
    
    [<Fact>]
    let ``Testing - Prevention of Dental Caries.csv`` () =
        
        let recommendation1 = { Type = Treatment
                                Grade = GradeB
                                Description = "Encounter for prophylactic fluoride administration"
                                Periodicity = Nothing
                                ICD = Some({ Code = "Z29.3"; Description = "Encounter for prophylactic fluoride administration" })
                                }
        let recommendation2 = { Type = Treatment
                                Grade = GradeB
                                Description = "topical fluoride varnish"
                                Periodicity = Nothing
                                ICD = None }
        
        let guidelineRecommendation3 = GuidelineProposal(GuidelineRecommendation.Multiple([recommendation1; recommendation2]))
        let guidelineRecommendation2 = GuidelineProposal(Recommendation ({
                                                                 Type = Treatment
                                                                 Grade = GradeB
                                                                 Description = "Encounter for prophylactic fluoride administration"
                                                                 Periodicity = Nothing
                                                                 ICD = Some ({ Code = "Z29.3"; Description = "Encounter for prophylactic fluoride administration" })
                                                                 }))
       
        let guidelineRecommendation1 = GuidelineProposal(Recommendation ({
                                                               Type = Treatment
                                                               Grade = NoGrade
                                                               Description = "topical fluoride varnish"
                                                               Periodicity = Nothing
                                                               ICD = None
                                                               }))
        
        let expectedGuideline =
            Decision ({|
                Branches = {| No = RejectionWithGrade(NoGrade);
                              Yes = Decision({|
                                Branches = {| No = Decision ({|
                                                        Branches = {| No = Delay
                                                                      Yes= guidelineRecommendation1 |};
                                                        LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other("primary tooth eruption"))) |});
                                            Yes = Decision({|
                                                    Branches = {|
                                                            No = RejectionWithGrade(NoGrade);
                                                            Yes = Decision ({|
                                                                   Branches = {| No = guidelineRecommendation2
                                                                                 Yes = guidelineRecommendation3 |};
                                                                    LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other("primary tooth eruption")))
                                                                |})
                                                        |};
                                                    LogicalRules = Singlet(Age(GreaterThan, Months 6M))
                                                |})
                                            |};
                                            LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other("water supply deficient in fluoride")))
                                        |})
                        |};
            LogicalRules = Singlet(Age (LowerThanOrEqual, Years 5M))
            |})
            
        let guidelinePath = guidelinesLoader 24
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
    
    [<Fact>]
    let ``Testing - Chlamydia and Gonorheea Screening.csv`` () =
        
        let multiple1 = { Type = Screening;
                         Grade = NoGrade;
                         Description = "NAAT for Chlamydia";
                         Periodicity = Nothing;
                         ICD = None };

        let multiple2 = { Type = Screening;
                             Grade = NoGrade;
                             Description = "NAAT for Gonorheea";
                             Periodicity = Nothing;
                             ICD = None };
        
        let guidelineRecommendation1 = Manifold([GuidelineProposal(Multiple([multiple1; multiple2])); Delay])
        //TODO: Why the \r in "inconsistent/rcondom use"
        let logicalRules1 =
          OR(
              Singlet(MedicalCondition(MedicalCondition.Other "partner with concurrent partners")),
              OR(Singlet(MedicalCondition(MedicalCondition.Other "new sex partners")),
                 OR(Singlet(MedicalCondition(MedicalCondition.Other "more than 1 sex partner")),
                    OR(Singlet(MedicalCondition(ICD { Code = "Z20.2"; Description = "Contact with and (suspected) exposure to infections with a predominantly sexual mode of transmission" })),
                       OR(Singlet(MedicalCondition(MedicalCondition.Other "transactional sex")),
                          OR(Singlet(MedicalCondition(MedicalCondition.Other "sexually transmitted infections")),
                             OR(Singlet(MedicalCondition(MedicalCondition.Other "history of sexually transmitted infections")),
                                OR(Singlet(MedicalCondition(ICD { Code = "Z65.1"; Description = "Imprisonment and other incarceration" })),
                                   OR(Singlet(MedicalCondition(MedicalCondition.Other "Military recruit")),
                                      AND(Singlet(MedicalCondition(MedicalCondition.Other "inconsistent\rcondom use")),
                                         AND(Singlet(MedicalCondition(MedicalCondition.Other "more than 1 sex partner")),
                                            Singlet(MedicalCondition(MedicalCondition.Other "partner with concurrent partners")
                                            )
                                         )
                                      )
                                   )
                                )
                             )
                          )
                       )
                    )
                 )
              )
          )
                
        let multiple3 = { Type = Screening;
                          Grade = NoGrade
                          Description = "NAAT for Chlamydia"
                          Periodicity = Nothing
                          ICD = None };

        let multiple4 = { Type = Screening;
                         Grade = NoGrade;
                         Description = "NAAT for Gonorheea";
                         Periodicity = Nothing;
                         ICD = None }

        let guidelineRecommendation2 = Manifold([GuidelineProposal(Multiple([multiple3; multiple4])); Delay])
        //TODO guidelineRecommendation2 seems equivalent to guidelineRecommendation1. Why do we have both?
        
        let expectedGuideline =
          Decision({| Branches = {| No = RejectionWithGrade(GradeI);
                                  Yes = Decision({| Branches = {| No = RejectionWithGrade(NoGrade);
                                                                Yes = Decision({| Branches = {| No = Decision({| Branches = {| No = RejectionWithGrade(NoGrade);
                                                                                                                               Yes = guidelineRecommendation1
                                                                                                                            |};
                                                                                                                LogicalRules = logicalRules1
                                                                                                                |});
                                                                                                Yes = guidelineRecommendation2
                                                                                            |};
                                                                                LogicalRules = Singlet(Age(LowerThanOrEqual,Years 24M))
                                                                                |})
                                                                |};
                                                    LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Sexually active"))
                                                |})
                                  |};
                    LogicalRules = Singlet (Sex Female) |})
          
        let guidelinePath = guidelinesLoader 9
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Diet and Physical Activity for Adults Without Known Risk Factors.csv`` () =

        let multiple1 = { Type = Behavior;
                      Grade = GradeC;
                      Description = "Dietary counseling and surveillance";
                      Periodicity = Nothing;
                      ICD = Some({ Code = "Z71.3"; Description = "Dietary counseling and surveillance" }) }
        let multiple2 = { Type = Behavior;
                          Grade = GradeC;
                          Description = "Exercise counseling";
                          Periodicity = Nothing;
                          ICD = Some({ Code = "Z71.82"; Description = "Exercise counseling" }) }
        
        let logicalRules1 = OR(Singlet(MedicalCondition (ICD ({ Code = "E66.9"; Description = "Obesity, unspecified" }))),
                                 OR(Singlet(MedicalCondition(ICD({ Code = "I10"; Description = "Essential (primary ) hypertension" }))),
                                    OR(Singlet(MedicalCondition(ICD({ Code = "E78.5"; Description = "Hyperlipidemia, unspecified" }))),
                                       OR(Singlet(MedicalCondition(ICD({ Code = "R73.09"; Description ="Other abnormal glucose" }))),
                                          Singlet(MedicalCondition(ICD({ Code = "E08-E13"; Description ="Diabetes mellitus" })))
                                       )
                                    )
                                 )
                            )
        let expectedGuideline =
            Decision({| Branches = {| No = RejectionWithGrade NoGrade;
                                      Yes = Decision({| Branches = {| No = RejectionWithGrade NoGrade;
                                                                      Yes = Decision({| Branches = {| No = RejectionWithGrade(NoGrade);
                                                                                                      Yes = GuidelineProposal(Multiple ([multiple1; multiple2]))
                                                                                                    |};
                                                                                        LogicalRules = Singlet(
                                                                                                MedicalCondition(
                                                                                                    MedicalCondition.Other "Interested and ready to make behavioral changes"
                                                                                                )
                                                                                                     )
                                                                                     |}) 
                                                                    |};
                                                        LogicalRules = logicalRules1
                                                    |}) 
                                   |};
                       LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 18M))
                    |})
            
        let guidelinePath = guidelinesLoader 12
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Vision in Children Ages 6 Months to 5 Years.csv`` () =

        let expectedGuideline =
                Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                          Yes = Decision {| Branches = {| No = RejectionWithGrade GradeI;
                                                                          Yes = GuidelineProposal(Multiple[{ Type = Screening;
                                                                                                              Grade = NoGrade;
                                                                                                              Description ="Visual acuity tests";
                                                                                                              Periodicity = Nothing;
                                                                                                              ICD = None };
                                                                                                            { Type = Screening;
                                                                                                              Grade = NoGrade;
                                                                                                              Description = "Ocular alignment tests";
                                                                                                              Periodicity = Nothing;
                                                                                                              ICD = None };
                                                                                                            { Type = Screening;
                                                                                                              Grade = NoGrade;
                                                                                                              Description = "Steroacuity tests";
                                                                                                              Periodicity = Nothing;
                                                                                                              ICD = None }
                                                                                                            ]
                                                                                                )
                                                                         |};
                                                           LogicalRules = Singlet(Age(GreaterThanOrEqual, Years 3M))
                                                           |}
                                        |};
                             LogicalRules = Singlet(Age(LowerThanOrEqual, Years 5M)) |}
        let guidelinePath = guidelinesLoader 36
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Tuberculosis Screening.csv`` () =

        let expectedGuideline =
                 Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                           Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                          Yes = GuidelineProposal(Single [{ Type = Screening;
                                                                                                                                            Grade = NoGrade;
                                                                                                                                            Description = "TST";
                                                                                                                                            Periodicity = Nothing;
                                                                                                                                            ICD = None };
                                                                                                                                          { Type = Screening;
                                                                                                                                            Grade = NoGrade;
                                                                                                                                            Description = "IGRA";
                                                                                                                                            Periodicity = Nothing;
                                                                                                                                            ICD = None }
                                                                                                                                          ]
                                                                                                                                )
                                                                                                        |};
                                                                                            LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "has lived in high risk TB congregate settings"))
                                                                                           |};
                                                                         Yes = GuidelineProposal(Single[{ Type = Screening;
                                                                                                          Grade = NoGrade;
                                                                                                          Description = "TST";
                                                                                                          Periodicity = Nothing;
                                                                                                          ICD = None };
                                                                                                        { Type = Screening;
                                                                                                          Grade = NoGrade;
                                                                                                          Description = "IGRA";
                                                                                                          Periodicity = Nothing;
                                                                                                          ICD = None }
                                                                                                        ]
                                                                                                )
                                                                         |};
                                                            LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "born in country with increased TB prevalence")),
                                                                             Singlet(MedicalCondition(MedicalCondition.Other "has lived in country with increased TB prevalence"))
                                                                             )
                                                            |}
                                            |};
                            LogicalRules = AND(Singlet(Age(GreaterThanOrEqual, Years 18M)),
                                               Not(Singlet(MedicalCondition (MedicalCondition.Other "Symptoms of tuberculosis")))
                                               )
                            |}
        let guidelinePath = guidelinesLoader 34
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Preeclampsia.csv`` () =

        let expectedGuideline =
                          Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                    Yes = Decision {| Branches = {| No = Delay;
                                                                                    Yes = GuidelineProposal(Recommendation{ Type = Screening;
                                                                                                                             Grade = NoGrade;
                                                                                                                             Description = "Repeated [Blood pressure measurement]";
                                                                                                                             Periodicity = Nothing;
                                                                                                                             ICD = None }
                                                                                                            )
                                                                                 |};
                                                                      LogicalRules = Singlet(MedicalCondition(ICD { Code = "R03.0"
                                                                                                                    Description = "Elevated blood-presure reading, without diagnosis of hypertension" }
                                                                                                            )
                                                                                            )
                                                                    |}
                                                |};
                                      LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
                                    |}
        let guidelinePath = guidelinesLoader 23
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Diet and Physical Activity for Adults with Risk Factors.csv`` () =
        
        let guidelineProposal1 = GuidelineProposal(Recommendation {   Type = Behavior;
                                                                      Grade = NoGrade;
                                                                      Description = "Tobacco abuse counseling";
                                                                      Periodicity = Nothing;
                                                                      ICD = Some { Code = "Z71.6"; Description = "Tobacco abuse counseling" }
                                                                  }
                                                  )
        
        let guidelineProposal2 = GuidelineProposal(Multiple[{Type = Behavior;
                                                             Grade = GradeB;
                                                             Description = "Dietary counseling and surveillance";
                                                             Periodicity = Nothing;
                                                             ICD = Some{ Code = "Z71.3"; Description = "Dietary counseling and surveillance" }
                                                         };
                                                           { Type = Behavior;
                                                             Grade = GradeB;
                                                             Description = "Exercise counseling";
                                                             Periodicity = Nothing;
                                                             ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" }
                                                           }
                                                         ]
                                                )
        
        let logicalRules1 = OR(Singlet(MedicalCondition(ICD { Code = "I10"; Description = "Essential (primary ) hypertension" })),
                                OR(Singlet(MedicalCondition(ICD { Code = "E78.5"; Description = "Hyperlipidemia, unspecified" })),
                                   OR(Singlet(MedicalCondition(ICD { Code = "E88.81"; Description = "Metabolic syndrome" })),
                                      Singlet(MedicalCondition(ICD { Code = "R73"; Description = "Elevated blood glucose level" })))))
        
        let decision1 = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                 Yes = guidelineProposal1
                                                                                        |};
                                                                    LogicalRules = Singlet(MedicalCondition( ICD { Code = "F17.200"; Description = "Nicotine dependence, unspecified, uncomplicated" }))
                                                                |};
                                                  Yes = guidelineProposal2
                                                |};
                                    LogicalRules = logicalRules1
                                 |}
                                 
        let guidelineProposal3 = GuidelineProposal(Multiple[{Type = Behavior;
                                                             Grade = GradeB;
                                                             Description = "Dietary counseling and surveillance";
                                                             Periodicity = Nothing;
                                                             ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" }
                                                            };
                                                           { Type = Behavior
                                                             Grade = GradeB
                                                             Description = "Exercise counseling"
                                                             Periodicity = Nothing
                                                             ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" }
                                                            }
                                                           ]
                                                 )
        //TODO logicalRules2 seems identical to logicalRules1
        let logicalRules2 = OR(Singlet(MedicalCondition(ICD { Code = "I10"; Description = "Essential (primary ) hypertension" })),
                              OR(Singlet(MedicalCondition(ICD { Code = "E78.5"; Description = "Hyperlipidemia, unspecified" })),
                                 OR(Singlet(MedicalCondition(ICD { Code = "E88.81"; Description = "Metabolic syndrome" })),
                                    Singlet(MedicalCondition(ICD { Code = "R73"; Description = "Elevated blood glucose level" }))
                                    )
                                 )
                              )
        
        let guidelineProposal4 = GuidelineProposal(
                                    Recommendation { Type = Screening;
                                                     Grade = NoGrade;
                                                     Description = "Encounter for screening for nutritional, metabolic and other endocrine disorders";
                                                     Periodicity = Nothing;
                                                     ICD = Some { Code = "Z13.2"; Description = "Encounter for screening for nutritional, metabolic and other endocrine disorders" } })
        
        let guidelineProposal5 = GuidelineProposal(Recommendation{Type = Behavior;
                                                                  Grade = NoGrade;
                                                                  Description = "Tobacco abuse counseling";
                                                                  Periodicity = Nothing;
                                                                  ICD = Some { Code = "Z71.6"; Description = "Tobacco abuse counseling" } })
        
        let decision2 =
                Decision {| Branches = {| No = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                        Yes = guidelineProposal5
                                                                                          |};
                                                                                           LogicalRules = Singlet(MedicalCondition(
                                                                                                                    ICD { Code = "F17.200"
                                                                                                                          Description = "Nicotine dependence, unspecified, uncomplicated" }
                                                                                                                                  
                                                                                                                   )
                                                                                                          )
                                                                                       |};
                                                                         Yes = guidelineProposal3
                                                                      |};
                                                           LogicalRules = logicalRules2
                                                        |};
                                          Yes = guidelineProposal4
                                       |};
                            LogicalRules = Singlet(Score(BMI, GreaterThanOrEqual, 30M))
                        |}
        
        let manifold1 = Manifold[ decision1; decision2 ]
        
        let guidelineProposal6 = GuidelineProposal(Recommendation { Type = Behavior;
                                                                    Grade = NoGrade;
                                                                    Description = "Tobacco abuse counseling";
                                                                    Periodicity = Nothing;
                                                                    ICD = Some { Code = "Z71.6"; Description = "Tobacco abuse counseling" }
                                                                 }
                                                )

        let expectedGuideline =     
            Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                      Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                     Yes = guidelineProposal6
                                                                                                  |};
                                                                                       LogicalRules = Singlet(MedicalCondition(ICD { Code = "F17.200"; Description = "Nicotine dependence, unspecified, uncomplicated" }))
                                                                                    |};
                                                                      Yes = manifold1
                                                                      |}; 
                                                            LogicalRules = Singlet(Score(BMI, GreaterThanOrEqual, 25M)) |}
                                      |};
                            LogicalRules = Singlet(Age(GreaterThanOrEqual, Years 18M))
            |} 
        let guidelinePath = guidelinesLoader 13
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Gestational Diabetes Mellitus.csv`` () =
        
        let guidelineProposal1 = GuidelineProposal(Recommendation{ Type = Screening;
                                                                   Grade = NoGrade;
                                                                   Description = "Oral glucose tolerance test";
                                                                   Periodicity = Nothing;
                                                                   ICD = None;
                                                                   })
        
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                  Yes = GuidelineProposal(Recommendation{ Type = Screening;
                                                                                          Grade = NoGrade;
                                                                                          Description = "Oral glucose tolerance test";
                                                                                          Periodicity = Nothing;
                                                                                          ICD = None
                                                                                         }
                                                                        )
                                                |};
                                    LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "oral glucose challenge test"))
                                 |}
                                 
        let logicalRules1 = OR(Singlet(MedicalCondition(ICD { Code = "E10"; Description = "Type 1 diabetes mellitus" })),
                                Singlet(MedicalCondition(ICD { Code = "E11"; Description = "Type 2 diabetes mellitus" })))

        let expectedGuideline =
             Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                       Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade GradeI;
                                                                                                      Yes = Decision {| Branches = {|
                                                                                                                                    No = guidelineProposal1;                   
                                                                                                                                    Yes = decision1
                                                                                                                                     |};
                                                                                                                        LogicalRules = Singlet(Biometric(Specified "weeks of gestation", LowerThan, { Value = 28M; UoM = Some "weeks" }))
                                                                                                                    |}
                                                                                                    |};
                                                                                        LogicalRules = Singlet(Biometric(Specified "weeks of gestation", GreaterThan, { Value = 24M; UoM = Some "weeks" }))
                                                                        |};
                                                                        Yes = RejectionWithGrade NoGrade
                                                                      |};
                                                            LogicalRules = logicalRules1
                                                            |}
                                    |};
                        LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
            |}
        let guidelinePath = guidelinesLoader 14
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Osteoporosis Screening.csv`` () =
        
        let guidelineProposal1 = GuidelineProposal(Single [{Type = Screening;
                                                            Grade = NoGrade;
                                                            Description = "Central DXA";
                                                            Periodicity = Nothing;
                                                            ICD = None};
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Peripheral DXA";
                                                             Periodicity = Nothing;
                                                             ICD = None};
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "QUS";
                                                             Periodicity = Nothing;
                                                             ICD = None }])
        
        let logicalRules1 = Not(OR(Singlet(MedicalCondition(MedicalCondition.Other "metabolic bone disease")),
                               OR(Singlet(MedicalCondition(MedicalCondition.Other "untreated hyperthyroidism")),
                                  OR(Singlet(MedicalCondition(ICD { Code ="Z79.5"; Description = "Long term (current) use of steroids" })),
                                     OR(Singlet(MedicalCondition(ICD { Code = "Z79.811"; Description = "Long term (current) use of aromatase inhibitors" })),
                                        Singlet(MedicalCondition(ICD { Code = "Z79.818"; Description = "Long term (current) use of other agents affecting estrogen receptors and estrogen levels" })))))))

        let logicalRules2 = OR(Singlet(Biometric(Specified "ost score", LowerThan, { Value = 2M; UoM = None })),
                              OR(Singlet(Biometric(Specified "ai score", GreaterThanOrEqual, { Value = 9M; UoM = None })),
                                 OR(Singlet(Biometric(Specified "osiris score", LowerThan, { Value = 1M; UoM = None })),
                                    OR(Singlet(MedicalCondition(MedicalCondition.Other "SC")),
                                       OR(Singlet(Biometric(Specified "e score", GreaterThanOrEqual, { Value = 6M; UoM = None })),
                                          Singlet(Biometric(Specified "frax", GreaterThanOrEqual, { Value = 9.3M; UoM = None })))))))
        
        let logicalRules3 = OR(Singlet(MedicalCondition(MedicalCondition.Other "Parental history of hip fracture")),
                                OR(Singlet(MedicalCondition(ICD { Code = "F10.10"; Description = "Alcohol abuse, uncomplicated" })),
                                   OR(Singlet(MedicalCondition(ICD { Code = "F17.200"; Description = "Nicotine dependence, unspecified, uncomplicated" })),
                                      Singlet(MedicalCondition(ICD { Code = "R63.6"; Description = "Underweight" })))))
        
        let guidelineProposal2 = GuidelineProposal(Single [{ Type = Screening;
                                                           Grade = NoGrade;
                                                           Description = "Central DXA";
                                                           Periodicity = Nothing;
                                                           ICD = None };
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Peripheral DXA";
                                                             Periodicity = Nothing;
                                                             ICD = None }
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "QUS";
                                                             Periodicity = Nothing;
                                                             ICD = None }])
        
        let logicalRules4 = Not(OR(Singlet(MedicalCondition(MedicalCondition.Other "metabolic bone disease")),
                               OR(Singlet(MedicalCondition(MedicalCondition.Other "untreated hyperthyroidism")),
                                  OR(Singlet(MedicalCondition(ICD { Code = "Z79.5"; Description = "Long term (current) use of steroids" })),
                                     OR(Singlet(MedicalCondition(ICD { Code = "Z79.811"; Description = "Long term (current) use of aromatase inhibitors" })),
                                        Singlet(MedicalCondition(ICD { Code = "Z79.818"; Description = "Long term (current) use of other agents affecting estrogen receptors and estrogen levels" })))))))

        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                      Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                                                                                     Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                                                                                                                     Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                                                                                                                                                     Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                                                                                                                                                                                     Yes = guidelineProposal1
                                                                                                                                                                                                     |};
                                                                                                                                                                                       LogicalRules = logicalRules1
                                                                                                                                                                                    |}
                                                                                                                                                                  |};
                                                                                                                                                     LogicalRules = logicalRules2
                                                                                                                                                     |}
                                                                                                                                  |};
                                                                                                                       LogicalRules = logicalRules3
                                                                                                                     |}
                                                                                                  |};
                                                                                       LogicalRules = Singlet(MedicalCondition(ICD { Code = "N95.1"; Description = "Menopausal and female climacteric states" }))
                                                                                    |};
                                                                     Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                     Yes = guidelineProposal2
                                                                                                  |};
                                                                                       LogicalRules = logicalRules4
                                                                                    |}
                                                              |};
                                                   LogicalRules = Singlet(Age (GreaterThanOrEqual, Years 65M))
                                        |}
                                    |};
                          LogicalRules = Singlet (Sex Female)
            |} 
        let guidelinePath = guidelinesLoader 21
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Obesity in Children and Adolescents.csv`` () =
        
        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                      Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                      Yes = GuidelineProposal(Multiple [{ Type = Behavior
                                                                                                          Grade = NoGrade
                                                                                                          Description = "Exercise counseling"
                                                                                                          Periodicity = Nothing
                                                                                                          ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" }};
                                                                                                        { Type = Behavior
                                                                                                          Grade = NoGrade
                                                                                                          Description = "Dietary counseling and surveillance"
                                                                                                          Periodicity = Nothing
                                                                                                          ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" } }
                                                                                                        ]
                                                                                              )
                                                                    |};
                                                         LogicalRules = Singlet(MedicalCondition(ICD { Code = "E66.9"; Description = "Obesity, unspecified" }))
                                                       |}
                                  |};
                         LogicalRules = AND(Singlet (Age (GreaterThanOrEqual, Years 6M)), Singlet (Age (LowerThan, Years 18M)))
                       |}
        let guidelinePath = guidelinesLoader 20
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
            
    [<Fact>]
    let ``Testing - Cancer (Genetic testing).csv`` () =
        
        let expectedGuideline =
             Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                       Yes = Decision {| Branches = {| No = RejectionWithGrade GradeD;
                                                                       Yes = GuidelineProposal(Recommendation { Type = Behavior
                                                                                                                Grade = GradeB
                                                                                                                Description = "Encounter for nonprocreative genetic counseling"
                                                                                                                Periodicity = Nothing
                                                                                                                ICD = Some { Code = "Z71.83"; Description = "Encounter for nonprocreative genetic counseling" } })
                                                                     |};
                                                        LogicalRules = OR(Singlet(MedicalCondition(ICD { Code = "Z80.3"; Description = "Family history of malignant neoplasm of brest" })),
                                                                         OR(Singlet(MedicalCondition(ICD { Code = "Z85.43"; Description = "Personal history of malignant neoplasm of ovary" })),
                                                                            OR(Singlet(MedicalCondition(ICD { Code = "Z85.44"; Description = "Personal history of malignant neoplasm of other female genital organs" })),
                                                                               OR(Singlet(MedicalCondition(MedicalCondition.Other "family history of peritoneal cancer")),
                                                                                  Singlet(MedicalCondition(MedicalCondition.Other "family history of  BRCA 1/2 gene mutations"))))))
                                                        |}
                                    |};
                         LogicalRules = Singlet (Sex Female)
                      |}

        let guidelinePath = guidelinesLoader 6
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Screening for Depression in Children and Adolescents.csv`` () =
        
        let expectedGuideline =
             Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                       Yes = Decision {| Branches = {| No = RejectionWithGrade GradeI
                                                                       Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                                                                                       Yes = GuidelineProposal(Multiple [{ Type = Treatment;
                                                                                                                                           Grade = NoGrade;
                                                                                                                                           Description = "pharmacotherapy";
                                                                                                                                           Periodicity = Nothing;
                                                                                                                                           ICD = None };
                                                                                                                                           { Type = Treatment;
                                                                                                                                             Grade = NoGrade;
                                                                                                                                             Description = "Individual Psychotherapy, Interpersonal";
                                                                                                                                             Periodicity = Nothing;
                                                                                                                                             ICD = Some { Code = "GZ53ZZZ"; Description = "Individual Psychotherapy, Interpersonal" } };
                                                                                                                                           { Type = Treatment;
                                                                                                                                             Grade = NoGrade;
                                                                                                                                             Description = "collaborative care";
                                                                                                                                             Periodicity = Nothing;
                                                                                                                                             ICD = None };
                                                                                                                                           { Type = Treatment;
                                                                                                                                             Grade = NoGrade;
                                                                                                                                             Description = "Individual Psychotherapy, Interpersonal";
                                                                                                                                             Periodicity = Nothing;
                                                                                                                                             ICD = Some { Code = "GZ53ZZZ"; Description = "Individual Psychotherapy, Interpersonal" } }
                                                                                                                                           ]
                                                                                                                                )
                                                                                                      |};
                                                                                           LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "PHQ-A")),
                                                                                                            Singlet(MedicalCondition(MedicalCondition.Other "BDI")))
                                                                                           |}
                                                                    |};
                                                            LogicalRules = Singlet(Age (GreaterThanOrEqual, Years 12M))
                                                        |}
                                    |};
                 LogicalRules = Singlet (Age (LowerThan, Years 18M)) |}

        let guidelinePath = guidelinesLoader 28
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Unhealthy Alcohol Use.csv`` () =
        
        let expectedGuideline =
              Decision {| Branches = {| No = Rejection;
                                        Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                        Yes = GuidelineProposal(Recommendation { Type = Behavior
                                                                                                                 Grade = NoGrade
                                                                                                                 Description = "Alcohol abuse counseling and surveillance"
                                                                                                                 Periodicity = Nothing
                                                                                                                 ICD = Some { Code = "Z71.4"
                                                                                                                              Description = "Alcohol abuse counseling and surveillance" } }
                                                                        )
                                                                     |};
                                                            LogicalRules = OR(Singlet(MedicalCondition(ICD { Code = "Z13.39"
                                                                                                             Description = "Encounter for screening examination for other mental health and behavioral disorders" })),
                                                                             OR(Singlet(MedicalCondition(MedicalCondition.Other "AUDIT-C")),
                                                                                Singlet(MedicalCondition (MedicalCondition.Other "SASQ"))))
                                                        |}
                                     |};
                            LogicalRules = OR(Singlet(Age(GreaterThan, Years 18M)),
                                              Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })))
                        |}

        let guidelinePath = guidelinesLoader 35
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]      
    let ``Testing - HBP.csv`` () =
        
        let guidelineProposal1 = GuidelineProposal(Single [{ Type = Screening;
                                                           Grade = NoGrade;
                                                           Description = "Ambulatory blood pressure measurement";
                                                           Periodicity = Nothing;
                                                           ICD = None };
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Home blood pressure measurement";
                                                             Periodicity = Nothing;
                                                             ICD = None }])
        let guidelineProposal2 = GuidelineProposal(Single [{ Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Ambulatory blood pressure measurement";
                                                             Periodicity = Nothing;
                                                             ICD = None };
                                                             { Type = Screening;
                                                               Grade = NoGrade;
                                                               Description = "Home blood pressure measurement";
                                                               Periodicity = Nothing;
                                                               ICD = None }])
        let logicalRules1 = Singlet(MedicalCondition(ICD { Code = "R03.0"; Description = "Elevated blood-presure reading, without diagnosis of hypertension" }))
        
        let logicalRules2 = Singlet(MedicalCondition(ICD { Code = "R03.0"; Description = "Elevated blood-presure reading, without diagnosis of hypertension" }))
        
        let logicalRules3 = OR(Singlet(Biometric(Specified "systolic blood pressure", GreaterThanOrEqual, { Value = 130M; UoM = Some "mmHg" })),
                               OR(Singlet(Biometric(Specified "diastolic blood pressure", GreaterThanOrEqual, { Value = 85M; UoM = Some "mmHg" })),
                                  OR(Singlet(MedicalCondition(ICD { Code = "E66.9"; Description = "Obesity, unspecified" })),
                                     OR(Singlet(MedicalCondition(ICD { Code = "E66.3"; Description = "Overweight" })),
                                        Singlet(MedicalCondition(MedicalCondition.Other "African Americans"))))))
        
        let guidelineProposal3 = GuidelineProposal(Single [{ Type = Screening;
                                                            Grade = NoGrade;
                                                            Description = "Ambulatory blood pressure measurement";
                                                            Periodicity = Nothing;
                                                            ICD = None };
                                                            { Type = Screening;
                                                              Grade = NoGrade;
                                                              Description = "Home blood pressure measurement";
                                                              Periodicity = Nothing;
                                                              ICD = None }])
        
        let logicalRules4 = Singlet(MedicalCondition(ICD { Code = "R03.0"; Description = "Elevated blood-presure reading, without diagnosis of hypertension" }))
        
        let expectedGuideline =
             Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                       Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                                                     Yes = guidelineProposal1
                                                                                                                                   |};
                                                                                                                       LogicalRules = logicalRules1
                                                                                                                    |};
                                                                                                       Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                                                       Yes = guidelineProposal2
                                                                                                                                       |};
                                                                                                                        LogicalRules = logicalRules2
                                                                                                                      |}
                                                                                                    |};
                                                                                          LogicalRules = logicalRules3
                                                                                         |};
                                                                           Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                           Yes = guidelineProposal3
                                                                                                          |};
                                                                                            LogicalRules = logicalRules4
                                                                                         |};
                                                                        |};
                                                        LogicalRules = Singlet(Age(GreaterThanOrEqual, Years 40M))
                                                        |}
                                                        |};
                LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 18M))
                |}

        let guidelinePath = guidelinesLoader 15
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Colorectal Cancer Screening.csv`` () =
        
        let guidelineProposal1 = GuidelineProposal(Single [{ Type = Screening;
                                                           Grade = NoGrade;
                                                           Description = "Fecal occult blood test";
                                                           Periodicity = Nothing;
                                                           ICD = None };
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Fecal immunochemical test";
                                                             Periodicity = Nothing;
                                                             ICD = None };
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Fecal DNA test";
                                                             Periodicity = Nothing;
                                                             ICD = None };
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Flexible sigmoidoscopy";
                                                             Periodicity = Nothing;
                                                             ICD = None };
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Colonoscopy";
                                                             Periodicity = Nothing;
                                                             ICD = None }
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "CT Colonography";
                                                             Periodicity = Nothing;
                                                             ICD = None }])
        
        let logicalRules1 = OR(Singlet (MedicalCondition(MedicalCondition.Other "Lynch Syndrome")),
                                   OR(Singlet(MedicalCondition(MedicalCondition.Other "Family history of Lynch Syndrome or Familial adenomatous polyposis")),
                                      OR(Singlet(MedicalCondition(ICD { Code = "D12"; Description = "Benign neoplasm of colon, rectum, anus and anal canal" })),
                                         OR(Singlet(MedicalCondition(MedicalCondition.Other "Family history of colorectal cancer")),
                                            OR(Singlet(MedicalCondition(MedicalCondition.Other "Z85.03 Personal history of malignant neoplasm of large intestine")),
                                               OR(Singlet(MedicalCondition(MedicalCondition.Other "Z85.04Personal history of malignant neoplasm of rectum, rectosigmoid junction, and anus")),
                                                  OR(Singlet(MedicalCondition(ICD { Code = "C18 "; Description = "Malignant neoplasm of colon" })),
                                                     OR(Singlet(MedicalCondition(ICD { Code = "C19"; Description = "Malignant neoplasm of rectosigmoid junction" })),
                                                        OR(Singlet(MedicalCondition(ICD { Code = "C20 "; Description = "Malignant neoplasm of rectum" })),
                                                           OR(Singlet(MedicalCondition(ICD { Code = "C21"; Description = "Malignant neoplasm of anus and anal canal" })),
                                                              OR(Singlet(MedicalCondition(ICD { Code = "K50"; Description = "Crohn's disease" })),
                                                                 Singlet(MedicalCondition(ICD { Code = "K51"; Description = "Ulcerative colitis" })))))))))))))
        
        let guidelineProposal2 = GuidelineProposal(Recommendation { Type = Screening;
                                                                   Grade = GradeC;
                                                                   Description = "Individualized follow-up";
                                                                   Periodicity = Nothing;
                                                                   ICD = None })
        
        let guidelineProposal3 = GuidelineProposal(Recommendation { Type = Screening;
                                                                    Grade = NoGrade;
                                                                    Description = "Other guideline";
                                                                    Periodicity = Nothing;
                                                                    ICD = None })
        
        let expectedGuideline =
             Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                      Yes = Decision {| Branches = {| No = guidelineProposal1;
                                                                                                      Yes = guidelineProposal2;
                                                                                                   |};
                                                                                        LogicalRules = Singlet(Age (GreaterThan, Years 75M))
                                                                                      |}
                                                                    |};
                                                        LogicalRules = AND(Singlet(Age(GreaterThanOrEqual, Years 50M)), Singlet (Age(LowerThanOrEqual, Years 85M)))
                                                     |};
                                       Yes = guidelineProposal3
                                    |};
                  LogicalRules = logicalRules1
                  |} 


        let guidelinePath = guidelinesLoader 10
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Tobacco Smoking Cessation (Unique).csv`` () =
        
        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                      Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                      Yes = Manifold [GuidelineProposal(Recommendation { Type = Behavior;
                                                                                                                         Grade = NoGrade;
                                                                                                                         Description = "Tobacco abuse counseling";
                                                                                                                         Periodicity = Nothing;
                                                                                                                         ICD = Some { Code = "Z71.6"; Description = "Tobacco abuse counseling" } });
                                                                                     GuidelineProposal(Recommendation { Type = Behavior;
                                                                                                                        Grade = NoGrade;
                                                                                                                        Description = "Electronic Nicotine Delivery Systems";
                                                                                                                        Periodicity = Nothing;
                                                                                                                        ICD = None });
                                                                                     Decision {| Branches = {| No = GuidelineProposal(Single [{ Type = Behavior;
                                                                                                                                                Grade = NoGrade;
                                                                                                                                                Description = "Nicotine Replacement";
                                                                                                                                                Periodicity = Nothing;
                                                                                                                                                ICD = Some { Code = "HZ80"; Description = "Nicotine Replacement" }};
                                                                                                                                             { Type = Treatment;
                                                                                                                                               Grade = NoGrade;
                                                                                                                                               Description = "Bupropion";
                                                                                                                                               Periodicity = Nothing;
                                                                                                                                               ICD = Some { Code = "HZ87"; Description = "Bupropion" } };
                                                                                                                                             { Type = Treatment;
                                                                                                                                               Grade = NoGrade;
                                                                                                                                               Description = "Varenicline treatment";
                                                                                                                                               Periodicity = Nothing;
                                                                                                                                               ICD = None }]);
                                                                                                                Yes = RejectionWithGrade NoGrade |};
                                                                                                 LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
                                                                                               |}]
                                                                      |};
                                                          LogicalRules = Singlet(MedicalCondition(ICD { Code = "F17.21"; Description = "Nicotine dependence, cigarettes" }))
                                                        |}
                                  |};
                        LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 18M))
            |} 


        let guidelinePath = guidelinesLoader 33
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Behavioral Weight Loss Interventions to Prevent Obesity-Related Morbidity and Mortality in Adults.csv`` () =
        
        let guidelineProposal1 = GuidelineProposal(Multiple [{ Type = Behavior;
                                                            Grade = GradeB;
                                                            Description = "Dietary counseling and surveillance";
                                                            Periodicity = Nothing;
                                                            ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" } };
                                                            { Type = Behavior;
                                                              Grade = GradeB;
                                                              Description = "Exercise counseling";
                                                              Periodicity = Nothing;
                                                              ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" } }])
        let guidelineProposal2 = GuidelineProposal(Recommendation { Type = Screening;
                                                                   Grade = NoGrade;
                                                                   Description = "individualized decision";
                                                                   Periodicity = Nothing;
                                                                   ICD = None })
        
        let guidelineProposal3 = GuidelineProposal(Multiple [{ Type = Behavior;
                                                             Grade = NoGrade;
                                                             Description = "Dietary counseling and surveillance";
                                                             Periodicity = Nothing;
                                                             ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" } };
                                                            { Type = Behavior;
                                                              Grade = NoGrade;
                                                              Description = "Exercise counseling";
                                                              Periodicity = Nothing;
                                                              ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" } }])
        
        let logicalRules1 = OR(Singlet(MedicalCondition(ICD { Code = "I10"; Description = "Essential (primary ) hypertension" })),
                              OR(Singlet(MedicalCondition(ICD { Code = "E78.5"; Description = "Hyperlipidemia, unspecified" })),
                                 OR(Singlet(MedicalCondition(ICD { Code = "R73"; Description = "Elevated blood glucose level" })),
                                    Singlet(MedicalCondition(MedicalCondition.Other "E08-E13 Diabetes mellitus")))))
        
        let guidelineProposal4 = GuidelineProposal(Recommendation { Type = Screening;
                                                                 Grade = NoGrade;
                                                                 Description = "individualized decision";
                                                                 Periodicity = Nothing;
                                                                 ICD = None })
        
        let guidelineProposal5 =  GuidelineProposal(Multiple [ { Type = Behavior
                                                                 Grade = NoGrade
                                                                 Description = "Dietary counseling and surveillance"
                                                                 Periodicity = Nothing
                                                                 ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" } }
                                                               { Type = Behavior
                                                                 Grade = NoGrade
                                                                 Description = "Exercise counseling"
                                                                 Periodicity = Nothing
                                                                 ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" } }]) 

        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                      Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = Decision {| Branches = {| No = Rejection;
                                                                                                                                    Yes = guidelineProposal1 |};
                                                                                                                       LogicalRules = Singlet(Score(BMI, GreaterThanOrEqual, 30M)) |};
                                                                                                     Yes = Decision {| Branches = {| No = guidelineProposal2;
                                                                                                                                     Yes = guidelineProposal3
                                                                                                                                  |};
                                                                                                                       LogicalRules = logicalRules1
                                                                                                                     |}
                                                                                                  |};
                                                                                       LogicalRules = AND(Singlet(Score(BMI, GreaterThanOrEqual, 25M)), Singlet(Score(BMI, LowerThan, 30M)))
                                                                                     |};
                                                                      Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = guidelineProposal4;
                                                                                                                                     Yes = guidelineProposal5 |};
                                                                                                                         LogicalRules = OR(Singlet(MedicalCondition(ICD { Code = "R73"; Description = "Elevated blood glucose level" })),
                                                                                                                                          Singlet(MedicalCondition(MedicalCondition.Other "E08-E13 Diabetes mellitus"))) |};
                                                                                                        Yes = GuidelineProposal(Recommendation { Type = Screening;
                                                                                                                                                 Grade = NoGrade;
                                                                                                                                                 Description = "individualized decision";
                                                                                                                                                 Periodicity = Nothing;
                                                                                                                                                 ICD = None }) |};
                                                                                       LogicalRules = OR(Singlet(MedicalCondition(ICD { Code = "I10"; Description = "Essential (primary ) hypertension" })),
                                                                                                        Singlet(MedicalCondition(ICD { Code = "E78.5"; Description = "Hyperlipidemia, unspecified" }))) |} |};
                                                          LogicalRules = AND(Singlet(Score(BMI, GreaterThanOrEqual, 18.5M)), Singlet(Score (BMI, LowerThan, 25M))) |} |};
                 LogicalRules = Singlet (Age (GreaterThan, Years 18M)) |} 
 
        let guidelinePath = guidelinesLoader 3
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Intimate Partner Violence Elder Abuse and Abuse of Vulnerable Adults.csv`` () =
        
        let guidelineProposal1 = GuidelineProposal(Single [{ Type = Screening;
                                                              Grade = NoGrade;
                                                             Description = "HARK";
                                                             Periodicity = Nothing;
                                                             ICD = None };
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "HITS";
                                                             Periodicity = Nothing;
                                                             ICD = None };
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "E-HITS";
                                                             Periodicity = Nothing;
                                                             ICD = None };
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "PVS";
                                                             Periodicity = Nothing;
                                                             ICD = None };
                                                           { Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "WAST";
                                                             Periodicity = Nothing;
                                                             ICD = None }])
        
        let logicalRules1 = OR(Singlet(Age(GreaterThanOrEqual, Years 60M)), Singlet(MedicalCondition(ICD { Code = "Z73.6"; Description = "Limitation of activities due to disability" })))
        let logicalRules2 = OR(Singlet(Age(GreaterThanOrEqual, Years 60M)), Singlet(MedicalCondition(ICD { Code = "Z73.6"; Description = "Limitation of activities due to disability" })))
        let expectedGuideline =
            Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                     Yes = RejectionWithGrade GradeI |};
                                                       LogicalRules = logicalRules1
                                                     |};
                                      Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                     Yes = RejectionWithGrade GradeI |};
                                                                                       LogicalRules = logicalRules2
                                                                                    |};
                                                                        Yes = guidelineProposal1 |};
                                                        LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "women of reproductive age"))
                                                        |}
                                |};
                    LogicalRules = Singlet (Sex Female) |} 

        let guidelinePath = guidelinesLoader 18
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A" guidelinePath
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Prevention of Falls in Community-dwelling Older Adults.csv`` () =
        
        let manifold1 = Manifold [GuidelineProposal(Recommendation { Type = Behavior;
                                                                     Grade = GradeB;
                                                                     Description = "Exercise interventions";
                                                                     Periodicity = Nothing;
                                                                     ICD = None });
                                  GuidelineProposal(Recommendation { Type = Behavior;
                                                                     Grade = GradeC;
                                                                     Description = "multifactiorial interventions";
                                                                     Periodicity = Nothing;
                                                                     ICD = None });
                                  GuidelineProposal(Recommendation { Type = Screening;
                                                                     Grade = GradeD;
                                                                     Description = "NOT";
                                                                     Periodicity = Nothing;
                                                                     ICD = None })]
        let logicalRules1 = OR(Singlet(MedicalCondition(ICD { Code = "Z91.81"; Description = "History of falling" })),
                                OR(Singlet(MedicalCondition(ICD { Code = "R26"; Description = "Abnormalities of gait and mobility" })),
                                   OR(Singlet(MedicalCondition(ICD { Code = "Z74.09"; Description = "Other reduced mobility" })),
                                      Singlet(Biometric(Specified "tug test", GreaterThanOrEqual, { Value = 13.5M; UoM = None })))))
        
        let logicalRules2 = AND(Not(Singlet(MedicalCondition(ICD { Code = "E55.9"; Description = "Vitamin D deficiency, unspecified" }))),
                             AND(Not(Singlet(MedicalCondition(ICD { Code = "M81.0"; Description = "Age-related osteoporosis without current pathological fracture" }))),
                                Singlet(MedicalCondition(MedicalCondition.Other "community-dwelling"))))
        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                      Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                      Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                      Yes = manifold1
                                                                                                      |};
                                                                                       LogicalRules = logicalRules1
                                                                                       |}
                                                                    |};
                                                        LogicalRules = logicalRules2
                                                        |}
                                    |};
            LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 65M)) |} 

        let guidelinePath = guidelinesLoader 25
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Rh(D) incompatibility (v2).csv`` () =
        
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                  Yes = GuidelineProposal(Recommendation { Type = Treatment;
                                                                                           Grade = NoGrade;
                                                                                           Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                           Periodicity = Nothing;
                                                                                           ICD = None }) |};
                                    LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Rh(D) positive infant"))
                                 |}
                                 
        let decision2 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                Yes = GuidelineProposal(Recommendation{ Type = Treatment;
                                                                                        Grade = NoGrade;
                                                                                        Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                        Periodicity = Nothing;
                                                                                        ICD = None }) |};
                                  LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "unsensitized"))
                                |}
        let logicalRules1 = AND(Singlet(Biometric(Specified "weeks of gestation", GreaterThanOrEqual, { Value = 24M; UoM = Some "weeks" })),
                                Singlet(Biometric(Specified "weeks of gestation", LowerThanOrEqual, { Value = 28M; UoM = Some "weeks" })))
        
        let decision3 = Decision {| Branches = {| No = GuidelineProposal(Recommendation { Type = Treatment;
                                                                                            Grade = NoGrade;
                                                                                            Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                            Periodicity = Nothing;
                                                                                            ICD = None })
                                                  Yes = GuidelineProposal(Recommendation { Type = Treatment;
                                                                                           Grade = NoGrade;
                                                                                           Description = "Administration of a 50 mcg dose of Rh(D) Immunoglobulin";
                                                                                           Periodicity = Nothing;
                                                                                           ICD = None })
                                        |};
                                      LogicalRules = Singlet(Biometric(Specified "weeks of gestation", LowerThan, { Value = 13M; UoM = Some "weeks" }))
                                    |}
        
        let logicalRules2 = OR(Singlet(MedicalCondition(MedicalCondition.Other "amniocentesis done")),
                             OR(Singlet(MedicalCondition(ICD { Code = "O04.80"; Description = "(Induced) termination of pregnancy with unspecified complications" })),
                                Singlet(MedicalCondition(ICD { Code = "O03"; Description = "Spontaneous abortion" }))))
        
        let decision5 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                  Yes = decision1
                                                |};
                                    LogicalRules = Singlet(Biometric(Specified "hours after delivery", LowerThan, { Value = 72M; UoM = None }))
                                 |}
                                 
        let logicalRules3 = Singlet(Biometric(Specified "weeks of gestation", GreaterThan, { Value = 28M; UoM = Some "weeks" }))
        
        let decision4 = Decision {| Branches = {| No = Decision {| Branches = {| No = Decision {| Branches = {| No = Decision {| Branches = {| No = Delay;
                                                                                                                                              Yes = decision5
                                                                                                                                            |};
                                                                                                                                 LogicalRules = logicalRules3
                                                                                                                                |};
                                                                                                                    Yes = decision2
                                                                                                                |};
                                                                                                    LogicalRules = logicalRules1
                                                                                                    |};
                                                                                    Yes = decision3
                                                                            |};
                                                                        LogicalRules = logicalRules2
                                                                  |};
                                                      Yes = RejectionWithGrade NoGrade
                                                    |};
                                    LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Rh(D) negative biological father")) |}
                                    
        let decision6 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                  Yes = GuidelineProposal(Recommendation { Type = Treatment;
                                                                                           Grade = NoGrade;
                                                                                           Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                           Periodicity = Nothing;
                                                                                           ICD = None }) |};
                                                  LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Rh(D) positive infant"))
                                  |}
                                    
        let decision5 = Decision {| Branches = {| No = Delay;
                                                  Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                  Yes = decision6
                                                                                |};
                                                                    LogicalRules = Singlet(Biometric(Specified "hours after delivery", LowerThan, { Value = 72M; UoM = None }))
                                                                |}
                                                |};
                                    LogicalRules = Singlet(Biometric(Specified "weeks of gestation", GreaterThan, { Value = 28M; UoM = Some "weeks" }))
                                 |}
                                 
        let decision7 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                    Yes = GuidelineProposal(Recommendation { Type = Treatment;
                                                                                             Grade = NoGrade;
                                                                                             Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                             Periodicity = Nothing;
                                                                                             ICD = None }) |};
                                       LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "unsensitized"))
                                    |}
        let decision8 = Decision {| Branches = {| No = decision5;
                                                Yes = decision7
                                            |};
                                 LogicalRules = AND(Singlet(Biometric(Specified "weeks of gestation", GreaterThanOrEqual, { Value = 24M; UoM = Some "weeks" })),
                                                 Singlet(Biometric(Specified "weeks of gestation", LowerThanOrEqual, { Value = 28M; UoM = Some "weeks" })))
                               |}
        let decision9 = Decision {| Branches = {| No = decision8;
                                                    Yes = Decision {| Branches = {| No = GuidelineProposal(Recommendation { Type = Treatment;
                                                                                                                            Grade = NoGrade
                                                                                                                            Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin"
                                                                                                                            Periodicity = Nothing
                                                                                                                            ICD = None });
                                                                                   Yes = GuidelineProposal(Recommendation { Type = Treatment
                                                                                                                            Grade = NoGrade
                                                                                                                            Description = "Administration of a 50 mcg dose of Rh(D) Immunoglobulin"
                                                                                                                            Periodicity = Nothing
                                                                                                                            ICD = None })
                                                                                 |};
                                                              
                                                                      LogicalRules = Singlet(Biometric(Specified "weeks of gestation", LowerThan, { Value = 13M; UoM = Some "weeks" }))
                                                                   |}
                                                 |};
                                      LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "amniocentesis done")),
                                                         OR(Singlet(MedicalCondition(ICD { Code = "O04.80"; Description = "(Induced) termination of pregnancy with unspecified complications" })),
                                                            Singlet(MedicalCondition(ICD { Code = "O03"; Description = "Spontaneous abortion" }))))
                                    |}
                                    
        let decision10 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                     Yes = Decision {| Branches = {| No = decision9;
                                                                                     Yes = RejectionWithGrade NoGrade |}
                                                                       LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Rh(D) negative biological father"))
                                                                    |}
                                                   |};
                                       LogicalRules = AND(Singlet(MedicalCondition(ICD { Code = "Z67.91"; Description = "Unspecified blood type, Rh negative" })),
                                                        Singlet(MedicalCondition(MedicalCondition.Other "unsensitized")))
                                    |}
        
        let decision11 = Decision {| Branches = {| No = Delay;
                                                   Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                   Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                                   Yes = GuidelineProposal(Recommendation { Type = Treatment;
                                                                                                                                                            Grade = NoGrade;
                                                                                                                                                            Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                                                                                            Periodicity = Nothing;
                                                                                                                                                            ICD = None })
                                                                                                                |};
                                                                                                    LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Rh(D) positive infant"))
                                                                                                  |}
                                                                                 |};
                                                                        LogicalRules = Singlet(Biometric(Specified "hours after delivery", LowerThan, { Value = 72M; UoM = None }))
                                                                  |}
                                                |};
                                      LogicalRules = Singlet(Biometric(Specified "weeks of gestation", GreaterThan, { Value = 28M; UoM = Some "weeks" }))
                                  |}
        
        let decision12 = Decision {| Branches = {| No = decision11;
                                                   Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                 Yes = GuidelineProposal(Recommendation { Type = Treatment;
                                                                                                                          Grade = NoGrade;
                                                                                                                          Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                                                          Periodicity = Nothing;
                                                                                                                          ICD = None })
                                                                              |};
                                                                  LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "unsensitized"))
                                                                 |}
                                                |};
                                     LogicalRules = AND(Singlet(Biometric(Specified "weeks of gestation", GreaterThanOrEqual, { Value = 24M; UoM = Some "weeks" })),
                                                      Singlet(Biometric(Specified "weeks of gestation", LowerThanOrEqual, { Value = 28M; UoM = Some "weeks" })))
                                   |}
                                   
        let decision13 = Decision {| Branches = {| No = GuidelineProposal(Recommendation { Type = Treatment;
                                                                                         Grade = NoGrade;
                                                                                         Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                         Periodicity = Nothing;
                                                                                         ICD = None });
                                                  Yes = GuidelineProposal(Recommendation { Type = Treatment;
                                                                                          Grade = NoGrade;
                                                                                          Description = "Administration of a 50 mcg dose of Rh(D) Immunoglobulin";
                                                                                          Periodicity = Nothing;
                                                                                          ICD = None })
                                                |};
                                      LogicalRules = Singlet(Biometric(Specified "weeks of gestation", LowerThan, { Value = 13M; UoM = Some "weeks" }))
                                |}
                                
        let decision14 = Decision {| Branches = {| No = Decision {| Branches = {| No = decision12;
                                                                                 Yes = decision13 |};
                                                                     LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "amniocentesis done")),
                                                                                      OR(Singlet(MedicalCondition(ICD { Code = "O04.80"; Description = "(Induced) termination of pregnancy with unspecified complications" })),
                                                                                         Singlet(MedicalCondition(ICD { Code = "O03"; Description = "Spontaneous abortion" })))) |};
                                                    Yes = RejectionWithGrade NoGrade;
                                                 |};
                                     LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Rh(D) negative biological father"))
                                  |}
        let expectedGuideline = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                          Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                                         Yes = decision4 |};
                                                                                                           LogicalRules = AND(Singlet(MedicalCondition(ICD { Code = "Z67.91"; Description = "Unspecified blood type, Rh negative" })),
                                                                                                                           Singlet(MedicalCondition(MedicalCondition.Other "unsensitized")))
                                                                                                        |};
                                                                                          Yes = Decision {| Branches = {| No = decision10;
                                                                                                                          Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                                                                          Yes = decision14
                                                                                                                                                        |};
                                                                                                                                            LogicalRules = AND(Singlet(MedicalCondition(ICD { Code = "Z67.91"; Description = "Unspecified blood type, Rh negative" })),
                                                                                                                                                             Singlet(MedicalCondition(MedicalCondition.Other "unsensitized")))
                                                                                                                                          |}
                                                                                                                        |};
                                                                                                             LogicalRules = AND(Singlet(MedicalCondition(ICD { Code = "Z01.83"; Description = "Encounter for blood typing" })),
                                                                                                                            Singlet(MedicalCondition(ICD { Code = "O36.01"; Description = "Maternal care for anti-D Rh antibodies" })))
                                                                                                          |}
                                                                                         |};
                                                                            LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "first prenatal visit done"))
                                                                          |}
                                                       |};
                                            LogicalRules = AND(Singlet (Sex Female), Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })))
                                         |} 


        let guidelinePath = guidelinesLoader 27
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
    
    [<Fact>]   
    let ``Testing - Adult Depression Screening.csv`` () =
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                 Yes = GuidelineProposal(Recommendation { Type = Screening;
                                                                                          Grade = NoGrade;
                                                                                          Description = "Additional assessment";
                                                                                          Periodicity = Nothing;
                                                                                          ICD = None })
                                             |};
                                LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "Patient Health Questionnaire")),
                                                 OR(Singlet(MedicalCondition(MedicalCondition.Other "Hospital Anxiety and Depression Scale")),
                                                    Singlet(MedicalCondition(ICD { Code = "Z13.31"; Description = "Encounter for screening for depression" }))))
                              |}
                              
        let decision2 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                    Yes = GuidelineProposal(Recommendation { Type = Screening;
                                                                                             Grade = NoGrade;
                                                                                             Description = "Additional assessment";
                                                                                             Periodicity = Nothing;
                                                                                             ICD = None }) |};
                                      LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "Edinburgh Postnatal Depression Scale")),
                                                        Singlet(MedicalCondition(ICD { Code = "Z13.31"; Description = "Encounter for screening for depression" })))
                                   |}
                                   
        let decision3 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                    Yes = GuidelineProposal(Recommendation { Type = Screening;
                                                                                             Grade = NoGrade;
                                                                                             Description = "Additional assessment";
                                                                                             Periodicity = Nothing;
                                                                                             ICD = None })
                                                 |};
                                      LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "Geriatric Depression Scale")),
                                                       Singlet(MedicalCondition(ICD { Code = "Z13.31"; Description = "Encounter for screening for depression" })))
                                    |}
                                    
        let logicalRules1 = OR(Singlet (Age (GreaterThanOrEqual, Years 18M)),
                             OR(Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })),
                                Singlet (MedicalCondition (MedicalCondition.Other "Woman after birth"))))
        let expectedGuideline =
            Decision {| Branches = {| No = Decision {| Branches = {| No = Decision {| Branches = {| No = decision1;
                                                                                                    Yes = decision2;
                                                                                                  |};
                                                                                        LogicalRules = OR(Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })),
                                                                                                         Singlet(MedicalCondition(MedicalCondition.Other "Woman after birth")))
                                                                                     |};
                                                                     Yes = decision3
                                                                    |};
                                                          LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Geriatric patient"))
                                                        |};
                                        Yes = RejectionWithGrade NoGrade |};
                        LogicalRules = logicalRules1
                    |}

        let guidelinePath = guidelinesLoader 1
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Cancer (Tobacco use prevention).csv`` () =

        let expectedGuideline =
              Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                        Yes = Decision {| Branches = {| No = GuidelineProposal(Recommendation { Type = Behavior;
                                                                                                                Grade = GradeB;
                                                                                                                Description = "Encounter for behavioral counseling interventions to prevent tobacco use";
                                                                                                                Periodicity = Nothing;
                                                                                                                ICD = None });
                                                                        Yes = RejectionWithGrade GradeI |};
                                                         LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "ever smoker"))
                                                        |}
                                      |};
                         LogicalRules = Singlet(Age(LowerThan, Years 18M));
              |} 

        let guidelinePath = guidelinesLoader 7
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Diabetes.csv`` () =
        
        let guidelineProposal1 = GuidelineProposal(Recommendation { Type = Screening;
                                                                      Grade = NoGrade;
                                                                      Description = "Other guideline";
                                                                      Periodicity = Nothing;
                                                                      ICD = None })
        
        let guidelineProposal2 = GuidelineProposal(Multiple [{ Type = Behavior;
                                                              Grade = GradeB;
                                                              Description = "Exercise counseling";
                                                              Periodicity = Nothing;
                                                              ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" } };
                                                              { Type = Behavior;
                                                                Grade = GradeB;
                                                                Description = "Dietary counseling and surveillance";
                                                                Periodicity = Nothing;
                                                                ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" } }])
        
        let logicalRules1 = OR(Singlet(Biometric(Specified "hemoglobin a1c", GreaterThanOrEqual, { Value = 5.7M; UoM = Some "%" })),
                              OR(Singlet(Biometric(Specified "fasting plasma glucose", GreaterThanOrEqual, { Value = 100M; UoM = Some "mg/dl" })),
                                 Singlet(Biometric(Specified "oral glucose tolerance test", GreaterThan, { Value = 140M; UoM = Some "mg/dl" }))))

        let logicalRules2 = AND(Singlet(Age (GreaterThanOrEqual, Years 40M)),
                              AND(Singlet(Age(LowerThanOrEqual, Years 70M)),
                               AND(Singlet(Score(BMI, GreaterThanOrEqual,25M)),
                                  Not(Singlet(MedicalCondition(ICD { Code = "E08-E13"; Description = "Diabetes mellitus" }))))))
        
        let logicalRules3 = OR(Singlet(MedicalCondition(ICD { Code = "Z83.3"; Description = "Family history of diabetes mellitus" })),
                              OR(Singlet(MedicalCondition(ICD { Code = "Z86.32"; Description = "Personal history of gestational diabetes" })),
                                 OR(Singlet(MedicalCondition(MedicalCondition.Other "E28.2Polycystic ovarian syndrome")),
                                    OR(Singlet(MedicalCondition (MedicalCondition.Other "African Americans")),
                                       OR(Singlet(MedicalCondition (MedicalCondition.Other "American Indians")),
                                          OR(Singlet(MedicalCondition(MedicalCondition.Other "Alaskan Natives")),
                                             OR(Singlet(MedicalCondition(MedicalCondition.Other "Asian Americans")),
                                                OR(Singlet(MedicalCondition(MedicalCondition.Other "Hispanics or Latinos")),
                                                   Singlet(MedicalCondition(MedicalCondition.Other"Native Hawaiians or Pacific Islanders"))))))))))
        let expectedGuideline =
                Decision {| Branches = {| No = guidelineProposal1;
                                          Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                          Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                          Yes = guidelineProposal2  |};
                                                                                            LogicalRules = logicalRules1
                                                                                        |}
                                                                       |};
                                                            LogicalRules = logicalRules2 |} |};
                            LogicalRules = logicalRules3 |} 

        let guidelinePath = guidelinesLoader 11
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Hepatitis B Screening.csv`` () =
        
        let manifold1 =  Manifold [GuidelineProposal(Recommendation { Type = Screening;
                                                                      Grade = NoGrade;
                                                                      Description = "Testing for antibodies to HBsAg (anti-HBs) and hepatitis B core antigen (anti-HBc)";
                                                                      Periodicity = Nothing;
                                                                      ICD = None });
                                   GuidelineProposal(Multiple [{ Type = Screening;
                                                                 Grade = NoGrade;
                                                                 Description = "screening for HBsAg";
                                                                 Periodicity = Nothing;
                                                                 ICD = None };
                                                                 { Type = Screening;
                                                                   Grade = NoGrade;
                                                                   Description = "neutralizing confirmatory test for HBV";
                                                                   Periodicity = Nothing;
                                                                   ICD = None }])
                                   ]
        let singlet1 = Singlet(Biometric(Specified "born in country with hepatitis b prevalence", GreaterThanOrEqual, { Value = 2M; UoM = Some "%" }))
        
        let manifold2 = Manifold [GuidelineProposal(Recommendation { Type = Screening;
                                                                     Grade = NoGrade;
                                                                     Description = "Testing for antibodies to HBsAg (anti-HBs) and hepatitis B core antigen (anti-HBc)";
                                                                     Periodicity = Nothing;
                                                                     ICD = None });
                                  GuidelineProposal(Multiple [{ Type = Screening;
                                                                Grade = NoGrade;
                                                                Description = "screening for HBsAg";
                                                                Periodicity = Nothing;
                                                                ICD = None };
                                                                { Type = Screening;
                                                                  Grade = NoGrade;
                                                                  Description = "neutralizing confirmatory test for HBV";
                                                                  Periodicity = Nothing;
                                                                  ICD = None }])]
        let logicalRules1 = AND(Not(Singlet(MedicalCondition(MedicalCondition.Other "Hepatitis B vaccinated as infant"))),
                                Singlet(Biometric(Specified "parents born in country with hepatitis b prevalence", GreaterThanOrEqual, { Value = 8M; UoM = Some "%" })))
        
        let manifold3 = Manifold[GuidelineProposal(Recommendation { Type = Screening;
                                                                    Grade = NoGrade;
                                                                    Description = "Testing for antibodies to HBsAg (anti-HBs) and hepatitis B core antigen (anti-HBc)";
                                                                    Periodicity = Nothing;
                                                                    ICD = None });
                                GuidelineProposal(Multiple[{ Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "screening for HBsAg";
                                                             Periodicity = Nothing;
                                                             ICD = None };
                                                             { Type = Screening;
                                                               Grade = NoGrade;
                                                               Description = "neutralizing confirmatory test for HBV";
                                                               Periodicity = Nothing;
                                                               ICD = None }])]
        
        let logicalRules2 = OR(Singlet(MedicalCondition(ICD { Code = "B20"; Description = "Human immunodeficiency virus HIV disease" })),
                               OR(Singlet(MedicalCondition(MedicalCondition.Other "injection drug users")),
                                  OR(Singlet(MedicalCondition(MedicalCondition.Other "man who has sex with men")),
                                     OR(Singlet(MedicalCondition(MedicalCondition.Other "household contact of person with HBV")),
                                        OR(Singlet(MedicalCondition(MedicalCondition.Other "sexual partener of person with HBV")),
                                           OR(Singlet(MedicalCondition(ICD { Code = "Z99.2"; Description = "Dependence on renal dialysis" })),
                                              Singlet(MedicalCondition(ICD { Code = "Z92.25"; Description = "Personal history of immunosupression therapy" }))))))))
        
        let decision1 = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                 Yes = manifold1
                                                                              |};
                                                                   LogicalRules = singlet1
                                                                 |};
                                                  Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                  Yes = manifold2
                                                                               |};
                                                                    LogicalRules = logicalRules1
                                                                 |}
                                                |};
                                    LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "born in US"))
                                 |};
        
        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                      Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = decision1;
                                                                                                     Yes = manifold3
                                                                                                  |};
                                                                                       LogicalRules = logicalRules2
                                                                                    |};
                                                                        Yes = Rejection
                                                                    |};
                                                        LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
                                                      |}
                                    |};
                        LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 13M))
                     |} 


        let guidelinePath = guidelinesLoader 17
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - HIV.csv`` () =
        
        let logicalRules1 = OR(Singlet(MedicalCondition(MedicalCondition.Other "new sex partners")),
                             OR(Singlet(MedicalCondition(MedicalCondition.Other "man who has sex with men")),
                                OR(Singlet(MedicalCondition(MedicalCondition.Other "F19.10 Other psychoactive substance abuse, uncomplicated")),
                                   OR(Singlet(MedicalCondition(MedicalCondition.Other "anal intercourse without a condom")),
                                      OR(AND(Singlet(MedicalCondition(MedicalCondition.Other "vaginal intercourse")),
                                            AND(Singlet(MedicalCondition(MedicalCondition.Other "inconsistent condom use")),
                                               AND(Singlet(MedicalCondition(MedicalCondition.Other "more than 1 partner")),
                                                  Singlet(MedicalCondition(MedicalCondition.Other "unknown partner HIV status"))))),
                                                    OR(Singlet(MedicalCondition(MedicalCondition.Other "transactional sex")),
                                                            OR(Singlet(MedicalCondition(MedicalCondition.Other "A 64 Unspecified sexually transmitted disease")),
                                                                OR(Singlet(MedicalCondition (ICD { Code = "Z20.2"; Description = "Contact with and (suspected) exposure to infections with a predominantly sexual mode of transmission" })),
                                                                    OR(Singlet(MedicalCondition (MedicalCondition.Other "sex partner who is living with HIV")),
                                                                        OR(Singlet(MedicalCondition (MedicalCondition.Other "sex partner at high-risk category of sexually transmitted infections")),
                                                                            Singlet(MedicalCondition (MedicalCondition.Other "Persons who request testing for sexually transmitted infections"))))))))))))
        
        let guidelineProposal1 = GuidelineProposal(Recommendation { Type = Screening;
                                                                     Grade = NoGrade;
                                                                     Description = "HIV-1 nucleic acid test";
                                                                     Periodicity = Nothing;
                                                                     ICD = None })
        let guidelineProposal2 = GuidelineProposal(Recommendation { Type = Screening;
                                                                     Grade = NoGrade;
                                                                     Description = "HIV-1 nucleic acid test";
                                                                     Periodicity = Nothing;
                                                                     ICD = None })
                         
        let decision1 = Decision {| Branches = {| No = GuidelineProposal(Recommendation { Type = Screening;
                                                                                         Grade = NoGrade;
                                                                                         Description = "HIV-1 nucleic acid test";
                                                                                         Periodicity = Nothing;
                                                                                         ICD = None });
                                                  Yes = GuidelineProposal(Recommendation { Type = Screening;
                                                                                           Grade = NoGrade;
                                                                                           Description = "Rapid HIV test";
                                                                                           Periodicity = Nothing;
                                                                                           ICD = None })
                                                 |};
                                   LogicalRules = Singlet(MedicalCondition(ICD { Code = "O80-O82"; Description = "Encounter for delivery" }))
                                 |}
        let expectedGuideline =
            Decision {| Branches = {| No = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                    Yes = guidelineProposal1
                                                                                                 |};
                                                                                      LogicalRules = logicalRules1
                                                                                   |};
                                                                    Yes = guidelineProposal2
                                                                   |};
                                                       LogicalRules = AND(Singlet(Age(GreaterThanOrEqual, Years 15M)),
                                                                            Singlet(Age(LowerThanOrEqual, Years 65M)))
                                                    |};
                                        Yes = decision1
                                    |};
                        LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
                     |}

        let guidelinePath = guidelinesLoader 16
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Abdominal Aortic Aneurysm.csv`` () =
        
        let guidelineProposal1 = GuidelineProposal(Recommendation { Type = Screening;
                                                                      Grade = NoGrade;
                                                                      Description = "Ultrasonography of Abdomen";
                                                                      Periodicity = Nothing;
                                                                      ICD = Some { Code = "BW40ZZZ"; Description = "Ultrasonography of Abdomen" } })
        let logicalRules1 = OR(Singlet(MedicalCondition(MedicalCondition.Other "History of vascular aneurysms")),
                              OR(Singlet(MedicalCondition(ICD { Code = "I25.10"; Description = "Atherosclerotic heart disease of native coronary artery without angina pectoris" })),
                                 OR(Singlet(MedicalCondition(ICD { Code = "I67.9"; Description = "Cerebrovascular disease, unspecified" })),
                                    OR(Singlet(MedicalCondition(ICD { Code = "I70"; Description = "Atherosclerosis" })),
                                       OR(Singlet(MedicalCondition(ICD { Code = "E78.00"; Description = "Pure hypercholesterolemia, unspecified" })),
                                          OR(Singlet(MedicalCondition(ICD { Code = "I10"; Description = "Essential (primary ) hypertension" })),
                                             Singlet(MedicalCondition(MedicalCondition.Other "Family history abdominal aortic aneurysm in a first-degree relative"))))))))
        
        let logicalRules2 = AND(Singlet(Age(GreaterThanOrEqual, Years 65M)), Singlet(Age(LowerThanOrEqual, Years 75M)))
        
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                   Yes = RejectionWithGrade GradeI
                                                |};
                                     LogicalRules = AND(Singlet(Age(GreaterThanOrEqual, Years 65M)),
                                                        Singlet(Age(LowerThanOrEqual, Years 75M)))
                                  |}
                                  
        let decision2 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                  Yes = GuidelineProposal(Recommendation { Type = Screening
                                                                                           Grade = NoGrade
                                                                                           Description = "Ultrasonography of Abdomen"
                                                                                           Periodicity = Nothing
                                                                                           ICD = Some { Code = "BW40ZZZ"; Description = "Ultrasonography of Abdomen" } })
                                               |};
                                     LogicalRules = AND(Singlet(Age(GreaterThanOrEqual, Years 65M)),
                                                        Singlet(Age(LowerThanOrEqual, Years 75M)))
                                  |}
                                  
        let decision3 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                 Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                 Yes = guidelineProposal1
                                                                               |};
                                                                     LogicalRules = logicalRules1
                                                                 |}
                                             |};
                                    LogicalRules = logicalRules2
                                |}                          
        
        let expectedGuideline =
            Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade GradeD;
                                                                     Yes = decision3
                                                                  |};
                                                       LogicalRules = Singlet (Sex Male)
                                                    |};
                                      Yes = Decision {| Branches = {| No = decision1;
                                                                      Yes = decision2
                                                                   |};
                                                        LogicalRules = Singlet (Sex Male)
                                                     |}
                                   |};
                        LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Ever smoker"))
                    |}

        let guidelinePath = guidelinesLoader 0
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Screening for Hepatitis C Virus Infection in Adolescents and Adults.csv`` () =                        
        let guidelineProposal1 = GuidelineProposal(Recommendation { Type = Screening;
                                                                     Grade = NoGrade;
                                                                     Description = "Encounter for screening for other viral diseases";
                                                                     Periodicity = OneTime;
                                                                     ICD = Some { Code = "Z11.59"; Description = "Encounter for screening for other viral diseases" } })
        
        let guidelineProposal2 = GuidelineProposal(Recommendation { Type = Screening;
                                                                  Grade = NoGrade;
                                                                  Description = "Encounter for screening for other viral diseases";
                                                                  Periodicity = Nothing;
                                                                  ICD = Some { Code = "Z11.59"; Description = "Encounter for screening for other viral diseases" } })
        let guidelineProposal3 = GuidelineProposal(Recommendation { Type = Screening;
                                                                    Grade = GradeB;
                                                                    Description = "Encounter for screening for other viral diseases";
                                                                    Periodicity = OneTime;
                                                                    ICD = Some { Code = "Z11.59"; Description = "Encounter for screening for other viral diseases" } })
        
        let guidelineProposal4 = GuidelineProposal(Recommendation { Type = Screening;
                                                                    Grade = GradeB;
                                                                    Description = "Encounter for screening for other viral diseases";
                                                                    Periodicity = Nothing;
                                                                    ICD = Some { Code = "Z11.59"; Description = "Encounter for screening for other viral diseases" } })
        
        let logicalRules1 = OR(Singlet(MedicalCondition(ICD { Code = "K76.9"; Description = "Liver disease, unspecified" })),
                                Singlet(MedicalCondition(ICD { Code = "R94.5"; Description = "Abnormal results of liver function studies" })))
        let expectedGuideline =
                Decision {| Branches = {| No = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                        Yes = guidelineProposal1
                                                                                                     |};
                                                                                            LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
                                                                                       |};
                                                                         Yes = guidelineProposal2
                                                                      |};
                                                            LogicalRules = Singlet(MedicalCondition(ICD { Code = "F19.10"; Description = "Other psychoactive substance abuse, uncomplicated" }))
                                                        |};
                                             
                                           Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = guidelineProposal3;
                                                                                                           Yes = guidelineProposal4
                                                                                                         |};
                                                                                            LogicalRules = Singlet(MedicalCondition(ICD { Code = "F19.10"; Description = "Other psychoactive substance abuse, uncomplicated" }))
                                                                                          |};
                                                                           Yes = RejectionWithGrade NoGrade
                                                                        |};
                                                              LogicalRules = logicalRules1
                                                         |}
                                        |};
                            LogicalRules = AND(Singlet (Age (GreaterThanOrEqual, Years 18M)), Singlet (Age (LowerThanOrEqual, Years 79M)))
                |} 


        let guidelinePath = guidelinesLoader 29
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Syphilis.csv`` () =
        
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                Yes = GuidelineProposal(Single [{ Type = Screening
                                                                                  Grade = NoGrade
                                                                                  Description = "FTA-ABS test"
                                                                                  Periodicity = Nothing
                                                                                  ICD = None };
                                                                                  { Type = Screening
                                                                                    Grade = NoGrade
                                                                                    Description = "TP-PA test"
                                                                                    Periodicity = Nothing
                                                                                    ICD = None }])
                                              |};
                                   LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "VDRL test")),
                                                     Singlet(MedicalCondition(MedicalCondition.Other "RPR test")))
                                |};
        
        let decision2 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                   Yes = GuidelineProposal(Single [{ Type = Screening
                                                                                     Grade = NoGrade
                                                                                     Description = "FTA-ABS test"
                                                                                     Periodicity = Nothing
                                                                                     ICD = None };
                                                                                    { Type = Screening
                                                                                      Grade = NoGrade
                                                                                      Description = "TP-PA test"
                                                                                      Periodicity = Nothing
                                                                                      ICD = None }])
                                                |};
                                     LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "VDRL test")),
                                                      Singlet(MedicalCondition(MedicalCondition.Other "RPR test")))
                                 |}
                                 
        let logicalRules1 = OR(Singlet(MedicalCondition(MedicalCondition.Other "man who has sex with men")),
                               Singlet(MedicalCondition(ICD { Code = "B20"; Description = "Human immunodeficiency virus HIV disease" })))
        
        let logicalRules2 = OR(Singlet(MedicalCondition(MedicalCondition.Other "man who has sex with men")),
                               OR(Singlet(MedicalCondition(ICD { Code = "B20"; Description = "Human immunodeficiency virus HIV disease" })),
                                  OR(Singlet(MedicalCondition(ICD { Code = "history of Z65.1"; Description = "Imprisonment and other incarceration" })),
                                     OR(Singlet(MedicalCondition(MedicalCondition.Other "history of transactional sex")),
                                        AND(Singlet(Sex Male), Singlet(Age(LowerThanOrEqual, Years 29M)))))))
        let logicalRules3 = OR(Singlet(MedicalCondition(MedicalCondition.Other "Adult")), Singlet(MedicalCondition(MedicalCondition.Other "Adolescent")))

        let decision3 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                 Yes = Decision {| Branches = {| No = decision1;
                                                                                 Yes = decision2
                                                                              |};
                                                                   LogicalRules = logicalRules1 |}
                                               |};
                                  LogicalRules = logicalRules2
                                  |}
                                  
        let logicalRules4 = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))                          
                                  
        let expectedGuideline = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                          Yes = Decision {| Branches = {| No = decision3;
                                                                                              Yes = RejectionWithGrade NoGrade |};
                                                                            LogicalRules = logicalRules4
                                                                         |}
                                                       |};
                                            LogicalRules = logicalRules3 |} 

        let guidelinePath = guidelinesLoader 32
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))

    [<Fact>]   
    let ``Testing - Cervical Cancer.csv`` () =                      
                                  
        let manifold1 = Manifold [GuidelineProposal(Recommendation { Type = Screening;
                                                                      Grade = NoGrade;
                                                                      Description = "Cervical cytology alone";
                                                                      Periodicity = EveryXYears 3;
                                                                      ICD = None });
                                    GuidelineProposal(Multiple [{ Type = Screening;
                                                                  Grade = NoGrade;
                                                                  Description = "High-risk human papillomavirus testing";
                                                                  Periodicity = Nothing;
                                                                  ICD = None };
                                                                  { Type = Screening;
                                                                    Grade = NoGrade;
                                                                    Description = "Cervical cytology";
                                                                    Periodicity = EveryXYears 5;
                                                                    ICD = None }]);
                                    GuidelineProposal(Recommendation { Type = Screening;
                                                                       Grade = NoGrade;
                                                                       Description = "High-risk human papillomavirus testing alone";
                                                                       Periodicity = EveryXYears 5;
                                                                       ICD = None })]
        let decision1 = Decision {| Branches = {| No = manifold1;
                                                 Yes = GuidelineProposal(Recommendation { Type = Screening;
                                                                                          Grade = NoGrade;
                                                                                          Description = "Individualized follow-up";
                                                                                          Periodicity = Nothing;
                                                                                          ICD = None }) |};
                                    LogicalRules = OR(Singlet(MedicalCondition(ICD { Code = "D84.9"; Description = "Immunodeficiency, unspecified" })),
                                                        Singlet(MedicalCondition(MedicalCondition.Other "Diethylstilbestrol treatment")))
                                 |}
        
        let logicalRules1 = AND(Singlet(Age(GreaterThanOrEqual, Years 30M)), Singlet(Age(LowerThanOrEqual,Years 65M)))
        
        let decision2 = Decision {| Branches = {| No = GuidelineProposal(Recommendation { Type = Screening;
                                                                                        Grade = NoGrade;
                                                                                        Description = "Cervical cytology alone";
                                                                                        Periodicity = EveryXYears 3;
                                                                                        ICD = None });
                                                 Yes = GuidelineProposal(Recommendation { Type = Screening;
                                                                                          Grade = NoGrade;
                                                                                          Description = "Individualized follow-up";
                                                                                          Periodicity = Nothing;
                                                                                          ICD = None }) |};
                                    LogicalRules = OR(Singlet(MedicalCondition(ICD { Code = "D84.9"; Description = "Immunodeficiency, unspecified" })),
                                                     Singlet(MedicalCondition(MedicalCondition.Other "Diethylstilbestrol treatment"))) |}
        
        let expectedGuideline =
                Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                          Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade GradeD;
                                                                                                                                        Yes = decision1
                                                                                                                                     |};
                                                                                                                          LogicalRules = logicalRules1
                                                                                                                       |};
                                                                                                         Yes = decision2 |};
                                                                                            LogicalRules = AND(Singlet(Age(GreaterThanOrEqual, Years 21M)),
                                                                                                               Singlet(Age(LowerThanOrEqual, Years 29M)))
                                                                                        |};
                                                                          Yes = RejectionWithGrade GradeD
                                                                       |};
                                                            LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z90.710"
                                                                                                          Description = "Acquired absence of both cervix and uterus" }))
                                                          |}
                                        |};
                            LogicalRules = Singlet (Sex Female)
                         |}

        let guidelinePath = guidelinesLoader 8
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Asymptomatic Bacteriuria.csv`` () =                      

        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade GradeD;
                                      Yes = GuidelineProposal(Recommendation { Type = Screening;
                                                                               Grade = NoGrade;
                                                                               Description = "Urine culture";
                                                                               Periodicity = Nothing;
                                                                               ICD = None })
                                   |};
                        LogicalRules = Singlet(MedicalCondition(ICD {Code = "Z33.1"; Description = "Pregnant state, incidental"}))
                     |} 



        let guidelinePath = guidelinesLoader 2
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
    
    [<Fact>]       
    let ``Testing - Prostate Cancer.csv`` () =                      
        
        let guidelineProposal1 = GuidelineProposal(Recommendation { Type = Screening;
                                                                   Grade = NoGrade;
                                                                   Description = "Encounter for screening for malignant neoplasm of prostate";
                                                                   Periodicity = Nothing;
                                                                   ICD = Some { Code = "Z12.5"; Description = "Encounter for screening for malignant neoplasm of prostate" } })
        
        let logicalRules1 = Singlet(Biometric(Specified "time passed from last screening", GreaterThanOrEqual, { Value = 2M; UoM = Some "years" }))
                
        let decision1 = Decision {| Branches = {| No = Delay;
                                                  Yes = guidelineProposal1
                                               |};
                                    LogicalRules = logicalRules1
                                 |}
                               
        let logicalRules2 = AND(Singlet(Age (GreaterThanOrEqual, Years 55M)), Singlet (Age (LowerThanOrEqual, Years 69M)))
        
        let expectedGuideline = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                          Yes = Decision {| Branches = {| No = RejectionWithGrade GradeD;
                                                                                          Yes = decision1
                                                                                       |}; 
                                                                            LogicalRules = logicalRules2
                                                                         |}
                                                       |};
                                            LogicalRules = Singlet (Sex Male)
                                         |}
                                         
        let guidelinePath = guidelinesLoader 26
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
            
    [<Fact>]       
    let ``Testing - Sexually Transmited Disease.csv`` () =                      
        
        let guidelineProposal1 = GuidelineProposal(Recommendation { Type = Behavior;
                                                                  Grade = GradeB;
                                                                  Description = "Z70 Counseling related to sexual attitude, behavior and orientation";
                                                                  Periodicity = Nothing;
                                                                  ICD = None })
        
        let logicalRules1 = OR(Singlet(MedicalCondition(MedicalCondition.Other "sexually transmitted infections")),
                              OR(Singlet(MedicalCondition(MedicalCondition.Other "sexually transmitted infections in last 1 years")),
                                 OR(Singlet(MedicalCondition(MedicalCondition.Other "Z72.5 High risk sexual behavior")),
                                    OR(Singlet(MedicalCondition(MedicalCondition.Other "more than 1 sex partner")),
                                       Singlet(MedicalCondition(MedicalCondition.Other "inconsistent condom use"))))))
        
        let guidelineProposal2 = GuidelineProposal(Recommendation { Type = Behavior;
                                                                      Grade = GradeB;
                                                                      Description = "Z70 Counseling related to sexual attitude, behavior and orientation";
                                                                      Periodicity = Nothing;
                                                                      ICD = None })
        let expectedGuideline =
            Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                     Yes = guidelineProposal1
                                                                  |};
                                                       LogicalRules = logicalRules1
                                                    |};
                                      Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                     Yes = guidelineProposal2
                                                                   |};
                                                       LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Sexually active"))
                                                    |}
                                   |};
                        LogicalRules = Singlet (MedicalCondition (MedicalCondition.Other "Adolescent"))
                     |} 
         
        let guidelinePath = guidelinesLoader 30
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
       
    [<Fact>]       
    let ``Testing - Skin Cancer.csv`` () =                      
        
        let guidelineProposal1 = GuidelineProposal(Recommendation { Type = Behavior;
                                                                  Grade = GradeB;
                                                                  Description = "Recommended counseling about minimizing exposure to ultraviolet radiation";
                                                                  Periodicity = Nothing;
                                                                  ICD = None })
        
        let guidelineProposal2 = GuidelineProposal(Recommendation { Type = Behavior;
                                                                  Grade = GradeC;
                                                                  Description = "Recommended counseling about minimizing exposure to ultraviolet radiation";
                                                                  Periodicity = Nothing;
                                                                  ICD = None })
        
        let logicalRules1 = OR(Singlet(MedicalCondition(MedicalCondition.Other "Fair skin type")),
                                OR(Singlet(MedicalCondition(MedicalCondition.Other "history of sunburns")),
                                   OR(Singlet(MedicalCondition(ICD { Code = "W89.1"; Description = "Exposure to tanning bed" })),
                                      OR(Singlet(MedicalCondition(ICD { Code = "Z85.828"; Description = "Personal history of other malignant neoplasm of skin" })),
                                         OR(Singlet(MedicalCondition(MedicalCondition.Other "increased number of nevi")),
                                            Singlet(MedicalCondition(ICD { Code = "D22"; Description = "Melanocytic nevi" })))))))
        
        let expectedGuideline = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                         Yes = guidelineProposal1
                                                                                      |};
                                                                            LogicalRules = Singlet(Age(GreaterThanOrEqual, Months 6M))
                                                                         |};
                                                         Yes = Decision {| Branches = {| No = RejectionWithGrade GradeI;
                                                                                         Yes = guidelineProposal2
                                                                                      |};
                                                                           LogicalRules = logicalRules1
                                                                        |}
                                                       |};
                                            LogicalRules = Singlet (Age (GreaterThan, Years 24M))
                                          |} 
         
        let guidelinePath = guidelinesLoader 31
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]  
    let ``Testing - Breast Cancer.csv`` () =                      
        
        let guidelineProposal1 = GuidelineProposal(Recommendation { Type = Screening;
                                                                  Grade = GradeC;
                                                                  Description = "Encounter for screening mammogram for malignant neoplasm of breast";
                                                                  Periodicity = EveryXYears 2;
                                                                  ICD = Some { Code = "Z12.31"
                                                                               Description = "Encounter for screening mammogram for malignant neoplasm of breast" } })
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                 Yes = guidelineProposal1
                                              |};
                                    LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z80.3"; Description = "Family history of malignant neoplasm of breast" }))
                                 |}
        let logicalRules1 = AND(Singlet(Age(GreaterThanOrEqual, Years 40M)), Singlet(Age(LowerThanOrEqual, Years 49M)))
        
        let guidelineProposal2 = GuidelineProposal(Recommendation { Type = Screening;
                                                                   Grade = GradeB;
                                                                   Description = "Encounter for screening mammogram for malignant neoplasm of breast";
                                                                   Periodicity = EveryXYears 2;
                                                                   ICD = Some { Code = "Z12.31"; 
                                                                   Description = "Encounter for screening mammogram for malignant neoplasm of breast" } })
        
        let logicalRules2 = AND(Singlet(Age (GreaterThanOrEqual, Years 50M)), Singlet (Age (LowerThanOrEqual, Years 74M)))
        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                      Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                     Yes = decision1
                                                                                                  |};
                                                                                       LogicalRules = logicalRules1
                                                                                    |};
                                                                      Yes = guidelineProposal2
                                                                   |};
                                                        LogicalRules = logicalRules2
                                                      |}
                                   |};
                        LogicalRules = Singlet (Sex Female)
                      |} 

         
        let guidelinePath = guidelinesLoader 4
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
    
    [<Fact>]  
    let ``Testing - Breastfeeding Supporting Intervention.csv`` () =
        
        let logicalRules1 = OR(Singlet(MedicalCondition(MedicalCondition.Other "Breastfeeding contraindications")),
                               OR(Singlet(MedicalCondition(MedicalCondition.Other "Child with Metabolic condition")),
                                  OR(Singlet(MedicalCondition(ICD { Code = "Child with E74.21"; Description = "Galactosemia" })),
                                     Singlet(MedicalCondition(MedicalCondition.Other "Child with P07.30 Preterm newborn, unspecified weeks of gestation")))))
        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                      Yes = Decision {| Branches = {| No = GuidelineProposal(Recommendation { Type = Behavior
                                                                                                              Grade = GradeB
                                                                                                              Description = "Breastfeeding supporting intervention"
                                                                                                              Periodicity = Nothing
                                                                                                              ICD = None });
                                                                      Yes = RejectionWithGrade NoGrade |};
                                                        LogicalRules = logicalRules1
                                                     |}
                                   |};
                        LogicalRules = OR(Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })),
                                          Singlet (MedicalCondition (MedicalCondition.Other "Woman after birth")))
                     |}

         
        let guidelinePath = guidelinesLoader 5
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]  
    let ``Testing - Perinatal Depression.csv`` () =
        
        let logicalRules1 = OR(Singlet(MedicalCondition(ICD { Code = "Z86.59"; Description = "Personal history of other mental and behavioral disorders" })),
                                OR(Singlet(MedicalCondition(MedicalCondition.Other "current depressive symptoms")),
                                   OR(Singlet(MedicalCondition(MedicalCondition.Other "adolescent parenthood")),
                                      OR(Singlet(MedicalCondition(ICD { Code = "Z63.32"; Description = "Other absence of family member" })),
                                         OR(Singlet(MedicalCondition(ICD { Code = "T76"; Description = "Adult and child abuse, neglect and other maltreatment, suspected" })),
                                            OR(Singlet(MedicalCondition(ICD{ Code = "T74"; Description = "Adult and child abuse, neglect and other maltreatment, confirmed" })),
                                               OR(Singlet(MedicalCondition(ICD { Code = "F41.9"; Description = "Anxiety disorder, unspecified" })),
                                                  Singlet(MedicalCondition(ICD { Code = "Z63.7"; Description = "Other stressful life events affecting family and household" })))))))))
        
        let guidelineProposal1 = GuidelineProposal(Single [{ Type = Treatment;
                                                           Grade = GradeB;
                                                           Description = "Individual Psychotherapy, Cognitive-Behavioral";
                                                           Periodicity = Nothing;
                                                           ICD = Some { Code = "GZ58ZZZ"; Description =  "Individual Psychotherapy, Cognitive-Behavioral" } };
                                                          { Type = Treatment;
                                                            Grade = GradeB;
                                                            Description = "Individual Psychotherapy, Interpersonal";
                                                            Periodicity = Nothing;
                                                            ICD = Some { Code = "GZ53ZZZ"; Description = "Individual Psychotherapy, Interpersonal" } }])
        
        let logicalRules2 = Singlet(MedicalCondition(ICD { Code = "F33"; Description = "Major depressive disorder, recurrent" }))
        
        let logicalRules3 = OR(Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })),
                                           Singlet(Biometric(Specified "postpartum", LowerThan, { Value = 1M; UoM = Some "years" })))
        
        let decision1 = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                 Yes = guidelineProposal1
                                                                              |};
                                                                   LogicalRules = logicalRules1
                                                                |};
                                                  Yes = RejectionWithGrade NoGrade
                                                |};
                                    LogicalRules = logicalRules2
                                 |}
        
        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                      Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                      Yes = decision1
                                                                   |};
                                                        LogicalRules = logicalRules3
                                                      |}
                                   |};
                        LogicalRules = Singlet (Sex Female)
                      |} 


         
        let guidelinePath = guidelinesLoader 22
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
type RoadmapGeneratorUtilsTests(output: ITestOutputHelper) =
    let write_obj obj = output.WriteLine (sprintf "Return: %A" obj)
    
    [<Fact>]
    let ``Testing - getAge' - pure function`` () =
        //TODO - clarify how datetime will come from front-end
        //http://www.fssnip.net/1G/title/Calculating-Age - source of Marius' function
        
        let referenceDateString : string = "11/27/2020"            
        let InputBirthDatesString : string list = ["4/26/1987"; "5/5/1993"; "5/10/2020"; "12/26/1987"; "12/26/2025"]
        
        let referenceDate = DateTime.Parse(referenceDateString, System.Globalization.CultureInfo.InvariantCulture)
        let InputBirthDates = [for date in InputBirthDatesString do yield DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture)]
                
        let expectedAge = [Years 33.586073059360730593607305936M
                           Years 27.560273972602739726027397260M
                           Years 0.5465753424657534246575342466M
                           Years 32.919406392694063926940639270M
                           Years 0M]
        
        let actualAge = InputBirthDates |> List.map(fun g -> getAge' referenceDate g)
        
        Assert.True((expectedAge = actualAge))
        
//    [<Fact>]
//    let ``Testing - getAge - impure function`` () =
//        let InputBirthDatesString : string list = ["4/26/1987"; "5/5/1993"; "5/10/2020"; "4/2/1987"; "12/2/1987"]
//        let InputBirthDates = [for date in InputBirthDatesString do yield DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture)]
//        
//        let calculateExpected (inputDates: DateTime list) =
//            let dateNow = DateTime.Now
//            [for date in inputDates -> Years (decimal dateNow.Year - decimal date.Year)]
//        
//        let expectedAge = [33, 27, 0, 33, 32]
//        let expected = calculateExpected InputBirthDates
//      
//        let actualAge = InputBirthDates |> List.map(fun g -> getAge g)
//        
//        write_obj expected
//        write_obj actualAge
//        
//        Assert.True(5 = 5)
    [<Fact>]
    let ``Testing comparatorCheck`` () =
        let comparators: Comparator list = [GreaterThan; LowerThan; LowerThanOrEqual;
                                            LowerThanOrEqual; GreaterThanOrEqual
                                            GreaterThanOrEqual; EqualTo; GreaterThan;
                                            LowerThan; LowerThanOrEqual; GreaterThanOrEqual;
                                            EqualTo]
        let xs =  [5; 5; 5; 5; 5; 5; 5; 5; 5; 5; 5; 5]
        let ys = [4; 6; 5; 6; 4; 5; 5; 7; 4; 4; 6; 8]
        let expected = [true; true; true; true; true; true; true
                        false; false; false; false; false]

        let actual = List.map3 comparatorCheck comparators xs ys
        
        Assert.True((expected = actual))
        
    [<Fact>]
    let ``Testing checkBiometricRule`` () =
        
        let users: User list = [
            {
            Id = "ageRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        };
            {
            Id = "ageRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        };
            {
            Id = "glyRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = [{| BiometricType = BiometricType.FromString "Glycemia";
                             BiometricMeasure = { Value = Decimal 100; UoM = Some "mg/dl" };
                             LastMod = 637424640000000000L |}]
        };
            {
            Id = "glyRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = [{| BiometricType = BiometricType.FromString "Glycemia";
                             BiometricMeasure = { Value = Decimal 100; UoM = Some "mg/dl" };
                             LastMod = 637424640000000000L |}]
        };
            {
            Id = "glyRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        };
            {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        };
            {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        };
            {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = [{|MedicalCondition = ICD({Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"})
                                   LastMod = 637424640000000000L|}]
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        };
            {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = [{|RejectedMedicalCondition = ICD({Code = "Z12.4";
                                                       Description = "Encounter for screening for malignant neoplasm of cervix"});
                                   LastMod = 637424640000000000L|}]
            Scores = []
            Biometrics = []
        };
            {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        };
            {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        };
            {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = [{|BiometricType = DBP; BiometricMeasure = {Value = Decimal 100; UoM = Some "Hg"}; LastMod = 600851475143L|}]
        };
            {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = [{|ScoreType = BMI; ScoreMeasure = Decimal 26.8; LastMod = 600851475143L|}]
            Biometrics = []
        };
            {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = [{|ScoreType = BMI; ScoreMeasure = Decimal 26.8; LastMod = 600851475143L|}]
            Biometrics = []
        };
            {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
            ]
        
        let rules: BiometricRules list = [Age (LowerThan, Years 50M)
                                          Age (GreaterThan, Years 50M)
                                          Glycemia(GreaterThan, { Value = Decimal 50; UoM = Some "mg/dl" })
                                          Glycemia(LowerThanOrEqual, { Value = Decimal 90; UoM = Some "mg/dl" })
                                          Glycemia(LowerThanOrEqual, { Value = Decimal 90; UoM = Some "mg/dl" })
                                          Sex (Other("Intersex"))
                                          Sex (Male)
                                          MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}))
                                          MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}))
                                          MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}))
                                          Biometric(DBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})
                                          Biometric(DBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})
                                          BiometricRules.Score(BMI, GreaterThanOrEqual, Decimal 18)
                                          BiometricRules.Score(BMI, LowerThan, Decimal 18)
                                          BiometricRules.Score(BMI, LowerThan, Decimal 18)]
        
        let expected = [Some true; Some false; Some true; Some false; None; Some false; Some true; Some true
                        Some false; None; None; Some true; Some true; Some false; None]
        
        let actual = List.map2 checkBiometricRule users rules
     
        Assert.True((expected = actual))
        
    [<Fact>]
    let ``Testing checkLogicalRule`` () =
        
        
        let user1 = {
            Id = "ageRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        let user2 = {
            Id = "SexRuleUser"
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
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = [{|ScoreType = BMI; ScoreMeasure = Decimal 26.8; LastMod = 600851475143L|}]
            Biometrics = []
        }
        
        let users: User list = [user1; user1; user1; user1; user1; user1; user1; user1; user1; user1; user1; user1; user2]
        
        let rules: LogicalRules list = [Singlet(Age (GreaterThanOrEqual, Years 50M))
                                        Not(Singlet(Age (GreaterThanOrEqual, Years 50M)))
                                        Not(Singlet(MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}))))
                                        AND(Singlet(Age (LowerThanOrEqual, Years 50M)), Singlet(Sex (Male)))
                                        AND(Singlet(Age (LowerThanOrEqual, Years 50M)), Singlet(Sex (Female)))
                                        OR(Singlet(Age (LowerThanOrEqual, Years 50M)), Singlet(Sex (Female)))
                                        OR(Singlet(Age (GreaterThanOrEqual, Years 50M)), Singlet(Sex (Female)))
                                        Any[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Female))]
                                        Any[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Female)); Singlet(BiometricRules.Score(BMI, LowerThan, Decimal 18))]
                                        Any[Singlet(Age (GreaterThanOrEqual, Years 50M)); Singlet(Sex (Female)); Singlet(BiometricRules.Score(BMI, LowerThan, Decimal 18))]
                                        Any[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Male)); Singlet(BiometricRules.Score(BMI, LowerThan, Decimal 18))]
                                        All[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Male)); Singlet(BiometricRules.Score(BMI, LowerThan, Decimal 18))]
                                        All[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Male)); Singlet(BiometricRules.Score(BMI, GreaterThan, Decimal 18))]]
        
        let expected = [false; true; true; true; false; true; false; true; true; false; true; false; true]
        
        let actual = List.map2 checkLogicalRule users rules
        
        Assert.True((expected = actual))
        
type QuestionGeneratorTests(output: ITestOutputHelper) =
    let write_obj obj = output.WriteLine (sprintf "Return: %A" obj)
    
    [<Fact>]
    let ``Testing biometricRuleToQuestion`` () =
        let biometricRules: BiometricRules list = [Age (GreaterThanOrEqual, Years 50M)
                                                   Glycemia(GreaterThan, { Value = Decimal 50; UoM = Some "mg/dl" })
                                                   Sex (Male)
                                                   Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})
                                                   Biometric(DBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})
                                                   Biometric(Specified "other", LowerThan, {Value = Decimal 120; UoM = Some "mm"})
                                                   MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}))
                                                   MedicalCondition (MedicalCondition.Other("Encounter for screening for malignant neoplasm of cervix"))
                                                   BiometricRules.Score(BMI, LowerThan, Decimal 18)]
        
        let qid = generateRandomID()
        
        let biometricRuleToQuestion' = biometricRuleToQuestion qid
        let actual = biometricRules |> List.map biometricRuleToQuestion'
        
        Assert.True((actual.[0].Id = qid))
        Assert.True((actual.[0].QuestionType = QuestionType.Count))
        Assert.True((actual.[0].Content = "What is your age?"))
        Assert.True((actual.[0].AnswerType = AnswerType.Count))
        Assert.True((actual.[0].Validation = [ {UoM = "years"; Min = 0.0; Max = 130.0} ]))
        Assert.True((actual.[0].UoMs = [ "years" ]))
        Assert.True((actual.[0].AnswerRecipient.SourceQuestionId = qid))
        
        Assert.True((actual.[1].Id = qid))
        Assert.True((actual.[1].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[1].Content = "What is your blood glucose level?"))
        Assert.True((actual.[1].AnswerType = AnswerType.Float))
        Assert.True((actual.[1].Validation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]))
        Assert.True((actual.[1].UoMs = ["mg/dL"; "mmol/L"]))
        Assert.True((actual.[1].AnswerRecipient.SourceQuestionId = qid))
        
        Assert.True((actual.[2].Id = qid))
        Assert.True((actual.[2].QuestionType = QuestionType.SingleSelect))
        Assert.True((actual.[2].Content = "What is your biological gender?"))
        Assert.True((actual.[2].AnswerType = AnswerType.SingleSelect))
        Assert.True((actual.[2].SelectOptions = [ "Female"; "Male" ]))
        Assert.True((actual.[2].AnswerRecipient.SourceQuestionId = qid))
        
        Assert.True((actual.[3].Id = qid))
        Assert.True((actual.[3].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[3].AnswerType = AnswerType.Integer))
        Assert.True((actual.[3].Content = "Please indicate your most recent systolic blood pressure readings."))
        Assert.True((actual.[3].Validation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 } ]))
        Assert.True((actual.[3].UoMs = ["mmHg"]))
        Assert.True((actual.[3].AnswerRecipient.SourceQuestionId = qid))
        
        Assert.True((actual.[4].Id = qid))
        Assert.True((actual.[4].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[4].Content = "Please indicate your most recent diastolic blood pressure readings."))
        Assert.True((actual.[4].AnswerType = AnswerType.Integer))
        Assert.True((actual.[4].Validation = [ { UoM = "mmHg"; Min = 30.0; Max = 370.0 } ]))
        Assert.True((actual.[4].UoMs = ["mmHg"]))
        Assert.True((actual.[4].AnswerRecipient.SourceQuestionId = qid))
        
        let (Biometric (s, _, _)) = biometricRules.[5]
        Assert.True((actual.[5].Id = qid))
        Assert.True((actual.[5].QuestionType = QuestionType.Numerical))
        Assert.True((actual.[5].Content = sprintf "Please indicate your most recent value for %s." (s.ToString())))
        Assert.True((actual.[5].AnswerType = AnswerType.Float))
        Assert.True((actual.[5].UoMs = ["mm"]))
        Assert.True((actual.[5].AnswerRecipient.SourceQuestionId = qid))
        
        let (BiometricRules.MedicalCondition(ICD{Code = code; Description = desc})) = biometricRules.[6]
        Assert.True((actual.[6].Id = qid))
        Assert.True((actual.[6].QuestionType = QuestionType.YesNo))
        Assert.True((actual.[6].Content = "Is the following condition true in your case? Condition: " + desc))
        Assert.True((actual.[6].AnswerType = AnswerType.Bool))
        Assert.True((actual.[6].AnswerRecipient.SourceQuestionId = qid))
        
        let(BiometricRules.MedicalCondition(MedicalCondition.Other(desc7))) = biometricRules.[7]
        Assert.True((actual.[7].Id = qid))
        Assert.True((actual.[7].QuestionType = QuestionType.YesNo))
        Assert.True((actual.[7].Content = "Is the following condition true in your case? Condition: " + desc7))
        Assert.True((actual.[7].AnswerType = AnswerType.Bool))
        Assert.True((actual.[7].AnswerRecipient.SourceQuestionId = qid))
        
        Assert.True((actual.[8].Id = qid))
        Assert.True((actual.[8].QuestionType = QuestionType.AutoSolve))
        Assert.True((actual.[8].Content = "This question is solved by the algorithm!"))
        Assert.True((actual.[8].AnswerType = AnswerType.Score))
        Assert.True((actual.[8].AnswerRecipient.SourceQuestionId = qid))
        
    [<Fact>]
        let ``Testing partitionBiometricEntities`` () =
            let lrs: LogicalRules list = [Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"})))
                                          Singlet(MedicalCondition (MedicalCondition.Other("Encounter for screening for malignant neoplasm of cervix")))
                                          Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"}))
                                          AND(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(Sex (Female)))
                                          OR(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))))
                                          OR(AND(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(Sex (Female))), Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))))
                                          Any[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Female)); Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"})))]
                                          All[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Female)); Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"})))]
                                          Not(Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))))]
            
            let actual = List.map2 partitionBiometricEntities lrs [{| MC = [MedicalCondition (ICD({ Code = "Z11.1"; Description = "blabla"}))];
                                                                      Rest = [MedicalCondition (ICD({ Code = "Z22.2"; Description = "barbar"}))];|};
                                                                   {| MC = [MedicalCondition (ICD({ Code = "Z11.1"; Description = "blabla"}))];
                                                                      Rest = [MedicalCondition (ICD({ Code = "Z22.2"; Description = "barbar"}))];|}
                                                                   {| MC = [MedicalCondition (ICD({ Code = "Z11.1"; Description = "blabla"}))];
                                                                      Rest = [MedicalCondition (ICD({ Code = "Z22.2"; Description = "barbar"}))];|}
                                                                   {| MC = [MedicalCondition (ICD({ Code = "Z11.1"; Description = "blabla"}))];
                                                                      Rest = [MedicalCondition (ICD({ Code = "Z22.2"; Description = "barbar"}))];|}
                                                                   {| MC = []; Rest = [];|}
                                                                   {| MC = []; Rest = [];|}
                                                                   {| MC = []; Rest = [];|}
                                                                   {| MC = []; Rest = [];|}
                                                                   {| MC = []; Rest = [];|}] 
            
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
        let ``Testing medConditionsToQuestion`` () =
            let conditions: MedicalCondition list = [MedicalCondition.ICD({ Code = "Z11.1"; Description = "blabla" });
                                                     MedicalCondition.Other("Encounter for screening for malignant neoplasm of cervix")]
            
            let actual = medConditionsToQuestion (conditions: MedicalCondition list)
            
            Assert.True((actual.QuestionType = QuestionType.MultipleSelect))
            Assert.True((actual.Content = "Please indicate which of the following applies to you."))
            Assert.True((actual.AnswerType = AnswerType.MultipleSelect))
            Assert.True((actual.SelectOptions = ["blabla"; "Encounter for screening for malignant neoplasm of cervix"]))
            
    [<Fact>]
        let ``Testing logicalRulesToQuestions`` () =
            let rules = [OR(AND(Singlet(Age (LowerThanOrEqual, Years 100M)), Singlet(Sex (Female))), Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))));
                         Not(Singlet(MedicalCondition (ICD({ Code = "B00.1"; Description = "bazbaz"}))));
                         Singlet(Biometric(SBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"})) ]
            
            let actual = List.map logicalRulesToQuestions rules
            
            Assert.True((actual.[0].[0].QuestionType = QuestionType.YesNo))
            Assert.True((actual.[0].[0].Content = "Is the following condition true in your case? Condition: bazbaz"))
            Assert.True((actual.[0].[0].AnswerType = AnswerType.Bool))
            
            Assert.True((actual.[0].[1].QuestionType = QuestionType.SingleSelect))
            Assert.True((actual.[0].[1].Content = "What is your biological gender?"))
            Assert.True((actual.[0].[1].AnswerType = AnswerType.SingleSelect))
            Assert.True((actual.[0].[1].SelectOptions = [ "Female"; "Male" ]))
            
            Assert.True((actual.[0].[2].QuestionType = QuestionType.Count))
            Assert.True((actual.[0].[2].Content = "What is your age?"))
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
        let ``Testing generateNextQuestion`` () =
            let user1 = {
                            Id = "user1"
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
                            LastSeedMod = 600851475143L
                            Age = Years 34M
                            MedicalConditions = [{|MedicalCondition = ICD({Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"})
                                                   LastMod = 637424640000000000L|}]
                            RejectedMedicalConditions = []
                            Scores = []
                            Biometrics = []
                          }
            let user2 = {
                            Id = "user2"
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
                            LastSeedMod = 600851475143L
                            Age = Years 34M
                            MedicalConditions = [{|MedicalCondition = ICD({Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"})
                                                   LastMod = 637424640000000000L|}]
                            RejectedMedicalConditions = []
                            Scores = []
                            Biometrics = [{|BiometricType = SBP; BiometricMeasure = {Value = Decimal 100; UoM = Some "mmHg"}; LastMod = 600851475143L|}]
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
        let ``Testing generateNextAction`` () =
            let user1 = {
                            Id = "user1"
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
                            LastSeedMod = 600851475143L
                            Age = Years 34M
                            MedicalConditions = [{|MedicalCondition = ICD({Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"})
                                                   LastMod = 637424640000000000L|}]
                            RejectedMedicalConditions = []
                            Scores = []
                            Biometrics = []
                          }
            
            let recommendation1 = Recommendation ({ Type = Treatment
                                                    Grade = NoGrade
                                                    Description = "topical fluoride varnish"
                                                    Periodicity = Nothing
                                                    ICD = None})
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
                                         Decision {| Branches = {| No = GuidelineProposal(Single [{ Type = Behavior;
                                                                                                    Grade = NoGrade;
                                                                                                    Description = "Nicotine Replacement";
                                                                                                    Periodicity = Nothing;
                                                                                                    ICD = Some { Code = "HZ80"; Description = "Nicotine Replacement" }}]);
                                                                    Yes = RejectionWithGrade NoGrade |};
                                                     LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))
                                                   |}
                                         Decision {| Branches = {| No = GuidelineProposal(Single [{ Type = Behavior;
                                                                                                    Grade = NoGrade;
                                                                                                    Description = "Nicotine Replacement";
                                                                                                    Periodicity = Nothing;
                                                                                                    ICD = Some { Code = "HZ80"; Description = "Nicotine Replacement" }}]);
                                                                    Yes = RejectionWithGrade NoGrade |};
                                                     LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z00.1"; Description = "Made up ICD for testing" }))
                                                   |}]
            
            let inputUsers = [user1; user1; user1; user1]
            let inputSelectionRules = [selectionRule1; selectionRule2; selectionRule3; selectionRule4]
            
            let actualAction = List.map2 generateNextAction inputUsers inputSelectionRules
            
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
        let ``Testing retrieveNextQuestion`` () =
            let user1 = {
                        Id = "user1"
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
                        LastSeedMod = 600851475143L
                        Age = Years 34M
                        MedicalConditions = [{|MedicalCondition = ICD({Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"})
                                               LastMod = 637424640000000000L|}]
                        RejectedMedicalConditions = []
                        Scores = []
                        Biometrics = []
                      }
            let user2 = {
                        Id = "user1"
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
                        LastSeedMod = 600851475143L
                        Age = Years 34M
                        MedicalConditions = [{|MedicalCondition = ICD({Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"})
                                               LastMod = 637424640000000000L|}]
                        RejectedMedicalConditions = []
                        Scores = []
                        Biometrics = [{|BiometricType = Specified "systolic blood pressure"; BiometricMeasure = {Value = Decimal 100; UoM = Some "mmHg"}; LastMod = 600851475143L|}]
                      }
            let user3 = {user2 with Biometrics = [{|BiometricType = Specified "systolic blood pressure"; BiometricMeasure = {Value = Decimal 150; UoM = Some "mmHg"}; LastMod = 600851475143L|}]}
            
            let inputUsers = [user1; user1; user2; user3]
            let inputIds = [500; 15; 15; 15]
            
            let actualAction = List.map2 retrieveNextQuestion inputUsers inputIds
            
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