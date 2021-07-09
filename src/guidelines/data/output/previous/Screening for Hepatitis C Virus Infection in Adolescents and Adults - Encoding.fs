Decision
  { LogicalRules =
                  AND
                    (Singlet (Age (GreaterThanOrEqual, Years 18M)),
                     Singlet (Age (LowerThanOrEqual, Years 79M)))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       OR
                                         (Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "K76.9"
                                                    Description =
                                                                 "Liver disease, unspecified" })),
                                          Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "R94.5"
                                                    Description =
                                                                 "Abnormal results of liver function studies" })))
                         Branches =
                                   { Yes = Rejection NoGrade
                                     No =
                                         Decision
                                           { LogicalRules =
                                                           Singlet
                                                             (MedicalCondition
                                                                (ICD
                                                                   { Code =
                                                                           "F19.10"
                                                                     Description =
                                                                                  "Injection drug user" }))
                                             Branches =
                                                       { Yes =
                                                              GuidelineProposal
                                                                (SimpleRecommendation
                                                                   { ID =
                                                                         "Z11.59"
                                                                     Title =
                                                                            "Hepatitis C"
                                                                     OneLiner =
                                                                               "An estimated 2.4 million people in the United States were living with hepatitis C during 2013–2016. <a href="https://www.cdc.gov/hepatitis/hcv/hcvfaq.htm#section1" target="_blank"><i>CDC</i></a>."
                                                                     Category =
                                                                               Screening
                                                                     Importance =
                                                                                 LifeSaving
                                                                     Description =
                                                                                  "Hepatitis C is a virus that can infect the liver.
For some people, hepatitis C is a short-term illness, but for more than half of people who become infected with the hepatitis C virus, it becomes a long-term, chronic infection. Chronic hepatitis C can result in serious, even life-threatening health problems like cirrhosis and liver cancer. People with chronic hepatitis C can often have no symptoms and don’t feel sick. When symptoms appear, they often are a sign of advanced liver disease. There is no vaccine for hepatitis C. The best way to prevent hepatitis C is by avoiding behaviors that can spread the disease, especially injecting drugs. <a href="https://www.cdc.gov/hepatitis/hcv/" target="_blank"><i>CDC</i></a>."
                                                                     Why =
                                                                          "The recommendation applies to all asymptomatic adults (including pregnant persons) aged 18 to 79 years without known liver disease. The most important risk factor for hepatitis C infection is past or current injection drug use."
                                                                     What =
                                                                           "Screening with anti-hepatitis C antibody testing followed by polymerase chain reaction testing for hepatitis C RNA is accurate for identifying patients with chronic hepatitis C infection. Currently, diagnostic evaluations are often performed with various noninvasive tests that have lower risk for harm than liver biopsy for diagnosing fibrosis stage or cirrhosis in persons who screen positive."
                                                                     ScreeningRisks =
                                                                                     "Getting tested for hepatitis C is important, because treatments can cure most people with hepatitis C in 8 to 12 weeks. <a href="https://www.cdc.gov/hepatitis/hcv/" target="_blank"><i>CDC</i></a>."
                                                                     ScreeningBenefits =
                                                                                        "Potential harms of screening include anxiety, patient labeling, and feelings of stigmatization."
                                                                     Grade =
                                                                            GradeB
                                                                     Periodicity =
                                                                                  Repeated
                                                                                    "Persons with continued risk for hepatitis c infection should screen periodically. agree on a schedule with your care provider."
                                                                     ICD =
                                                                          Some
                                                                            { Code =
                                                                                    "Z11.59"
                                                                              Description =
                                                                                           "Encounter for screening for other viral diseases" } })
                                                         No =
                                                             GuidelineProposal
                                                               (SimpleRecommendation
                                                                  { ID =
                                                                        "Z11.59"
                                                                    Title =
                                                                           "Hepatitis C"
                                                                    OneLiner =
                                                                              "An estimated 2.4 million people in the United States were living with hepatitis C during 2013–2016. <a href="https://www.cdc.gov/hepatitis/hcv/hcvfaq.htm#section1" target="_blank"><i>CDC</i></a>."
                                                                    Category =
                                                                              Screening
                                                                    Importance =
                                                                                LifeSaving
                                                                    Description =
                                                                                 "Hepatitis C is a virus that can infect the liver.
For some people, hepatitis C is a short-term illness, but for more than half of people who become infected with the hepatitis C virus, it becomes a long-term, chronic infection. Chronic hepatitis C can result in serious, even life-threatening health problems like cirrhosis and liver cancer. People with chronic hepatitis C can often have no symptoms and don’t feel sick. When symptoms appear, they often are a sign of advanced liver disease. There is no vaccine for hepatitis C. The best way to prevent hepatitis C is by avoiding behaviors that can spread the disease, especially injecting drugs. <a href="https://www.cdc.gov/hepatitis/hcv/" target="_blank"><i>CDC</i></a>."
                                                                    Why =
                                                                         "The recommendation applies to all asymptomatic adults (including pregnant persons) aged 18 to 79 years without known liver disease. The most important risk factor for hepatitis C infection is past or current injection drug use."
                                                                    What =
                                                                          "Screening with anti-hepatitis C antibody testing followed by polymerase chain reaction testing for hepatitis C RNA is accurate for identifying patients with chronic hepatitis C infection. Currently, diagnostic evaluations are often performed with various noninvasive tests that have lower risk for harm than liver biopsy for diagnosing fibrosis stage or cirrhosis in persons who screen positive."
                                                                    ScreeningRisks =
                                                                                    "Getting tested for hepatitis C is important, because treatments can cure most people with hepatitis C in 8 to 12 weeks. <a href="https://www.cdc.gov/hepatitis/hcv/" target="_blank"><i>CDC</i></a>."
                                                                    ScreeningBenefits =
                                                                                       "Potential harms of screening include anxiety, patient labeling, and feelings of stigmatization."
                                                                    Grade =
                                                                           GradeB
                                                                    Periodicity =
                                                                                 OneTime
                                                                    ICD =
                                                                         Some
                                                                           { Code =
                                                                                   "Z11.59"
                                                                             Description =
                                                                                          "Encounter for screening for other viral diseases" } }) } } } }
                No =
                    Decision
                      { LogicalRules =
                                      Singlet
                                        (MedicalCondition
                                           (ICD
                                              { Code = "F19.10"
                                                Description =
                                                             "Injection drug user" }))
                        Branches =
                                  { Yes =
                                         GuidelineProposal
                                           (SimpleRecommendation
                                              { ID = "Z11.59"
                                                Title = "Hepatitis C"
                                                OneLiner =
                                                          "An estimated 2.4 million people in the United States were living with hepatitis C during 2013–2016. <a href="https://www.cdc.gov/hepatitis/hcv/hcvfaq.htm#section1" target="_blank"><i>CDC</i></a>."
                                                Category = Screening
                                                Importance = LifeSaving
                                                Description =
                                                             "Hepatitis C is a virus that can infect the liver.
For some people, hepatitis C is a short-term illness, but for more than half of people who become infected with the hepatitis C virus, it becomes a long-term, chronic infection. Chronic hepatitis C can result in serious, even life-threatening health problems like cirrhosis and liver cancer. People with chronic hepatitis C can often have no symptoms and don’t feel sick. When symptoms appear, they often are a sign of advanced liver disease. There is no vaccine for hepatitis C. The best way to prevent hepatitis C is by avoiding behaviors that can spread the disease, especially injecting drugs. <a href="https://www.cdc.gov/hepatitis/hcv/" target="_blank"><i>CDC</i></a>."
                                                Why =
                                                     "The recommendation applies to all asymptomatic adults (including pregnant persons) aged 18 to 79 years without known liver disease. The most important risk factor for hepatitis C infection is past or current injection drug use."
                                                What =
                                                      "Screening with anti-hepatitis C antibody testing followed by polymerase chain reaction testing for hepatitis C RNA is accurate for identifying patients with chronic hepatitis C infection. Currently, diagnostic evaluations are often performed with various noninvasive tests that have lower risk for harm than liver biopsy for diagnosing fibrosis stage or cirrhosis in persons who screen positive."
                                                ScreeningRisks =
                                                                "Getting tested for hepatitis C is important, because treatments can cure most people with hepatitis C in 8 to 12 weeks. <a href="https://www.cdc.gov/hepatitis/hcv/" target="_blank"><i>CDC</i></a>."
                                                ScreeningBenefits =
                                                                   "Potential harms of screening include anxiety, patient labeling, and feelings of stigmatization."
                                                Grade = NoGrade
                                                Periodicity =
                                                             Repeated
                                                               "Persons with continued risk for hepatitis c infection should screen periodically. agree on a schedule with your care provider."
                                                ICD =
                                                     Some
                                                       { Code = "Z11.59"
                                                         Description =
                                                                      "Encounter for screening for other viral diseases" } })
                                    No =
                                        Decision
                                          { LogicalRules =
                                                          AND
                                                            (Singlet
                                                               (Sex Female),
                                                             Singlet
                                                               (MedicalCondition
                                                                  (ICD
                                                                     { Code =
                                                                             "Z33.1"
                                                                       Description =
                                                                                    "Pregnant state, incidental" })))
                                            Branches =
                                                      { Yes =
                                                             GuidelineProposal
                                                               (SimpleRecommendation
                                                                  { ID =
                                                                        "Z11.59"
                                                                    Title =
                                                                           "Hepatitis C"
                                                                    OneLiner =
                                                                              "An estimated 2.4 million people in the United States were living with hepatitis C during 2013–2016. <a href="https://www.cdc.gov/hepatitis/hcv/hcvfaq.htm#section1" target="_blank"><i>CDC</i></a>."
                                                                    Category =
                                                                              Screening
                                                                    Importance =
                                                                                LifeSaving
                                                                    Description =
                                                                                 "Hepatitis C is a virus that can infect the liver.
For some people, hepatitis C is a short-term illness, but for more than half of people who become infected with the hepatitis C virus, it becomes a long-term, chronic infection. Chronic hepatitis C can result in serious, even life-threatening health problems like cirrhosis and liver cancer. People with chronic hepatitis C can often have no symptoms and don’t feel sick. When symptoms appear, they often are a sign of advanced liver disease. There is no vaccine for hepatitis C. The best way to prevent hepatitis C is by avoiding behaviors that can spread the disease, especially injecting drugs. <a href="https://www.cdc.gov/hepatitis/hcv/" target="_blank"><i>CDC</i></a>."
                                                                    Why =
                                                                         "The recommendation applies to all asymptomatic adults (including pregnant persons) aged 18 to 79 years without known liver disease. The most important risk factor for hepatitis C infection is past or current injection drug use."
                                                                    What =
                                                                          "Screening with anti-hepatitis C antibody testing followed by polymerase chain reaction testing for hepatitis C RNA is accurate for identifying patients with chronic hepatitis C infection. Currently, diagnostic evaluations are often performed with various noninvasive tests that have lower risk for harm than liver biopsy for diagnosing fibrosis stage or cirrhosis in persons who screen positive."
                                                                    ScreeningRisks =
                                                                                    "Getting tested for hepatitis C is important, because treatments can cure most people with hepatitis C in 8 to 12 weeks. <a href="https://www.cdc.gov/hepatitis/hcv/" target="_blank"><i>CDC</i></a>."
                                                                    ScreeningBenefits =
                                                                                       "Potential harms of screening include anxiety, patient labeling, and feelings of stigmatization."
                                                                    Grade =
                                                                           NoGrade
                                                                    Periodicity =
                                                                                 OneTime
                                                                    ICD =
                                                                         Some
                                                                           { Code =
                                                                                   "Z11.59"
                                                                             Description =
                                                                                          "Encounter for screening for other viral diseases" } })
                                                        No = Rejection NoGrade } } } } } }