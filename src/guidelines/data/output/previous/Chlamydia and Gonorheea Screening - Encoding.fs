Decision
  { LogicalRules = Singlet (Sex Female)
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (MedicalCondition
                                            (Other "Sexually active"))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            Singlet
                                                              (Age
                                                                 (LowerThanOrEqual,
                                                                  Years 24M))
                                              Branches =
                                                        { Yes =
                                                               GuidelineProposal
                                                                 (SimpleRecommendation
                                                                    { ID =
                                                                          "R.00041"
                                                                      Title =
                                                                             "Chlamydia and Gonorrhea"
                                                                      OneLiner =
                                                                                "Chlamydia and gonorrhea are easily cured but can cause serious health problems as well as infertility if left untreated."
                                                                      Category =
                                                                                Screening
                                                                      Importance =
                                                                                  WellBeing
                                                                      Description =
                                                                                   "Chlamydia and gonorrhea are the most commonly reported sexually transmitted infections (STIs) in the United States. In 2012, more than 1.4 million cases of chlamydia and more than 330 000 cases of gonorrhea were reported to the Centers for Disease Control and Prevention (CDC). Chlamydial infections are 10 times more prevalent than gonococcal infections (4.7% vs. 0.4%) in women
aged 18 to 26 years."
                                                                      Why =
                                                                           "This recommendation applies to all sexually active adolescents and adults, including pregnant women. The most important risk factors for chlamydial and gonococcal infections are age, with the highest infection rates occurring in women aged 20 to
24 y, new or multiple sex partners, a sex partner with concurrent partners, or a sex partner with a
sexually transmitted infection (STI), inconsistent condom use among persons who are not in mutually monogamous relationships, previous or concurrent STI, and exchanging sex for money or drugs."
                                                                      What =
                                                                            "NAAT - nucleic acid amplification tests (NAATs) is the test used to screen for infection with Chlamydia or Gonorheea; The test for both infections can be done using the same sample. It can be done using urine as well as clinician-collected endocervical, vaginal and male urethral samples. They can also be done with vaginal samples which are self-collected in clinical settings.
Rectal and pharyngeal swabs can be collected from persons who engage in anal and oral sex."
                                                                      ScreeningRisks =
                                                                                      "Early diagnosis and treatment of gonorrhoea and chlamydia reduces the risk of complications developing, such as pelvic inflammatory disease (PID), epididymo-orchitis (inflammation of the testicles), infertility, and sometimes reactive arthritis. In pregnant women, treatment improves both maternal and infant outcome."
                                                                      ScreeningBenefits =
                                                                                         "Harms of screening for chlamydia and gonorrhea are small to none. Potential harms  include false-positive or false-negative results as well as labeling and anxiety associated with positive results."
                                                                      Grade =
                                                                             GradeB
                                                                      Periodicity =
                                                                                   Nothing
                                                                      ICD = None })
                                                          No =
                                                              Decision
                                                                { LogicalRules =
                                                                                OR
                                                                                  (Singlet
                                                                                     (MedicalCondition
                                                                                        (Other
                                                                                           "Partner with concurrent partners")),
                                                                                   OR
                                                                                     (Singlet
                                                                                        (MedicalCondition
                                                                                           (Other
                                                                                              "New sex partners")),
                                                                                      OR
                                                                                        (Singlet
                                                                                           (MedicalCondition
                                                                                              (Other
                                                                                                 "Multiple sex partners")),
                                                                                         OR
                                                                                           (Singlet
                                                                                              (MedicalCondition
                                                                                                 (ICD
                                                                                                    { Code =
                                                                                                            "Z20.2"
                                                                                                      Description =
                                                                                                                   "Contact with and (suspected) exposure to infections with a predominantly sexual mode of transmission" })),
                                                                                            OR
                                                                                              (Singlet
                                                                                                 (MedicalCondition
                                                                                                    (Other
                                                                                                       "History of sexually transmitted infections within the past year")),
                                                                                               OR
                                                                                                 (AND
                                                                                                    (Not
                                                                                                       (Singlet
                                                                                                          (MedicalCondition
                                                                                                             (Other
                                                                                                                "In mutually monogamous relationship"))),
                                                                                                     Singlet
                                                                                                       (MedicalCondition
                                                                                                          (Other
                                                                                                             "Inconsistent condom use"))),
                                                                                                  Singlet
                                                                                                    (MedicalCondition
                                                                                                       (Other
                                                                                                          "Transactional sex"))))))))
                                                                  Branches =
                                                                            { Yes =
                                                                                   GuidelineProposal
                                                                                     (SimpleRecommendation
                                                                                        { ID =
                                                                                              "R.00041"
                                                                                          Title =
                                                                                                 "Chlamydia and Gonorrhea"
                                                                                          OneLiner =
                                                                                                    "Chlamydia and gonorrhea are easily cured but can cause serious health problems as well as infertility if left untreated."
                                                                                          Category =
                                                                                                    Screening
                                                                                          Importance =
                                                                                                      WellBeing
                                                                                          Description =
                                                                                                       "Chlamydia and gonorrhea are the most commonly reported sexually transmitted infections (STIs) in the United States. In 2012, more than 1.4 million cases of chlamydia and more than 330 000 cases of gonorrhea were reported to the Centers for Disease Control and Prevention (CDC). Chlamydial infections are 10 times more prevalent than gonococcal infections (4.7% vs. 0.4%) in women
aged 18 to 26 years."
                                                                                          Why =
                                                                                               "This recommendation applies to all sexually active adolescents and adults, including pregnant women. The most important risk factors for chlamydial and gonococcal infections are age, with the highest infection rates occurring in women aged 20 to
24 y, new or multiple sex partners, a sex partner with concurrent partners, or a sex partner with a
sexually transmitted infection (STI), inconsistent condom use among persons who are not in mutually monogamous relationships, previous or concurrent STI, and exchanging sex for money or drugs."
                                                                                          What =
                                                                                                "NAAT - nucleic acid amplification tests (NAATs) is the test used to screen for infection with Chlamydia or Gonorheea; The test for both infections can be done using the same sample. It can be done using urine as well as clinician-collected endocervical, vaginal and male urethral samples. They can also be done with vaginal samples which are self-collected in clinical settings.
Rectal and pharyngeal swabs can be collected from persons who engage in anal and oral sex."
                                                                                          ScreeningRisks =
                                                                                                          "Early diagnosis and treatment of gonorrhoea and chlamydia reduces the risk of complications developing, such as pelvic inflammatory disease (PID), epididymo-orchitis (inflammation of the testicles), infertility, and sometimes reactive arthritis. In pregnant women, treatment improves both maternal and infant outcome."
                                                                                          ScreeningBenefits =
                                                                                                             "Harms of screening for chlamydia and gonorrhea are small to none. Potential harms  include false-positive or false-negative results as well as labeling and anxiety associated with positive results."
                                                                                          Grade =
                                                                                                 GradeB
                                                                                          Periodicity =
                                                                                                       Nothing
                                                                                          ICD =
                                                                                               None })
                                                                              No =
                                                                                  Rejection
                                                                                    NoGrade } } } }
                                     No = Rejection NoGrade } }
                No = Rejection GradeI } }