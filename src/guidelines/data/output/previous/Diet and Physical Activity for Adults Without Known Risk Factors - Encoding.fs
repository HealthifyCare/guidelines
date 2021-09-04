Decision
  { LogicalRules =
                  AND
                    (Singlet (Age (GreaterThanOrEqual, Years 18M)),
                     AND
                       (Singlet (Score (BMI, GreaterThanOrEqual, 18.5M)),
                        Singlet (Score (BMI, LowerThanOrEqual, 30M))))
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
                                                  { Code = "R73"
                                                    Description =
                                                                 "Elevated blood glucose level" }));
                                          Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "E16.2"
                                                    Description =
                                                                 "Hypoglycemia, unspecified" }));
                                          Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "E08-E13"
                                                    Description =
                                                                 "Diabetes mellitus" }))]
                         Branches =
                                   { Yes = Rejection NoGrade
                                     No =
                                         GuidelineProposal
                                           (ComposedRecommendation
                                              { ID = "AR.00006"
                                                Title = "CVD Prevention"
                                                OneLiner =
                                                          "Cardiovascular disease, which includes heart attack and stroke, is the leading cause of death in the US."
                                                Importance = WellBeing
                                                Description =
                                                             "There is a positive but small benefit of behavioral counseling for the prevention of CVD in adults without obesity and without high blood pressure, abnormal blood glucose levels or diabetes. It is recommended that you talk to your care provider about the benefits of behavioral counseling to promote a healthy diet and physical exercise in your case."
                                                Relation = AND
                                                RecommendationsList =
                                                                     [SimpleRecommendation
                                                                        { ID =
                                                                              "Z71.3"
                                                                          Title =
                                                                                 "Counseling for healthy diet"
                                                                          OneLiner =
                                                                                    "Cardiovascular disease, which includes heart attack and stroke, is the leading cause of death in the US."
                                                                          Category =
                                                                                    Behavior
                                                                          Importance =
                                                                                      WellBeing
                                                                          Description =
                                                                                       "All persons, regardless of their CVD risk status, benefit from healthy eating behaviors. Dietary messages documented in the interventions typically focuse on general heart-healthy eating patterns (increased consumption
of fruits, vegetables, fiber, and whole grains; decreased
consumption of salt, fat, and red and processed meats). This guidance is generally consistent with major dietary recommendations, including the United States Department of Health and Human Services’ 2015-2020 Dietary Guidelines for Americans."
                                                                          Why =
                                                                               "This recommendation applies to adults 18 years or older who are of normalweight or overweight. It does not apply to persons who have known CVD risk factors (hypertension, dyslipidemia, abnormal blood glucose levels, or diabetes) or persons with obesity or who are underweight."
                                                                          What =
                                                                                "Counseling interventions to promote a healthy diet. Behavioral change techniques that are being used include goal setting and planning, monitoring and feedback, motivational interviewing, addressing barriers to change, increasing social support, and general education and advice."
                                                                          ScreeningRisks =
                                                                                          "Behavioral counseling interventions have
been found to improve healthful behaviors, including beneficial
effects on fruit and vegetable consumption, total daily caloric
intake, salt intake, and physical activity levels. Behavioral counseling interventions led to improvements in systolic and diastolic blood pressure levels, low-density lipoprotein cholesterol (LDL-C) levels, body mass index (BMI), and waist circumference that persisted over 6 to 12 months."
                                                                          ScreeningBenefits =
                                                                                             ""
                                                                          Grade =
                                                                                 GradeC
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
                                                                                    "Cardiovascular disease, which includes heart attack and stroke, is the leading cause of death in the US."
                                                                          Category =
                                                                                    Behavior
                                                                          Importance =
                                                                                      WellBeing
                                                                          Description =
                                                                                       "All persons, regardless of their CVD risk status, benefit from appropriate physical activity. National guidelines suggest that United States adults should perform at least 150 minutes of moderate-intensity or at least 75 minutes of vigorous-intensity physical activity per week, or an equivalent combination of moderate- and vigorous- intensity physical activity, and also should perform strengthening activities at least twice per week. Physical activity messages used in behavioral interventions emphasize gradually increasing aerobic activities to recommended levels, with many
studies emphasizing walking."
                                                                          Why =
                                                                               "This recommendation applies to adults 18 years or older who are of normalweight or overweight. It does not apply to persons who have known CVD risk factors (hypertension, dyslipidemia, abnormal blood glucose levels, or diabetes) or persons with obesity or who are underweight."
                                                                          What =
                                                                                "Counseling interventions to promote physical activity. Behavioral change techniques that are being used include goal setting and planning, monitoring and feedback, motivational interviewing, addressing barriers to change, increasing social support, and general education and advice."
                                                                          ScreeningRisks =
                                                                                          "Behavioral counseling interventions have
been found to improve healthful behaviors, including beneficial
effects on fruit and vegetable consumption, total daily caloric
intake, salt intake, and physical activity levels. Behavioral counseling interventions led to improvements in systolic and diastolic blood pressure levels, low-density lipoprotein cholesterol (LDL-C) levels, body mass index (BMI), and waist circumference that persisted over 6 to 12 months."
                                                                          ScreeningBenefits =
                                                                                             ""
                                                                          Grade =
                                                                                 GradeC
                                                                          Periodicity =
                                                                                       Nothing
                                                                          ICD =
                                                                               Some
                                                                                 { Code =
                                                                                         "Z71.82"
                                                                                   Description =
                                                                                                "Exercise counseling" } }] }) } }
                No = Rejection NoGrade } }