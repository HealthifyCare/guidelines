Decision
  { LogicalRules = Singlet (Sex Female)
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       AND
                                         (Singlet
                                            (Age (GreaterThanOrEqual, Years 50M)),
                                          Singlet
                                            (Age (LowerThanOrEqual, Years 74M)))
                         Branches =
                                   { Yes =
                                          GuidelineProposal
                                            (SimpleRecommendation
                                               { ID = "Z12.31"
                                                 Title = "Breast Cancer"
                                                 OneLiner =
                                                           "Breast cancer is the second most common cancer among women in the United States. <a href = "https://gis.cdc.gov/Cancer/USCS/#/AtAGlance/" target = "_blank"><i>CDC</i></a>."
                                                 Category = Screening
                                                 Importance = LifeSaving
                                                 Description =
                                                              "Breast cancer is a disease in which cells in the breast grow out of control. There are different kinds of breast cancer. The kind of breast cancer depends on which cells in the breast turn into cancer. Breast cancer can spread outside the breast through blood vessels and lymph vessels. When breast cancer spreads to other parts of the body, it is said to have metastasized. <a href = "https://www.cdc.gov/cancer/breast/basic_info/what-is-breast-cancer.htm" target = "_blank"><i>CDC</i></a>."
                                                 Why =
                                                      "Advancing age is the most important risk factor for breast cancer in most women. Having a first-degree relative with breast cancer is associated with an approximately 2-fold increased risk for breast cancer in women aged 40 to 49 years. Increased breast density is a risk factor for breast cancer.<br> While screening mammography in women aged 40 to 49 years may reduce the risk for breast cancer death, the number of deaths averted is smaller than that in older women and the number of false-positive results and unnecessary biopsies is larger. For these reasons, screening for breast cancer in women aged 40 to 49 should be an individualized decision made together with the clinician."
                                                 What = "Mammography."
                                                 ScreeningRisks =
                                                                 "Breast screening helps identify breast cancer early. The earlier the condition is found, the better the chances of surviving it. You're also less likely to need a mastectomy (breast removal) or chemotherapy if breast cancer is detected at an early stage. More information can be found <a href = "https://www.nhs.uk/conditions/breast-cancer-screening/why-its-offered/" target =  "_blank">here</a>."
                                                 ScreeningBenefits =
                                                                    "The risks of breast screening are overtreatment, unnecessary distress, missed diagnosis, radiation. More information can be found <a href = "https://www.nhs.uk/conditions/breast-cancer-screening/why-its-offered/" target =  "_blank">here</a>."
                                                 Grade = GradeB
                                                 Periodicity = EveryXYears 2
                                                 ICD =
                                                      Some
                                                        { Code = "Z12.31"
                                                          Description =
                                                                       "Encounter for screening mammogram for malignant neoplasm of breast" } })
                                     No =
                                         Decision
                                           { LogicalRules =
                                                           AND
                                                             (Singlet
                                                                (Age
                                                                   (GreaterThanOrEqual,
                                                                    Years 40M)),
                                                              Singlet
                                                                (Age
                                                                   (LowerThanOrEqual,
                                                                    Years 49M)))
                                             Branches =
                                                       { Yes =
                                                              Decision
                                                                { LogicalRules =
                                                                                Singlet
                                                                                  (MedicalCondition
                                                                                     (ICD
                                                                                        { Code =
                                                                                                "Z80.3"
                                                                                          Description =
                                                                                                       "Family history of malignant neoplasm of breast" }))
                                                                  Branches =
                                                                            { Yes =
                                                                                   GuidelineProposal
                                                                                     (SimpleRecommendation
                                                                                        { ID =
                                                                                              "Z12.31"
                                                                                          Title =
                                                                                                 "Breast Cancer"
                                                                                          OneLiner =
                                                                                                    "Breast cancer is the second most common cancer among women in the United States. <a href = "https://gis.cdc.gov/Cancer/USCS/#/AtAGlance/" target = "_blank"><i>CDC</i></a>."
                                                                                          Category =
                                                                                                    Screening
                                                                                          Importance =
                                                                                                      LifeSaving
                                                                                          Description =
                                                                                                       "Breast cancer is a disease in which cells in the breast grow out of control. There are different kinds of breast cancer. The kind of breast cancer depends on which cells in the breast turn into cancer. Breast cancer can spread outside the breast through blood vessels and lymph vessels. When breast cancer spreads to other parts of the body, it is said to have metastasized. <a href = "https://www.cdc.gov/cancer/breast/basic_info/what-is-breast-cancer.htm" target = "_blank"><i>CDC</i></a>."
                                                                                          Why =
                                                                                               "Advancing age is the most important risk factor for breast cancer in most women. Having a first-degree relative with breast cancer is associated with an approximately 2-fold increased risk for breast cancer in women aged 40 to 49 years. Increased breast density is a risk factor for breast cancer.<br> While screening mammography in women aged 40 to 49 years may reduce the risk for breast cancer death, the number of deaths averted is smaller than that in older women and the number of false-positive results and unnecessary biopsies is larger. For these reasons, screening for breast cancer in women aged 40 to 49 should be an individualized decision made together with the clinician."
                                                                                          What =
                                                                                                "Mammography."
                                                                                          ScreeningRisks =
                                                                                                          "Breast screening helps identify breast cancer early. The earlier the condition is found, the better the chances of surviving it. You're also less likely to need a mastectomy (breast removal) or chemotherapy if breast cancer is detected at an early stage. More information can be found <a href = "https://www.nhs.uk/conditions/breast-cancer-screening/why-its-offered/" target =  "_blank">here</a>."
                                                                                          ScreeningBenefits =
                                                                                                             "The risks of breast screening are overtreatment, unnecessary distress, missed diagnosis, radiation. More information can be found <a href = "https://www.nhs.uk/conditions/breast-cancer-screening/why-its-offered/" target =  "_blank">here</a>."
                                                                                          Grade =
                                                                                                 GradeC
                                                                                          Periodicity =
                                                                                                       EveryXYears
                                                                                                         2
                                                                                          ICD =
                                                                                               Some
                                                                                                 { Code =
                                                                                                         "Z12.31"
                                                                                                   Description =
                                                                                                                "Encounter for screening mammogram for malignant neoplasm of breast" } })
                                                                              No =
                                                                                  Rejection
                                                                                    NoGrade } }
                                                         No = Rejection NoGrade } } } }
                No = Rejection NoGrade } }