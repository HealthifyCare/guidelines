module Tests.GuidelinesEncoding

open Xunit
open Xunit.Abstractions

open Guidelines
open Types
open Parser
open GuidelinesGlobal

[<Trait("Category", "UnitTest")>]        
type GuidelinesEncodingTests(output: ITestOutputHelper) =
    let writeActual path guideline = output.WriteLine (sprintf "Testing Guideline: %s \n Actual Encoding: \n %A \n" path guideline)
    let writeExpected path guideline = output.WriteLine (sprintf "Testing Guideline: %s \n Expected Encoding: \n %A \n" path guideline)
    
    let writeObject object = output.WriteLine (sprintf "%A" object)
    
    let guidelinesLoader index =
        (DATADIR |> loadPaths).[index].GuidelinePath
        
    [<Fact>]
    let ``Testing - Lung Cancer Screening`` () =
        // TODO: Warnings
        let logicalRules3 = OR(
                                Singlet (MedicalCondition (ICD { Code = "F17.21"; Description = "Nicotine dependence, cigarettes" })),
                                   AND (Singlet (MedicalCondition (ICD { Code = "F7.211"; Description = "Nicotine dependence, cigarettes, in remission" })),
                                      Singlet (Biometric (Specified "duration of [f7.211: nicotine dependence, cigarettes, in remission]", LowerThanOrEqual, { Value = 15M; UoM = Some "years" })))
                            )
        let logicalRules2 = Singlet(Biometric(Specified("pack-year"), GreaterThanOrEqual, { Value = 30M; UoM = None }))
        
        let logicalRules1 = AND(Singlet (Age (GreaterThanOrEqual, Years 55M)), Singlet (Age (LowerThanOrEqual, Years 80M)))
        let guidelineRecommendation = GuidelineProposal(
                                        Recommendation { ID = "GR.00035"; Type = Screening
                                                         Grade = GradeB
                                                         Description = "LDCT"
                                                         Periodicity = EveryXYears 1
                                                         ICD = None
                                                         Details = {
                                                                Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                            } }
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
//        for item in GUIDELINES_DATA do
//            writeObject item
        
        Assert.True((expectedGuideline = actualGuideline))
    
    [<Fact>]
    let ``Testing - Prevention of Dental Caries`` () =
        
        let recommendation1 = { ID = "Z29.3"
                                Type = Treatment
                                Grade = GradeB
                                Description = "Encounter for prophylactic fluoride administration"
                                Periodicity = Nothing
                                ICD = Some({ Code = "Z29.3"; Description = "Encounter for prophylactic fluoride administration" })
                                Details = {
                                            Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                        }}
        let recommendation2 = { ID = "GR.00020"
                                Type = Treatment
                                Grade = GradeB
                                Description = "topical fluoride varnish"
                                Periodicity = Nothing
                                ICD = None
                                Details = {
                                            Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                        }}
        
        let guidelineRecommendation3 = GuidelineProposal(GuidelineRecommendation.Multiple([recommendation1; recommendation2]))
        let guidelineRecommendation2 = GuidelineProposal(Recommendation ({
                                                                 ID = "Z29.3"
                                                                 Type = Treatment
                                                                 Grade = GradeB
                                                                 Description = "Encounter for prophylactic fluoride administration"
                                                                 Periodicity = Nothing
                                                                 ICD = Some ({ Code = "Z29.3"; Description = "Encounter for prophylactic fluoride administration" })
                                                                 Details = {
                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                    }}))
       
        let guidelineRecommendation1 = GuidelineProposal(Recommendation ({
                                                               ID = "GR.00020"
                                                               Type = Treatment
                                                               Grade = GradeB
                                                               Description = "topical fluoride varnish"
                                                               Periodicity = Nothing
                                                               ICD = None
                                                               Details = {
                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                    }}))
        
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
                                                    LogicalRules = Singlet(Biometric (Specified "progeny age", GreaterThan, { Value = 6M; UoM = Some "months" }))
                                                |})
                                            |};
                                            LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other("water supply deficient in fluoride")))
                                        |})
                        |};
            LogicalRules = AND (Singlet (MedicalCondition (MedicalCondition.Other "Have kids")),
                                Singlet (Biometric (Specified "progeny age", LowerThanOrEqual, { Value = 5M; UoM = Some "years" })))
            |})
            
        let guidelinePath = guidelinesLoader 24
        let actualGuideline = guidelineParser guidelinePath
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
    
    [<Fact>]
    let ``Testing - Chlamydia and Gonorheea Screening`` () =
        
        let multiple1 = {ID = "GR.00041" 
                         Type = Screening;
                         Grade = NoGrade;
                         Description = "NAAT for Chlamydia";
                         Periodicity = Nothing;
                         ICD = None
                         Details = {
                                    Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                }};

        let multiple2 = {    ID = "GR.00042"
                             Type = Screening;
                             Grade = NoGrade;
                             Description = "NAAT for Gonorheea";
                             Periodicity = Nothing;
                             ICD = None
                             Details = {
                                    Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                }};
        
        let guidelineRecommendation1 = Manifold([GuidelineProposal(Multiple([multiple1; multiple2])); Delay])
        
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
                                      AND(Singlet(MedicalCondition(MedicalCondition.Other "inconsistent condom use")),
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
                
        let multiple3 = { ID = "GR.00041"
                          Type = Screening;
                          Grade = NoGrade
                          Description = "NAAT for Chlamydia"
                          Periodicity = Nothing
                          ICD = None
                          Details = {
                                    Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                }};

        let multiple4 = {ID = "GR.00042"
                         Type = Screening;
                         Grade = NoGrade;
                         Description = "NAAT for Gonorheea";
                         Periodicity = Nothing;
                         ICD = None
                         Details = {
                                    Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                }}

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
          
        let guidelinePath = guidelinesLoader 9
        let actualGuideline = guidelineParser guidelinePath
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Diet and Physical Activity for Adults Without Known Risk Factors`` () =

        let multiple1 = { ID = "Z71.3"
                          Type = Behavior;
                          Grade = GradeC;
                          Description = "Dietary counseling and surveillance";
                          Periodicity = Nothing;
                          ICD = Some({ Code = "Z71.3"; Description = "Dietary counseling and surveillance" })
                          Details = {
                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                    }}
        let multiple2 = { ID = "Z71.82"
                          Type = Behavior;
                          Grade = GradeC;
                          Description = "Exercise counseling";
                          Periodicity = Nothing;
                          ICD = Some({ Code = "Z71.82"; Description = "Exercise counseling" })
                          Details = {
                                    Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                }}
        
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Vision in Children Ages 6 Months to 5 Years`` () =

        let expectedGuideline =
                Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                          Yes = Decision {| Branches = {| No = RejectionWithGrade GradeI;
                                                                          Yes = GuidelineProposal(Multiple[{  ID = "GR.00009"
                                                                                                              Type = Screening;
                                                                                                              Grade = GradeB;
                                                                                                              Description ="Visual acuity tests";
                                                                                                              Periodicity = Nothing;
                                                                                                              ICD = None
                                                                                                              Details = {
                                                                                                                            Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                        }};
                                                                                                            { ID = "GR.00010"
                                                                                                              Type = Screening;
                                                                                                              Grade = GradeB;
                                                                                                              Description = "Ocular alignment tests";
                                                                                                              Periodicity = Nothing;
                                                                                                              ICD = None
                                                                                                              Details = {
                                                                                                                            Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                        }};
                                                                                                            { ID = "GR.00011"
                                                                                                              Type = Screening;
                                                                                                              Grade = GradeB;
                                                                                                              Description = "Steroacuity tests";
                                                                                                              Periodicity = Nothing;
                                                                                                              ICD = None
                                                                                                              Details = {
                                                                                                                            Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                        }}
                                                                                                            ]
                                                                                                )
                                                                         |};
                                                           LogicalRules = Singlet(Biometric(Specified "progeny age", GreaterThanOrEqual, { Value = 3M; UoM = Some "years" }))
                                                           |}
                                        |};
                             LogicalRules = Singlet(Biometric(Specified "progeny age", LowerThanOrEqual, { Value = 5M; UoM = Some "years" })) |}
        let guidelinePath = guidelinesLoader 36
        let actualGuideline = guidelineParser guidelinePath
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Tuberculosis Screening`` () =

        let expectedGuideline =
                 Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                           Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                          Yes = GuidelineProposal(GuidelineRecommendation.Single [{ ID = "GR.00030";
                                                                                                                                            Type = Screening;
                                                                                                                                            Grade = GradeB;
                                                                                                                                            Description = "TST";
                                                                                                                                            Periodicity = Nothing;
                                                                                                                                            ICD = None;
                                                                                                                                            Details = {
                                                                                                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                                    }};
                                                                                                                                          { ID = "GR.00031"
                                                                                                                                            Type = Screening;
                                                                                                                                            Grade = GradeB;
                                                                                                                                            Description = "IGRA";
                                                                                                                                            Periodicity = Nothing;
                                                                                                                                            ICD = None
                                                                                                                                            Details = {
                                                                                                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                                    }}
                                                                                                                                          ]
                                                                                                                                )
                                                                                                        |};
                                                                                            LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "has lived in high risk TB congregate settings"))
                                                                                           |};
                                                                         Yes = GuidelineProposal(GuidelineRecommendation.Single[{ ID = "GR.00030";
                                                                                                          Type = Screening;
                                                                                                          Grade = GradeB;
                                                                                                          Description = "TST";
                                                                                                          Periodicity = Nothing;
                                                                                                          ICD = None;
                                                                                                          Details = {
                                                                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                    }};
                                                                                                        { ID = "GR.00031"
                                                                                                          Type = Screening;
                                                                                                          Grade = GradeB;
                                                                                                          Description = "IGRA";
                                                                                                          Periodicity = Nothing;
                                                                                                          ICD = None
                                                                                                          Details = {
                                                                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                    }}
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Preeclampsia`` () =

        let expectedGuideline =
                          Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                    Yes = Decision {| Branches = {| No = Delay;
                                                                                    Yes = GuidelineProposal(Recommendation{  ID = "GR.00016"
                                                                                                                             Type = Screening;
                                                                                                                             Grade = GradeB;
                                                                                                                             Description = "Blood pressure measurement";
                                                                                                                             Periodicity = Nothing;
                                                                                                                             ICD = None
                                                                                                                             Details = {
                                                                                                                                            Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                        }}
                                                                                                            )
                                                                                 |};
                                                                      LogicalRules = AND (Singlet (Biometric (SBP, GreaterThanOrEqual, { Value = 120M; UoM = Some "mmHg" })),
                                                                                      AND (Singlet (Biometric (SBP, LowerThanOrEqual, { Value = 129M; UoM = Some "mmHg" })),
                                                                                         Singlet (Biometric (DBP, LowerThan, { Value = 80M; UoM = Some "mmHg" }))
                                                                                                            )
                                                                                            )
                                                                    |}
                                                |};
                                      LogicalRules = AND(Singlet(Sex Female), Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })))
                                    |}
        let guidelinePath = guidelinesLoader 23
        let actualGuideline = guidelineParser guidelinePath
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Diet and Physical Activity for Adults with Risk Factors`` () =
        
        let guidelineProposal1 = GuidelineProposal(Recommendation {   ID = "Z71.6"
                                                                      Type = Behavior;
                                                                      Grade = NoGrade;
                                                                      Description = "Tobacco abuse counseling";
                                                                      Periodicity = Nothing;
                                                                      ICD = Some { Code = "Z71.6"; Description = "Tobacco abuse counseling" }
                                                                      Details = {
                                                                                 Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                }
                                                                  }
                                                  )
        
        let guidelineProposal2 = GuidelineProposal(Multiple[{ID = "Z71.3"
                                                             Type = Behavior;
                                                             Grade = GradeB;
                                                             Description = "Dietary counseling and surveillance";
                                                             Periodicity = Nothing;
                                                             ICD = Some{ Code = "Z71.3"; Description = "Dietary counseling and surveillance" }
                                                             Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }
                                                         };
                                                           { ID = "Z71.82"
                                                             Type = Behavior;
                                                             Grade = GradeB;
                                                             Description = "Exercise counseling";
                                                             Periodicity = Nothing;
                                                             ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" }
                                                             Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }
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
                                 
        let guidelineProposal3 = GuidelineProposal(Multiple[{ID = "Z71.3"
                                                             Type = Behavior;
                                                             Grade = GradeB;
                                                             Description = "Dietary counseling and surveillance";
                                                             Periodicity = Nothing;
                                                             ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" }
                                                             Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }
                                                            };
                                                           { ID = "Z71.82"
                                                             Type = Behavior
                                                             Grade = GradeB
                                                             Description = "Exercise counseling"
                                                             Periodicity = Nothing
                                                             ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" }
                                                             Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }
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
                                    Recommendation { ID = "Z13.2"
                                                     Type = Screening;
                                                     Grade = NoGrade;
                                                     Description = "Encounter for screening for nutritional, metabolic and other endocrine disorders";
                                                     Periodicity = Nothing;
                                                     ICD = Some { Code = "Z13.2"; Description = "Encounter for screening for nutritional, metabolic and other endocrine disorders" }
                                                     Details = {
                                                                 Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                } })
        
        let guidelineProposal5 = GuidelineProposal(Recommendation{ID = "Z71.6"
                                                                  Type = Behavior;
                                                                  Grade = NoGrade;
                                                                  Description = "Tobacco abuse counseling";
                                                                  Periodicity = Nothing;
                                                                  ICD = Some { Code = "Z71.6"; Description = "Tobacco abuse counseling" }
                                                                  Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        } })
        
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
        
        let guidelineProposal6 = GuidelineProposal(Recommendation { ID = "Z71.6"
                                                                    Type = Behavior;
                                                                    Grade = NoGrade;
                                                                    Description = "Tobacco abuse counseling";
                                                                    Periodicity = Nothing;
                                                                    ICD = Some { Code = "Z71.6"; Description = "Tobacco abuse counseling" }
                                                                    Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Gestational Diabetes Mellitus`` () =
        
        let guidelineProposal1 = GuidelineProposal(Recommendation{ ID = "GR.00045"
                                                                   Type = Screening;
                                                                   Grade = NoGrade;
                                                                   Description = "Oral glucose tolerance test";
                                                                   Periodicity = Nothing;
                                                                   ICD = None
                                                                   Details = {
                                                                             Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                            }
                                                                   })
        
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                  Yes = GuidelineProposal(Recommendation{ ID = "GR.00045"
                                                                                          Type = Screening;
                                                                                          Grade = NoGrade;
                                                                                          Description = "Oral glucose tolerance test";
                                                                                          Periodicity = Nothing;
                                                                                          ICD = None
                                                                                          Details = {
                                                                                                     Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                    }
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Osteoporosis Screening`` () =
        
        let guidelineProposal1 = GuidelineProposal(GuidelineRecommendation.Single [{ID = "GR.00032";
                                                            Type = Screening;
                                                            Grade = NoGrade;
                                                            Description = "Central DXA";
                                                            Periodicity = Nothing;
                                                            ICD = None;
                                                            Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                           { ID = "GR.00033";
                                                             Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Peripheral DXA";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                           { ID = "GR.00034"
                                                             Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "QUS";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }}])
        
        let logicalRules1 = Not(OR(Singlet(MedicalCondition(MedicalCondition.Other "metabolic bone disease")),
                               OR(Singlet(MedicalCondition(MedicalCondition.Other "untreated hyperthyroidism")),
                                  OR(Singlet(MedicalCondition(ICD { Code ="Z79.5"; Description = "Long term (current) use of steroids" })),
                                     OR(Singlet(MedicalCondition(ICD { Code = "Z79.811"; Description = "Long term (current) use of aromatase inhibitors" })),
                                        Singlet(MedicalCondition(ICD { Code = "Z79.818"; Description = "Long term (current) use of other agents affecting estrogen receptors and estrogen levels" })))))))

        let logicalRules2 = OR(Singlet(Biometric(Specified "ost score", LowerThan, { Value = 2M; UoM = None })),
                              OR(Singlet(Biometric(Specified "orai score", GreaterThanOrEqual, { Value = 9M; UoM = None })),
                                 OR(Singlet(Biometric(Specified "osiris score", LowerThan, { Value = 1M; UoM = None })),
                                    OR(Singlet(Biometric(Specified "score score", GreaterThanOrEqual, { Value = 6M; UoM = None })),
                                          Singlet(Biometric(Specified "frax", GreaterThanOrEqual, { Value = 9.3M; UoM = None }))))))
        
        let logicalRules3 = OR(Singlet(MedicalCondition(MedicalCondition.Other "Parental history of hip fracture")),
                                OR(Singlet(MedicalCondition(ICD { Code = "F10.10"; Description = "Alcohol abuse, uncomplicated" })),
                                   OR(Singlet(MedicalCondition(ICD { Code = "F17.200"; Description = "Nicotine dependence, unspecified, uncomplicated" })),
                                      Singlet(Score(BMI, LowerThanOrEqual, 18.5M)))))
        
        let guidelineProposal2 = GuidelineProposal(GuidelineRecommendation.Single [{ID = "GR.00032";
                                                            Type = Screening;
                                                            Grade = NoGrade;
                                                            Description = "Central DXA";
                                                            Periodicity = Nothing;
                                                            ICD = None;
                                                            Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                           { ID = "GR.00033"
                                                             Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Peripheral DXA";
                                                             Periodicity = Nothing;
                                                             ICD = None
                                                             Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                           { ID = "GR.00034";
                                                             Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "QUS";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }}])
        
        let logicalRules4 = Not(OR(Singlet(MedicalCondition(MedicalCondition.Other "metabolic bone disease")),
                               OR(Singlet(MedicalCondition(MedicalCondition.Other "untreated hyperthyroidism")),
                                  OR(Singlet(MedicalCondition(ICD { Code = "Z79.5"; Description = "Long term (current) use of steroids" })),
                                     OR(Singlet(MedicalCondition(ICD { Code = "Z79.811"; Description = "Long term (current) use of aromatase inhibitors" })),
                                        Singlet(MedicalCondition(ICD { Code = "Z79.818"; Description = "Long term (current) use of other agents affecting estrogen receptors and estrogen levels" })))))))

        let expectedGuideline =
            Decision {| Branches = {| No = Rejection;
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Obesity in Children and Adolescents`` () =
        
        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                      Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                      Yes = GuidelineProposal(Multiple [{ ID = "Z71.82"
                                                                                                          Type = Behavior
                                                                                                          Grade = NoGrade
                                                                                                          Description = "Exercise counseling"
                                                                                                          Periodicity = Nothing
                                                                                                          ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" }
                                                                                                          Details = {
                                                                                                                     Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                    }};
                                                                                                        { ID = "Z71.3"
                                                                                                          Type = Behavior
                                                                                                          Grade = NoGrade
                                                                                                          Description = "Dietary counseling and surveillance"
                                                                                                          Periodicity = Nothing
                                                                                                          ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" }
                                                                                                          Details = {
                                                                                                                     Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                    }}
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
            
    [<Fact>]
    let ``Testing - Cancer (Genetic testing)`` () =
        
        let expectedGuideline =
             Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                       Yes = Decision {| Branches = {| No = RejectionWithGrade GradeD;
                                                                       Yes = GuidelineProposal(Recommendation { ID = "Z71.83"
                                                                                                                Type = Behavior
                                                                                                                Grade = GradeB
                                                                                                                Description = "Encounter for nonprocreative genetic counseling"
                                                                                                                Periodicity = Nothing
                                                                                                                ICD = Some { Code = "Z71.83"; Description = "Encounter for nonprocreative genetic counseling" }
                                                                                                                Details = {
                                                                                                                     Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                    }})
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]
    let ``Testing - Screening for Depression in Children and Adolescents`` () =
        
        let expectedGuideline =
             Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                       Yes = Decision {| Branches = {| No = RejectionWithGrade GradeI
                                                                       Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                                                                                       Yes = GuidelineProposal(Multiple [{ ID = "GR.00046"
                                                                                                                                           Type = Treatment;
                                                                                                                                           Grade = NoGrade;
                                                                                                                                           Description = "pharmacotherapy";
                                                                                                                                           Periodicity = Nothing;
                                                                                                                                           ICD = None
                                                                                                                                           Details = {
                                                                                                                                                     Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                                    }};
                                                                                                                                           { ID = "GZ53ZZZ"
                                                                                                                                             Type = Treatment;
                                                                                                                                             Grade = NoGrade;
                                                                                                                                             Description = "Individual Psychotherapy, Interpersonal";
                                                                                                                                             Periodicity = Nothing;
                                                                                                                                             ICD = Some { Code = "GZ53ZZZ"; Description = "Individual Psychotherapy, Interpersonal" }
                                                                                                                                             Details = {
                                                                                                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                                        }};
                                                                                                                                           { ID = "GR.00047"
                                                                                                                                             Type = Treatment;
                                                                                                                                             Grade = NoGrade;
                                                                                                                                             Description = "collaborative care";
                                                                                                                                             Periodicity = Nothing;
                                                                                                                                             ICD = None
                                                                                                                                             Details = {
                                                                                                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                                        }};
                                                                                                                                           { ID = "GZ53ZZZ"
                                                                                                                                             Type = Treatment;
                                                                                                                                             Grade = NoGrade;
                                                                                                                                             Description = "Individual Psychotherapy, Interpersonal";
                                                                                                                                             Periodicity = Nothing;
                                                                                                                                             ICD = Some { Code = "GZ53ZZZ"; Description = "Individual Psychotherapy, Interpersonal" }
                                                                                                                                             Details = {
                                                                                                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                                        }}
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Unhealthy Alcohol Use`` () =
        
        let expectedGuideline =
              Decision {| Branches = {| No = Rejection;
                                        Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                        Yes = GuidelineProposal(Recommendation { ID = "Z71.4"
                                                                                                                 Type = Behavior
                                                                                                                 Grade = NoGrade
                                                                                                                 Description = "Alcohol abuse counseling and surveillance"
                                                                                                                 Periodicity = Nothing
                                                                                                                 ICD = Some { Code = "Z71.4"
                                                                                                                              Description = "Alcohol abuse counseling and surveillance" }
                                                                                                                 Details = {
                                                                                                                             Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                            }}
                                                                        )
                                                                     |};
                                                            LogicalRules = OR(Singlet(MedicalCondition(ICD { Code = "Z13.39"
                                                                                                             Description = "Encounter for screening examination for other mental health and behavioral disorders" })),
                                                                             OR(Singlet(MedicalCondition(MedicalCondition.Other "AUDIT-C")),
                                                                                Singlet(MedicalCondition (MedicalCondition.Other "SASQ"))))
                                                        |}
                                     |};
                            LogicalRules = OR(Singlet(Age(GreaterThan, Years 18M)),
                                              AND(Singlet(Sex Female), Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" }))))
                        |}

        let guidelinePath = guidelinesLoader 35
        let actualGuideline = guidelineParser guidelinePath
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]      
    let ``Testing - HBP`` () =
        
        let guidelineProposal1 = GuidelineProposal(GuidelineRecommendation.Single [{ID = "GR.00026";
                                                            Type = Screening;
                                                            Grade = NoGrade;
                                                            Description = "Ambulatory blood pressure measurement";
                                                            Periodicity = Nothing;
                                                            ICD = None;
                                                            Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                           { ID = "GR.00027";
                                                             Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Home blood pressure measurement";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }}])
        let guidelineProposal2 = GuidelineProposal(GuidelineRecommendation.Single [{ ID = "GR.00026";
                                                             Type = Screening;
                                                             Grade = NoGrade;
                                                             Description = "Ambulatory blood pressure measurement";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                             { ID = "GR.00027"
                                                               Type = Screening;
                                                               Grade = NoGrade;
                                                               Description = "Home blood pressure measurement";
                                                               Periodicity = Nothing;
                                                               ICD = None
                                                               Details = {
                                                                             Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                            }}])
        let logicalRules1 = Singlet(MedicalCondition(ICD { Code = "R03.0"; Description = "Elevated blood-presure reading, without diagnosis of hypertension" }))
        
        let logicalRules2 = Singlet(MedicalCondition(ICD { Code = "R03.0"; Description = "Elevated blood-presure reading, without diagnosis of hypertension" }))
        
        let logicalRules3 = OR(Singlet(Biometric(SBP, GreaterThanOrEqual, { Value = 130M; UoM = Some "mmHg" })),
                               OR(Singlet(Biometric(DBP, GreaterThanOrEqual, { Value = 85M; UoM = Some "mmHg" })),
                                  OR(Singlet(MedicalCondition(ICD { Code = "E66.9"; Description = "Obesity, unspecified" })),
                                     OR(Singlet(MedicalCondition(ICD { Code = "E66.3"; Description = "Overweight" })),
                                        Singlet(MedicalCondition(MedicalCondition.Other "African Americans"))))))
        
        let guidelineProposal3 = GuidelineProposal(GuidelineRecommendation.Single [{ID = "GR.00026";
                                                            Type = Screening;
                                                            Grade = NoGrade;
                                                            Description = "Ambulatory blood pressure measurement";
                                                            Periodicity = Nothing;
                                                            ICD = None;
                                                            Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                            { ID = "GR.00027"
                                                              Type = Screening;
                                                              Grade = NoGrade;
                                                              Description = "Home blood pressure measurement";
                                                              Periodicity = Nothing;
                                                              ICD = None
                                                              Details = {
                                                                         Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }}])
        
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Colorectal Cancer Screening`` () =
        
        let guidelineProposal1 = GuidelineProposal(GuidelineRecommendation.Single [{ID = "GR.00002";
                                                            Type = Screening;
                                                            Grade = GradeA;
                                                            Description = "Fecal occult blood test";
                                                            Periodicity = Nothing;
                                                            ICD = None;
                                                            Details = {
                                                                      Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                      }};
                                                           { ID = "GR.00003";
                                                             Type = Screening;
                                                             Grade = GradeA;
                                                             Description = "Fecal immunochemical test";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                      Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                      }};
                                                           { ID = "GR.00004";
                                                             Type = Screening;
                                                             Grade = GradeA;
                                                             Description = "Fecal DNA test";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                      Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                      }};
                                                           { ID = "GR.00005";
                                                             Type = Screening;
                                                             Grade = GradeA;
                                                             Description = "Flexible sigmoidoscopy";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                      Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                      }};
                                                           { ID = "GR.00006";
                                                             Type = Screening;
                                                             Grade = GradeA;
                                                             Description = "Colonoscopy";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                      Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                      }};
                                                           { ID = "GR.00007";
                                                             Type = Screening;
                                                             Grade = GradeA;
                                                             Description = "CT Colonography";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                      Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                      }}])
        
        let logicalRules1 = OR(Singlet (MedicalCondition(MedicalCondition.Other "Lynch Syndrome")),
                                   OR(Singlet(MedicalCondition(MedicalCondition.Other "Family history of Lynch Syndrome or Familial adenomatous polyposis")),
                                      OR(Singlet(MedicalCondition(ICD { Code = "D12"; Description = "Benign neoplasm of colon, rectum, anus and anal canal" })),
                                         OR(Singlet(MedicalCondition(MedicalCondition.Other "Family history of colorectal cancer")),
                                            OR(Singlet(MedicalCondition(MedicalCondition.Other "Z85.03 Personal history of malignant neoplasm of large intestine")),
                                               OR(Singlet(MedicalCondition(MedicalCondition.Other "Z85.04 Personal history of malignant neoplasm of rectum, rectosigmoid junction, and anus")),
                                                  OR(Singlet(MedicalCondition(ICD { Code = "C18"; Description = "Malignant neoplasm of colon" })),
                                                     OR(Singlet(MedicalCondition(ICD { Code = "C19"; Description = "Malignant neoplasm of rectosigmoid junction" })),
                                                        OR(Singlet(MedicalCondition(ICD { Code = "C20"; Description = "Malignant neoplasm of rectum" })),
                                                           OR(Singlet(MedicalCondition(ICD { Code = "C21"; Description = "Malignant neoplasm of anus and anal canal" })),
                                                              OR(Singlet(MedicalCondition(ICD { Code = "K50"; Description = "Crohn's disease" })),
                                                                 Singlet(MedicalCondition(ICD { Code = "K51"; Description = "Ulcerative colitis" })))))))))))))
        
        let guidelineProposal2 = GuidelineProposal(Recommendation {ID = "GR.00008"
                                                                   Type = Screening;
                                                                   Grade = GradeC;
                                                                   Description = "Individualized follow-up";
                                                                   Periodicity = Nothing;
                                                                   ICD = None
                                                                   Details = {
                                                                      Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                      }})
        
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
                                       Yes = RejectionWithGrade NoGrade
                                    |};
                  LogicalRules = logicalRules1
                  |} 


        let guidelinePath = guidelinesLoader 10
        let actualGuideline = guidelineParser guidelinePath
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Tobacco Smoking Cessation (Unique)`` () =
        
        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                      Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                      Yes = Manifold [GuidelineProposal(Recommendation { ID = "Z71.6"
                                                                                                                         Type = Behavior;
                                                                                                                         Grade = NoGrade;
                                                                                                                         Description = "Tobacco abuse counseling";
                                                                                                                         Periodicity = Nothing;
                                                                                                                         ICD = Some { Code = "Z71.6"; Description = "Tobacco abuse counseling" }
                                                                                                                         Details = {
                                                                                                                                    Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                    }});
                                                                                     GuidelineProposal(Recommendation { ID = "GR.00013"
                                                                                                                        Type = Behavior;
                                                                                                                        Grade = NoGrade;
                                                                                                                        Description = "Electronic Nicotine Delivery Systems";
                                                                                                                        Periodicity = Nothing;
                                                                                                                        ICD = None
                                                                                                                        Details = {
                                                                                                                                    Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                    }});
                                                                                     Decision {| Branches = {| No = GuidelineProposal(GuidelineRecommendation.Single [{ ID = "HZ80";
                                                                                                                                                Type = Behavior;
                                                                                                                                                Grade = NoGrade;
                                                                                                                                                Description = "Nicotine Replacement";
                                                                                                                                                Periodicity = Nothing;
                                                                                                                                                ICD = Some { Code = "HZ80"; Description = "Nicotine Replacement" };
                                                                                                                                                Details = {
                                                                                                                                                           Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                                           }};
                                                                                                                                             { ID = "HZ87";
                                                                                                                                               Type = Treatment;
                                                                                                                                               Grade = NoGrade;
                                                                                                                                               Description = "Bupropion";
                                                                                                                                               Periodicity = Nothing;
                                                                                                                                               ICD = Some { Code = "HZ87"; Description = "Bupropion" };
                                                                                                                                               Details = {
                                                                                                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                                          }};
                                                                                                                                             { ID = "GR.00012";
                                                                                                                                               Type = Treatment;
                                                                                                                                               Grade = NoGrade;
                                                                                                                                               Description = "Varenicline treatment";
                                                                                                                                               Periodicity = Nothing;
                                                                                                                                               ICD = None;
                                                                                                                                               Details = {
                                                                                                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                                          }}]);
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Behavioral Weight Loss Interventions to Prevent Obesity-Related Morbidity and Mortality in Adults`` () =
        
        let guidelineProposal1 = GuidelineProposal(Multiple [{ ID = "Z71.3"
                                                               Type = Behavior;
                                                               Grade = GradeB;
                                                               Description = "Dietary counseling and surveillance";
                                                               Periodicity = Nothing;
                                                               ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" }
                                                               Details = {
                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                          }};
                                                            { ID = "Z71.82"
                                                              Type = Behavior;
                                                              Grade = GradeB;
                                                              Description = "Exercise counseling";
                                                              Periodicity = Nothing;
                                                              ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" }
                                                              Details = {
                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                          }}])
        let guidelineProposal2 = GuidelineProposal(Recommendation {ID = "GR.00019"
                                                                   Type = Screening;
                                                                   Grade = NoGrade;
                                                                   Description = "Individualized decision";
                                                                   Periodicity = Nothing;
                                                                   ICD = None
                                                                   Details = {
                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                          }})
        
        let guidelineProposal3 = GuidelineProposal(Multiple [{ID = "Z71.3"
                                                              Type = Behavior;
                                                              Grade = NoGrade;
                                                              Description = "Dietary counseling and surveillance";
                                                              Periodicity = Nothing;
                                                              ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" }
                                                              Details = {
                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                          }};
                                                            { ID = "Z71.82"
                                                              Type = Behavior;
                                                              Grade = NoGrade;
                                                              Description = "Exercise counseling";
                                                              Periodicity = Nothing;
                                                              ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" }
                                                              Details = {
                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                          }}])
        
        let logicalRules1 = OR(Singlet(MedicalCondition(ICD { Code = "I10"; Description = "Essential (primary) hypertension" })),
                              OR(Singlet(MedicalCondition(ICD { Code = "E78.5"; Description = "Hyperlipidemia, unspecified" })),
                                 OR(Singlet(MedicalCondition(ICD { Code = "R73"; Description = "Elevated blood glucose level" })),
                                    Singlet(MedicalCondition(ICD {Code = "E08-E13"; Description = "Diabetes mellitus"})))))
        
        let guidelineProposal4 = GuidelineProposal(Recommendation {ID = "GR.00019"
                                                                   Type = Screening;
                                                                   Grade = NoGrade;
                                                                   Description = "Individualized decision";
                                                                   Periodicity = Nothing;
                                                                   ICD = None
                                                                   Details = {
                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                          }})
        
        let guidelineProposal5 =  GuidelineProposal(Multiple [ { ID = "Z71.3"
                                                                 Type = Behavior
                                                                 Grade = NoGrade
                                                                 Description = "Dietary counseling and surveillance"
                                                                 Periodicity = Nothing
                                                                 ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" }
                                                                 Details = {
                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                          }}
                                                               { ID = "Z71.82"
                                                                 Type = Behavior
                                                                 Grade = NoGrade
                                                                 Description = "Exercise counseling"
                                                                 Periodicity = Nothing
                                                                 ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" }
                                                                 Details = {
                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                          }}]) 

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
                                                                                                                                          Singlet(MedicalCondition(ICD {Code = "E08-E13"; Description = "Diabetes mellitus"}))) |};
                                                                                                        Yes = GuidelineProposal(Recommendation { ID = "GR.00019"
                                                                                                                                                 Type = Screening;
                                                                                                                                                 Grade = NoGrade;
                                                                                                                                                 Description = "Individualized decision";
                                                                                                                                                 Periodicity = Nothing;
                                                                                                                                                 ICD = None
                                                                                                                                                 Details = {
                                                                                                                                                          Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                                                                                                          }}) |};
                                                                                       LogicalRules = OR(Singlet(MedicalCondition(ICD { Code = "I10"; Description = "Essential (primary) hypertension" })),
                                                                                                        Singlet(MedicalCondition(ICD { Code = "E78.5"; Description = "Hyperlipidemia, unspecified" }))) |} |};
                                                          LogicalRules = AND(Singlet(Score(BMI, GreaterThanOrEqual, 18.5M)), Singlet(Score (BMI, LowerThan, 25M))) |} |};
                 LogicalRules = Singlet (Age (GreaterThan, Years 18M)) |} 
 
        let guidelinePath = guidelinesLoader 3
        let actualGuideline = guidelineParser guidelinePath
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Intimate Partner Violence Elder Abuse and Abuse of Vulnerable Adults`` () =
        
        let guidelineProposal1 = GuidelineProposal(GuidelineRecommendation.Single [{ ID = "GR.00021";
                                                             Type = Screening;
                                                             Grade = GradeB;
                                                             Description = "HARK";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                           { ID = "GR.00022";
                                                             Type = Screening;
                                                             Grade = GradeB;
                                                             Description = "HITS";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                           { ID = "GR.00023";
                                                             Type = Screening;
                                                             Grade = GradeB;
                                                             Description = "E-HITS";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                           { ID = "GR.00024";
                                                             Type = Screening;
                                                             Grade = GradeB;
                                                             Description = "PVS";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }};
                                                           { ID = "GR.00025";
                                                             Type = Screening;
                                                             Grade = GradeB;
                                                             Description = "WAST";
                                                             Periodicity = Nothing;
                                                             ICD = None;
                                                             Details = {
                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }}])
        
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
                                                        LogicalRules = AND (Singlet (Age (GreaterThanOrEqual, Years 15M)), Singlet (Age (LowerThanOrEqual, Years 49M)))
                                                        |}
                                |};
                    LogicalRules = Singlet (Sex Female) |} 

        let guidelinePath = guidelinesLoader 18
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A" guidelinePath
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Prevention of Falls in Community-dwelling Older Adults`` () =
        
        let manifold1 = Manifold [GuidelineProposal(Recommendation { ID = "GR.00036"
                                                                     Type = Behavior;
                                                                     Grade = GradeB;
                                                                     Description = "Exercise interventions";
                                                                     Periodicity = Nothing;
                                                                     ICD = None
                                                                     Details = {
                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }});
                                  GuidelineProposal(Recommendation { ID = "GR.00038"
                                                                     Type = Behavior;
                                                                     Grade = GradeC;
                                                                     Description = "multifactiorial interventions";
                                                                     Periodicity = Nothing;
                                                                     ICD = None
                                                                     Details = {
                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }});
                                  GuidelineProposal(Recommendation { ID = ""
                                                                     Type = Screening;
                                                                     Grade = GradeD;
                                                                     Description = "NOT"; //TODO Fix this!
                                                                     Periodicity = Nothing;
                                                                     ICD = None
                                                                     Details = {
                                                                        Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""
                                                                        }})]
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Rh(D) incompatibility (v2)`` () =
        
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                  Yes = GuidelineProposal(Recommendation { ID = ""
                                                                                           Type = Treatment;
                                                                                           Grade = NoGrade;
                                                                                           Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                           Periodicity = Nothing;
                                                                                           ICD = None
                                                                                           Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}}) |};
                                    LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "Rh(D) positive infant"))
                                 |}
                                 
        let decision2 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                Yes = GuidelineProposal(Recommendation{ ID = ""
                                                                                        Type = Treatment;
                                                                                        Grade = NoGrade;
                                                                                        Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                        Periodicity = Nothing;
                                                                                        ICD = None
                                                                                        Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                        }) |};
                                  LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "unsensitized"))
                                |}
        let logicalRules1 = AND(Singlet(Biometric(Specified "weeks of gestation", GreaterThanOrEqual, { Value = 24M; UoM = Some "weeks" })),
                                Singlet(Biometric(Specified "weeks of gestation", LowerThanOrEqual, { Value = 28M; UoM = Some "weeks" })))
        
        let decision3 = Decision {| Branches = {| No = GuidelineProposal(Recommendation {   ID = ""
                                                                                            Type = Treatment;
                                                                                            Grade = NoGrade;
                                                                                            Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                            Periodicity = Nothing;
                                                                                            ICD = None
                                                                                            Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                            })
                                                  Yes = GuidelineProposal(Recommendation { ID = ""
                                                                                           Type = Treatment;
                                                                                           Grade = NoGrade;
                                                                                           Description = "Administration of a 50 mcg dose of Rh(D) Immunoglobulin";
                                                                                           Periodicity = Nothing;
                                                                                           ICD = None
                                                                                           Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                           })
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
                                                  Yes = GuidelineProposal(Recommendation { ID = ""
                                                                                           Type = Treatment;
                                                                                           Grade = NoGrade;
                                                                                           Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                           Periodicity = Nothing;
                                                                                           ICD = None
                                                                                           Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                           }) |};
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
                                                    Yes = GuidelineProposal(Recommendation { ID = ""
                                                                                             Type = Treatment;
                                                                                             Grade = NoGrade;
                                                                                             Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                             Periodicity = Nothing;
                                                                                             ICD = None
                                                                                             Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                             }) |};
                                       LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "unsensitized"))
                                    |}
        let decision8 = Decision {| Branches = {| No = decision5;
                                                Yes = decision7
                                            |};
                                 LogicalRules = AND(Singlet(Biometric(Specified "weeks of gestation", GreaterThanOrEqual, { Value = 24M; UoM = Some "weeks" })),
                                                 Singlet(Biometric(Specified "weeks of gestation", LowerThanOrEqual, { Value = 28M; UoM = Some "weeks" })))
                               |}
        let decision9 = Decision {| Branches = {| No = decision8;
                                                    Yes = Decision {| Branches = {| No = GuidelineProposal(Recommendation { ID = ""
                                                                                                                            Type = Treatment;
                                                                                                                            Grade = NoGrade
                                                                                                                            Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin"
                                                                                                                            Periodicity = Nothing
                                                                                                                            ICD = None
                                                                                                                            Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                                                            });
                                                                                   Yes = GuidelineProposal(Recommendation { ID = ""
                                                                                                                            Type = Treatment
                                                                                                                            Grade = NoGrade
                                                                                                                            Description = "Administration of a 50 mcg dose of Rh(D) Immunoglobulin"
                                                                                                                            Periodicity = Nothing
                                                                                                                            ICD = None
                                                                                                                            Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                                                            })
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
                                                                                                                   Yes = GuidelineProposal(Recommendation { ID = ""
                                                                                                                                                            Type = Treatment;
                                                                                                                                                            Grade = NoGrade;
                                                                                                                                                            Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                                                                                            Periodicity = Nothing;
                                                                                                                                                            ICD = None
                                                                                                                                                            Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                                                                                            })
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
                                                                                 Yes = GuidelineProposal(Recommendation { ID = ""
                                                                                                                          Type = Treatment;
                                                                                                                          Grade = NoGrade;
                                                                                                                          Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                                                          Periodicity = Nothing;
                                                                                                                          ICD = None
                                                                                                                          Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                                                          })
                                                                              |};
                                                                  LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "unsensitized"))
                                                                 |}
                                                |};
                                     LogicalRules = AND(Singlet(Biometric(Specified "weeks of gestation", GreaterThanOrEqual, { Value = 24M; UoM = Some "weeks" })),
                                                      Singlet(Biometric(Specified "weeks of gestation", LowerThanOrEqual, { Value = 28M; UoM = Some "weeks" })))
                                   |}
                                   
        let decision13 = Decision {| Branches = {| No = GuidelineProposal(Recommendation {ID = ""
                                                                                          Type = Treatment;
                                                                                          Grade = NoGrade;
                                                                                          Description = "Administration of a  300 mcg dose of Rh(D) Immunoglobulin";
                                                                                          Periodicity = Nothing;
                                                                                          ICD = None
                                                                                          Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                          });
                                                  Yes = GuidelineProposal(Recommendation {ID = ""
                                                                                          Type = Treatment;
                                                                                          Grade = NoGrade;
                                                                                          Description = "Administration of a 50 mcg dose of Rh(D) Immunoglobulin";
                                                                                          Periodicity = Nothing;
                                                                                          ICD = None
                                                                                          Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                          })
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
    
    [<Fact>]   
    let ``Testing - Adult Depression Screening`` () =
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                 Yes = GuidelineProposal(Recommendation { ID = "GR.00039"
                                                                                          Type = Screening;
                                                                                          Grade = NoGrade;
                                                                                          Description = "Additional assessment";
                                                                                          Periodicity = Nothing;
                                                                                          ICD = None
                                                                                          Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                          })
                                             |};
                                LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "Patient Health Questionnaire")),
                                                 OR(Singlet(MedicalCondition(MedicalCondition.Other "Hospital Anxiety and Depression Scale")),
                                                    Singlet(MedicalCondition(ICD { Code = "Z13.31"; Description = "Encounter for screening for depression" }))))
                              |}
                              
        let decision2 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                    Yes = GuidelineProposal(Recommendation { ID = "GR.00039"
                                                                                             Type = Screening;
                                                                                             Grade = NoGrade;
                                                                                             Description = "Additional assessment";
                                                                                             Periodicity = Nothing;
                                                                                             ICD = None
                                                                                             Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                             }) |};
                                      LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "Edinburgh Postnatal Depression Scale")),
                                                        Singlet(MedicalCondition(ICD { Code = "Z13.31"; Description = "Encounter for screening for depression" })))
                                   |}
                                   
        let decision3 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                    Yes = GuidelineProposal(Recommendation { ID = "GR.00039"
                                                                                             Type = Screening;
                                                                                             Grade = NoGrade;
                                                                                             Description = "Additional assessment";
                                                                                             Periodicity = Nothing;
                                                                                             ICD = None
                                                                                             Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                             })
                                                 |};
                                      LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "Geriatric Depression Scale")),
                                                       Singlet(MedicalCondition(ICD { Code = "Z13.31"; Description = "Encounter for screening for depression" })))
                                    |}
                                    
        let logicalRules1 = OR(Singlet (Age (GreaterThanOrEqual, Years 18M)),
                             OR(Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })),
                                Singlet (MedicalCondition (MedicalCondition.Other "Woman after birth"))))
        
        let expectedGuideline =                    
            Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                      Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = decision1;
                                                                                                     Yes = decision2;
                                                                                                  |};
                                                                                       LogicalRules = OR (Singlet (MedicalCondition (ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })), Singlet (MedicalCondition (MedicalCondition.Other "Woman after birth"))) |};
                                                                      Yes = decision3 |};
                                                        LogicalRules = Singlet (MedicalCondition (MedicalCondition.Other "Geriatric patient")) |} |}
                        LogicalRules = logicalRules1 |}

        let guidelinePath = guidelinesLoader 1
        let actualGuideline = guidelineParser guidelinePath
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Cancer (Tobacco use prevention)`` () =

        let expectedGuideline =
              Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                        Yes = Decision {| Branches = {| No = GuidelineProposal(Recommendation { ID = "GR.00015"
                                                                                                                Type = Behavior;
                                                                                                                Grade = GradeB;
                                                                                                                Description = "Encounter for behavioral counseling interventions to prevent tobacco use";
                                                                                                                Periodicity = Nothing;
                                                                                                                ICD = None
                                                                                                                Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                                                });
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Diabetes`` () =
        
        let guidelineProposal2 = GuidelineProposal(Multiple [{ID = "Z71.82"
                                                              Type = Behavior;
                                                              Grade = GradeB;
                                                              Description = "Exercise counseling";
                                                              Periodicity = Nothing;
                                                              ICD = Some { Code = "Z71.82"; Description = "Exercise counseling" }
                                                              Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                              };
                                                              { ID = "Z71.3"
                                                                Type = Behavior;
                                                                Grade = GradeB;
                                                                Description = "Dietary counseling and surveillance";
                                                                Periodicity = Nothing;
                                                                ICD = Some { Code = "Z71.3"; Description = "Dietary counseling and surveillance" }
                                                                Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                }])
        
        let logicalRules1 = OR(Singlet(Biometric(Specified "hemoglobin a1c", GreaterThanOrEqual, { Value = 5.7M; UoM = Some "%" })),
                              OR(Singlet(Biometric(Specified "fasting plasma glucose", GreaterThanOrEqual, { Value = 100M; UoM = Some "mg/dl" })),
                                 Singlet(Biometric(Specified "oral glucose tolerance test", GreaterThan, { Value = 140M; UoM = Some "mg/dl" }))))

        let logicalRules2 = AND(Singlet(Age (GreaterThanOrEqual, Years 40M)),
                              AND(Singlet(Age(LowerThanOrEqual, Years 70M)),
                               AND(Singlet(Score(BMI, GreaterThanOrEqual,25M)),
                                  Not(Singlet(MedicalCondition(ICD { Code = "E08-E13"; Description = "Diabetes mellitus" }))))))
        
        let logicalRules3 = OR(Singlet(MedicalCondition(ICD { Code = "Z83.3"; Description = "Family history of diabetes mellitus" })),
                              OR(Singlet(MedicalCondition(ICD { Code = "Z86.32"; Description = "Personal history of gestational diabetes" })),
                                 OR(Singlet(MedicalCondition(ICD { Code = "E28.2"; Description = "Polycystic ovarian syndrome"} )),
                                    OR(Singlet(MedicalCondition (MedicalCondition.Other "African Americans")),
                                       OR(Singlet(MedicalCondition (MedicalCondition.Other "American Indians")),
                                          OR(Singlet(MedicalCondition(MedicalCondition.Other "Alaskan Natives")),
                                             OR(Singlet(MedicalCondition(MedicalCondition.Other "Asian Americans")),
                                                OR(Singlet(MedicalCondition(MedicalCondition.Other "Hispanics or Latinos")),
                                                   Singlet(MedicalCondition(MedicalCondition.Other"Native Hawaiians or Pacific Islanders"))))))))))
        let expectedGuideline =
                Decision {| Branches = {| No = RejectionWithGrade NoGrade;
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Hepatitis B Screening`` () =
        
        let manifold1 =  Manifold [GuidelineProposal(Recommendation { ID = "GR.00051"
                                                                      Type = Screening;
                                                                      Grade = GradeB;
                                                                      Description = "Testing for antibodies to HBsAg (anti-HBs) and hepatitis B core antigen (anti-HBc)";
                                                                      Periodicity = Nothing;
                                                                      ICD = None
                                                                      Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                      });
                                   GuidelineProposal(Multiple [{ ID = "GR.00014"
                                                                 Type = Screening;
                                                                 Grade = GradeB;
                                                                 Description = "screening for HBsAg";
                                                                 Periodicity = Nothing;
                                                                 ICD = None
                                                                 Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                 };
                                                                 { ID = "GR.00049"
                                                                   Type = Screening;
                                                                   Grade = GradeB;
                                                                   Description = "neutralizing confirmatory test for HBV";
                                                                   Periodicity = Nothing;
                                                                   ICD = None
                                                                   Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                   }])
                                   ]
        let singlet1 = Singlet (MedicalCondition (MedicalCondition.Other "born in country with hepatitis B prevalence greater than or equal to 2%"))
        
        let manifold2 = Manifold [GuidelineProposal(Recommendation { ID = "GR.00051"
                                                                     Type = Screening;
                                                                     Grade = GradeB;
                                                                     Description = "Testing for antibodies to HBsAg (anti-HBs) and hepatitis B core antigen (anti-HBc)";
                                                                     Periodicity = Nothing;
                                                                     ICD = None
                                                                     Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                     });
                                  GuidelineProposal(Multiple [{ ID = "GR.00014"
                                                                Type = Screening;
                                                                Grade = GradeB;
                                                                Description = "screening for HBsAg";
                                                                Periodicity = Nothing;
                                                                ICD = None
                                                                Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                };
                                                                { ID = "GR.00049"
                                                                  Type = Screening;
                                                                  Grade = GradeB;
                                                                  Description = "neutralizing confirmatory test for HBV";
                                                                  Periodicity = Nothing;
                                                                  ICD = None
                                                                  Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                  }])]
        let logicalRules1 = AND(Not(Singlet(MedicalCondition(MedicalCondition.Other "Hepatitis B vaccinated as infant"))),
                                Singlet (MedicalCondition (MedicalCondition.Other "parents born in country with hepatitis B prevalence greater than or equal to 8%")))
        
        let manifold3 = Manifold[GuidelineProposal(Recommendation { ID = "GR.00051"
                                                                    Type = Screening;
                                                                    Grade = GradeB;
                                                                    Description = "Testing for antibodies to HBsAg (anti-HBs) and hepatitis B core antigen (anti-HBc)";
                                                                    Periodicity = Nothing;
                                                                    ICD = None
                                                                    Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                    });
                                GuidelineProposal(Multiple[{ ID = "GR.00014"
                                                             Type = Screening;
                                                             Grade = GradeB;
                                                             Description = "screening for HBsAg";
                                                             Periodicity = Nothing;
                                                             ICD = None
                                                             Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                             };
                                                             { ID = "GR.00049"
                                                               Type = Screening;
                                                               Grade = GradeB;
                                                               Description = "neutralizing confirmatory test for HBV";
                                                               Periodicity = Nothing;
                                                               ICD = None
                                                               Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                               }])]
        
        let logicalRules2 = OR(Singlet(MedicalCondition(ICD { Code = "B20"; Description = "Human immunodeficiency virus (HIV) disease" })),
                               OR(Singlet(MedicalCondition(MedicalCondition.Other "injection drug users")),
                                  OR(AND (Singlet (Sex Male), Singlet (MedicalCondition (MedicalCondition.Other "man who has sex with men"))),
                                     OR(Singlet(MedicalCondition(MedicalCondition.Other "household contact of person with HBV")),
                                        OR(Singlet(MedicalCondition(MedicalCondition.Other "sexual partner of person with HBV")),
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
                                    LogicalRules = Singlet(MedicalCondition(MedicalCondition.Other "born in the USA"))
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
                                                        LogicalRules = AND (Singlet (Sex Female), Singlet (MedicalCondition (ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })))
                                                      |}
                                    |};
                        LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 13M))
                     |} 


        let guidelinePath = guidelinesLoader 17
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A" guidelinePath
        printf "%A" actualGuideline
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - HIV`` () =
        
        let logicalRules1 = OR(Singlet(MedicalCondition(MedicalCondition.Other "new sex partners")),
                             OR(AND(Singlet(Sex Male), Singlet(MedicalCondition(MedicalCondition.Other "man who has sex with men"))),
                                OR(Singlet(MedicalCondition (ICD { Code = "F19.10"; Description = "Other psychoactive substance abuse, uncomplicated" })),
                                   OR(Singlet(MedicalCondition(MedicalCondition.Other "anal intercourse without a condom")),
                                      OR(AND(Singlet(MedicalCondition(MedicalCondition.Other "vaginal intercourse")),
                                            AND(Singlet(MedicalCondition(MedicalCondition.Other "inconsistent condom use")),
                                               AND(Singlet(MedicalCondition(MedicalCondition.Other "more than 1 partner")),
                                                  Singlet(MedicalCondition(MedicalCondition.Other "unknown partner HIV status"))))),
                                                    OR(Singlet(MedicalCondition(MedicalCondition.Other "transactional sex")),
                                                            OR(Singlet(MedicalCondition(ICD {Code = "A64"; Description = "Unspecified sexually transmitted disease"})),
                                                                OR(Singlet(MedicalCondition (ICD { Code = "Z20.2"; Description = "Contact with and (suspected) exposure to infections with a predominantly sexual mode of transmission" })),
                                                                    OR(Singlet(MedicalCondition (MedicalCondition.Other "sex partner who is living with HIV")),
                                                                        OR(Singlet(MedicalCondition (MedicalCondition.Other "sex partner at high-risk category of sexually transmitted infections")),
                                                                            Singlet(MedicalCondition (MedicalCondition.Other "Persons who request testing for sexually transmitted infections"))))))))))))
        
        let guidelineProposal1 = GuidelineProposal(Recommendation {  ID = "GR.00029"
                                                                     Type = Screening;
                                                                     Grade = GradeA;
                                                                     Description = "HIV-1 nucleic acid test";
                                                                     Periodicity = Nothing;
                                                                     ICD = None
                                                                     Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                     })
        let guidelineProposal2 = GuidelineProposal(Recommendation {  ID = "GR.00029"
                                                                     Type = Screening;
                                                                     Grade = GradeA;
                                                                     Description = "HIV-1 nucleic acid test";
                                                                     Periodicity = Nothing;
                                                                     ICD = None
                                                                     Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                     })
                         
        let decision1 = Decision {| Branches = {| No = GuidelineProposal(Recommendation {ID = "GR.00029"
                                                                                         Type = Screening;
                                                                                         Grade = GradeA;
                                                                                         Description = "HIV-1 nucleic acid test";
                                                                                         Periodicity = Nothing;
                                                                                         ICD = None
                                                                                         Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                         });
                                                  Yes = GuidelineProposal(Recommendation { ID = "GR.00028"
                                                                                           Type = Screening;
                                                                                           Grade = GradeA;
                                                                                           Description = "Rapid HIV test";
                                                                                           Periodicity = Nothing;
                                                                                           ICD = None
                                                                                           Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                           })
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
                        LogicalRules = AND(Singlet (Sex Female), Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })))
                     |}

        let guidelinePath = guidelinesLoader 16
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Abdominal Aortic Aneurysm`` () =
        
        let guidelineProposal1 = GuidelineProposal(Recommendation {   ID = "BW40ZZZ"
                                                                      Type = Screening;
                                                                      Grade = GradeC;
                                                                      Description = "Ultrasonography of Abdomen";
                                                                      Periodicity = Nothing;
                                                                      ICD = Some { Code = "BW40ZZZ"; Description = "Ultrasonography of Abdomen" }
                                                                      Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                      })
        let logicalRules1 = OR(Singlet(MedicalCondition(MedicalCondition.Other "History of vascular aneurysms")),
                              OR(Singlet(MedicalCondition(ICD { Code = "I25.10"; Description = "Atherosclerotic heart disease of native coronary artery without angina pectoris" })),
                                 OR(Singlet(MedicalCondition(ICD { Code = "I67.9"; Description = "Cerebrovascular disease, unspecified" })),
                                    OR(Singlet(MedicalCondition(ICD { Code = "I70"; Description = "Atherosclerosis" })),
                                       OR(Singlet(MedicalCondition(ICD { Code = "E78.00"; Description = "Pure hypercholesterolemia, unspecified" })),
                                          OR(Singlet(MedicalCondition(ICD { Code = "I10"; Description = "Essential (primary) hypertension" })),
                                             Singlet(MedicalCondition(MedicalCondition.Other "Family history abdominal aortic aneurysm in a first-degree relative"))))))))
        
        let logicalRules2 = AND(Singlet(Age(GreaterThanOrEqual, Years 65M)), Singlet(Age(LowerThanOrEqual, Years 75M)))
        
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                   Yes = RejectionWithGrade GradeI
                                                |};
                                     LogicalRules = AND(Singlet(Age(GreaterThanOrEqual, Years 65M)),
                                                        Singlet(Age(LowerThanOrEqual, Years 75M)))
                                  |}
                                  
        let decision2 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                  Yes = GuidelineProposal(Recommendation { ID = "BW40ZZZ"
                                                                                           Type = Screening
                                                                                           Grade = GradeB
                                                                                           Description = "Ultrasonography of Abdomen"
                                                                                           Periodicity = Nothing
                                                                                           ICD = Some { Code = "BW40ZZZ"; Description = "Ultrasonography of Abdomen" }
                                                                                           Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                           })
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Screening for Hepatitis C Virus Infection in Adolescents and Adults`` () =                                            
        let guidelineProposal1 = GuidelineProposal(Recommendation {  ID = "Z11.59"
                                                                     Type = Screening;
                                                                     Grade = NoGrade;
                                                                     Description = "Encounter for screening for other viral diseases";
                                                                     Periodicity = OneTime;
                                                                     ICD = Some { Code = "Z11.59"; Description = "Encounter for screening for other viral diseases" }
                                                                     Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                     })
        
        let guidelineProposal2 = GuidelineProposal(Recommendation {ID = "Z11.59"
                                                                   Type = Screening;
                                                                   Grade = NoGrade;
                                                                   Description = "Encounter for screening for other viral diseases";
                                                                   Periodicity = Nothing;
                                                                   ICD = Some { Code = "Z11.59"; Description = "Encounter for screening for other viral diseases" }
                                                                   Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                  })
        let guidelineProposal3 = GuidelineProposal(Recommendation { ID = "Z11.59"
                                                                    Type = Screening;
                                                                    Grade = GradeB;
                                                                    Description = "Encounter for screening for other viral diseases";
                                                                    Periodicity = OneTime;
                                                                    ICD = Some { Code = "Z11.59"; Description = "Encounter for screening for other viral diseases" }
                                                                    Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                    })
        
        let guidelineProposal4 = GuidelineProposal(Recommendation { ID = "Z11.59"
                                                                    Type = Screening;
                                                                    Grade = GradeB;
                                                                    Description = "Encounter for screening for other viral diseases";
                                                                    Periodicity = Nothing;
                                                                    ICD = Some { Code = "Z11.59"; Description = "Encounter for screening for other viral diseases" }
                                                                    Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                    })
        
        let logicalRules1 = OR(Singlet(MedicalCondition(ICD { Code = "K76.9"; Description = "Liver disease, unspecified" })),
                                Singlet(MedicalCondition(ICD { Code = "R94.5"; Description = "Abnormal results of liver function studies" })))
        let expectedGuideline =
                Decision {| Branches = {| No = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                                                        Yes = guidelineProposal1
                                                                                                     |};
                                                                                            LogicalRules = AND(Singlet(Sex Female), Singlet(MedicalCondition(ICD { Code = "Z33.1"; Description = "Pregnant state, incidental" })))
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Syphilis`` () =
        
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                Yes = GuidelineProposal(GuidelineRecommendation.Single [{ ID = "GR.00017";
                                                                                  Type = Screening;
                                                                                  Grade = NoGrade;
                                                                                  Description = "FTA-ABS test";
                                                                                  Periodicity = Nothing;
                                                                                  ICD = None;
                                                                                  Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                  };
                                                                                  { ID = "GR.00018";
                                                                                    Type = Screening;
                                                                                    Grade = NoGrade;
                                                                                    Description = "TP-PA test";
                                                                                    Periodicity = Nothing;
                                                                                    ICD = None;
                                                                                    Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                    }])
                                              |};
                                   LogicalRules = OR(Singlet(MedicalCondition(MedicalCondition.Other "VDRL test")),
                                                     Singlet(MedicalCondition(MedicalCondition.Other "RPR test")))
                                |};
        
        let decision2 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                   Yes = GuidelineProposal(GuidelineRecommendation.Single [{ ID = "GR.00017";
                                                                                     Type = Screening;
                                                                                     Grade = NoGrade;
                                                                                     Description = "FTA-ABS test";
                                                                                     Periodicity = Nothing;
                                                                                     ICD = None;
                                                                                     Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                     };
                                                                                    { ID = "GR.00018";
                                                                                      Type = Screening;
                                                                                      Grade = NoGrade;
                                                                                      Description = "TP-PA test";
                                                                                      Periodicity = Nothing;
                                                                                      ICD = None;
                                                                                      Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                      }])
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))

    [<Fact>]   
    let ``Testing - Cervical Cancer`` () =                      
                                    
        let logicalRules = OR (Singlet (MedicalCondition (MedicalCondition.Other "partner with concurrent partners")),
                               OR (Singlet (MedicalCondition (MedicalCondition.Other "new sex partners")),
                                  OR (Singlet (MedicalCondition (MedicalCondition.Other "more than 1 sex partner")),
                                     OR (Singlet (MedicalCondition (ICD { Code = "Z20.2"; Description = "Contact with and (suspected) exposure to infections with a predominantly sexual mode of transmission" })),
                                        OR (Singlet (MedicalCondition (MedicalCondition.Other "transactional sex")),
                                           OR (Singlet (MedicalCondition (MedicalCondition.Other "sexually transmitted infections")),
                                              OR (Singlet (MedicalCondition (MedicalCondition.Other "history of sexually transmitted infections")),
                                                 OR (Singlet (MedicalCondition (ICD { Code = "Z65.1"; Description = "Imprisonment and other incarceration" })),
                                                    OR (Singlet (MedicalCondition (MedicalCondition.Other "Military recruit")),
                                                       AND (Singlet (MedicalCondition (MedicalCondition.Other "inconsistent condom use")),
                                                          AND (Singlet (MedicalCondition (MedicalCondition.Other "more than 1 sex partner")), Singlet (MedicalCondition (MedicalCondition.Other "partner with concurrent partners")))))))))))))
                         
        let expectedGuideline =
                Decision {| Branches = {| No = RejectionWithGrade GradeI
                                          Yes = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                                          Yes = Decision {| Branches = {| No = Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                                                                                                                         Yes = Manifold [GuidelineProposal (Multiple
                                                                                                                                                                               [{ ID = "GR.00041"
                                                                                                                                                                                  Type = Screening
                                                                                                                                                                                  Grade = GradeB
                                                                                                                                                                                  Description = "NAAT for Chlamydia"
                                                                                                                                                                                  Periodicity = Nothing
                                                                                                                                                                                  ICD = None
                                                                                                                                                                                  Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } };
                                                                                                                                                                                { ID = "GR.00042"
                                                                                                                                                                                  Type = Screening
                                                                                                                                                                                  Grade = GradeB
                                                                                                                                                                                  Description = "NAAT for Gonorheea"
                                                                                                                                                                                  Periodicity = Nothing
                                                                                                                                                                                  ICD = None
                                                                                                                                                                                  Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } }]);
                                                                                                                                                                                  Delay] |}
                                                                                                                           LogicalRules = logicalRules |}
                                                                                                          Yes = Manifold [GuidelineProposal (Multiple
                                                                                                                                                   [{ ID = "GR.00041"
                                                                                                                                                      Type = Screening
                                                                                                                                                      Grade = GradeB
                                                                                                                                                      Description = "NAAT for Chlamydia"
                                                                                                                                                      Periodicity = Nothing
                                                                                                                                                      ICD = None
                                                                                                                                                      Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } };
                                                                                                                                                    { ID = "GR.00042"
                                                                                                                                                      Type = Screening
                                                                                                                                                      Grade = GradeB
                                                                                                                                                      Description = "NAAT for Gonorheea"
                                                                                                                                                      Periodicity = Nothing
                                                                                                                                                      ICD = None
                                                                                                                                                      Details = { Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = "" } }]);
                                                                                                                                                      Delay] |}
                                                                                            LogicalRules = Singlet (Age (LowerThanOrEqual, Years 24M)) |} |}
                                                            LogicalRules = Singlet (MedicalCondition (MedicalCondition.Other "Sexually active")) |} |}
                            LogicalRules = Singlet (Sex Female) |}                                                                                          
                                                                                                                                        
        let guidelinePath = guidelinesLoader 8
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]   
    let ``Testing - Asymptomatic Bacteriuria`` () =                      

        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade GradeD;
                                      Yes = GuidelineProposal(Recommendation { ID = "GR.00050"
                                                                               Type = Screening;
                                                                               Grade = GradeB;
                                                                               Description = "Urine culture for Asymptomatic Bacteriuria screening";
                                                                               Periodicity = Nothing;
                                                                               ICD = None
                                                                               Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                               })
                                   |};
                        LogicalRules = Singlet(MedicalCondition(ICD {Code = "Z33.1"; Description = "Pregnant state, incidental"}))
                     |} 



        let guidelinePath = guidelinesLoader 2
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
    
    [<Fact>]       
    let ``Testing - Prostate Cancer`` () =                      
        
        let guidelineProposal1 = GuidelineProposal(Recommendation {ID = "Z12.5"
                                                                   Type = Screening;
                                                                   Grade = GradeC;
                                                                   Description = "Encounter for screening for malignant neoplasm of prostate";
                                                                   Periodicity = Nothing;
                                                                   ICD = Some { Code = "Z12.5"; Description = "Encounter for screening for malignant neoplasm of prostate" }
                                                                   Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                   })
        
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
            
    [<Fact>]       
    let ``Testing - Sexually Transmited Disease`` () =                      
        
        let guidelineProposal1 = GuidelineProposal(Recommendation {ID = "Z70"
                                                                   Type = Behavior;
                                                                   Grade = GradeB;
                                                                   Description = "Counseling related to sexual attitude, behavior and orientation";
                                                                   Periodicity = Nothing;
                                                                   ICD = Some { Code = "Z70"; Description = "Counseling related to sexual attitude, behavior and orientation" }
                                                                   Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                  })
        
        let logicalRules1 = OR(Singlet(MedicalCondition(MedicalCondition.Other "sexually transmitted infections")),
                              OR(Singlet(MedicalCondition(MedicalCondition.Other "sexually transmitted infections in last 1 years")),
                                 OR(Singlet(MedicalCondition(MedicalCondition.ICD { Code = "Z72.5"; Description = "High risk sexual behavior"})),
                                    OR(Singlet(MedicalCondition(MedicalCondition.Other "more than 1 sex partner")),
                                       Singlet(MedicalCondition(MedicalCondition.Other "inconsistent condom use"))))))
        
        let guidelineProposal2 = GuidelineProposal(Recommendation {   ID = "Z70"
                                                                      Type = Behavior;
                                                                      Grade = GradeB;
                                                                      Description = "Counseling related to sexual attitude, behavior and orientation";
                                                                      Periodicity = Nothing;
                                                                      ICD = Some { Code = "Z70"; Description = "Counseling related to sexual attitude, behavior and orientation" }
                                                                      Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                      })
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
                        LogicalRules = Singlet (Age(LowerThanOrEqual, Years 19M))
                     |} 
         
        let guidelinePath = guidelinesLoader 30
        let actualGuideline = guidelineParser guidelinePath
        
        printf "%A\n" guidelinePath
        printf "%A" actualGuideline
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
       
    [<Fact>]       
    let ``Testing - Skin Cancer`` () =                      
        
        let guidelineProposal1 = GuidelineProposal(Recommendation {ID = "GR.00001"
                                                                   Type = Behavior;
                                                                   Grade = GradeB;
                                                                   Description = "Recommended counseling about minimizing exposure to ultraviolet radiation";
                                                                   Periodicity = Nothing;
                                                                   ICD = None
                                                                   Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                  })
        
        let guidelineProposal2 = GuidelineProposal(Recommendation {ID = "GR.00001"
                                                                   Type = Behavior;
                                                                   Grade = GradeC;
                                                                   Description = "Recommended counseling about minimizing exposure to ultraviolet radiation";
                                                                   Periodicity = Nothing;
                                                                   ICD = None
                                                                   Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                  })
        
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]  
    let ``Testing - Breast Cancer`` () =                      
        
        let guidelineProposal1 = GuidelineProposal(Recommendation {ID = "Z12.31"
                                                                   Type = Screening;
                                                                   Grade = GradeC;
                                                                   Description = "Encounter for screening mammogram for malignant neoplasm of breast";
                                                                   Periodicity = EveryXYears 2;
                                                                   ICD = Some { Code = "Z12.31"
                                                                                Description = "Encounter for screening mammogram for malignant neoplasm of breast" }
                                                                   Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                  })
        let decision1 = Decision {| Branches = {| No = RejectionWithGrade NoGrade;
                                                 Yes = guidelineProposal1
                                              |};
                                    LogicalRules = Singlet(MedicalCondition(ICD { Code = "Z80.3"; Description = "Family history of malignant neoplasm of breast" }))
                                 |}
        let logicalRules1 = AND(Singlet(Age(GreaterThanOrEqual, Years 40M)), Singlet(Age(LowerThanOrEqual, Years 49M)))
        
        let guidelineProposal2 = GuidelineProposal(Recommendation {ID = "Z12.31"
                                                                   Type = Screening;
                                                                   Grade = GradeB;
                                                                   Description = "Encounter for screening mammogram for malignant neoplasm of breast";
                                                                   Periodicity = EveryXYears 2;
                                                                   ICD = Some { Code = "Z12.31"; 
                                                                   Description = "Encounter for screening mammogram for malignant neoplasm of breast" }
                                                                   Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                   })
        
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
    
    [<Fact>]  
    let ``Testing - Breastfeeding Supporting Intervention`` () =
        
        let logicalRules1 = OR(Singlet(MedicalCondition(MedicalCondition.Other "Breastfeeding contraindications")),
                               OR(Singlet(MedicalCondition(MedicalCondition.Other "Child with Metabolic condition")),
                                  OR(Singlet(MedicalCondition(ICD { Code = "Child with E74.21"; Description = "Galactosemia" })),
                                     Singlet(MedicalCondition(MedicalCondition.Other "Child with P07.30 Preterm newborn, unspecified weeks of gestation")))))
        let expectedGuideline =
            Decision {| Branches = {| No = RejectionWithGrade NoGrade
                                      Yes = Decision {| Branches = {| No = GuidelineProposal(Recommendation { ID = "GR.00040"
                                                                                                              Type = Behavior
                                                                                                              Grade = GradeB
                                                                                                              Description = "Breastfeeding supporting intervention"
                                                                                                              Periodicity = Nothing
                                                                                                              ICD = None
                                                                                                              Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                                                                              });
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
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
        
    [<Fact>]  
    let ``Testing - Perinatal Depression`` () =
        
        let logicalRules1 = OR(Singlet (Age (LowerThanOrEqual, Years 19M)),
                              OR(Singlet(MedicalCondition(ICD { Code = "Z86.59"; Description = "Personal history of other mental and behavioral disorders" })),
                                OR(Singlet(MedicalCondition(MedicalCondition.Other "current depressive symptoms")),
                                  OR(Singlet(MedicalCondition(ICD { Code = "Z63.32"; Description = "Other absence of family member" })),
                                     OR(Singlet(MedicalCondition(ICD { Code = "T76"; Description = "Adult and child abuse, neglect and other maltreatment, suspected" })),
                                        OR(Singlet(MedicalCondition(ICD{ Code = "T74"; Description = "Adult and child abuse, neglect and other maltreatment, confirmed" })),
                                           OR(Singlet(MedicalCondition(ICD { Code = "F41.9"; Description = "Anxiety disorder, unspecified" })),
                                              Singlet(MedicalCondition(ICD { Code = "Z63.7"; Description = "Other stressful life events affecting family and household" })))))))))
        
        let guidelineProposal1 = GuidelineProposal(GuidelineRecommendation.Single [{ID = "GZ58ZZZ";
                                                            Type = Treatment;
                                                            Grade = GradeB;
                                                            Description = "Individual Psychotherapy, Cognitive-Behavioral";
                                                            Periodicity = Nothing;
                                                            ICD = Some { Code = "GZ58ZZZ"; Description =  "Individual Psychotherapy, Cognitive-Behavioral" };
                                                            Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                           };
                                                          { ID = "GZ53ZZZ";
                                                            Type = Treatment;
                                                            Grade = GradeB;
                                                            Description = "Individual Psychotherapy, Interpersonal";
                                                            Periodicity = Nothing;
                                                            ICD = Some { Code = "GZ53ZZZ"; Description = "Individual Psychotherapy, Interpersonal" };
                                                            Details = {Importance = ""; Category = RecommendationCategory.NoCategory; Why = ""; What = ""; Explanation = ""; Risks = ""}
                                                            }])
        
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
        
//        printf "%A\n" guidelinePath
//        printf "%A" actualGuideline
        
        writeActual guidelinePath actualGuideline
        writeExpected guidelinePath expectedGuideline
        
        Assert.True((expectedGuideline = actualGuideline))
    