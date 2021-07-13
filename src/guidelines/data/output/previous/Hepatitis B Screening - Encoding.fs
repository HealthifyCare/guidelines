Decision
  { LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 13M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       AND
                                         (Singlet (Sex Female),
                                          Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "Z33.1"
                                                    Description =
                                                                 "Pregnant state, incidental" })))
                         Branches =
                                   { Yes = Rejection NoGrade
                                     No =
                                         Decision
                                           { LogicalRules =
                                                           OR
                                                             (Singlet
                                                                (MedicalCondition
                                                                   (ICD
                                                                      { Code =
                                                                              "B20"
                                                                        Description =
                                                                                     "Human immunodeficiency virus (HIV) disease" })),
                                                              OR
                                                                (Singlet
                                                                   (MedicalCondition
                                                                      (ICD
                                                                         { Code =
                                                                                 "F19.10"
                                                                           Description =
                                                                                        "Injection drug user" })),
                                                                 OR
                                                                   (AND
                                                                      (Singlet
                                                                         (Sex
                                                                            Male),
                                                                       Singlet
                                                                         (MedicalCondition
                                                                            (Other
                                                                               "man who has sex with men"))),
                                                                    OR
                                                                      (Singlet
                                                                         (MedicalCondition
                                                                            (Other
                                                                               "household contact of person with HBV")),
                                                                       OR
                                                                         (Singlet
                                                                            (MedicalCondition
                                                                               (Other
                                                                                  "sexual partner of person with HBV")),
                                                                          OR
                                                                            (Singlet
                                                                               (MedicalCondition
                                                                                  (ICD
                                                                                     { Code =
                                                                                             "Z99.2"
                                                                                       Description =
                                                                                                    "Dependence on renal dialysis" })),
                                                                             Singlet
                                                                               (MedicalCondition
                                                                                  (ICD
                                                                                     { Code =
                                                                                             "Z92.25"
                                                                                       Description =
                                                                                                    "Personal history of immunosuppression therapy" }))))))))
                                             Branches =
                                                       { Yes =
                                                              GuidelineProposal
                                                                (SequentialRecommendation
                                                                   { ID =
                                                                         "SR.00003"
                                                                     Title =
                                                                            "Hepatitis B"
                                                                     OneLiner =
                                                                               "Approximately 15%-25% of people suffering of Chronic Hepatitis B die because of the complications of the disease, such as cirrhosis and liver cancer."
                                                                     Importance =
                                                                                 LifeSaving
                                                                     Description =
                                                                                  "Screening for hepatitis B should be performed with HBsAg tests approved by the US Food and Drug Administration, followed by a confirmatory test for initially reactive results."
                                                                     SequentialRelations =
                                                                                          [{ ParentId =
                                                                                                       "SR.00003"
                                                                                             RecommendationId =
                                                                                                               "R.00049"
                                                                                             Rank =
                                                                                                   2 };
                                                                                           { ParentId =
                                                                                                       "SR.00003"
                                                                                             RecommendationId =
                                                                                                               "R.00014"
                                                                                             Rank =
                                                                                                   1 }]
                                                                     RecommendationsList =
                                                                                          [SimpleRecommendation
                                                                                             { ID =
                                                                                                   "R.00049"
                                                                                               Title =
                                                                                                      "Confirmatory Test"
                                                                                               OneLiner =
                                                                                                         "Approximately 15%-25% of people suffering of Chronic Hepatitis B die because of the complications of the disease, such as cirrhosis and liver cancer."
                                                                                               Category =
                                                                                                         Screening
                                                                                               Importance =
                                                                                                           LifeSaving
                                                                                               Description =
                                                                                                            "Hepatitis B is an infection of the liver caused by a virus that's spread through blood and body fluids. It is most prevalent in communities with origins in regions of the world where Hepatitis B is prevalent, or certain communities and settings at high risk. Some people with hepatitis B are sick for only a few weeks (known as “acute” infection), but for others, the disease progresses to a serious, lifelong illness known as chronic hepatitis B."
                                                                                               Why =
                                                                                                    "This recommendation applies to asymptomatic, nonpregnant adolescents and adults at increased risk for HBV infection, including those who were vaccinated before being screened for HBV infection."
                                                                                               What =
                                                                                                     "A confirmatory test for Hepatitis B should be performed if the initial HbsAg test had reactive results. Talk to your health-care provider to see what tests are available. More <a href="https://www.cdc.gov/hepatitis/hbv/bfaq.htm#bFAQf01" target="_blank">info</a>."
                                                                                               ScreeningRisks =
                                                                                                               "The treatment of Hepatits B has net benefits in reducing contagion, complications and mortality associated with the disease."
                                                                                               ScreeningBenefits =
                                                                                                                  "Potential harms are associated with screening and the stigma of being investigated for Hepatitis B. The risks associated with the screening procedures are very low."
                                                                                               Grade =
                                                                                                      GradeB
                                                                                               Periodicity =
                                                                                                            Nothing
                                                                                               ICD =
                                                                                                    None };
                                                                                           SimpleRecommendation
                                                                                             { ID =
                                                                                                   "R.00014"
                                                                                               Title =
                                                                                                      "HBsAg Test"
                                                                                               OneLiner =
                                                                                                         "Approximately 15%-25% of people suffering of Chronic Hepatitis B die because of the complications of the disease, such as cirrhosis and liver cancer."
                                                                                               Category =
                                                                                                         Screening
                                                                                               Importance =
                                                                                                           LifeSaving
                                                                                               Description =
                                                                                                            "Hepatitis B is an infection of the liver caused by a virus that's spread through blood and body fluids. It is most prevalent in communities with origins in regions of the world where Hepatitis B is prevalent, or certain communities and settings at high risk. Some people with hepatitis B are sick for only a few weeks (known as “acute” infection), but for others, the disease progresses to a serious, lifelong illness known as chronic hepatitis B."
                                                                                               Why =
                                                                                                    "This recommendation applies to asymptomatic, nonpregnant adolescents and adults at increased risk for HBV infection, including those who were vaccinated before being screened for HBV infection."
                                                                                               What =
                                                                                                     "Hepatitis B surface antigen (HbsAg) test, to be followed by a confirmatory test for initially reactive results. More <a href="https://www.cdc.gov/hepatitis/hbv/bfaq.htm#bFAQf01" target="_blank">info</a>."
                                                                                               ScreeningRisks =
                                                                                                               "The treatment of Hepatits B has net benefits in reducing contagion, complications and mortality associated with the disease."
                                                                                               ScreeningBenefits =
                                                                                                                  "Potential harms are associated with screening and the stigma of being investigated for Hepatitis B. The risks associated with the screening procedures are very low."
                                                                                               Grade =
                                                                                                      GradeB
                                                                                               Periodicity =
                                                                                                            Nothing
                                                                                               ICD =
                                                                                                    None }] })
                                                         No =
                                                             Decision
                                                               { LogicalRules =
                                                                               Singlet
                                                                                 (MedicalCondition
                                                                                    (Other
                                                                                       "born in the USA"))
                                                                 Branches =
                                                                           { Yes =
                                                                                  Decision
                                                                                    { LogicalRules =
                                                                                                    AND
                                                                                                      (Not
                                                                                                         (Singlet
                                                                                                            (MedicalCondition
                                                                                                               (Other
                                                                                                                  "Hepatitis B vaccinated as infant"))),
                                                                                                       Singlet
                                                                                                         (MedicalCondition
                                                                                                            (Other
                                                                                                               "parents born in country with hepatitis B prevalence greater than or equal to 8%")))
                                                                                      Branches =
                                                                                                { Yes =
                                                                                                       GuidelineProposal
                                                                                                         (SequentialRecommendation
                                                                                                            { ID =
                                                                                                                  "SR.00003"
                                                                                                              Title =
                                                                                                                     "Hepatitis B"
                                                                                                              OneLiner =
                                                                                                                        "Approximately 15%-25% of people suffering of Chronic Hepatitis B die because of the complications of the disease, such as cirrhosis and liver cancer."
                                                                                                              Importance =
                                                                                                                          LifeSaving
                                                                                                              Description =
                                                                                                                           "Screening for hepatitis B should be performed with HBsAg tests approved by the US Food and Drug Administration, followed by a confirmatory test for initially reactive results."
                                                                                                              SequentialRelations =
                                                                                                                                   [{ ParentId =
                                                                                                                                                "SR.00003"
                                                                                                                                      RecommendationId =
                                                                                                                                                        "R.00049"
                                                                                                                                      Rank =
                                                                                                                                            2 };
                                                                                                                                    { ParentId =
                                                                                                                                                "SR.00003"
                                                                                                                                      RecommendationId =
                                                                                                                                                        "R.00014"
                                                                                                                                      Rank =
                                                                                                                                            1 }]
                                                                                                              RecommendationsList =
                                                                                                                                   [SimpleRecommendation
                                                                                                                                      { ID =
                                                                                                                                            "R.00049"
                                                                                                                                        Title =
                                                                                                                                               "Confirmatory Test"
                                                                                                                                        OneLiner =
                                                                                                                                                  "Approximately 15%-25% of people suffering of Chronic Hepatitis B die because of the complications of the disease, such as cirrhosis and liver cancer."
                                                                                                                                        Category =
                                                                                                                                                  Screening
                                                                                                                                        Importance =
                                                                                                                                                    LifeSaving
                                                                                                                                        Description =
                                                                                                                                                     "Hepatitis B is an infection of the liver caused by a virus that's spread through blood and body fluids. It is most prevalent in communities with origins in regions of the world where Hepatitis B is prevalent, or certain communities and settings at high risk. Some people with hepatitis B are sick for only a few weeks (known as “acute” infection), but for others, the disease progresses to a serious, lifelong illness known as chronic hepatitis B."
                                                                                                                                        Why =
                                                                                                                                             "This recommendation applies to asymptomatic, nonpregnant adolescents and adults at increased risk for HBV infection, including those who were vaccinated before being screened for HBV infection."
                                                                                                                                        What =
                                                                                                                                              "A confirmatory test for Hepatitis B should be performed if the initial HbsAg test had reactive results. Talk to your health-care provider to see what tests are available. More <a href="https://www.cdc.gov/hepatitis/hbv/bfaq.htm#bFAQf01" target="_blank">info</a>."
                                                                                                                                        ScreeningRisks =
                                                                                                                                                        "The treatment of Hepatits B has net benefits in reducing contagion, complications and mortality associated with the disease."
                                                                                                                                        ScreeningBenefits =
                                                                                                                                                           "Potential harms are associated with screening and the stigma of being investigated for Hepatitis B. The risks associated with the screening procedures are very low."
                                                                                                                                        Grade =
                                                                                                                                               GradeB
                                                                                                                                        Periodicity =
                                                                                                                                                     Nothing
                                                                                                                                        ICD =
                                                                                                                                             None };
                                                                                                                                    SimpleRecommendation
                                                                                                                                      { ID =
                                                                                                                                            "R.00014"
                                                                                                                                        Title =
                                                                                                                                               "HBsAg Test"
                                                                                                                                        OneLiner =
                                                                                                                                                  "Approximately 15%-25% of people suffering of Chronic Hepatitis B die because of the complications of the disease, such as cirrhosis and liver cancer."
                                                                                                                                        Category =
                                                                                                                                                  Screening
                                                                                                                                        Importance =
                                                                                                                                                    LifeSaving
                                                                                                                                        Description =
                                                                                                                                                     "Hepatitis B is an infection of the liver caused by a virus that's spread through blood and body fluids. It is most prevalent in communities with origins in regions of the world where Hepatitis B is prevalent, or certain communities and settings at high risk. Some people with hepatitis B are sick for only a few weeks (known as “acute” infection), but for others, the disease progresses to a serious, lifelong illness known as chronic hepatitis B."
                                                                                                                                        Why =
                                                                                                                                             "This recommendation applies to asymptomatic, nonpregnant adolescents and adults at increased risk for HBV infection, including those who were vaccinated before being screened for HBV infection."
                                                                                                                                        What =
                                                                                                                                              "Hepatitis B surface antigen (HbsAg) test, to be followed by a confirmatory test for initially reactive results. More <a href="https://www.cdc.gov/hepatitis/hbv/bfaq.htm#bFAQf01" target="_blank">info</a>."
                                                                                                                                        ScreeningRisks =
                                                                                                                                                        "The treatment of Hepatits B has net benefits in reducing contagion, complications and mortality associated with the disease."
                                                                                                                                        ScreeningBenefits =
                                                                                                                                                           "Potential harms are associated with screening and the stigma of being investigated for Hepatitis B. The risks associated with the screening procedures are very low."
                                                                                                                                        Grade =
                                                                                                                                               GradeB
                                                                                                                                        Periodicity =
                                                                                                                                                     Nothing
                                                                                                                                        ICD =
                                                                                                                                             None }] })
                                                                                                  No =
                                                                                                      Rejection
                                                                                                        NoGrade } }
                                                                             No =
                                                                                 Decision
                                                                                   { LogicalRules =
                                                                                                   Singlet
                                                                                                     (MedicalCondition
                                                                                                        (Other
                                                                                                           "born in country with hepatitis B prevalence greater than or equal to 2%"))
                                                                                     Branches =
                                                                                               { Yes =
                                                                                                      GuidelineProposal
                                                                                                        (SequentialRecommendation
                                                                                                           { ID =
                                                                                                                 "SR.00003"
                                                                                                             Title =
                                                                                                                    "Hepatitis B"
                                                                                                             OneLiner =
                                                                                                                       "Approximately 15%-25% of people suffering of Chronic Hepatitis B die because of the complications of the disease, such as cirrhosis and liver cancer."
                                                                                                             Importance =
                                                                                                                         LifeSaving
                                                                                                             Description =
                                                                                                                          "Screening for hepatitis B should be performed with HBsAg tests approved by the US Food and Drug Administration, followed by a confirmatory test for initially reactive results."
                                                                                                             SequentialRelations =
                                                                                                                                  [{ ParentId =
                                                                                                                                               "SR.00003"
                                                                                                                                     RecommendationId =
                                                                                                                                                       "R.00049"
                                                                                                                                     Rank =
                                                                                                                                           2 };
                                                                                                                                   { ParentId =
                                                                                                                                               "SR.00003"
                                                                                                                                     RecommendationId =
                                                                                                                                                       "R.00014"
                                                                                                                                     Rank =
                                                                                                                                           1 }]
                                                                                                             RecommendationsList =
                                                                                                                                  [SimpleRecommendation
                                                                                                                                     { ID =
                                                                                                                                           "R.00049"
                                                                                                                                       Title =
                                                                                                                                              "Confirmatory Test"
                                                                                                                                       OneLiner =
                                                                                                                                                 "Approximately 15%-25% of people suffering of Chronic Hepatitis B die because of the complications of the disease, such as cirrhosis and liver cancer."
                                                                                                                                       Category =
                                                                                                                                                 Screening
                                                                                                                                       Importance =
                                                                                                                                                   LifeSaving
                                                                                                                                       Description =
                                                                                                                                                    "Hepatitis B is an infection of the liver caused by a virus that's spread through blood and body fluids. It is most prevalent in communities with origins in regions of the world where Hepatitis B is prevalent, or certain communities and settings at high risk. Some people with hepatitis B are sick for only a few weeks (known as “acute” infection), but for others, the disease progresses to a serious, lifelong illness known as chronic hepatitis B."
                                                                                                                                       Why =
                                                                                                                                            "This recommendation applies to asymptomatic, nonpregnant adolescents and adults at increased risk for HBV infection, including those who were vaccinated before being screened for HBV infection."
                                                                                                                                       What =
                                                                                                                                             "A confirmatory test for Hepatitis B should be performed if the initial HbsAg test had reactive results. Talk to your health-care provider to see what tests are available. More <a href="https://www.cdc.gov/hepatitis/hbv/bfaq.htm#bFAQf01" target="_blank">info</a>."
                                                                                                                                       ScreeningRisks =
                                                                                                                                                       "The treatment of Hepatits B has net benefits in reducing contagion, complications and mortality associated with the disease."
                                                                                                                                       ScreeningBenefits =
                                                                                                                                                          "Potential harms are associated with screening and the stigma of being investigated for Hepatitis B. The risks associated with the screening procedures are very low."
                                                                                                                                       Grade =
                                                                                                                                              GradeB
                                                                                                                                       Periodicity =
                                                                                                                                                    Nothing
                                                                                                                                       ICD =
                                                                                                                                            None };
                                                                                                                                   SimpleRecommendation
                                                                                                                                     { ID =
                                                                                                                                           "R.00014"
                                                                                                                                       Title =
                                                                                                                                              "HBsAg Test"
                                                                                                                                       OneLiner =
                                                                                                                                                 "Approximately 15%-25% of people suffering of Chronic Hepatitis B die because of the complications of the disease, such as cirrhosis and liver cancer."
                                                                                                                                       Category =
                                                                                                                                                 Screening
                                                                                                                                       Importance =
                                                                                                                                                   LifeSaving
                                                                                                                                       Description =
                                                                                                                                                    "Hepatitis B is an infection of the liver caused by a virus that's spread through blood and body fluids. It is most prevalent in communities with origins in regions of the world where Hepatitis B is prevalent, or certain communities and settings at high risk. Some people with hepatitis B are sick for only a few weeks (known as “acute” infection), but for others, the disease progresses to a serious, lifelong illness known as chronic hepatitis B."
                                                                                                                                       Why =
                                                                                                                                            "This recommendation applies to asymptomatic, nonpregnant adolescents and adults at increased risk for HBV infection, including those who were vaccinated before being screened for HBV infection."
                                                                                                                                       What =
                                                                                                                                             "Hepatitis B surface antigen (HbsAg) test, to be followed by a confirmatory test for initially reactive results. More <a href="https://www.cdc.gov/hepatitis/hbv/bfaq.htm#bFAQf01" target="_blank">info</a>."
                                                                                                                                       ScreeningRisks =
                                                                                                                                                       "The treatment of Hepatits B has net benefits in reducing contagion, complications and mortality associated with the disease."
                                                                                                                                       ScreeningBenefits =
                                                                                                                                                          "Potential harms are associated with screening and the stigma of being investigated for Hepatitis B. The risks associated with the screening procedures are very low."
                                                                                                                                       Grade =
                                                                                                                                              GradeB
                                                                                                                                       Periodicity =
                                                                                                                                                    Nothing
                                                                                                                                       ICD =
                                                                                                                                            None }] })
                                                                                                 No =
                                                                                                     Rejection
                                                                                                       NoGrade } } } } } } } }
                No = Rejection NoGrade } }