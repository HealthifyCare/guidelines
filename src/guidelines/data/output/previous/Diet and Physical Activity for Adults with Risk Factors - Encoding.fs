Decision
  { LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 18M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Any
                                         [Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "I10"
                                                    Description =
                                                                 "Essential (primary) hypertension" }));
                                          Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "E78.5"
                                                    Description =
                                                                 "Hyperlipidemia, unspecified" }));
                                          Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "E88.81"
                                                    Description =
                                                                 "Metabolic syndrome" }));
                                          Singlet
                                            (MedicalCondition
                                               (Other
                                                  "10-year CVD risk greater than or equal to 7.5%"))]
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            OR
                                                              (Singlet
                                                                 (Score
                                                                    (BMI,
                                                                     GreaterThan,
                                                                     30M)),
                                                               OR
                                                                 (Singlet
                                                                    (MedicalCondition
                                                                       (ICD
                                                                          { Code =
                                                                                  "R73"
                                                                            Description =
                                                                                         "Elevated blood glucose level" })),
                                                                  OR
                                                                    (Singlet
                                                                       (MedicalCondition
                                                                          (ICD
                                                                             { Code =
                                                                                     "E16.2"
                                                                               Description =
                                                                                            "Hypoglycemia, unspecified" })),
                                                                     Singlet
                                                                       (MedicalCondition
                                                                          (ICD
                                                                             { Code =
                                                                                     "Z72.0"
                                                                               Description =
                                                                                            "Tobacco use" })))))
                                              Branches =
                                                        { Yes =
                                                               Rejection NoGrade
                                                          No =
                                                              GuidelineProposal
                                                                (ComposedRecommendation
                                                                   { ID =
                                                                         "AR.00005"
                                                                     Title =
                                                                            "CVD Prevention"
                                                                     OneLiner =
                                                                               "Someone in the United States has a stroke every 40 seconds. Every 4 minutes, someone dies of stroke. <a href="https://www.cdc.gov/stroke/facts.htm" target="_blank"><i>CDC</i></a>."
                                                                     Importance =
                                                                                 WellBeing
                                                                     Description =
                                                                                  "Adults with cardiovascular disease risk factors are recommended to receive behavioral counseling interventions to promote a healthy diet and physical activity."
                                                                     Relation =
                                                                               AND
                                                                     RecommendationsList =
                                                                                          [SimpleRecommendation
                                                                                             { ID =
                                                                                                   "Z71.3"
                                                                                               Title =
                                                                                                      "Counseling for a healthy diet"
                                                                                               OneLiner =
                                                                                                         "Cardiovascular disease (CVD) is a leading cause of death in the US."
                                                                                               Category =
                                                                                                         Behavior
                                                                                               Importance =
                                                                                                           WellBeing
                                                                                               Description =
                                                                                                            "All persons, regardless of their CVD risk status, benefit from healthy eating behaviors. Common dietary counseling advice includes reductions in saturated fats, sodium, and sweets/sugars and increased consumption of fruits, vegetables, and whole grains. The Dietary Approaches to Stop Hypertension (DASH) diet, low-sodium diet, and the Mediterranean diet are commonly recommended diets. Good nutrition guides can be found <a href="https://health.
gov/our-work/food-nutrition/2015-2020-dietary-guidelines" target="_blank">here</a>, <a href="https://www.
choosemyplate.gov/" target="_blank">here</a>, and <a href="https://www.thecommunityguide.org/topic/nutrition" target="_blank">here</a>. Also, information on the <a href="https://www.nhlbi.nih.gov/health-topics/dash-eating-plan" target="_blank">DASH Eating plan</a> and the <a href="https://www.nejm.org/doi/10.1056/NEJMoa1800389" target="_blank">Mediterranean diet</a>."
                                                                                               Why =
                                                                                                    "This recommendation applies to adults 18 years or older with known hypertension or elevated blood pressure, those with dyslipidemia, or those who have mixed or multiple risk factors such as metabolic syndrome or an estimated 10-year CVD risk of 7.5% or greater."
                                                                                               What =
                                                                                                     "Counseling interventions to promote a healthy diet. Interventions usually involve a median of 12 contacts, with an estimated 6 hours of contact time over 6 to 18 months. Interventions typically involve some 1-on-1 time with an interventionist and include motivational interviewing and behavioral change techniques such as goal setting, problem solving, and self-monitoring. Primary care clinicians as well as a wide range of specially trained professionals, including nurses, registered dietitians, nutritionists, masters- and doctoral-level counselors trained in behavioral methods, and lifestyle coaches, can deliver these interventions."
                                                                                               ScreeningRisks =
                                                                                                               "There is evidence that counseling interventions reduce overall CVD events (eg, myocardial infarction and stroke), improve blood pressure, lipid and fasting blood glucose levels, and body weight/adiposity, as well as improve healthy eating habits."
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
                                                                                                      "Counseling for physical activity"
                                                                                               OneLiner =
                                                                                                         "Cardiovascular disease (CVD) is a leading cause of death in the US."
                                                                                               Category =
                                                                                                         Behavior
                                                                                               Importance =
                                                                                                           WellBeing
                                                                                               Description =
                                                                                                            "All persons, regardless of their CVD risk status, benefit from appropriate physical activity. Physical activity counseling focuses on patients achieving 90 to 180 minutes per week of moderate to vigorous activity. Good supporting material can be found <a href="https://health.gov/our-work/physical-activity/move-your-waycampaign" target="_blank">here</a> and <a href="https://www.thecommunityguide.org/topic/physical-activity" target="_blank">here</a>."
                                                                                               Why =
                                                                                                    "This recommendation applies to adults 18 years or older with known hypertension or elevated blood pressure, those with dyslipidemia, or those who have mixed or multiple risk factors such as metabolic syndrome or an estimated 10-year CVD risk of 7.5% or greater."
                                                                                               What =
                                                                                                     "Counseling interventions to promote physical activity. Interventions usually involve a median of 12 contacts, with an estimated 6 hours of contact time over 6 to 18 months. Interventions typically involve some 1-on-1 time with an interventionist and include motivational interviewing and behavioral change techniques such as goal setting, problem solving, and self-monitoring. Primary care clinicians as well as a wide range of specially trained professionals, including nurses, exercise specialists, physical therapists, masters- and doctoral-level counselors trained in behavioral methods, and lifestyle coaches, can deliver these interventions."
                                                                                               ScreeningRisks =
                                                                                                               "There is evidence that counseling interventions reduce overall CVD events (eg, myocardial infarction and stroke), improve blood pressure, lipid and fasting blood glucose levels, and body weight/adiposity, as well as improve healthy eating habits."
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
                                                                                                                     "Exercise counseling" } }] }) } }
                                     No = Rejection NoGrade } }
                No = Rejection NoGrade } }