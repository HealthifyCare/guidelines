Decision
  { LogicalRules = Singlet (MedicalCondition (Other "Ever smoker"))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules = Singlet (Sex Male)
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            AND
                                                              (Singlet
                                                                 (Age
                                                                    (GreaterThanOrEqual,
                                                                     Years 65M)),
                                                               Singlet
                                                                 (Age
                                                                    (LowerThanOrEqual,
                                                                     Years 75M)))
                                              Branches =
                                                        { Yes =
                                                               GuidelineProposal
                                                                 (SimpleRecommendation
                                                                    { ID =
                                                                          "BW40ZZZ"
                                                                      Title =
                                                                             "Abdomen Ultrasonography"
                                                                      OneLiner =
                                                                                "Although rare, the risk for death associated to the rupture of the AAA is as high as 81%."
                                                                      Category =
                                                                                Screening
                                                                      Importance =
                                                                                  LifeSaving
                                                                      Description =
                                                                                   "An abdominal aortic aneurysm (AAA) is a bulge or swelling in the aorta, the main blood vessel that runs from the heart down through the chest and tummy. An AAA can be dangerous if it is not spotted early on. It can get bigger over time and could burst (rupture), causing life-threatening bleeding."
                                                                      Why =
                                                                           "Risk factors for AAA include older age, male sex, smoking, and having a first-degree relative with an AAA."
                                                                      What =
                                                                            "Abdominal duplex ultrasonography is the standard approach for AAA screening."
                                                                      ScreeningRisks =
                                                                                      "Screening can pick up an AAA before it bursts. If an AAA is found, you can choose to have regular scans to monitor it or surgery to stop it bursting. The screening test is very quick, painless and reliable. Research suggests it can halve the risk of dying from an AAA."
                                                                      ScreeningBenefits =
                                                                                         "Screening with ultrasonography is noninvasive, is simple to perform, has high sensitivity and specificity for detecting AAA, and does not expose patients to radiation."
                                                                      Grade =
                                                                             GradeB
                                                                      Periodicity =
                                                                                   Nothing
                                                                      ICD =
                                                                           Some
                                                                             { Code =
                                                                                     "BW40ZZZ"
                                                                               Description =
                                                                                            "Ultrasonography of Abdomen" } })
                                                          No = Rejection NoGrade } }
                                     No =
                                         Decision
                                           { LogicalRules =
                                                           AND
                                                             (Singlet
                                                                (Age
                                                                   (GreaterThanOrEqual,
                                                                    Years 65M)),
                                                              Singlet
                                                                (Age
                                                                   (LowerThanOrEqual,
                                                                    Years 75M)))
                                             Branches =
                                                       { Yes = Rejection GradeI
                                                         No = Rejection NoGrade } } } }
                No =
                    Decision
                      { LogicalRules = Singlet (Sex Male)
                        Branches =
                                  { Yes =
                                         Decision
                                           { LogicalRules =
                                                           AND
                                                             (Singlet
                                                                (Age
                                                                   (GreaterThanOrEqual,
                                                                    Years 65M)),
                                                              Singlet
                                                                (Age
                                                                   (LowerThanOrEqual,
                                                                    Years 75M)))
                                             Branches =
                                                       { Yes =
                                                              Decision
                                                                { LogicalRules =
                                                                                OR
                                                                                  (Any
                                                                                     [Singlet
                                                                                        (MedicalCondition
                                                                                           (Other
                                                                                              "History of vascular aneurysms"));
                                                                                      Singlet
                                                                                        (MedicalCondition
                                                                                           (ICD
                                                                                              { Code =
                                                                                                      "I25.10"
                                                                                                Description =
                                                                                                             "Atherosclerotic heart disease of native coronary artery without angina pectoris" }));
                                                                                      Singlet
                                                                                        (MedicalCondition
                                                                                           (ICD
                                                                                              { Code =
                                                                                                      "I67.9"
                                                                                                Description =
                                                                                                             "Cerebrovascular disease, unspecified" }));
                                                                                      Singlet
                                                                                        (MedicalCondition
                                                                                           (ICD
                                                                                              { Code =
                                                                                                      "I70"
                                                                                                Description =
                                                                                                             "Atherosclerosis" }));
                                                                                      Singlet
                                                                                        (MedicalCondition
                                                                                           (ICD
                                                                                              { Code =
                                                                                                      "E78.00"
                                                                                                Description =
                                                                                                             "Pure hypercholesterolemia, unspecified" }));
                                                                                      Singlet
                                                                                        (MedicalCondition
                                                                                           (ICD
                                                                                              { Code =
                                                                                                      "I10"
                                                                                                Description =
                                                                                                             "Essential (primary) hypertension" }))],
                                                                                   Singlet
                                                                                     (MedicalCondition
                                                                                        (Other
                                                                                           "Family history abdominal aortic aneurysm in a first-degree relative")))
                                                                  Branches =
                                                                            { Yes =
                                                                                   GuidelineProposal
                                                                                     (SimpleRecommendation
                                                                                        { ID =
                                                                                              "BW40ZZZ"
                                                                                          Title =
                                                                                                 "Abdomen Ultrasonography"
                                                                                          OneLiner =
                                                                                                    "Although rare, the risk for death associated to the rupture of the AAA is as high as 81%."
                                                                                          Category =
                                                                                                    Screening
                                                                                          Importance =
                                                                                                      LifeSaving
                                                                                          Description =
                                                                                                       "An abdominal aortic aneurysm (AAA) is a bulge or swelling in the aorta, the main blood vessel that runs from the heart down through the chest and tummy. An AAA can be dangerous if it is not spotted early on. It can get bigger over time and could burst (rupture), causing life-threatening bleeding."
                                                                                          Why =
                                                                                               "Risk factors for AAA include older age, male sex, smoking, and having a first-degree relative with an AAA."
                                                                                          What =
                                                                                                "Abdominal duplex ultrasonography is the standard approach for AAA screening."
                                                                                          ScreeningRisks =
                                                                                                          "Screening can pick up an AAA before it bursts. If an AAA is found, you can choose to have regular scans to monitor it or surgery to stop it bursting. The screening test is very quick, painless and reliable. Research suggests it can halve the risk of dying from an AAA."
                                                                                          ScreeningBenefits =
                                                                                                             "Screening with ultrasonography is noninvasive, is simple to perform, has high sensitivity and specificity for detecting AAA, and does not expose patients to radiation."
                                                                                          Grade =
                                                                                                 GradeC
                                                                                          Periodicity =
                                                                                                       Nothing
                                                                                          ICD =
                                                                                               Some
                                                                                                 { Code =
                                                                                                         "BW40ZZZ"
                                                                                                   Description =
                                                                                                                "Ultrasonography of Abdomen" } })
                                                                              No =
                                                                                  Rejection
                                                                                    NoGrade } }
                                                         No = Rejection NoGrade } }
                                    No = Rejection GradeD } } } }