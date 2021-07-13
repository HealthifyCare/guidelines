Decision
  { LogicalRules = Singlet (Age (LowerThan, Years 18M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (Age (GreaterThanOrEqual, Years 12M))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            OR
                                                              (Singlet
                                                                 (Sex Female),
                                                               OR
                                                                 (Singlet
                                                                    (Age
                                                                       (GreaterThan,
                                                                        Years
                                                                          14M)),
                                                                  OR
                                                                    (Singlet
                                                                       (Score
                                                                          (BMI,
                                                                           GreaterThan,
                                                                           25M)),
                                                                     OR
                                                                       (Singlet
                                                                          (MedicalCondition
                                                                             (Other
                                                                                "Hispanic")),
                                                                        OR
                                                                          (Singlet
                                                                             (MedicalCondition
                                                                                (ICD
                                                                                   { Code =
                                                                                           "Z81.8"
                                                                                     Description =
                                                                                                  "Family history of depression" })),
                                                                           OR
                                                                             (Any
                                                                                [Singlet
                                                                                   (MedicalCondition
                                                                                      (ICD
                                                                                         { Code =
                                                                                                 "Z86.59"
                                                                                           Description =
                                                                                                        "Prior episode of depression" }));
                                                                                 Singlet
                                                                                   (MedicalCondition
                                                                                      (ICD
                                                                                         { Code =
                                                                                                 "Z86.59"
                                                                                           Description =
                                                                                                        "Personal history of other mental and behavioral disorders - depression in youth" }));
                                                                                 Singlet
                                                                                   (MedicalCondition
                                                                                      (Other
                                                                                         "Chronic medical illness"))],
                                                                              OR
                                                                                (Any
                                                                                   [Singlet
                                                                                      (MedicalCondition
                                                                                         (ICD
                                                                                            { Code =
                                                                                                    "Z62.810"
                                                                                              Description =
                                                                                                           "Childhood abuse" }));
                                                                                    Singlet
                                                                                      (MedicalCondition
                                                                                         (ICD
                                                                                            { Code =
                                                                                                    "Z62.812"
                                                                                              Description =
                                                                                                           "Childhood neglect" }));
                                                                                    Singlet
                                                                                      (MedicalCondition
                                                                                         (ICD
                                                                                            { Code =
                                                                                                    "Z65.5"
                                                                                              Description =
                                                                                                           "Exposure to traumatic events (including natural disasters)" }));
                                                                                    Singlet
                                                                                      (MedicalCondition
                                                                                         (ICD
                                                                                            { Code =
                                                                                                    "Z63.4"
                                                                                              Description =
                                                                                                           "Loss of a loved one" }));
                                                                                    Singlet
                                                                                      (MedicalCondition
                                                                                         (ICD
                                                                                            { Code =
                                                                                                    "Z63.0"
                                                                                              Description =
                                                                                                           "Loss of romantic relationship" }));
                                                                                    Singlet
                                                                                      (MedicalCondition
                                                                                         (ICD
                                                                                            { Code =
                                                                                                    "Z63.8"
                                                                                              Description =
                                                                                                           "Family conflict" }))],
                                                                                 Any
                                                                                   [Singlet
                                                                                      (MedicalCondition
                                                                                         (Other
                                                                                            "Uncertainty about sexual orientation"));
                                                                                    Singlet
                                                                                      (MedicalCondition
                                                                                         (Other
                                                                                            "Low socioeconomic status"));
                                                                                    Singlet
                                                                                      (MedicalCondition
                                                                                         (Other
                                                                                            "Poor academic performance"))])))))))
                                              Branches =
                                                        { Yes =
                                                               GuidelineProposal
                                                                 (ComposedRecommendation
                                                                    { ID =
                                                                          "OR.00009"
                                                                      Title =
                                                                             "Youth Depression"
                                                                      OneLiner =
                                                                                "Among children and adolescents aged 8 to 15 years, 2% of boys and 4% of girls reported having depression in the past year."
                                                                      Importance =
                                                                                  WellBeing
                                                                      Description =
                                                                                   "Two of the most widely used and documented screening instruments are the Patient Health Questionnaire for Adolescents and the primary care version of the Beck Depression Inventory."
                                                                      Relation =
                                                                                OR
                                                                      RecommendationsList =
                                                                                           [SimpleRecommendation
                                                                                              { ID =
                                                                                                    "R.00046"
                                                                                                Title =
                                                                                                       "PHQ-A"
                                                                                                OneLiner =
                                                                                                          "Among children and adolescents aged 8 to
15 years, 2% of boys and 4% of girls reported having
depression in the past year."
                                                                                                Category =
                                                                                                          Screening
                                                                                                Importance =
                                                                                                            WellBeing
                                                                                                Description =
                                                                                                             "Depression is a leading cause of disability in the United States. Children and adolescents with MDD typically have functional impairments in their performance at school or work, as well as in their interactions with their families and peers. Depression can also negatively affect the developmental trajectories of affected youth. Major depressive disorder in children and adolescents is strongly associated with recurrent depression in adulthood; other mental disorders; and increased risk for suicidal ideation, suicide attempts, and suicide completion."
                                                                                                Why =
                                                                                                     "Risk factors for depression include female sex, older age, family history of depression, prior episode of depression, other mental health or behavioral problems, chronic medical illness, overweight and obesity, Hispanic race/ethnicity, childhood abuse or neglect, exposure to traumatic events (including natural disasters), loss of a loved one or romantic relationship, family conflict, uncertainty about sexual orientation, low socioeconomic status, and poor academic performance."
                                                                                                What =
                                                                                                      "Patient Health Questionnaire for Adolescents (PHQ-A). The initial screening is followed
by a second phase in which skilled clinicians take
into account contextual factors surrounding the patient's current situation, through either additional probing or a formal diagnostic interview."
                                                                                                ScreeningRisks =
                                                                                                                "Medication, Psychotherapy, combined therapy or collaborative care are treatment approaches which are effective  in reducing the severity of depression thus improving the simptoms and performance."
                                                                                                ScreeningBenefits =
                                                                                                                   "Potential harms of screening are low and are associated to the social stigma of association with depression."
                                                                                                Grade =
                                                                                                       GradeB
                                                                                                Periodicity =
                                                                                                             Nothing
                                                                                                ICD =
                                                                                                     None };
                                                                                            SimpleRecommendation
                                                                                              { ID =
                                                                                                    "R.00047"
                                                                                                Title =
                                                                                                       "BDI"
                                                                                                OneLiner =
                                                                                                          "Among children and adolescents aged 8 to
15 years, 2% of boys and 4% of girls reported having
depression in the past year."
                                                                                                Category =
                                                                                                          Screening
                                                                                                Importance =
                                                                                                            WellBeing
                                                                                                Description =
                                                                                                             "Depression is a leading cause of disability in the United States. Children and adolescents with MDD typically have functional impairments in their performance at school or work, as well as in their interactions with their families and peers. Depression can also negatively affect the developmental trajectories of affected youth. Major depressive disorder in children and adolescents is strongly associated with recurrent depression in adulthood; other mental disorders; and increased risk for suicidal ideation, suicide attempts, and suicide completion."
                                                                                                Why =
                                                                                                     "Risk factors for depression include female sex, older age, family history of depression, prior episode of depression, other mental health or behavioral problems, chronic medical illness, overweight and obesity, Hispanic race/ethnicity, childhood abuse or neglect, exposure to traumatic events (including natural disasters), loss of a loved one or romantic relationship, family conflict, uncertainty about sexual orientation, low socioeconomic status, and poor academic performance."
                                                                                                What =
                                                                                                      "The primary care version of the Beck Depression Inventory. The initial screening is followed
by a second phase in which skilled clinicians take
into account contextual factors surrounding the patient's current situation, through either additional probing or a formal diagnostic interview."
                                                                                                ScreeningRisks =
                                                                                                                "Medication, Psychotherapy, combined therapy or collaborative care are treatment approaches which are effective  in reducing the severity of depression thus improving the simptoms and performance."
                                                                                                ScreeningBenefits =
                                                                                                                   "Potential harms of screening are low and are associated to the social stigma of association with depression."
                                                                                                Grade =
                                                                                                       GradeB
                                                                                                Periodicity =
                                                                                                             Nothing
                                                                                                ICD =
                                                                                                     None }] })
                                                          No = Rejection NoGrade } }
                                     No = Rejection GradeI } }
                No = Rejection NoGrade } }