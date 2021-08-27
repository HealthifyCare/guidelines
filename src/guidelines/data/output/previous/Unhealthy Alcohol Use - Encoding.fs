Decision
  { LogicalRules = Singlet (Age (GreaterThan, Years 18M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (MedicalCondition (Other "Ever drink"))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            OR
                                                              (Singlet
                                                                 (MedicalCondition
                                                                    (ICD
                                                                       { Code =
                                                                               "F10.10"
                                                                         Description =
                                                                                      "Alcohol abuse, diagnosis" })),
                                                               Singlet
                                                                 (MedicalCondition
                                                                    (ICD
                                                                       { Code =
                                                                               "Z71.4"
                                                                         Description =
                                                                                      "Alcohol abuse counseling and surveillance" })))
                                              Branches =
                                                        { Yes =
                                                               Rejection NoGrade
                                                          No =
                                                              GuidelineProposal
                                                                (ComposedRecommendation
                                                                   { ID =
                                                                         "OR.00012"
                                                                     Title =
                                                                            "Unhealthy Alcohol Use"
                                                                     OneLiner =
                                                                               "Excessive alcohol use led to approximately 95,000 deaths and 2.8 million years of potential life lost (YPLL) each year in the United States from 2011 – 2015. <a href="https://www.cdc.gov/alcohol/fact-sheets/alcohol-use.htm" target="_blank"><i>CDC</i></a>."
                                                                     Importance =
                                                                                 WellBeing
                                                                     Description =
                                                                                  "Two screening methods with best accuracy for assessing unhealthy alcohol use in adults 18 years or older include the abbreviated Alcohol Use Disorders Identification Test-Consumption (AUDIT-C) and the NIAAA-recommended Single Alcohol Screening Question (SASQ)."
                                                                     Relation =
                                                                               OR
                                                                     RecommendationsList =
                                                                                          [SimpleRecommendation
                                                                                             { ID =
                                                                                                   "R.00062"
                                                                                               Title =
                                                                                                      "AUDIT-C"
                                                                                               OneLiner =
                                                                                                         "One of 10 deaths among adults aged 20
to 64 years can be attributed to excessive alcohol use."
                                                                                               Category =
                                                                                                         Screening
                                                                                               Importance =
                                                                                                           WellBeing
                                                                                               Description =
                                                                                                            "Reduction in alcohol use lowers your chance of developing disease like alcohol liver disease or cancer (breast, gastrointestinal, mouth, neck).
More than half of the alcohol leading deaths were due to acute events like motor vehicle collisions.
Unhealthy alcohol use is the third leading preventable cause of death. <br>Alcohol use during pregnancy can result in preterm birth and low birthweight. It is a major preventable cause of birth defects and developmental disabilities. <a href="https://www.cdc.gov/ncbddd/fasd/facts.html" target="_blank">Fetal alcohol spectrum disorders</a>, affects development of the fetal brain, endocrine sys-tem, gastrointestinal tract, heart, kidney, and liver."
                                                                                               Why =
                                                                                                    "The recommendation applies to adults 18 years or older, including pregnant women."
                                                                                               What =
                                                                                                     "The abbreviated Alcohol Use Disorders Identification Test-Consumption (AUDIT-C). The test has good sensitivity and specificity for detecting the full spectrum of unhealthy alcohol use across multiple populations. The AUDIT-C has 3 questions about frequency of alcohol use, typical amount of alcohol use, and occasions of heavy use, and takes 1 to 2 minutes to administer. The USAUDIT and USAUDIT-C are based on US standards."
                                                                                               ScreeningRisks =
                                                                                                               ""
                                                                                               ScreeningBenefits =
                                                                                                                  "Possible harms may include stigma, anxiety, labeling, discrimination, privacy concerns, and interference with the patient-clinician relationship."
                                                                                               Grade =
                                                                                                      GradeB
                                                                                               Periodicity =
                                                                                                            Nothing
                                                                                               ICD =
                                                                                                    None };
                                                                                           SimpleRecommendation
                                                                                             { ID =
                                                                                                   "R.00063"
                                                                                               Title =
                                                                                                      "SASQ"
                                                                                               OneLiner =
                                                                                                         "One of 10 deaths among adults aged 20
to 64 years can be attributed to excessive alcohol use."
                                                                                               Category =
                                                                                                         Screening
                                                                                               Importance =
                                                                                                           WellBeing
                                                                                               Description =
                                                                                                            "Reduction in alcohol use lowers your chance of developing disease like alcohol liver disease or cancer (breast, gastrointestinal, mouth, neck).
More than half of the alcohol leading deaths were due to acute events like motor vehicle collisions.
Unhealthy alcohol use is the third leading preventable cause of death. <br>Alcohol use during pregnancy can result in preterm birth and low birthweight. It is a major preventable cause of birth defects and developmental disabilities. <a href="https://www.cdc.gov/ncbddd/fasd/facts.html" target="_blank">Fetal alcohol spectrum disorders</a>, affects development of the fetal brain, endocrine sys-tem, gastrointestinal tract, heart, kidney, and liver."
                                                                                               Why =
                                                                                                    "The recommendation applies to adults 18 years or older, including pregnant women."
                                                                                               What =
                                                                                                     "The NIAAA-recommended Single Alcohol Screening Question (SASQ). The SASQ also has adequate sensitivity and specificity across the unhealthy alcohol use spectrum and requires less than 1 minute to administer, asking “How many times in the past year have you had 5 [for men] or 4 [for women and all adults older than 65 years] or more drinks in a day?”."
                                                                                               ScreeningRisks =
                                                                                                               ""
                                                                                               ScreeningBenefits =
                                                                                                                  "Possible harms may include stigma, anxiety, labeling, discrimination, privacy concerns, and interference with the patient-clinician relationship."
                                                                                               Grade =
                                                                                                      GradeB
                                                                                               Periodicity =
                                                                                                            Nothing
                                                                                               ICD =
                                                                                                    None }] }) } }
                                     No = Rejection NoGrade } }
                No = Rejection GradeI } }