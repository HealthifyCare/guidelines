Decision
  { LogicalRules = Singlet (Age (LowerThanOrEqual, Years 19M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (MedicalCondition
                                            (Other "Sexually active"))
                         Branches =
                                   { Yes =
                                          GuidelineProposal
                                            (SimpleRecommendation
                                               { ID = "Z70"
                                                 Title = "STI"
                                                 OneLiner =
                                                           "Approximately 20 million new cases of sexually transmited diseases (STIs) occur each year in the United States half of which occur in persons aged 15 to 24 years."
                                                 Category = Screening
                                                 Importance = LifeSaving
                                                 Description =
                                                              "Sexually transmitted infections are frequently asymptomatic, which leads persons to unknowingly transmit STIs to others. Serious sequelae of STIs include pelvic inﬂammatory disease, infertility, and cancer. 
Untreated STIs present during pregnancy or birth may cause harms to the infant, including perinatal infection, death, and serious physical and mental disabilities."
                                                 Why =
                                                      "Factors that put a person at increased risk to get infected include being diagnosed with an STI within the past year, not consistently using condoms, having multiple sex partners or having a partner(s) at high risk for STIs, belonging to a population that has a high STI prevalence (such as persons seeking STI testing or attending an STI clinic, sexual and gender minorities, persons living with HIV, persons with injection drug use, persons who exchange sex for money or drugs, persons who have recently been in a correctional facility, and some racial/ethnic minority groups)."
                                                 What =
                                                       "Behavioral counseling. Successful approaches provide basic information about STIs and STI transmission; assessed the person’s risk for transmission; and provided training in pertinent skills, such as condom use, communication about safe sex, problem solving, and goal setting. Many successful interventions use a targeted approach to the age, sex, and ethnicity of the participants and also aimed to increase motivation or commitment to safe sex practices. Intervention methods included face-to-face counseling, videos, written materials, and telephone support. 
Advice includes: abstinence, correct and consistent condom use, and limiting the number of sex partners."
                                                 ScreeningRisks =
                                                                 "Intensive behavioral counseling interventions reduce the likelihood of STIs in sexually active adolescents and in adults who are at increased risk."
                                                 ScreeningBenefits = ""
                                                 Grade = GradeB
                                                 Periodicity = Nothing
                                                 ICD =
                                                      Some
                                                        { Code = "Z70"
                                                          Description =
                                                                       "Counseling related to sexual attitude, behavior and orientation" } })
                                     No = Rejection NoGrade } }
                No =
                    Decision
                      { LogicalRules =
                                      OR
                                        (Singlet
                                           (MedicalCondition
                                              (Other
                                                 "partner with concurrent partners")),
                                         OR
                                           (Singlet
                                              (MedicalCondition
                                                 (Other "new sex partners")),
                                            OR
                                              (Singlet
                                                 (MedicalCondition
                                                    (Other
                                                       "multiple sex partners")),
                                               OR
                                                 (Singlet
                                                    (MedicalCondition
                                                       (ICD
                                                          { Code = "Z20.2"
                                                            Description =
                                                                         "Contact with and (suspected) exposure to infections with a predominantly sexual mode of transmission" })),
                                                  OR
                                                    (Singlet
                                                       (MedicalCondition
                                                          (Other
                                                             "history of sexually transmitted infections within the past year")),
                                                     OR
                                                       (AND
                                                          (Not
                                                             (Singlet
                                                                (MedicalCondition
                                                                   (Other
                                                                      "in mutually monogamous relationship"))),
                                                           Singlet
                                                             (MedicalCondition
                                                                (Other
                                                                   "inconsistent condom use"))),
                                                        Any
                                                          [Singlet
                                                             (MedicalCondition
                                                                (Other
                                                                   "persons who seek STD testing"));
                                                           Singlet
                                                             (MedicalCondition
                                                                (Other
                                                                   "persons who attend STD clinics"));
                                                           Singlet
                                                             (MedicalCondition
                                                                (ICD
                                                                   { Code =
                                                                           "B20"
                                                                     Description =
                                                                                  "Human immunodeficiency virus (HIV) disease" }));
                                                           Singlet
                                                             (MedicalCondition
                                                                (ICD
                                                                   { Code =
                                                                           "F19.10"
                                                                     Description =
                                                                                  "Injection drug user" }));
                                                           Singlet
                                                             (MedicalCondition
                                                                (Other
                                                                   "transactional sex"));
                                                           Singlet
                                                             (MedicalCondition
                                                                (Other
                                                                   "entered correctional facilities"));
                                                           Singlet
                                                             (MedicalCondition
                                                                (Other
                                                                   "Black or American Indian/Alaska Native or Native Hawaiian/Other Pacific Islander"))]))))))
                        Branches =
                                  { Yes =
                                         GuidelineProposal
                                           (SimpleRecommendation
                                              { ID = "Z70"
                                                Title = "STI"
                                                OneLiner =
                                                          "Approximately 20 million new cases of sexually transmited diseases (STIs) occur each year in the United States half of which occur in persons aged 15 to 24 years."
                                                Category = Screening
                                                Importance = LifeSaving
                                                Description =
                                                             "Sexually transmitted infections are frequently asymptomatic, which leads persons to unknowingly transmit STIs to others. Serious sequelae of STIs include pelvic inﬂammatory disease, infertility, and cancer. 
Untreated STIs present during pregnancy or birth may cause harms to the infant, including perinatal infection, death, and serious physical and mental disabilities."
                                                Why =
                                                     "Factors that put a person at increased risk to get infected include being diagnosed with an STI within the past year, not consistently using condoms, having multiple sex partners or having a partner(s) at high risk for STIs, belonging to a population that has a high STI prevalence (such as persons seeking STI testing or attending an STI clinic, sexual and gender minorities, persons living with HIV, persons with injection drug use, persons who exchange sex for money or drugs, persons who have recently been in a correctional facility, and some racial/ethnic minority groups)."
                                                What =
                                                      "Behavioral counseling. Successful approaches provide basic information about STIs and STI transmission; assessed the person’s risk for transmission; and provided training in pertinent skills, such as condom use, communication about safe sex, problem solving, and goal setting. Many successful interventions use a targeted approach to the age, sex, and ethnicity of the participants and also aimed to increase motivation or commitment to safe sex practices. Intervention methods included face-to-face counseling, videos, written materials, and telephone support. 
Advice includes: abstinence, correct and consistent condom use, and limiting the number of sex partners."
                                                ScreeningRisks =
                                                                "Intensive behavioral counseling interventions reduce the likelihood of STIs in sexually active adolescents and in adults who are at increased risk."
                                                ScreeningBenefits = ""
                                                Grade = GradeB
                                                Periodicity = Nothing
                                                ICD =
                                                     Some
                                                       { Code = "Z70"
                                                         Description =
                                                                      "Counseling related to sexual attitude, behavior and orientation" } })
                                    No = Rejection NoGrade } } } }