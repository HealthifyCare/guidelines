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
        let guidelinePath = guidelinesLoader 9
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
        let guidelinePath = guidelinesLoader 10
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

        let guidelinePath = guidelinesLoader 11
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

        let guidelinePath = guidelinesLoader 12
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

        let guidelinePath = guidelinesLoader 13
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

        let guidelinePath = guidelinesLoader 14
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


        let guidelinePath = guidelinesLoader 15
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


        let guidelinePath = guidelinesLoader 16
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
 
        let guidelinePath = guidelinesLoader 17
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

        let guidelinePath = guidelinesLoader 19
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


        let guidelinePath = guidelinesLoader 20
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

        let guidelinePath = guidelinesLoader 21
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

        let guidelinePath = guidelinesLoader 22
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

        let guidelinePath = guidelinesLoader 23
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A" guidelinePath
        printf "%A" actualGuideline
        
        write guidelinePath actualGuideline
        
        Assert.True((expectedGuideline = actualGuideline))