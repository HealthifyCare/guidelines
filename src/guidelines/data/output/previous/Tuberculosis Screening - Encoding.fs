Decision
  { LogicalRules =
                  AND
                    (Singlet (Age (GreaterThanOrEqual, Years 18M)),
                     Not
                       (Singlet
                          (MedicalCondition (Other "Symptoms of tuberculosis"))))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (MedicalCondition
                                            (Other
                                               "Born in country with increased TB prevalence or has lived in country with increased TB prevalence"))
                         Branches =
                                   { Yes =
                                          GuidelineProposal
                                            (ComposedRecommendation
                                               { ID = "OR.00011"
                                                 Title = "Tuberculosis"
                                                 OneLiner =
                                                           "Up to 13 million people are estimated to live with latent TB infection in the United States. <a href="https://www.cdc.gov/tb/statistics/default.htm" target="_blank"><i>CDC</i></a>."
                                                 Importance = LifeSaving
                                                 Description =
                                                              "Screening tests include the Mantoux tuberculin skin test (TST) and interferon-gamma release assays (IGRA). Both are moderately sensitive and highly specific for the detection of tuberculosis."
                                                 Relation = OR
                                                 RecommendationsList =
                                                                      [SimpleRecommendation
                                                                         { ID =
                                                                               "R.00030"
                                                                           Title =
                                                                                  "TST"
                                                                           OneLiner =
                                                                                     "The number of tuberculosis reported cases in the US in 2019 was 8,916, a rate of 2.7 per 100,000 persons. <a href="https://www.cdc.gov/tb/statistics/default.htm" target="_blank"><i>CDC</i></a>."
                                                                           Category =
                                                                                     Screening
                                                                           Importance =
                                                                                       LifeSaving
                                                                           Description =
                                                                                        "Tuberculosis (TB) is a bacterial infection spread through inhaling tiny droplets from the coughs or sneezes of an infected person.
It mainly affects the lungs, but it can affect any part of the body, including the tummy (abdomen), glands, bones and nervous system.
TB is a potentially serious condition, but it can be cured if it's treated with the right antibiotics."
                                                                           Why =
                                                                                "This recommendation applies to adults 18 years and older at increased risk for tuberculosis, who do not have symptoms of tuberculosis. Persons with increased risk for tuberculosis include persons who were born in, or are former residents of, countries with increased tuberculosis prevalence and persons who live in, or have livedin, high-riskcongregate settings (eg,homeless sheltersandcorrectional facilities)."
                                                                           What =
                                                                                 "Mantoux tuberculin skin test (TST) is a screening method which requires intradermal placement of purified protein derivative and interpretation of response 48 to 72 hours later. This is done by injecting a small volume of tuberculin protein suspension under the skin of the forearm. The skin test reaction is measured in millimeters of the induration (a palpable, raised, hardened area or swelling). Requires 2 medical appointments, for the instillation of the protein and for the reading. May be positive in cases of people who have been vaccinated for tuberculosis even if they do not have the active or latent infection."
                                                                           ScreeningRisks =
                                                                                           "The screening has net benefits for preventing progression of latent Tuberculosis to active disease and the complications associated with it."
                                                                           ScreeningBenefits =
                                                                                              "The potential harms of screening are low and include the stigma associated with screening for Tuberculosis, or treatment of false positives."
                                                                           Grade =
                                                                                  GradeB
                                                                           Periodicity =
                                                                                        Nothing
                                                                           ICD =
                                                                                None };
                                                                       SimpleRecommendation
                                                                         { ID =
                                                                               "R.00031"
                                                                           Title =
                                                                                  "IGRA"
                                                                           OneLiner =
                                                                                     "The number of tuberculosis reported cases in the US in 2019 was 8,916, a rate of 2.7 per 100,000 persons. <a href="https://www.cdc.gov/tb/statistics/default.htm" target="_blank"><i>CDC</i></a>."
                                                                           Category =
                                                                                     Screening
                                                                           Importance =
                                                                                       LifeSaving
                                                                           Description =
                                                                                        "Tuberculosis (TB) is a bacterial infection spread through inhaling tiny droplets from the coughs or sneezes of an infected person.
It mainly affects the lungs, but it can affect any part of the body, including the tummy (abdomen), glands, bones and nervous system.
TB is a potentially serious condition, but it can be cured if it's treated with the right antibiotics."
                                                                           Why =
                                                                                "This recommendation applies to adults 18 years and older at increased risk for tuberculosis, who do not have symptoms of tuberculosis. Persons with increased risk for tuberculosis include persons who were born in, or are former residents of, countries with increased tuberculosis prevalence and persons who live in, or have livedin, high-riskcongregate settings (eg,homeless sheltersandcorrectional facilities)."
                                                                           What =
                                                                                 "Interferon-gamma release assays (IGRA) require a single venous bloodsample and laboratory processing within 8 to 30hours after collection. Is preferrably used in cases of people who have been vaccinated against tuberculosis to screen for latent disease. Requires only one medical appointment."
                                                                           ScreeningRisks =
                                                                                           "The screening has net benefits for preventing progression of latent Tuberculosis to active disease and the complications associated with it."
                                                                           ScreeningBenefits =
                                                                                              "The potential harms of screening are low and include the stigma associated with screening for Tuberculosis, or treatment of false positives."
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
                                                                   "Has lived in high risk TB congregate settings"))
                                             Branches =
                                                       { Yes =
                                                              GuidelineProposal
                                                                (ComposedRecommendation
                                                                   { ID =
                                                                         "OR.00011"
                                                                     Title =
                                                                            "Tuberculosis"
                                                                     OneLiner =
                                                                               "Up to 13 million people are estimated to live with latent TB infection in the United States. <a href="https://www.cdc.gov/tb/statistics/default.htm" target="_blank"><i>CDC</i></a>."
                                                                     Importance =
                                                                                 LifeSaving
                                                                     Description =
                                                                                  "Screening tests include the Mantoux tuberculin skin test (TST) and interferon-gamma release assays (IGRA). Both are moderately sensitive and highly specific for the detection of tuberculosis."
                                                                     Relation =
                                                                               OR
                                                                     RecommendationsList =
                                                                                          [SimpleRecommendation
                                                                                             { ID =
                                                                                                   "R.00030"
                                                                                               Title =
                                                                                                      "TST"
                                                                                               OneLiner =
                                                                                                         "The number of tuberculosis reported cases in the US in 2019 was 8,916, a rate of 2.7 per 100,000 persons. <a href="https://www.cdc.gov/tb/statistics/default.htm" target="_blank"><i>CDC</i></a>."
                                                                                               Category =
                                                                                                         Screening
                                                                                               Importance =
                                                                                                           LifeSaving
                                                                                               Description =
                                                                                                            "Tuberculosis (TB) is a bacterial infection spread through inhaling tiny droplets from the coughs or sneezes of an infected person.
It mainly affects the lungs, but it can affect any part of the body, including the tummy (abdomen), glands, bones and nervous system.
TB is a potentially serious condition, but it can be cured if it's treated with the right antibiotics."
                                                                                               Why =
                                                                                                    "This recommendation applies to adults 18 years and older at increased risk for tuberculosis, who do not have symptoms of tuberculosis. Persons with increased risk for tuberculosis include persons who were born in, or are former residents of, countries with increased tuberculosis prevalence and persons who live in, or have livedin, high-riskcongregate settings (eg,homeless sheltersandcorrectional facilities)."
                                                                                               What =
                                                                                                     "Mantoux tuberculin skin test (TST) is a screening method which requires intradermal placement of purified protein derivative and interpretation of response 48 to 72 hours later. This is done by injecting a small volume of tuberculin protein suspension under the skin of the forearm. The skin test reaction is measured in millimeters of the induration (a palpable, raised, hardened area or swelling). Requires 2 medical appointments, for the instillation of the protein and for the reading. May be positive in cases of people who have been vaccinated for tuberculosis even if they do not have the active or latent infection."
                                                                                               ScreeningRisks =
                                                                                                               "The screening has net benefits for preventing progression of latent Tuberculosis to active disease and the complications associated with it."
                                                                                               ScreeningBenefits =
                                                                                                                  "The potential harms of screening are low and include the stigma associated with screening for Tuberculosis, or treatment of false positives."
                                                                                               Grade =
                                                                                                      GradeB
                                                                                               Periodicity =
                                                                                                            Nothing
                                                                                               ICD =
                                                                                                    None };
                                                                                           SimpleRecommendation
                                                                                             { ID =
                                                                                                   "R.00031"
                                                                                               Title =
                                                                                                      "IGRA"
                                                                                               OneLiner =
                                                                                                         "The number of tuberculosis reported cases in the US in 2019 was 8,916, a rate of 2.7 per 100,000 persons. <a href="https://www.cdc.gov/tb/statistics/default.htm" target="_blank"><i>CDC</i></a>."
                                                                                               Category =
                                                                                                         Screening
                                                                                               Importance =
                                                                                                           LifeSaving
                                                                                               Description =
                                                                                                            "Tuberculosis (TB) is a bacterial infection spread through inhaling tiny droplets from the coughs or sneezes of an infected person.
It mainly affects the lungs, but it can affect any part of the body, including the tummy (abdomen), glands, bones and nervous system.
TB is a potentially serious condition, but it can be cured if it's treated with the right antibiotics."
                                                                                               Why =
                                                                                                    "This recommendation applies to adults 18 years and older at increased risk for tuberculosis, who do not have symptoms of tuberculosis. Persons with increased risk for tuberculosis include persons who were born in, or are former residents of, countries with increased tuberculosis prevalence and persons who live in, or have livedin, high-riskcongregate settings (eg,homeless sheltersandcorrectional facilities)."
                                                                                               What =
                                                                                                     "Interferon-gamma release assays (IGRA) require a single venous bloodsample and laboratory processing within 8 to 30hours after collection. Is preferrably used in cases of people who have been vaccinated against tuberculosis to screen for latent disease. Requires only one medical appointment."
                                                                                               ScreeningRisks =
                                                                                                               "The screening has net benefits for preventing progression of latent Tuberculosis to active disease and the complications associated with it."
                                                                                               ScreeningBenefits =
                                                                                                                  "The potential harms of screening are low and include the stigma associated with screening for Tuberculosis, or treatment of false positives."
                                                                                               Grade =
                                                                                                      GradeB
                                                                                               Periodicity =
                                                                                                            Nothing
                                                                                               ICD =
                                                                                                    None }] })
                                                         No = Rejection NoGrade } } } }
                No = Rejection NoGrade } }