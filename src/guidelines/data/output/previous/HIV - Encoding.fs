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
                                       Singlet
                                         (MedicalCondition
                                            (ICD
                                               { Code = "O80-O82"
                                                 Description =
                                                              "Encounter for delivery" }))
                         Branches =
                                   { Yes =
                                          GuidelineProposal
                                            (SimpleRecommendation
                                               { ID = "R.00028"
                                                 Title = "HIV"
                                                 OneLiner =
                                                           "Approximately 1.1 million persons in the US are currently living with HIV, and more than 700,000 persons have died of AIDS since the first cases were reported in 1981."
                                                 Category = Screening
                                                 Importance = LifeSaving
                                                 Description =
                                                              "HIV (human immunodeficiency virus) is a virus that damages the cells in your immune system and weakens your ability to fight everyday infections and disease.
AIDS (acquired immune deficiency syndrome) is the name used to describe a number of potentially life-threatening infections and illnesses that happen when your immune system has been severely damaged by the HIV virus.
While AIDS cannot be transmitted from 1 person to another, the HIV virus can.
There's currently no cure for HIV, but there are very effective drug treatments that enable most people with the virus to live a long and healthy life. 
With an early diagnosis and effective treatments, most people with HIV will not develop any AIDS-related illnesses and will live a near-normal lifespan."
                                                 Why =
                                                      "This recommendation applies to adolescents, adults, and all pregnant persons regardless of age. Risk factors for HIV include new sex partners, male-to-male sexual contact, injection drug use, inconsistent condom use, transactional sex, and persons who request testing for STIs."
                                                 What =
                                                       "Pregnant women presenting in labor with unknown HIV status are screened with a rapid HIV test to get results as soon as possible. When using a rapid HIV test for screening, positive results should be confirmed. Therefore, if possible, it is recommended to take an antigen/antibody immunoassay test for HIV before presenting for delivery."
                                                 ScreeningRisks =
                                                                 "Early detection and
treatment of HIV infection would result in substantial benefits. Identification and treatment of pregnant women living with HIV infection is of substantial benefit in reducing the rate of mother-to-child transmission."
                                                 ScreeningBenefits = ""
                                                 Grade = GradeA
                                                 Periodicity = Nothing
                                                 ICD = None })
                                     No =
                                         GuidelineProposal
                                           (SimpleRecommendation
                                              { ID = "R.00029"
                                                Title = "HIV"
                                                OneLiner =
                                                          "Approximately 1.1 million persons in the US are currently living with HIV, and more than 700,000 persons have died of AIDS since the first cases were reported in 1981."
                                                Category = Screening
                                                Importance = LifeSaving
                                                Description =
                                                             "HIV (human immunodeficiency virus) is a virus that damages the cells in your immune system and weakens your ability to fight everyday infections and disease.
AIDS (acquired immune deficiency syndrome) is the name used to describe a number of potentially life-threatening infections and illnesses that happen when your immune system has been severely damaged by the HIV virus.
While AIDS cannot be transmitted from 1 person to another, the HIV virus can.
There's currently no cure for HIV, but there are very effective drug treatments that enable most people with the virus to live a long and healthy life. 
With an early diagnosis and effective treatments, most people with HIV will not develop any AIDS-related illnesses and will live a near-normal lifespan."
                                                Why =
                                                     "This recommendation applies to adolescents, adults, and all pregnant persons regardless of age. Risk factors for HIV include new sex partners, male-to-male sexual contact, injection drug use, inconsisten condom use, transactional sex, and persons who request testing for STIs."
                                                What =
                                                      "An antigen/antibody immunoassay test for HIV. The test detects HIV-1 and HIV-2 antibodies and the HIV-1 p24 antigen, with supplemental testing after a reactive assay to differentiate between HIV-1 and HIV-2 antibodies. If supplemental testing for HIV-1/HIV-2 antibodies is nonreactive or indeterminate (or if acute HIV infection or recent exposure is suspected or reported), an HIV-1 nucleic acid test is recommended to differentiate acute HIV-1 infection from a false positive test result."
                                                ScreeningRisks =
                                                                "Early detection and
treatment of HIV infection would result in substantial benefits."
                                                ScreeningBenefits = ""
                                                Grade = GradeA
                                                Periodicity = Nothing
                                                ICD = None }) } }
                No =
                    Decision
                      { LogicalRules =
                                      AND
                                        (Singlet
                                           (Age (GreaterThanOrEqual, Years 15M)),
                                         Singlet
                                           (Age (LowerThanOrEqual, Years 65M)))
                        Branches =
                                  { Yes =
                                         GuidelineProposal
                                           (SimpleRecommendation
                                              { ID = "R.00029"
                                                Title = "HIV"
                                                OneLiner =
                                                          "Approximately 1.1 million persons in the US are currently living with HIV, and more than 700,000 persons have died of AIDS since the first cases were reported in 1981."
                                                Category = Screening
                                                Importance = LifeSaving
                                                Description =
                                                             "HIV (human immunodeficiency virus) is a virus that damages the cells in your immune system and weakens your ability to fight everyday infections and disease.
AIDS (acquired immune deficiency syndrome) is the name used to describe a number of potentially life-threatening infections and illnesses that happen when your immune system has been severely damaged by the HIV virus.
While AIDS cannot be transmitted from 1 person to another, the HIV virus can.
There's currently no cure for HIV, but there are very effective drug treatments that enable most people with the virus to live a long and healthy life. 
With an early diagnosis and effective treatments, most people with HIV will not develop any AIDS-related illnesses and will live a near-normal lifespan."
                                                Why =
                                                     "This recommendation applies to adolescents, adults, and all pregnant persons regardless of age. Risk factors for HIV include new sex partners, male-to-male sexual contact, injection drug use, inconsisten condom use, transactional sex, and persons who request testing for STIs."
                                                What =
                                                      "An antigen/antibody immunoassay test for HIV. The test detects HIV-1 and HIV-2 antibodies and the HIV-1 p24 antigen, with supplemental testing after a reactive assay to differentiate between HIV-1 and HIV-2 antibodies. If supplemental testing for HIV-1/HIV-2 antibodies is nonreactive or indeterminate (or if acute HIV infection or recent exposure is suspected or reported), an HIV-1 nucleic acid test is recommended to differentiate acute HIV-1 infection from a false positive test result."
                                                ScreeningRisks =
                                                                "Early detection and
treatment of HIV infection would result in substantial benefits."
                                                ScreeningBenefits = ""
                                                Grade = GradeA
                                                Periodicity = Nothing
                                                ICD = None })
                                    No =
                                        Decision
                                          { LogicalRules =
                                                          OR
                                                            (Singlet
                                                               (MedicalCondition
                                                                  (Other
                                                                     "New sex partners")),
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
                                                                                   "F19.10"
                                                                             Description =
                                                                                          "Injection drug user" })),
                                                                   OR
                                                                     (Singlet
                                                                        (MedicalCondition
                                                                           (Other
                                                                              "Anal intercourse without a condom")),
                                                                      OR
                                                                        (AND
                                                                           (Singlet
                                                                              (Sex
                                                                                 Female),
                                                                            Singlet
                                                                              (MedicalCondition
                                                                                 (Other
                                                                                    "Vaginal intercourse without a condom and with more than 1 partner whose HIV status is unknown"))),
                                                                         OR
                                                                           (Singlet
                                                                              (MedicalCondition
                                                                                 (Other
                                                                                    "Transactional sex")),
                                                                            OR
                                                                              (Singlet
                                                                                 (MedicalCondition
                                                                                    (ICD
                                                                                       { Code =
                                                                                               "A64"
                                                                                         Description =
                                                                                                      "Unspecified sexually transmitted disease" })),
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
                                                                                             "Sex partner who is living with HIV")),
                                                                                     OR
                                                                                       (Singlet
                                                                                          (MedicalCondition
                                                                                             (Other
                                                                                                "Sex partner at high-risk category of sexually transmitted infections")),
                                                                                        Singlet
                                                                                          (MedicalCondition
                                                                                             (Other
                                                                                                "Person who requests testing for sexually transmitted infections"))))))))))))
                                            Branches =
                                                      { Yes =
                                                             GuidelineProposal
                                                               (SimpleRecommendation
                                                                  { ID =
                                                                        "R.00029"
                                                                    Title =
                                                                           "HIV"
                                                                    OneLiner =
                                                                              "Approximately 1.1 million persons in the US are currently living with HIV, and more than 700,000 persons have died of AIDS since the first cases were reported in 1981."
                                                                    Category =
                                                                              Screening
                                                                    Importance =
                                                                                LifeSaving
                                                                    Description =
                                                                                 "HIV (human immunodeficiency virus) is a virus that damages the cells in your immune system and weakens your ability to fight everyday infections and disease.
AIDS (acquired immune deficiency syndrome) is the name used to describe a number of potentially life-threatening infections and illnesses that happen when your immune system has been severely damaged by the HIV virus.
While AIDS cannot be transmitted from 1 person to another, the HIV virus can.
There's currently no cure for HIV, but there are very effective drug treatments that enable most people with the virus to live a long and healthy life. 
With an early diagnosis and effective treatments, most people with HIV will not develop any AIDS-related illnesses and will live a near-normal lifespan."
                                                                    Why =
                                                                         "This recommendation applies to adolescents, adults, and all pregnant persons regardless of age. Risk factors for HIV include new sex partners, male-to-male sexual contact, injection drug use, inconsisten condom use, transactional sex, and persons who request testing for STIs."
                                                                    What =
                                                                          "An antigen/antibody immunoassay test for HIV. The test detects HIV-1 and HIV-2 antibodies and the HIV-1 p24 antigen, with supplemental testing after a reactive assay to differentiate between HIV-1 and HIV-2 antibodies. If supplemental testing for HIV-1/HIV-2 antibodies is nonreactive or indeterminate (or if acute HIV infection or recent exposure is suspected or reported), an HIV-1 nucleic acid test is recommended to differentiate acute HIV-1 infection from a false positive test result."
                                                                    ScreeningRisks =
                                                                                    "Early detection and
treatment of HIV infection would result in substantial benefits."
                                                                    ScreeningBenefits =
                                                                                       ""
                                                                    Grade =
                                                                           GradeA
                                                                    Periodicity =
                                                                                 Nothing
                                                                    ICD = None })
                                                        No = Rejection NoGrade } } } } } }