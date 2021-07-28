Decision
  { LogicalRules = Singlet (Age (GreaterThan, Years 24M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       OR
                                         (Singlet
                                            (MedicalCondition
                                               (Other "Fair skin type")),
                                          OR
                                            (Singlet
                                               (MedicalCondition
                                                  (Other "history of sunburns")),
                                             OR
                                               (Singlet
                                                  (MedicalCondition
                                                     (ICD
                                                        { Code = "W89.1"
                                                          Description =
                                                                       "Exposure to tanning bed" })),
                                                OR
                                                  (Singlet
                                                     (MedicalCondition
                                                        (ICD
                                                           { Code = "Z85.828"
                                                             Description =
                                                                          "Personal history of other malignant neoplasm of skin" })),
                                                   OR
                                                     (Singlet
                                                        (MedicalCondition
                                                           (Other
                                                              "increased number of nevi")),
                                                      Singlet
                                                        (MedicalCondition
                                                           (ICD
                                                              { Code = "D22"
                                                                Description =
                                                                             "Melanocytic nevi" })))))))
                         Branches =
                                   { Yes =
                                          GuidelineProposal
                                            (SimpleRecommendation
                                               { ID = "R.00001"
                                                 Title = "Skin Cancer"
                                                 OneLiner =
                                                           "Skin cancer is the most common external icon form of cancer in the United States. <a href="https://www.cdc.gov/cancer/skin/statistics/index.htm" target="_blank"><i>CDC</i></a>."
                                                 Category = Behavior
                                                 Importance = WellBeing
                                                 Description =
                                                              "A substantial body of observational evidence demonstrates that the strongest connection between UV radiation exposure and skin cancer results from exposure in childhood and adolescence."
                                                 Why =
                                                      "Persons with fair skin types (ivory or pale skin, light eye color, red or blond hair, freckles, those who sunburn easily) are at increased risk of skin cancer and should be counseled. Other factors that further increase risk include a history of sunburns, previous use of indoor tanning beds, and a family or personal history of skin cancer. Persons with an increased number of nevi and atypical nevi are at increased risk of melanoma. Persons with a compromised immune system (eg, persons living with HIV, persons who have received an organ transplant) are at increased risk of skin cancer."
                                                 What =
                                                       "Counsel about minimizing exposure to UV radiation. Behavioral counseling interventions target sun protection behaviors to reduce UV radiation exposure, including use of broad-spectrum sunscreen with a sun-protection factor of 15 or greater; wearing hats, sunglasses, or sun-protective clothing; avoiding sun exposure; seeking shade during midday hours (10 AM to 4 PM); and avoiding indoor tanning use."
                                                 ScreeningRisks =
                                                                 "Many counseling interventions were found to be moderately effective in modifying sun protection behaviors among children, adolescents, and young adults but less effective in adults."
                                                 ScreeningBenefits =
                                                                    "Potential harms of interventions promoting sun protection behaviors include skin reactions to sunscreen lotion, vitamin D deficiency, reduced physical activity due to avoiding the outdoors, and a paradoxical increase in sun exposure from a false
reassurance of protection from sunscreen use."
                                                 Grade = GradeC
                                                 Periodicity = Nothing
                                                 ICD = None })
                                     No = Rejection GradeI } }
                No =
                    Decision
                      { LogicalRules =
                                      Singlet
                                        (Age (GreaterThanOrEqual, Years 0.5M))
                        Branches =
                                  { Yes =
                                         GuidelineProposal
                                           (SimpleRecommendation
                                              { ID = "R.00001"
                                                Title = "Skin Cancer"
                                                OneLiner =
                                                          "Skin cancer is the most common external icon form of cancer in the United States. <a href="https://www.cdc.gov/cancer/skin/statistics/index.htm" target="_blank"><i>CDC</i></a>."
                                                Category = Behavior
                                                Importance = WellBeing
                                                Description =
                                                             "A substantial body of observational evidence demonstrates that the strongest connection between UV radiation exposure and skin cancer results from exposure in childhood and adolescence."
                                                Why =
                                                     "Persons with fair skin types (ivory or pale skin, light eye color, red or blond hair, freckles, those who sunburn easily) are at increased risk of skin cancer and should be counseled. Other factors that further increase risk include a history of sunburns, previous use of indoor tanning beds, and a family or personal history of skin cancer. Persons with an increased number of nevi and atypical nevi are at increased risk of melanoma. Persons with a compromised immune system (eg, persons living with HIV, persons who have received an organ transplant) are at increased risk of skin cancer."
                                                What =
                                                      "Counsel about minimizing exposure to UV radiation. Behavioral counseling interventions target sun protection behaviors to reduce UV radiation exposure, including use of broad-spectrum sunscreen with a sun-protection factor of 15 or greater; wearing hats, sunglasses, or sun-protective clothing; avoiding sun exposure; seeking shade during midday hours (10 AM to 4 PM); and avoiding indoor tanning use."
                                                ScreeningRisks =
                                                                "Many counseling interventions were found to be moderately effective in modifying sun protection behaviors among children, adolescents, and young adults but less effective in adults."
                                                ScreeningBenefits =
                                                                   "Potential harms of interventions promoting sun protection behaviors include skin reactions to sunscreen lotion, vitamin D deficiency, reduced physical activity due to avoiding the outdoors, and a paradoxical increase in sun exposure from a false
reassurance of protection from sunscreen use."
                                                Grade = GradeB
                                                Periodicity = Nothing
                                                ICD = None })
                                    No = Rejection NoGrade } } } }