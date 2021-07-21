Decision
  { LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 10M))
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
                                                             (AND
                                                                (Singlet
                                                                   (Sex Male),
                                                                 Singlet
                                                                   (MedicalCondition
                                                                      (Other
                                                                         "Man who has sex with men"))),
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
                                                                                    "Z65.1"
                                                                              Description =
                                                                                           "History of imprisonment and other incarceration" })),
                                                                    OR
                                                                      (Singlet
                                                                         (MedicalCondition
                                                                            (Other
                                                                               "Transactional sex")),
                                                                       AND
                                                                         (Singlet
                                                                            (Sex
                                                                               Male),
                                                                          Singlet
                                                                            (Age
                                                                               (LowerThanOrEqual,
                                                                                Years
                                                                                  29M)))))))
                                             Branches =
                                                       { Yes =
                                                              Decision
                                                                { LogicalRules =
                                                                                OR
                                                                                  (Singlet
                                                                                     (MedicalCondition
                                                                                        (Other
                                                                                           "Man who has sex with men")),
                                                                                   Singlet
                                                                                     (MedicalCondition
                                                                                        (ICD
                                                                                           { Code =
                                                                                                   "B20"
                                                                                             Description =
                                                                                                          "Human immunodeficiency virus (HIV) disease" })))
                                                                  Branches =
                                                                            { Yes =
                                                                                   GuidelineProposal
                                                                                     (SequentialRecommendation
                                                                                        { ID =
                                                                                              "SR.00001"
                                                                                          Title =
                                                                                                 "Syphilis"
                                                                                          OneLiner =
                                                                                                    "You should get tested regularly if you are pregnant, are a man who has sex with men, have HIV infection, and/or have partner(s) who have tested positive for syphilis. <a href="https://www.cdc.gov/std/syphilis/default.htm" target="_blank"><i>CDC</i></a>."
                                                                                          Importance =
                                                                                                      LifeSaving
                                                                                          Description =
                                                                                                       "There are numerous screening tests for syphilis. The most common is a combination of nontreponemal and treponemal antibody tests."
                                                                                          SequentialRelations =
                                                                                                               [{ ParentId =
                                                                                                                            "SR.00001"
                                                                                                                  RecommendationId =
                                                                                                                                    "OR.00003"
                                                                                                                  Rank =
                                                                                                                        1 };
                                                                                                                { ParentId =
                                                                                                                            "SR.00001"
                                                                                                                  RecommendationId =
                                                                                                                                    "OR.00004"
                                                                                                                  Rank =
                                                                                                                        2 }]
                                                                                          RecommendationsList =
                                                                                                               [ComposedRecommendation
                                                                                                                  { ID =
                                                                                                                        "OR.00004"
                                                                                                                    Title =
                                                                                                                           "Confirmatory Treponemal Test"
                                                                                                                    OneLiner =
                                                                                                                              "Syphilis can be cured with the right antibiotics. However, treatment will not undo any damage that the infection has already caused."
                                                                                                                    Importance =
                                                                                                                                LifeSaving
                                                                                                                    Description =
                                                                                                                                 "The confirmatory test can be either the Fluorescent Treponemal Antibody Absorption [FTA-ABS] test or the Treponema Pallidum Particle Agglutination [TP-PA] test."
                                                                                                                    Relation =
                                                                                                                              OR
                                                                                                                    RecommendationsList =
                                                                                                                                         [SimpleRecommendation
                                                                                                                                            { ID =
                                                                                                                                                  "R.00017"
                                                                                                                                              Title =
                                                                                                                                                     "FTA-ABS"
                                                                                                                                              OneLiner =
                                                                                                                                                        "During 2019, there were 129,813 reported new diagnoses of syphilis (all stages), compared to 37,968 new diagnoses of HIV infection in 2018. <a href="https://www.cdc.gov/std/syphilis/stdfact-syphilis-detailed.htm" target="_blank"><i>CDC</i></a>."
                                                                                                                                              Category =
                                                                                                                                                        Screening
                                                                                                                                              Importance =
                                                                                                                                                          LifeSaving
                                                                                                                                              Description =
                                                                                                                                                           "Syphilis is a sexually transmited infection which is treatable and may have serious complications. Left untreated, syphilis can progress to late-stage disease in approximately 15% of persons who are infected. 
Consequences of late-stage syphilis include development of inflammatory lesions throughout the body (eg, aortitis, gummatous lesions, and osteitis), which can lead to cardiovascular or organ dysfunction. Syphilis infection of the central nervous system (neurosyphilis) can occur at any stage of disease and can result in blindness, paresis, tabes dorsalis, and dementia. Syphilis infection also increases the risk for acquiring or transmitting HIV infection."
                                                                                                                                              Why =
                                                                                                                                                   "Men who have sex with men (MSM) and men and women living with HIV have the highest risk for syphilis infection. Other factors that are also associated with increased prevalence rates include a history of incarceration or commercial sex work, geography, race/ethnicity, and being a male younger than 29 years."
                                                                                                                                              What =
                                                                                                                                                    "Fluorescent Treponemal Antibody Absorption [FTA-ABS] test."
                                                                                                                                              ScreeningRisks =
                                                                                                                                                              "Diagnosis and effective treatment with antibiotics can prevent progression to late-stage disease, with small associated harms, providing an overall substantial health benefit."
                                                                                                                                              ScreeningBenefits =
                                                                                                                                                                 "Possible harms are due to the possibility of false-positive results, anxiety, labeling and social stigma associated with sexually transmited infections."
                                                                                                                                              Grade =
                                                                                                                                                     GradeA
                                                                                                                                              Periodicity =
                                                                                                                                                           EveryXMonths
                                                                                                                                                             3
                                                                                                                                              ICD =
                                                                                                                                                   None };
                                                                                                                                          SimpleRecommendation
                                                                                                                                            { ID =
                                                                                                                                                  "R.00018"
                                                                                                                                              Title =
                                                                                                                                                     "TP-PA"
                                                                                                                                              OneLiner =
                                                                                                                                                        "During 2019, there were 129,813 reported new diagnoses of syphilis (all stages), compared to 37,968 new diagnoses of HIV infection in 2018. <a href="https://www.cdc.gov/std/syphilis/stdfact-syphilis-detailed.htm" target="_blank"><i>CDC</i></a>."
                                                                                                                                              Category =
                                                                                                                                                        Screening
                                                                                                                                              Importance =
                                                                                                                                                          LifeSaving
                                                                                                                                              Description =
                                                                                                                                                           "Syphilis is a sexually transmited infection which is treatable and may have serious complications. Left untreated, syphilis can progress to late-stage disease in approximately 15% of persons who are infected. 
Consequences of late-stage syphilis include development of inflammatory lesions throughout the body (eg, aortitis, gummatous lesions, and osteitis), which can lead to cardiovascular or organ dysfunction. Syphilis infection of the central nervous system (neurosyphilis) can occur at any stage of disease and can result in blindness, paresis, tabes dorsalis, and dementia. Syphilis infection also increases the risk for acquiring or transmitting HIV infection."
                                                                                                                                              Why =
                                                                                                                                                   "Men who have sex with men (MSM) and men and women living with HIV have the highest risk for syphilis infection. Other factors that are also associated with increased prevalence rates include a history of incarceration or commercial sex work, geography, race/ethnicity, and being a male younger than 29 years."
                                                                                                                                              What =
                                                                                                                                                    "Treponema Pallidum Particle Agglutination [TP-PA] test."
                                                                                                                                              ScreeningRisks =
                                                                                                                                                              "Diagnosis and effective treatment with antibiotics can prevent progression to late-stage disease, with small associated harms, providing an overall substantial health benefit."
                                                                                                                                              ScreeningBenefits =
                                                                                                                                                                 "Possible harms are due to the possibility of false-positive results, anxiety, labeling and social stigma associated with sexually transmited infections."
                                                                                                                                              Grade =
                                                                                                                                                     GradeA
                                                                                                                                              Periodicity =
                                                                                                                                                           EveryXMonths
                                                                                                                                                             3
                                                                                                                                              ICD =
                                                                                                                                                   None }] };
                                                                                                                ComposedRecommendation
                                                                                                                  { ID =
                                                                                                                        "OR.00003"
                                                                                                                    Title =
                                                                                                                           "Initial Nontreponemal Test"
                                                                                                                    OneLiner =
                                                                                                                              "Syphilis can be cured with the right antibiotics. However, treatment will not undo any damage that the infection has already caused."
                                                                                                                    Importance =
                                                                                                                                LifeSaving
                                                                                                                    Description =
                                                                                                                                 "The initial test can be either the Venereal Disease Research Laboratory [VDRL] test or the Rapid Plasma Reagin [RPR] test."
                                                                                                                    Relation =
                                                                                                                              OR
                                                                                                                    RecommendationsList =
                                                                                                                                         [SimpleRecommendation
                                                                                                                                            { ID =
                                                                                                                                                  "R.00060"
                                                                                                                                              Title =
                                                                                                                                                     "VDRL"
                                                                                                                                              OneLiner =
                                                                                                                                                        "During 2019, there were 129,813 reported new diagnoses of syphilis (all stages), compared to 37,968 new diagnoses of HIV infection in 2018. <a href="https://www.cdc.gov/std/syphilis/stdfact-syphilis-detailed.htm" target="_blank"><i>CDC</i></a>."
                                                                                                                                              Category =
                                                                                                                                                        Screening
                                                                                                                                              Importance =
                                                                                                                                                          LifeSaving
                                                                                                                                              Description =
                                                                                                                                                           "Syphilis is a sexually transmited infection which is treatable and may have serious complications. Left untreated, syphilis can progress to late-stage disease in approximately 15% of persons who are infected. 
Consequences of late-stage syphilis include development of inflammatory lesions throughout the body (eg, aortitis, gummatous lesions, and osteitis), which can lead to cardiovascular or organ dysfunction. Syphilis infection of the central nervous system (neurosyphilis) can occur at any stage of disease and can result in blindness, paresis, tabes dorsalis, and dementia. Syphilis infection also increases the risk for acquiring or transmitting HIV infection."
                                                                                                                                              Why =
                                                                                                                                                   "Men who have sex with men (MSM) and men and women living with HIV have the highest risk for syphilis infection. Other factors that are also associated with increased prevalence rates include a history of incarceration or commercial sex work, geography, race/ethnicity, and being a male younger than 29 years."
                                                                                                                                              What =
                                                                                                                                                    "Venereal Disease Research Laboratory [VDRL] test."
                                                                                                                                              ScreeningRisks =
                                                                                                                                                              "Diagnosis and effective treatment with antibiotics can prevent progression to late-stage disease, with small associated harms, providing an overall substantial health benefit."
                                                                                                                                              ScreeningBenefits =
                                                                                                                                                                 "Possible harms are due to the possibility of false-positive results, anxiety, labeling and social stigma associated with sexually transmited infections."
                                                                                                                                              Grade =
                                                                                                                                                     GradeA
                                                                                                                                              Periodicity =
                                                                                                                                                           EveryXMonths
                                                                                                                                                             3
                                                                                                                                              ICD =
                                                                                                                                                   None };
                                                                                                                                          SimpleRecommendation
                                                                                                                                            { ID =
                                                                                                                                                  "R.00061"
                                                                                                                                              Title =
                                                                                                                                                     "RPR"
                                                                                                                                              OneLiner =
                                                                                                                                                        "During 2019, there were 129,813 reported new diagnoses of syphilis (all stages), compared to 37,968 new diagnoses of HIV infection in 2018. <a href="https://www.cdc.gov/std/syphilis/stdfact-syphilis-detailed.htm" target="_blank"><i>CDC</i></a>."
                                                                                                                                              Category =
                                                                                                                                                        Screening
                                                                                                                                              Importance =
                                                                                                                                                          LifeSaving
                                                                                                                                              Description =
                                                                                                                                                           "Syphilis is a sexually transmited infection which is treatable and may have serious complications. Left untreated, syphilis can progress to late-stage disease in approximately 15% of persons who are infected. 
Consequences of late-stage syphilis include development of inflammatory lesions throughout the body (eg, aortitis, gummatous lesions, and osteitis), which can lead to cardiovascular or organ dysfunction. Syphilis infection of the central nervous system (neurosyphilis) can occur at any stage of disease and can result in blindness, paresis, tabes dorsalis, and dementia. Syphilis infection also increases the risk for acquiring or transmitting HIV infection."
                                                                                                                                              Why =
                                                                                                                                                   "Men who have sex with men (MSM) and men and women living with HIV have the highest risk for syphilis infection. Other factors that are also associated with increased prevalence rates include a history of incarceration or commercial sex work, geography, race/ethnicity, and being a male younger than 29 years."
                                                                                                                                              What =
                                                                                                                                                    "Rapid Plasma Reagin [RPR] test."
                                                                                                                                              ScreeningRisks =
                                                                                                                                                              "Diagnosis and effective treatment with antibiotics can prevent progression to late-stage disease, with small associated harms, providing an overall substantial health benefit."
                                                                                                                                              ScreeningBenefits =
                                                                                                                                                                 "Possible harms are due to the possibility of false-positive results, anxiety, labeling and social stigma associated with sexually transmited infections."
                                                                                                                                              Grade =
                                                                                                                                                     GradeA
                                                                                                                                              Periodicity =
                                                                                                                                                           EveryXMonths
                                                                                                                                                             3
                                                                                                                                              ICD =
                                                                                                                                                   None }] }] })
                                                                              No =
                                                                                  GuidelineProposal
                                                                                    (SequentialRecommendation
                                                                                       { ID =
                                                                                             "SR.00002"
                                                                                         Title =
                                                                                                "Syphilis"
                                                                                         OneLiner =
                                                                                                   "You should get tested regularly if you are pregnant, are a man who has sex with men, have HIV infection, and/or have partner(s) who have tested positive for syphilis. <a href="https://www.cdc.gov/std/syphilis/default.htm" target="_blank"><i>CDC</i></a>."
                                                                                         Importance =
                                                                                                     LifeSaving
                                                                                         Description =
                                                                                                      "There are numerous screening tests for syphilis. The most common is a combination of nontreponemal and treponemal antibody tests."
                                                                                         SequentialRelations =
                                                                                                              [{ ParentId =
                                                                                                                           "SR.00002"
                                                                                                                 RecommendationId =
                                                                                                                                   "OR.00003"
                                                                                                                 Rank =
                                                                                                                       1 };
                                                                                                               { ParentId =
                                                                                                                           "SR.00002"
                                                                                                                 RecommendationId =
                                                                                                                                   "OR.00004"
                                                                                                                 Rank =
                                                                                                                       2 }]
                                                                                         RecommendationsList =
                                                                                                              [ComposedRecommendation
                                                                                                                 { ID =
                                                                                                                       "OR.00004"
                                                                                                                   Title =
                                                                                                                          "Confirmatory Treponemal Test"
                                                                                                                   OneLiner =
                                                                                                                             "Syphilis can be cured with the right antibiotics. However, treatment will not undo any damage that the infection has already caused."
                                                                                                                   Importance =
                                                                                                                               LifeSaving
                                                                                                                   Description =
                                                                                                                                "The confirmatory test can be either the Fluorescent Treponemal Antibody Absorption [FTA-ABS] test or the Treponema Pallidum Particle Agglutination [TP-PA] test."
                                                                                                                   Relation =
                                                                                                                             OR
                                                                                                                   RecommendationsList =
                                                                                                                                        [SimpleRecommendation
                                                                                                                                           { ID =
                                                                                                                                                 "R.00017"
                                                                                                                                             Title =
                                                                                                                                                    "FTA-ABS"
                                                                                                                                             OneLiner =
                                                                                                                                                       "During 2019, there were 129,813 reported new diagnoses of syphilis (all stages), compared to 37,968 new diagnoses of HIV infection in 2018. <a href="https://www.cdc.gov/std/syphilis/stdfact-syphilis-detailed.htm" target="_blank"><i>CDC</i></a>."
                                                                                                                                             Category =
                                                                                                                                                       Screening
                                                                                                                                             Importance =
                                                                                                                                                         LifeSaving
                                                                                                                                             Description =
                                                                                                                                                          "Syphilis is a sexually transmited infection which is treatable and may have serious complications. Left untreated, syphilis can progress to late-stage disease in approximately 15% of persons who are infected. 
Consequences of late-stage syphilis include development of inflammatory lesions throughout the body (eg, aortitis, gummatous lesions, and osteitis), which can lead to cardiovascular or organ dysfunction. Syphilis infection of the central nervous system (neurosyphilis) can occur at any stage of disease and can result in blindness, paresis, tabes dorsalis, and dementia. Syphilis infection also increases the risk for acquiring or transmitting HIV infection."
                                                                                                                                             Why =
                                                                                                                                                  "Men who have sex with men (MSM) and men and women living with HIV have the highest risk for syphilis infection. Other factors that are also associated with increased prevalence rates include a history of incarceration or commercial sex work, geography, race/ethnicity, and being a male younger than 29 years."
                                                                                                                                             What =
                                                                                                                                                   "Fluorescent Treponemal Antibody Absorption [FTA-ABS] test."
                                                                                                                                             ScreeningRisks =
                                                                                                                                                             "Diagnosis and effective treatment with antibiotics can prevent progression to late-stage disease, with small associated harms, providing an overall substantial health benefit."
                                                                                                                                             ScreeningBenefits =
                                                                                                                                                                "Possible harms are due to the possibility of false-positive results, anxiety, labeling and social stigma associated with sexually transmited infections."
                                                                                                                                             Grade =
                                                                                                                                                    GradeA
                                                                                                                                             Periodicity =
                                                                                                                                                          EveryXYears
                                                                                                                                                            1
                                                                                                                                             ICD =
                                                                                                                                                  None };
                                                                                                                                         SimpleRecommendation
                                                                                                                                           { ID =
                                                                                                                                                 "R.00018"
                                                                                                                                             Title =
                                                                                                                                                    "TP-PA"
                                                                                                                                             OneLiner =
                                                                                                                                                       "During 2019, there were 129,813 reported new diagnoses of syphilis (all stages), compared to 37,968 new diagnoses of HIV infection in 2018. <a href="https://www.cdc.gov/std/syphilis/stdfact-syphilis-detailed.htm" target="_blank"><i>CDC</i></a>."
                                                                                                                                             Category =
                                                                                                                                                       Screening
                                                                                                                                             Importance =
                                                                                                                                                         LifeSaving
                                                                                                                                             Description =
                                                                                                                                                          "Syphilis is a sexually transmited infection which is treatable and may have serious complications. Left untreated, syphilis can progress to late-stage disease in approximately 15% of persons who are infected. 
Consequences of late-stage syphilis include development of inflammatory lesions throughout the body (eg, aortitis, gummatous lesions, and osteitis), which can lead to cardiovascular or organ dysfunction. Syphilis infection of the central nervous system (neurosyphilis) can occur at any stage of disease and can result in blindness, paresis, tabes dorsalis, and dementia. Syphilis infection also increases the risk for acquiring or transmitting HIV infection."
                                                                                                                                             Why =
                                                                                                                                                  "Men who have sex with men (MSM) and men and women living with HIV have the highest risk for syphilis infection. Other factors that are also associated with increased prevalence rates include a history of incarceration or commercial sex work, geography, race/ethnicity, and being a male younger than 29 years."
                                                                                                                                             What =
                                                                                                                                                   "Treponema Pallidum Particle Agglutination [TP-PA] test."
                                                                                                                                             ScreeningRisks =
                                                                                                                                                             "Diagnosis and effective treatment with antibiotics can prevent progression to late-stage disease, with small associated harms, providing an overall substantial health benefit."
                                                                                                                                             ScreeningBenefits =
                                                                                                                                                                "Possible harms are due to the possibility of false-positive results, anxiety, labeling and social stigma associated with sexually transmited infections."
                                                                                                                                             Grade =
                                                                                                                                                    GradeA
                                                                                                                                             Periodicity =
                                                                                                                                                          EveryXYears
                                                                                                                                                            1
                                                                                                                                             ICD =
                                                                                                                                                  None }] };
                                                                                                               ComposedRecommendation
                                                                                                                 { ID =
                                                                                                                       "OR.00003"
                                                                                                                   Title =
                                                                                                                          "Initial Nontreponemal Test"
                                                                                                                   OneLiner =
                                                                                                                             "Syphilis can be cured with the right antibiotics. However, treatment will not undo any damage that the infection has already caused."
                                                                                                                   Importance =
                                                                                                                               LifeSaving
                                                                                                                   Description =
                                                                                                                                "The initial test can be either the Venereal Disease Research Laboratory [VDRL] test or the Rapid Plasma Reagin [RPR] test."
                                                                                                                   Relation =
                                                                                                                             OR
                                                                                                                   RecommendationsList =
                                                                                                                                        [SimpleRecommendation
                                                                                                                                           { ID =
                                                                                                                                                 "R.00060"
                                                                                                                                             Title =
                                                                                                                                                    "VDRL"
                                                                                                                                             OneLiner =
                                                                                                                                                       "During 2019, there were 129,813 reported new diagnoses of syphilis (all stages), compared to 37,968 new diagnoses of HIV infection in 2018. <a href="https://www.cdc.gov/std/syphilis/stdfact-syphilis-detailed.htm" target="_blank"><i>CDC</i></a>."
                                                                                                                                             Category =
                                                                                                                                                       Screening
                                                                                                                                             Importance =
                                                                                                                                                         LifeSaving
                                                                                                                                             Description =
                                                                                                                                                          "Syphilis is a sexually transmited infection which is treatable and may have serious complications. Left untreated, syphilis can progress to late-stage disease in approximately 15% of persons who are infected. 
Consequences of late-stage syphilis include development of inflammatory lesions throughout the body (eg, aortitis, gummatous lesions, and osteitis), which can lead to cardiovascular or organ dysfunction. Syphilis infection of the central nervous system (neurosyphilis) can occur at any stage of disease and can result in blindness, paresis, tabes dorsalis, and dementia. Syphilis infection also increases the risk for acquiring or transmitting HIV infection."
                                                                                                                                             Why =
                                                                                                                                                  "Men who have sex with men (MSM) and men and women living with HIV have the highest risk for syphilis infection. Other factors that are also associated with increased prevalence rates include a history of incarceration or commercial sex work, geography, race/ethnicity, and being a male younger than 29 years."
                                                                                                                                             What =
                                                                                                                                                   "Venereal Disease Research Laboratory [VDRL] test."
                                                                                                                                             ScreeningRisks =
                                                                                                                                                             "Diagnosis and effective treatment with antibiotics can prevent progression to late-stage disease, with small associated harms, providing an overall substantial health benefit."
                                                                                                                                             ScreeningBenefits =
                                                                                                                                                                "Possible harms are due to the possibility of false-positive results, anxiety, labeling and social stigma associated with sexually transmited infections."
                                                                                                                                             Grade =
                                                                                                                                                    GradeA
                                                                                                                                             Periodicity =
                                                                                                                                                          EveryXYears
                                                                                                                                                            1
                                                                                                                                             ICD =
                                                                                                                                                  None };
                                                                                                                                         SimpleRecommendation
                                                                                                                                           { ID =
                                                                                                                                                 "R.00061"
                                                                                                                                             Title =
                                                                                                                                                    "RPR"
                                                                                                                                             OneLiner =
                                                                                                                                                       "During 2019, there were 129,813 reported new diagnoses of syphilis (all stages), compared to 37,968 new diagnoses of HIV infection in 2018. <a href="https://www.cdc.gov/std/syphilis/stdfact-syphilis-detailed.htm" target="_blank"><i>CDC</i></a>."
                                                                                                                                             Category =
                                                                                                                                                       Screening
                                                                                                                                             Importance =
                                                                                                                                                         LifeSaving
                                                                                                                                             Description =
                                                                                                                                                          "Syphilis is a sexually transmited infection which is treatable and may have serious complications. Left untreated, syphilis can progress to late-stage disease in approximately 15% of persons who are infected. 
Consequences of late-stage syphilis include development of inflammatory lesions throughout the body (eg, aortitis, gummatous lesions, and osteitis), which can lead to cardiovascular or organ dysfunction. Syphilis infection of the central nervous system (neurosyphilis) can occur at any stage of disease and can result in blindness, paresis, tabes dorsalis, and dementia. Syphilis infection also increases the risk for acquiring or transmitting HIV infection."
                                                                                                                                             Why =
                                                                                                                                                  "Men who have sex with men (MSM) and men and women living with HIV have the highest risk for syphilis infection. Other factors that are also associated with increased prevalence rates include a history of incarceration or commercial sex work, geography, race/ethnicity, and being a male younger than 29 years."
                                                                                                                                             What =
                                                                                                                                                   "Rapid Plasma Reagin [RPR] test."
                                                                                                                                             ScreeningRisks =
                                                                                                                                                             "Diagnosis and effective treatment with antibiotics can prevent progression to late-stage disease, with small associated harms, providing an overall substantial health benefit."
                                                                                                                                             ScreeningBenefits =
                                                                                                                                                                "Possible harms are due to the possibility of false-positive results, anxiety, labeling and social stigma associated with sexually transmited infections."
                                                                                                                                             Grade =
                                                                                                                                                    GradeA
                                                                                                                                             Periodicity =
                                                                                                                                                          EveryXYears
                                                                                                                                                            1
                                                                                                                                             ICD =
                                                                                                                                                  None }] }] }) } }
                                                         No = Rejection NoGrade } } } }
                No = Rejection NoGrade } }