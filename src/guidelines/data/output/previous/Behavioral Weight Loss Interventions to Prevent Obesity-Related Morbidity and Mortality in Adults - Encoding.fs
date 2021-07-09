Decision
  { LogicalRules = Singlet (Age (GreaterThan, Years 18M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       AND
                                         (Singlet
                                            (Score
                                               (BMI, GreaterThanOrEqual, 18.5M)),
                                          Singlet (Score (BMI, LowerThan, 25M)))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            OR
                                                              (Singlet
                                                                 (MedicalCondition
                                                                    (ICD
                                                                       { Code =
                                                                               "I10"
                                                                         Description =
                                                                                      "Essential (primary) hypertension" })),
                                                               Singlet
                                                                 (MedicalCondition
                                                                    (ICD
                                                                       { Code =
                                                                               "E78.5"
                                                                         Description =
                                                                                      "Hyperlipidemia, unspecified" })))
                                              Branches =
                                                        { Yes =
                                                               GuidelineProposal
                                                                 (SimpleRecommendation
                                                                    { ID =
                                                                          "R.00019"
                                                                      Title = ""
                                                                      OneLiner =
                                                                                ""
                                                                      Category =
                                                                                Behavior
                                                                      Importance =
                                                                                  WellBeing
                                                                      Description =
                                                                                   ""
                                                                      Why =
                                                                           "some text GR.00026"
                                                                      What =
                                                                            "Dietary counseling and surveillance"
                                                                      ScreeningRisks =
                                                                                      ""
                                                                      ScreeningBenefits =
                                                                                         ""
                                                                      Grade =
                                                                             NoGrade
                                                                      Periodicity =
                                                                                   Nothing
                                                                      ICD = None })
                                                          No =
                                                              Decision
                                                                { LogicalRules =
                                                                                OR
                                                                                  (Singlet
                                                                                     (MedicalCondition
                                                                                        (ICD
                                                                                           { Code =
                                                                                                   "R73"
                                                                                             Description =
                                                                                                          "Elevated blood glucose level" })),
                                                                                   Singlet
                                                                                     (MedicalCondition
                                                                                        (ICD
                                                                                           { Code =
                                                                                                   "E08-E13"
                                                                                             Description =
                                                                                                          "Diabetes mellitus" })))
                                                                  Branches =
                                                                            { Yes =
                                                                                   GuidelineProposal
                                                                                     (ComposedRecommendation
                                                                                        { ID =
                                                                                              "AR.00002"
                                                                                          Title =
                                                                                                 "AR2"
                                                                                          OneLiner =
                                                                                                    "One Liner."
                                                                                          Description =
                                                                                                       "Description."
                                                                                          Relation =
                                                                                                    AND
                                                                                          RecommendationsList =
                                                                                                               [SimpleRecommendation
                                                                                                                  { ID =
                                                                                                                        "Z71.3"
                                                                                                                    Title =
                                                                                                                           ""
                                                                                                                    OneLiner =
                                                                                                                              ""
                                                                                                                    Category =
                                                                                                                              Behavior
                                                                                                                    Importance =
                                                                                                                                WellBeing
                                                                                                                    Description =
                                                                                                                                 "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                                                    Why =
                                                                                                                         "The is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
                                                                                                                    What =
                                                                                                                          "Dietary counseling and surveillance"
                                                                                                                    ScreeningRisks =
                                                                                                                                    ""
                                                                                                                    ScreeningBenefits =
                                                                                                                                       ""
                                                                                                                    Grade =
                                                                                                                           NoGrade
                                                                                                                    Periodicity =
                                                                                                                                 Nothing
                                                                                                                    ICD =
                                                                                                                         Some
                                                                                                                           { Code =
                                                                                                                                   "Z71.3"
                                                                                                                             Description =
                                                                                                                                          "Dietary counseling and surveillance" } };
                                                                                                                SimpleRecommendation
                                                                                                                  { ID =
                                                                                                                        "Z71.82"
                                                                                                                    Title =
                                                                                                                           ""
                                                                                                                    OneLiner =
                                                                                                                              ""
                                                                                                                    Category =
                                                                                                                              Behavior
                                                                                                                    Importance =
                                                                                                                                WellBeing
                                                                                                                    Description =
                                                                                                                                 "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                                                    Why =
                                                                                                                         "The is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
                                                                                                                    What =
                                                                                                                          "Exercise counseling"
                                                                                                                    ScreeningRisks =
                                                                                                                                    ""
                                                                                                                    ScreeningBenefits =
                                                                                                                                       ""
                                                                                                                    Grade =
                                                                                                                           NoGrade
                                                                                                                    Periodicity =
                                                                                                                                 Nothing
                                                                                                                    ICD =
                                                                                                                         Some
                                                                                                                           { Code =
                                                                                                                                   "Z71.82"
                                                                                                                             Description =
                                                                                                                                          "Exercise counseling" } }] })
                                                                              No =
                                                                                  GuidelineProposal
                                                                                    (SimpleRecommendation
                                                                                       { ID =
                                                                                             "R.00019"
                                                                                         Title =
                                                                                                ""
                                                                                         OneLiner =
                                                                                                   ""
                                                                                         Category =
                                                                                                   Behavior
                                                                                         Importance =
                                                                                                     WellBeing
                                                                                         Description =
                                                                                                      ""
                                                                                         Why =
                                                                                              "some text GR.00026"
                                                                                         What =
                                                                                               "Dietary counseling and surveillance"
                                                                                         ScreeningRisks =
                                                                                                         ""
                                                                                         ScreeningBenefits =
                                                                                                            ""
                                                                                         Grade =
                                                                                                NoGrade
                                                                                         Periodicity =
                                                                                                      Nothing
                                                                                         ICD =
                                                                                              None }) } } } }
                                     No =
                                         Decision
                                           { LogicalRules =
                                                           AND
                                                             (Singlet
                                                                (Score
                                                                   (BMI,
                                                                    GreaterThanOrEqual,
                                                                    25M)),
                                                              Singlet
                                                                (Score
                                                                   (BMI,
                                                                    LowerThan,
                                                                    30M)))
                                             Branches =
                                                       { Yes =
                                                              Decision
                                                                { LogicalRules =
                                                                                Any
                                                                                  [Singlet
                                                                                     (MedicalCondition
                                                                                        (ICD
                                                                                           { Code =
                                                                                                   "I10"
                                                                                             Description =
                                                                                                          "Essential (primary) hypertension" }));
                                                                                   Singlet
                                                                                     (MedicalCondition
                                                                                        (ICD
                                                                                           { Code =
                                                                                                   "E78.5"
                                                                                             Description =
                                                                                                          "Hyperlipidemia, unspecified" }));
                                                                                   Singlet
                                                                                     (MedicalCondition
                                                                                        (ICD
                                                                                           { Code =
                                                                                                   "R73"
                                                                                             Description =
                                                                                                          "Elevated blood glucose level" }));
                                                                                   Singlet
                                                                                     (MedicalCondition
                                                                                        (ICD
                                                                                           { Code =
                                                                                                   "E08-E13"
                                                                                             Description =
                                                                                                          "Diabetes mellitus" }))]
                                                                  Branches =
                                                                            { Yes =
                                                                                   GuidelineProposal
                                                                                     (ComposedRecommendation
                                                                                        { ID =
                                                                                              "AR.00001"
                                                                                          Title =
                                                                                                 "AR1"
                                                                                          OneLiner =
                                                                                                    "One Liner."
                                                                                          Description =
                                                                                                       "Description."
                                                                                          Relation =
                                                                                                    AND
                                                                                          RecommendationsList =
                                                                                                               [SimpleRecommendation
                                                                                                                  { ID =
                                                                                                                        "Z71.3"
                                                                                                                    Title =
                                                                                                                           ""
                                                                                                                    OneLiner =
                                                                                                                              ""
                                                                                                                    Category =
                                                                                                                              Behavior
                                                                                                                    Importance =
                                                                                                                                WellBeing
                                                                                                                    Description =
                                                                                                                                 "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                                                    Why =
                                                                                                                         "The is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
                                                                                                                    What =
                                                                                                                          "Dietary counseling and surveillance"
                                                                                                                    ScreeningRisks =
                                                                                                                                    ""
                                                                                                                    ScreeningBenefits =
                                                                                                                                       ""
                                                                                                                    Grade =
                                                                                                                           NoGrade
                                                                                                                    Periodicity =
                                                                                                                                 Nothing
                                                                                                                    ICD =
                                                                                                                         Some
                                                                                                                           { Code =
                                                                                                                                   "Z71.3"
                                                                                                                             Description =
                                                                                                                                          "Dietary counseling and surveillance" } };
                                                                                                                SimpleRecommendation
                                                                                                                  { ID =
                                                                                                                        "Z71.82"
                                                                                                                    Title =
                                                                                                                           ""
                                                                                                                    OneLiner =
                                                                                                                              ""
                                                                                                                    Category =
                                                                                                                              Behavior
                                                                                                                    Importance =
                                                                                                                                WellBeing
                                                                                                                    Description =
                                                                                                                                 "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                                                    Why =
                                                                                                                         "The is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
                                                                                                                    What =
                                                                                                                          "Exercise counseling"
                                                                                                                    ScreeningRisks =
                                                                                                                                    ""
                                                                                                                    ScreeningBenefits =
                                                                                                                                       ""
                                                                                                                    Grade =
                                                                                                                           NoGrade
                                                                                                                    Periodicity =
                                                                                                                                 Nothing
                                                                                                                    ICD =
                                                                                                                         Some
                                                                                                                           { Code =
                                                                                                                                   "Z71.82"
                                                                                                                             Description =
                                                                                                                                          "Exercise counseling" } }] })
                                                                              No =
                                                                                  GuidelineProposal
                                                                                    (SimpleRecommendation
                                                                                       { ID =
                                                                                             "R.00019"
                                                                                         Title =
                                                                                                ""
                                                                                         OneLiner =
                                                                                                   ""
                                                                                         Category =
                                                                                                   Behavior
                                                                                         Importance =
                                                                                                     WellBeing
                                                                                         Description =
                                                                                                      ""
                                                                                         Why =
                                                                                              "some text GR.00026"
                                                                                         What =
                                                                                               "Dietary counseling and surveillance"
                                                                                         ScreeningRisks =
                                                                                                         ""
                                                                                         ScreeningBenefits =
                                                                                                            ""
                                                                                         Grade =
                                                                                                NoGrade
                                                                                         Periodicity =
                                                                                                      Nothing
                                                                                         ICD =
                                                                                              None }) } }
                                                         No =
                                                             Decision
                                                               { LogicalRules =
                                                                               Singlet
                                                                                 (Score
                                                                                    (BMI,
                                                                                     GreaterThanOrEqual,
                                                                                     30M))
                                                                 Branches =
                                                                           { Yes =
                                                                                  GuidelineProposal
                                                                                    (ComposedRecommendation
                                                                                       { ID =
                                                                                             "AR.00003"
                                                                                         Title =
                                                                                                "AR3"
                                                                                         OneLiner =
                                                                                                   "One Liner."
                                                                                         Description =
                                                                                                      "Description."
                                                                                         Relation =
                                                                                                   AND
                                                                                         RecommendationsList =
                                                                                                              [SimpleRecommendation
                                                                                                                 { ID =
                                                                                                                       "Z71.3"
                                                                                                                   Title =
                                                                                                                          ""
                                                                                                                   OneLiner =
                                                                                                                             ""
                                                                                                                   Category =
                                                                                                                             Behavior
                                                                                                                   Importance =
                                                                                                                               WellBeing
                                                                                                                   Description =
                                                                                                                                "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                                                   Why =
                                                                                                                        "The is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
                                                                                                                   What =
                                                                                                                         "Dietary counseling and surveillance"
                                                                                                                   ScreeningRisks =
                                                                                                                                   ""
                                                                                                                   ScreeningBenefits =
                                                                                                                                      ""
                                                                                                                   Grade =
                                                                                                                          GradeB
                                                                                                                   Periodicity =
                                                                                                                                Nothing
                                                                                                                   ICD =
                                                                                                                        Some
                                                                                                                          { Code =
                                                                                                                                  "Z71.3"
                                                                                                                            Description =
                                                                                                                                         "Dietary counseling and surveillance" } };
                                                                                                               SimpleRecommendation
                                                                                                                 { ID =
                                                                                                                       "Z71.82"
                                                                                                                   Title =
                                                                                                                          ""
                                                                                                                   OneLiner =
                                                                                                                             ""
                                                                                                                   Category =
                                                                                                                             Behavior
                                                                                                                   Importance =
                                                                                                                               WellBeing
                                                                                                                   Description =
                                                                                                                                "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                                                   Why =
                                                                                                                        "The is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
                                                                                                                   What =
                                                                                                                         "Exercise counseling"
                                                                                                                   ScreeningRisks =
                                                                                                                                   ""
                                                                                                                   ScreeningBenefits =
                                                                                                                                      ""
                                                                                                                   Grade =
                                                                                                                          GradeB
                                                                                                                   Periodicity =
                                                                                                                                Nothing
                                                                                                                   ICD =
                                                                                                                        Some
                                                                                                                          { Code =
                                                                                                                                  "Z71.82"
                                                                                                                            Description =
                                                                                                                                         "Exercise counseling" } }] })
                                                                             No =
                                                                                 Rejection
                                                                                   NoGrade } } } } } }
                No = Rejection NoGrade } }