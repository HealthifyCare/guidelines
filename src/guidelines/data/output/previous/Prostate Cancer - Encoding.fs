Decision
  { LogicalRules = Singlet (Sex Male)
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       AND
                                         (Singlet
                                            (Age (GreaterThanOrEqual, Years 55M)),
                                          Singlet
                                            (Age (LowerThanOrEqual, Years 69M)))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            Singlet
                                                              (Biometric
                                                                 (Specified
                                                                    "Time passed from last z12.5 screening",
                                                                  GreaterThanOrEqual,
                                                                  { Value = 2M
                                                                    UoM =
                                                                         Some
                                                                           "years" }))
                                              Branches =
                                                        { Yes =
                                                               GuidelineProposal
                                                                 (SimpleRecommendation
                                                                    { ID =
                                                                          "Z12.5"
                                                                      Title =
                                                                             "Prostate Cancer"
                                                                      OneLiner =
                                                                                "Aside from skin cancer, prostate cancer is the most common cancer among men in the United States. <i>CDC</i>"
                                                                      Category =
                                                                                Screening
                                                                      Importance =
                                                                                  LifeSaving
                                                                      Description =
                                                                                   "Cancer is a disease in which cells in the body grow out of control. When cancer starts in the prostate, it is called prostate cancer. Many men with prostate cancer—especially those with tumors that have not spread beyond the prostate—die of other causes without ever having any symptoms from the cancer. <a href = "https://www.cdc.gov/cancer/prostate/basic_info/index.htm" target="_blank"><i>CDC</i></a>"
                                                                      Why =
                                                                           "Older age, African American race, and family history of prostate cancer are the most important risk factors for prostate cancer."
                                                                      What =
                                                                            "The decision to be screened for prostate cancer should be an individual one. It is recommended that you discuss the potential benefits and harms of screening with your clinician."
                                                                      ScreeningRisks =
                                                                                      "Studies show that PSA-based screening programs in men aged 55 to 69 years may prevent approximately 1.3 deaths from prostate cancer over approximately 13 years per 1000 men screened. Screening programs may also prevent approximately 3 cases of metastatic prostate cancer per 1000 men screened. Current results from screening trials show no reductions in all-cause mortality from screening."
                                                                      ScreeningBenefits =
                                                                                         "Potential harms of screening include frequent false-positive results and psychological harms. Harms of diagnostic procedures include complications
of prostate biopsy, such as pain, hematospermia (blood in semen or ejaculate), and infection. The false-positive and complication rates from biopsy are higher in older men. PSA-based screening for prostate cancer leads to the diagnosis of prostate cancer in some men whose cancer would never have become symptomatic during their lifetime. Treatment of these men results in harms and provides them with no benefit. This is known as overdiagnosis, and follow-up of large randomized trials suggests that 20% to 50% of men diagnosed with
prostate cancer through screening may be overdiagnosed."
                                                                      Grade =
                                                                             GradeC
                                                                      Periodicity =
                                                                                   EveryXYears
                                                                                     2
                                                                      ICD =
                                                                           Some
                                                                             { Code =
                                                                                     "Z12.5"
                                                                               Description =
                                                                                            "Encounter for screening for malignant neoplasm of prostate" } })
                                                          No = Delay } }
                                     No = Rejection GradeD } }
                No = Rejection NoGrade } }