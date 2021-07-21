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
                                                                      Title =
                                                                             "Weight Loss"
                                                                      OneLiner =
                                                                                "There's no quick fix for obesity. Weight loss programmes take time and commitment, and work best when fully completed."
                                                                      Category =
                                                                                Behavior
                                                                      Importance =
                                                                                  WellBeing
                                                                      Description =
                                                                                   "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                      Why =
                                                                           "This recommendation applies to adults with a BMI between 18.5 and 25 who have been diagnosed with high blood pressure or who have high levels of fat in blood test results. It also applies to adults with a BMI between 25 and 30 who do not have a diagnose of high blood pressure, hyperlipidemia, or high blood glucose levels."
                                                                      What =
                                                                            "The decision to pursue behavioral interventions for weight loss should be individualized. We recommend that you talk to your care provider."
                                                                      ScreeningRisks =
                                                                                      "There is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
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
                                                                                     (SimpleRecommendation
                                                                                        { ID =
                                                                                              "R.00059"
                                                                                          Title =
                                                                                                 "Weight Loss"
                                                                                          OneLiner =
                                                                                                    "There's no quick fix for obesity. Weight loss programmes take time and commitment, and work best when fully completed."
                                                                                          Category =
                                                                                                    Behavior
                                                                                          Importance =
                                                                                                      WellBeing
                                                                                          Description =
                                                                                                       "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                          Why =
                                                                                               "This recommendation applies to all adults with a BMI >= 30, or with an increased risk factor, such as high blood glucose level, diabetes, high blood pressure, or high levels of fat in blood test results."
                                                                                          What =
                                                                                                "Behavioral weight loss interventions. Most of the intensive interventions last for 1 to 2 years, and the majority have 12 or more sessions in the first year. Most behavioral interventions encourage self-monitoring of weight and provide tools to support weight loss or weight loss maintenance (eg, pedometers, food scales, or exercise videos) and use various delivery methods (group, individual, mixed, and technology- or print-based). The interventionists can be highly diverse and include primary care clinicians, behavioral therapists, psychologists, registered dietitians, exercise physiologists, lifestyle coaches, and other staff."
                                                                                          ScreeningRisks =
                                                                                                          "There is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
                                                                                          ScreeningBenefits =
                                                                                                             ""
                                                                                          Grade =
                                                                                                 NoGrade
                                                                                          Periodicity =
                                                                                                       Nothing
                                                                                          ICD =
                                                                                               None })
                                                                              No =
                                                                                  GuidelineProposal
                                                                                    (SimpleRecommendation
                                                                                       { ID =
                                                                                             "R.00019"
                                                                                         Title =
                                                                                                "Weight Loss"
                                                                                         OneLiner =
                                                                                                   "There's no quick fix for obesity. Weight loss programmes take time and commitment, and work best when fully completed."
                                                                                         Category =
                                                                                                   Behavior
                                                                                         Importance =
                                                                                                     WellBeing
                                                                                         Description =
                                                                                                      "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                         Why =
                                                                                              "This recommendation applies to adults with a BMI between 18.5 and 25 who have been diagnosed with high blood pressure or who have high levels of fat in blood test results. It also applies to adults with a BMI between 25 and 30 who do not have a diagnose of high blood pressure, hyperlipidemia, or high blood glucose levels."
                                                                                         What =
                                                                                               "The decision to pursue behavioral interventions for weight loss should be individualized. We recommend that you talk to your care provider."
                                                                                         ScreeningRisks =
                                                                                                         "There is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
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
                                                                                     (SimpleRecommendation
                                                                                        { ID =
                                                                                              "R.00059"
                                                                                          Title =
                                                                                                 "Weight Loss"
                                                                                          OneLiner =
                                                                                                    "There's no quick fix for obesity. Weight loss programmes take time and commitment, and work best when fully completed."
                                                                                          Category =
                                                                                                    Behavior
                                                                                          Importance =
                                                                                                      WellBeing
                                                                                          Description =
                                                                                                       "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                          Why =
                                                                                               "This recommendation applies to all adults with a BMI >= 30, or with an increased risk factor, such as high blood glucose level, diabetes, high blood pressure, or high levels of fat in blood test results."
                                                                                          What =
                                                                                                "Behavioral weight loss interventions. Most of the intensive interventions last for 1 to 2 years, and the majority have 12 or more sessions in the first year. Most behavioral interventions encourage self-monitoring of weight and provide tools to support weight loss or weight loss maintenance (eg, pedometers, food scales, or exercise videos) and use various delivery methods (group, individual, mixed, and technology- or print-based). The interventionists can be highly diverse and include primary care clinicians, behavioral therapists, psychologists, registered dietitians, exercise physiologists, lifestyle coaches, and other staff."
                                                                                          ScreeningRisks =
                                                                                                          "There is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
                                                                                          ScreeningBenefits =
                                                                                                             ""
                                                                                          Grade =
                                                                                                 NoGrade
                                                                                          Periodicity =
                                                                                                       Nothing
                                                                                          ICD =
                                                                                               None })
                                                                              No =
                                                                                  GuidelineProposal
                                                                                    (SimpleRecommendation
                                                                                       { ID =
                                                                                             "R.00019"
                                                                                         Title =
                                                                                                "Weight Loss"
                                                                                         OneLiner =
                                                                                                   "There's no quick fix for obesity. Weight loss programmes take time and commitment, and work best when fully completed."
                                                                                         Category =
                                                                                                   Behavior
                                                                                         Importance =
                                                                                                     WellBeing
                                                                                         Description =
                                                                                                      "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                         Why =
                                                                                              "This recommendation applies to adults with a BMI between 18.5 and 25 who have been diagnosed with high blood pressure or who have high levels of fat in blood test results. It also applies to adults with a BMI between 25 and 30 who do not have a diagnose of high blood pressure, hyperlipidemia, or high blood glucose levels."
                                                                                         What =
                                                                                               "The decision to pursue behavioral interventions for weight loss should be individualized. We recommend that you talk to your care provider."
                                                                                         ScreeningRisks =
                                                                                                         "There is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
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
                                                                                    (SimpleRecommendation
                                                                                       { ID =
                                                                                             "R.00059"
                                                                                         Title =
                                                                                                "Weight Loss"
                                                                                         OneLiner =
                                                                                                   "There's no quick fix for obesity. Weight loss programmes take time and commitment, and work best when fully completed."
                                                                                         Category =
                                                                                                   Behavior
                                                                                         Importance =
                                                                                                     WellBeing
                                                                                         Description =
                                                                                                      "Obesity is associated with health problems such as increased risk for coronary heart disease, type 2 diabetes, various types of cancer, gallstones, and disability. Obesity is also associated with an increased risk for death, particularly among adults younger than 65 years."
                                                                                         Why =
                                                                                              "This recommendation applies to all adults with a BMI >= 30, or with an increased risk factor, such as high blood glucose level, diabetes, high blood pressure, or high levels of fat in blood test results."
                                                                                         What =
                                                                                               "Behavioral weight loss interventions. Most of the intensive interventions last for 1 to 2 years, and the majority have 12 or more sessions in the first year. Most behavioral interventions encourage self-monitoring of weight and provide tools to support weight loss or weight loss maintenance (eg, pedometers, food scales, or exercise videos) and use various delivery methods (group, individual, mixed, and technology- or print-based). The interventionists can be highly diverse and include primary care clinicians, behavioral therapists, psychologists, registered dietitians, exercise physiologists, lifestyle coaches, and other staff."
                                                                                         ScreeningRisks =
                                                                                                         "There is adequate evidence that intensive, multicomponent behavioral interventions in adults with obesity can lead to clinically significant improvements in weight status and reduce the incidence of type 2 diabetes among adults with obesity and elevated plasma glucose levels."
                                                                                         ScreeningBenefits =
                                                                                                            ""
                                                                                         Grade =
                                                                                                GradeB
                                                                                         Periodicity =
                                                                                                      Nothing
                                                                                         ICD =
                                                                                              None })
                                                                             No =
                                                                                 Rejection
                                                                                   NoGrade } } } } } }
                No = Rejection NoGrade } }