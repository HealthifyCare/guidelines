Decision
  { LogicalRules =
                  AND
                    (Singlet (Sex Female),
                     Singlet
                       (MedicalCondition
                          (ICD { Code = "Z33.1"
                                 Description = "Pregnant state, incidental" })))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Any
                                         [Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "E10"
                                                    Description =
                                                                 "Type 1 diabetes mellitus" }));
                                          Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "E11"
                                                    Description =
                                                                 "Type 2 diabetes mellitus" }))]
                         Branches =
                                   { Yes = Rejection NoGrade
                                     No =
                                         Decision
                                           { LogicalRules =
                                                           Singlet
                                                             (Biometric
                                                                (Specified
                                                                   "Weeks of gestation",
                                                                 GreaterThan,
                                                                 { Value = 24M
                                                                   UoM =
                                                                        Some
                                                                          "weeks" }))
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
                                                                                        (Age
                                                                                           (GreaterThan,
                                                                                            Years
                                                                                              35M)),
                                                                                      OR
                                                                                        (Singlet
                                                                                           (MedicalCondition
                                                                                              (ICD
                                                                                                 { Code =
                                                                                                         "Z86.32"
                                                                                                   Description =
                                                                                                                "Personal history of Gestational Diabetes" })),
                                                                                         OR
                                                                                           (Singlet
                                                                                              (MedicalCondition
                                                                                                 (ICD
                                                                                                    { Code =
                                                                                                            "Z83.3"
                                                                                                      Description =
                                                                                                                   "Family history of diabetes mellitus" })),
                                                                                            Any
                                                                                              [Singlet
                                                                                                 (MedicalCondition
                                                                                                    (Other
                                                                                                       "Hispanic"));
                                                                                               Singlet
                                                                                                 (MedicalCondition
                                                                                                    (Other
                                                                                                       "American Indian"));
                                                                                               Singlet
                                                                                                 (MedicalCondition
                                                                                                    (Other
                                                                                                       "South or East Asian"));
                                                                                               Singlet
                                                                                                 (MedicalCondition
                                                                                                    (Other
                                                                                                       "Black"));
                                                                                               Singlet
                                                                                                 (MedicalCondition
                                                                                                    (Other
                                                                                                       "Native Hawaiian or Pacific Islander"))]))))
                                                                  Branches =
                                                                            { Yes =
                                                                                   Decision
                                                                                     { LogicalRules =
                                                                                                     Singlet
                                                                                                       (Biometric
                                                                                                          (Specified
                                                                                                             "Weeks of gestation",
                                                                                                           LowerThan,
                                                                                                           { Value =
                                                                                                                    28M
                                                                                                             UoM =
                                                                                                                  Some
                                                                                                                    "weeks" }))
                                                                                       Branches =
                                                                                                 { Yes =
                                                                                                        GuidelineProposal
                                                                                                          (SequentialRecommendation
                                                                                                             { ID =
                                                                                                                   "SR.00002"
                                                                                                               Title =
                                                                                                                      "Gestational Diabetes"
                                                                                                               OneLiner =
                                                                                                                         "Every year, 2% to 10% of pregnancies in the United States are affected by gestational diabetes. <i>CDC</i>"
                                                                                                               Importance =
                                                                                                                           WellBeing
                                                                                                               Description =
                                                                                                                            "This is a 2-steps approach for gestational diabetis testing. First the oral glucose challenge test is administered and, if the results are above the thresholds, patients receive the oral glucose tolerance test."
                                                                                                               SequentialRelations =
                                                                                                                                    [{ ParentId =
                                                                                                                                                 "SR.00002"
                                                                                                                                       RecommendationId =
                                                                                                                                                         "R.00048"
                                                                                                                                       Rank =
                                                                                                                                             1 };
                                                                                                                                     { ParentId =
                                                                                                                                                 "SR.00002"
                                                                                                                                       RecommendationId =
                                                                                                                                                         "R.00042"
                                                                                                                                       Rank =
                                                                                                                                             2 }]
                                                                                                               RecommendationsList =
                                                                                                                                    [SimpleRecommendation
                                                                                                                                       { ID =
                                                                                                                                             "R.00042"
                                                                                                                                         Title =
                                                                                                                                                "Oral Glucose Tolerance Test"
                                                                                                                                         OneLiner =
                                                                                                                                                   "Every year, 2% to 10% of pregnancies in the United States are affected by gestational diabetes. CDC"
                                                                                                                                         Category =
                                                                                                                                                   Screening
                                                                                                                                         Importance =
                                                                                                                                                     WellBeing
                                                                                                                                         Description =
                                                                                                                                                      "Gestational diabetes occurs when your body can’t make enough insulin during your pregnancy. Insulin is a hormone made by your pancreas that acts like a key to let blood sugar into the cells in your body for use as energy.
All pregnant women have some insulin resistance during late pregnancy. However, some women have insulin resistance even before they get pregnant. They start pregnancy with an increased need for insulin and are more likely to have gestational diabetes. Gestational diabetes affects about 240,000 (7%) of the 4 million annual births in the United States. Pregnant women who are diagnosed with gestational diabetes before 24 weeks may be at even greater risk for maternal and fetal complications and type 2 diabetes and may benefit from early identification and treatment. Women with gestational diabetes are at increased risk for type 2 diabetes mellitus. More <a href="https://www.cdc.gov/diabetes/basics/gestational.html" target="_blank">info</a>."
                                                                                                                                         Why =
                                                                                                                                              "This recommendation applies to pregnant women who have not been previously diagnosed with type 1 or 2 diabetes mellitus. Several factors increase a woman’s risk for GDM, including obesity, increased maternal age, history of gestational diabetes, family history of diabetes, and belonging to an ethnic group at increased risk for gestational diabetes (Hispanic, Native American, South or East Asian, African American, or Pacific Island descent)."
                                                                                                                                         What =
                                                                                                                                               "The oral glucose tolerance test. This is the second step in the 2-step gestational diabetes screening and will be performed only if the measurements of the oral glucose challenge test were above the threshold.  The oral glucose tolerance test measures your blood sugar before and after you drink a liquid that contains glucose. You’ll fast (not eat) overnight before the test and have your blood drawn to determine your fasting blood sugar level. Then you’ll drink the liquid and have your blood sugar level checked 1 and 2 hours afterward. Gestational diabetes mellitus is diagnosed if 1 glucose value falls at or above the specified glucose thresholds."
                                                                                                                                         ScreeningRisks =
                                                                                                                                                         "There is adequate evidence that treatment of screen-detected gestational diabetes with dietary modifications, glucose monitoring, and insulin (if needed) can significantly reduce the risk for preeclampsia, fetal macrosomia, and shoulder dystocia."
                                                                                                                                         ScreeningBenefits =
                                                                                                                                                            "Potential harms of screening for gestational diabetes include psychological harms and intensive medical interventions (induction of labor, cesarean delivery, or admission to the neonatal intensive care unit). Possible adverse effects of treatment include neonatal or maternal hypoglycemia and maternal stress."
                                                                                                                                         Grade =
                                                                                                                                                GradeB
                                                                                                                                         Periodicity =
                                                                                                                                                      Nothing
                                                                                                                                         ICD =
                                                                                                                                              None };
                                                                                                                                     SimpleRecommendation
                                                                                                                                       { ID =
                                                                                                                                             "R.00048"
                                                                                                                                         Title =
                                                                                                                                                "Oral Glucose Challenge Test"
                                                                                                                                         OneLiner =
                                                                                                                                                   "Every year, 2% to 10% of pregnancies in the United States are affected by gestational diabetes. CDC"
                                                                                                                                         Category =
                                                                                                                                                   Screening
                                                                                                                                         Importance =
                                                                                                                                                     WellBeing
                                                                                                                                         Description =
                                                                                                                                                      "Gestational diabetes occurs when your body can’t make enough insulin during your pregnancy. Insulin is a hormone made by your pancreas that acts like a key to let blood sugar into the cells in your body for use as energy.
All pregnant women have some insulin resistance during late pregnancy. However, some women have insulin resistance even before they get pregnant. They start pregnancy with an increased need for insulin and are more likely to have gestational diabetes. Gestational diabetes affects about 240,000 (7%) of the 4 million annual births in the United States. Pregnant women who are diagnosed with gestational diabetes before 24 weeks may be at even greater risk for maternal and fetal complications and type 2 diabetes and may benefit from early identification and treatment. Women with gestational diabetes are at increased risk for type 2 diabetes mellitus. More <a href="https://www.cdc.gov/diabetes/basics/gestational.html" target="_blank">info</a>."
                                                                                                                                         Why =
                                                                                                                                              "This recommendation applies to pregnant women who have not been previously diagnosed with type 1 or 2 diabetes mellitus. Several factors increase a woman’s risk for GDM, including obesity, increased maternal age, history of gestational diabetes, family history of diabetes, and belonging to an ethnic group at increased risk for gestational diabetes (Hispanic, Native American, South or East Asian, African American, or Pacific Island descent)."
                                                                                                                                         What =
                                                                                                                                               "The oral glucose challenge test. This is the first step in the the 2-step gestational diabetes test, and is performed between 24 and 28 weeks of gestation in a nonfasting state. If the screening threshold is met or exceeded (130 mg/dL, 135 mg/dl, or 140 mg/dL [7.21, 7.49, or 7.77 mmol/L]), you will receive the oral glucose tolerance test."
                                                                                                                                         ScreeningRisks =
                                                                                                                                                         "There is adequate evidence that treatment of screen-detected gestational diabetes with dietary modifications, glucose monitoring, and insulin (if needed) can significantly reduce the risk for preeclampsia, fetal macrosomia, and shoulder dystocia."
                                                                                                                                         ScreeningBenefits =
                                                                                                                                                            "Potential harms of screening for gestational diabetes include psychological harms and intensive medical interventions (induction of labor, cesarean delivery, or admission to the neonatal intensive care unit). Possible adverse effects of treatment include neonatal or maternal hypoglycemia and maternal stress."
                                                                                                                                         Grade =
                                                                                                                                                GradeB
                                                                                                                                         Periodicity =
                                                                                                                                                      Nothing
                                                                                                                                         ICD =
                                                                                                                                              None }] })
                                                                                                   No =
                                                                                                       GuidelineProposal
                                                                                                         (SimpleRecommendation
                                                                                                            { ID =
                                                                                                                  "R.00045"
                                                                                                              Title =
                                                                                                                     "Gestational Diabetes"
                                                                                                              OneLiner =
                                                                                                                        "Every year, 2% to 10% of pregnancies in the United States are affected by gestational diabetes. CDC"
                                                                                                              Category =
                                                                                                                        Screening
                                                                                                              Importance =
                                                                                                                          WellBeing
                                                                                                              Description =
                                                                                                                           "Gestational diabetes occurs when your body can’t make enough insulin during your pregnancy. Insulin is a hormone made by your pancreas that acts like a key to let blood sugar into the cells in your body for use as energy. </br>All pregnant women have some insulin resistance during late pregnancy. However, some women have insulin resistance even before they get pregnant. They start pregnancy with an increased need for insulin and are more likely to have gestational diabetes. Gestational diabetes affects about 240,000 (7%) of the 4 million annual births in the United States. Pregnant women who are diagnosed with gestational diabetes before 24 weeks may be at even greater risk for maternal and fetal complications and type 2 diabetes and may benefit from early identification and treatment. Women with gestational diabetes are at increased risk for type 2 diabetes mellitus. More <a href="https://www.cdc.gov/diabetes/basics/gestational.html" target="_blank">info</a>."
                                                                                                              Why =
                                                                                                                   "This recommendation applies to pregnant women who have not been previously diagnosed with type 1 or 2 diabetes mellitus. Several factors increase a woman’s risk for GDM, including obesity, increased maternal age, history of gestational diabetes, family history of diabetes, and belonging to an ethnic group at increased risk for gestational diabetes (Hispanic, Native American, South or East Asian, African American, or Pacific Island descent)."
                                                                                                              What =
                                                                                                                    "The oral glucose tolerance test. This measures your blood sugar before and after you drink a liquid that contains glucose. You’ll fast (not eat) overnight before the test and have your blood drawn to determine your fasting blood sugar level. Then you’ll drink the liquid and have your blood sugar level checked 1 and 2 hours afterward. Gestational diabetes mellitus is diagnosed if 1 glucose value falls at or above the specified glucose thresholds."
                                                                                                              ScreeningRisks =
                                                                                                                              "There is adequate evidence that treatment of screen-detected gestational diabetes with dietary modifications, glucose monitoring, and insulin (if needed) can significantly reduce the risk for preeclampsia, fetal macrosomia, and shoulder dystocia."
                                                                                                              ScreeningBenefits =
                                                                                                                                 "Potential harms of screening for gestational diabetes include psychological harms and intensive medical interventions (induction of labor, cesarean delivery, or admission to the neonatal intensive care unit). Possible adverse effects of treatment include neonatal or maternal hypoglycemia and maternal stress."
                                                                                                              Grade =
                                                                                                                     GradeB
                                                                                                              Periodicity =
                                                                                                                           Nothing
                                                                                                              ICD =
                                                                                                                   None }) } }
                                                                              No =
                                                                                  Rejection
                                                                                    NoGrade } }
                                                         No = Rejection GradeI } } } }
                No = Rejection NoGrade } }