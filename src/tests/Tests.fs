module Tests

open System
open System.Collections.Generic
open Xunit
open Xunit.Abstractions

open Guidelines
open Types
open Parser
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
        
        let guidelinePath = guidelinesLoader 0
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
            
        let guidelinePath = guidelinesLoader 1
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
          
        let guidelinePath = guidelinesLoader 2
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
            
        let guidelinePath = guidelinesLoader 3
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
        let guidelinePath = guidelinesLoader 4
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
        let guidelinePath = guidelinesLoader 5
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
        let guidelinePath = guidelinesLoader 6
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
        let guidelinePath = guidelinesLoader 7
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
        let guidelinePath = guidelinesLoader 8
        let actualGuideline = guidelineParser guidelinePath
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))