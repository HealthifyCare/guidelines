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
                                            (Other "first prenatal visit done"))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            AND
                                                              (Singlet
                                                                 (MedicalCondition
                                                                    (ICD
                                                                       { Code =
                                                                               "Z67.91"
                                                                         Description =
                                                                                      "Unspecified blood type, Rh negative" })),
                                                               Singlet
                                                                 (MedicalCondition
                                                                    (Other
                                                                       "unsensitized")))
                                              Branches =
                                                        { Yes =
                                                               Decision
                                                                 { LogicalRules =
                                                                                 Singlet
                                                                                   (MedicalCondition
                                                                                      (Other
                                                                                         "Rh(D) negative biological father"))
                                                                   Branches =
                                                                             { Yes =
                                                                                    Rejection
                                                                                      NoGrade
                                                                               No =
                                                                                   Decision
                                                                                     { LogicalRules =
                                                                                                     AND
                                                                                                       (Singlet
                                                                                                          (Biometric
                                                                                                             (Specified
                                                                                                                "WEEKS OF GESTATION",
                                                                                                              GreaterThanOrEqual,
                                                                                                              { Value =
                                                                                                                       24M
                                                                                                                UoM =
                                                                                                                     Some
                                                                                                                       "weeks" })),
                                                                                                        Singlet
                                                                                                          (Biometric
                                                                                                             (Specified
                                                                                                                "WEEKS OF GESTATION",
                                                                                                              LowerThanOrEqual,
                                                                                                              { Value =
                                                                                                                       28M
                                                                                                                UoM =
                                                                                                                     Some
                                                                                                                       "weeks" })))
                                                                                       Branches =
                                                                                                 { Yes =
                                                                                                        GuidelineProposal
                                                                                                          (SimpleRecommendation
                                                                                                             { ID =
                                                                                                                   "O36.01"
                                                                                                               Title =
                                                                                                                      "Rh Antibody Testing"
                                                                                                               OneLiner =
                                                                                                                         "Rh (D) blood typing and antibody testing prevents maternal sensitization and improves outcomes for newborns."
                                                                                                               Category =
                                                                                                                         Screening
                                                                                                               Importance =
                                                                                                                           LifeSaving
                                                                                                               Description =
                                                                                                                            "There are 4 main blood groups (types of blood) – A, B, AB and O. Your blood group is determined by the genes you inherit from your parents.
Each group can be either RhD positive or RhD negative, which means in total there are 8 blood groups. Pregnant women are always given a blood group test. This is because if the mother is RhD negative but the child has inherited RhD-positive blood from the father, it could cause the baby to develop complications if left untreated. In the case when your blood and the blood of your baby mix, your body will start making antibodies that can damage your baby's red blood cells, causing the baby to develop anemia or other problems."
                                                                                                               Why =
                                                                                                                    "Antibody testing is strongly recommended for all pregnant women during their first visit for pregnancy-related care.  Repeated antibody testing for unsensitized Rh (D)-negative women (unless the father is also known to be Rh [D]-negative) and intervention with Rh (D) immunoglobulin, as appropriate, provides additional benefit over a single test at the first prenatal visit in preventing maternal sensitization and improving outcomes for newborns."
                                                                                                               What =
                                                                                                                     "Antibody testing."
                                                                                                               ScreeningRisks =
                                                                                                                               ""
                                                                                                               ScreeningBenefits =
                                                                                                                                  ""
                                                                                                               Grade =
                                                                                                                      NoGrade
                                                                                                               Periodicity =
                                                                                                                            Nothing
                                                                                                               ICD =
                                                                                                                    Some
                                                                                                                      { Code =
                                                                                                                              "O36.01"
                                                                                                                        Description =
                                                                                                                                     "Maternal care for anti-D Rh antibodies" } })
                                                                                                   No =
                                                                                                       Rejection
                                                                                                         NoGrade } } } }
                                                          No = Rejection NoGrade } }
                                     No =
                                         GuidelineProposal
                                           (ComposedRecommendation
                                              { ID = "AR.00008"
                                                Title = "Rh(D) Testing"
                                                OneLiner =
                                                          "Rh (D) blood typing and antibody testing prevents maternal sensitization and improves outcomes for newborns."
                                                Importance = LifeSaving
                                                Description =
                                                             "Rh(D) blood typing and antibody testing are strongly recommended for all pregnant women during their first visit for pregnancy-related care."
                                                Relation = AND
                                                RecommendationsList =
                                                                     [SimpleRecommendation
                                                                        { ID =
                                                                              "Z01.83"
                                                                          Title =
                                                                                 "Blood Typing"
                                                                          OneLiner =
                                                                                    "Rh (D) blood typing and antibody testing prevents maternal sensitization and improves outcomes for newborns."
                                                                          Category =
                                                                                    Screening
                                                                          Importance =
                                                                                      LifeSaving
                                                                          Description =
                                                                                       "There are 4 main blood groups (types of blood) – A, B, AB and O. Your blood group is determined by the genes you inherit from your parents.
Each group can be either RhD positive or RhD negative, which means in total there are 8 blood groups. Pregnant women are always given a blood group test. This is because if the mother is RhD negative but the child has inherited RhD-positive blood from the father, it could cause the baby to develop complications if left untreated. In the case when your blood and the blood of your baby mix, your body will start making antibodies that can damage your baby's red blood cells, causing the baby to develop anemia or other problems."
                                                                          Why =
                                                                               "Rh (D) blood typing is strongly recommended for all pregnant women during their first visit for pregnancy-related care."
                                                                          What =
                                                                                "Blood typing."
                                                                          ScreeningRisks =
                                                                                          ""
                                                                          ScreeningBenefits =
                                                                                             ""
                                                                          Grade =
                                                                                 GradeA
                                                                          Periodicity =
                                                                                       Nothing
                                                                          ICD =
                                                                               Some
                                                                                 { Code =
                                                                                         "Z01.83"
                                                                                   Description =
                                                                                                "Encounter for blood typing" } };
                                                                      SimpleRecommendation
                                                                        { ID =
                                                                              "O36.01"
                                                                          Title =
                                                                                 "Rh Antibody Testing"
                                                                          OneLiner =
                                                                                    "Rh (D) blood typing and antibody testing prevents maternal sensitization and improves outcomes for newborns."
                                                                          Category =
                                                                                    Screening
                                                                          Importance =
                                                                                      LifeSaving
                                                                          Description =
                                                                                       "There are 4 main blood groups (types of blood) – A, B, AB and O. Your blood group is determined by the genes you inherit from your parents.
Each group can be either RhD positive or RhD negative, which means in total there are 8 blood groups. Pregnant women are always given a blood group test. This is because if the mother is RhD negative but the child has inherited RhD-positive blood from the father, it could cause the baby to develop complications if left untreated. In the case when your blood and the blood of your baby mix, your body will start making antibodies that can damage your baby's red blood cells, causing the baby to develop anemia or other problems."
                                                                          Why =
                                                                               "Antibody testing is strongly recommended for all pregnant women during their first visit for pregnancy-related care.  Repeated antibody testing for unsensitized Rh (D)-negative women (unless the father is also known to be Rh [D]-negative) and intervention with Rh (D) immunoglobulin, as appropriate, provides additional benefit over a single test at the first prenatal visit in preventing maternal sensitization and improving outcomes for newborns."
                                                                          What =
                                                                                "Antibody testing."
                                                                          ScreeningRisks =
                                                                                          ""
                                                                          ScreeningBenefits =
                                                                                             ""
                                                                          Grade =
                                                                                 GradeA
                                                                          Periodicity =
                                                                                       Nothing
                                                                          ICD =
                                                                               Some
                                                                                 { Code =
                                                                                         "O36.01"
                                                                                   Description =
                                                                                                "Maternal care for anti-D Rh antibodies" } }] }) } }
                No = Rejection NoGrade } }