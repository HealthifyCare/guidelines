Decision
  { LogicalRules = Singlet (Sex Female)
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       OR
                                         (Singlet
                                            (MedicalCondition
                                               (ICD
                                                  { Code = "Z33.1"
                                                    Description =
                                                                 "Pregnant state, incidental" })),
                                          AND
                                            (Singlet
                                               (MedicalCondition
                                                  (Other "postpartum")),
                                             Singlet
                                               (Biometric
                                                  (Specified "POSTPARTUM",
                                                   LowerThan,
                                                   { Value = 1M
                                                     UoM = Some "years" }))))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            Singlet
                                                              (MedicalCondition
                                                                 (ICD
                                                                    { Code =
                                                                            "F33"
                                                                      Description =
                                                                                   "Major depressive disorder, recurrent" }))
                                              Branches =
                                                        { Yes =
                                                               Rejection NoGrade
                                                          No =
                                                              Decision
                                                                { LogicalRules =
                                                                                OR
                                                                                  (Singlet
                                                                                     (Age
                                                                                        (LowerThanOrEqual,
                                                                                         Years
                                                                                           19M)),
                                                                                   OR
                                                                                     (Singlet
                                                                                        (MedicalCondition
                                                                                           (ICD
                                                                                              { Code =
                                                                                                      "Z86.59"
                                                                                                Description =
                                                                                                             "Personal history of other mental and behavioral disorders" })),
                                                                                      OR
                                                                                        (Singlet
                                                                                           (MedicalCondition
                                                                                              (Other
                                                                                                 "current depressive symptoms")),
                                                                                         OR
                                                                                           (Singlet
                                                                                              (MedicalCondition
                                                                                                 (ICD
                                                                                                    { Code =
                                                                                                            "Z63.32"
                                                                                                      Description =
                                                                                                                   "Other absence of family member" })),
                                                                                            OR
                                                                                              (Singlet
                                                                                                 (MedicalCondition
                                                                                                    (ICD
                                                                                                       { Code =
                                                                                                               "Z91.410"
                                                                                                         Description =
                                                                                                                      "Personal history of adult physical and sexual abuse" })),
                                                                                               OR
                                                                                                 (Singlet
                                                                                                    (MedicalCondition
                                                                                                       (ICD
                                                                                                          { Code =
                                                                                                                  "F41.9"
                                                                                                            Description =
                                                                                                                         "Anxiety disorder, unspecified" })),
                                                                                                  Singlet
                                                                                                    (MedicalCondition
                                                                                                       (ICD
                                                                                                          { Code =
                                                                                                                  "Z63.7"
                                                                                                            Description =
                                                                                                                         "Other stressful life events affecting family and household" }))))))))
                                                                  Branches =
                                                                            { Yes =
                                                                                   GuidelineProposal
                                                                                     (ComposedRecommendation
                                                                                        { ID =
                                                                                              "OR.00008"
                                                                                          Title =
                                                                                                 "Perinatal Depression"
                                                                                          OneLiner =
                                                                                                    "Perinatal depression is the occurrence of adepressive disorder during pregnancy or following childbirth."
                                                                                          Importance =
                                                                                                      WellBeing
                                                                                          Description =
                                                                                                       "Counseling interventions to prevent perinatal depression mainly include cognitive behavioral therapy and interpersonal therapy."
                                                                                          Relation =
                                                                                                    OR
                                                                                          RecommendationsList =
                                                                                                               [SimpleRecommendation
                                                                                                                  { ID =
                                                                                                                        "GZ58ZZZ"
                                                                                                                    Title =
                                                                                                                           "Cognitive-Behavioral Therapy"
                                                                                                                    OneLiner =
                                                                                                                              "As many as 1 in 7 women are affected by perinatal depression, which is the occurrence of a depressive disorder during pregnancy or following childbirth."
                                                                                                                    Category =
                                                                                                                              Screening
                                                                                                                    Importance =
                                                                                                                                WellBeing
                                                                                                                    Description =
                                                                                                                                 "Perinatal depression is the occurrence of a depressive disorder during pregnancy or following childbirth, and is one of the most common complications of pregnancy and the postpartum period. It is well established that perinatal depression can result in adverse short- and long-term effects on both the woman and child."
                                                                                                                    Why =
                                                                                                                         "Clinical risk factors that may be associated with the development of perinatal depression include a personal or family history of depression, history of physical or sexual abuse, having an unplanned or unwanted pregnancy, current stressful life events, pregestational or gestational diabetes, and complications during pregnancy (eg, preterm delivery or pregnancy loss). In addition, social factors such as low socioeconomic status, lack of social or financial support, and adolescent parenthood have also been shown to increase the risk of developing perinatal depression."
                                                                                                                    What =
                                                                                                                          "Cognitive behavioral therapy focuses on the concept that positive changes in mood and behavior can be achieved by addressing and managing negative thoughts, beliefs, and attitudes and by increasing positive events and activities. Common therapeutic techniques include patient education, goal-setting, interventions to identify and modify maladaptive thought patterns, and behavioral activation. One example of a cognitive behavioral approach is the “<a href="https://www.mothersandbabiesprogram.org/" target="_blank">Mothers and Babies</a>” program."
                                                                                                                    ScreeningRisks =
                                                                                                                                    "There is convincing evidence that counseling interventions, such as cognitive behavioral therapy and interpersonal therapy, are effective in preventing perinatal depression in those at increased
risk."
                                                                                                                    ScreeningBenefits =
                                                                                                                                       ""
                                                                                                                    Grade =
                                                                                                                           GradeB
                                                                                                                    Periodicity =
                                                                                                                                 Nothing
                                                                                                                    ICD =
                                                                                                                         Some
                                                                                                                           { Code =
                                                                                                                                   "GZ58ZZZ"
                                                                                                                             Description =
                                                                                                                                          "Individual Psychotherapy, Cognitive-Behavioral" } };
                                                                                                                SimpleRecommendation
                                                                                                                  { ID =
                                                                                                                        "GZ53ZZZ"
                                                                                                                    Title =
                                                                                                                           "Interpersonal Therapy"
                                                                                                                    OneLiner =
                                                                                                                              "As many as 1 in 7 women are affected by perinatal depression, which is the occurrence of a depressive disorder during pregnancy or following childbirth."
                                                                                                                    Category =
                                                                                                                              Screening
                                                                                                                    Importance =
                                                                                                                                WellBeing
                                                                                                                    Description =
                                                                                                                                 "Perinatal depression is the occurrence of a depressive disorder during pregnancy or following childbirth, and is one of the most common complications of pregnancy and the postpartum period. It is well established that perinatal depression can result in adverse short- and long-term effects on both the woman and child."
                                                                                                                    Why =
                                                                                                                         "Clinical risk factors that may be associated with the development of perinatal depression include a personal or family history of depression, history of physical or sexual abuse, having an unplanned or unwanted pregnancy, current stressful life events, pregestational or gestational diabetes, and complications during pregnancy (eg, preterm delivery or pregnancy loss). In addition, social factors such as low socioeconomic status, lack of social or financial support, and adolescent parenthood have also been shown to increase the risk of developing perinatal depression."
                                                                                                                    What =
                                                                                                                          "Interpersonal therapy focuses on treating interpersonal issues thought to contribute to the development or maintenance of psychological disorders. Common therapeutic techniques include the use of exploratory questions (ie, open-ended and clarifying questions), role-playing, decision analysis, and communication analysis. The Reach Out, Stand Strong, Essentials for New Mothers (ROSE) program is an example of an interpersonal therapy approach."
                                                                                                                    ScreeningRisks =
                                                                                                                                    "There is convincing evidence that counseling interventions, such as cognitive behavioral therapy and interpersonal therapy, are effective in preventing perinatal depression in those at increased
risk."
                                                                                                                    ScreeningBenefits =
                                                                                                                                       ""
                                                                                                                    Grade =
                                                                                                                           GradeB
                                                                                                                    Periodicity =
                                                                                                                                 Nothing
                                                                                                                    ICD =
                                                                                                                         Some
                                                                                                                           { Code =
                                                                                                                                   "GZ53ZZZ"
                                                                                                                             Description =
                                                                                                                                          "Individual Psychotherapy, Interpersonal" } }] })
                                                                              No =
                                                                                  Rejection
                                                                                    NoGrade } } } }
                                     No = Rejection NoGrade } }
                No = Rejection NoGrade } }