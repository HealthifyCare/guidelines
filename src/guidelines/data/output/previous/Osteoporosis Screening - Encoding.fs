Decision
  { LogicalRules = Singlet (Sex Female)
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (Age (GreaterThanOrEqual, Years 65M))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            OR
                                                              (Singlet
                                                                 (MedicalCondition
                                                                    (Other
                                                                       "Metabolic bone disease")),
                                                               OR
                                                                 (Singlet
                                                                    (MedicalCondition
                                                                       (Other
                                                                          "Untreated hyperthyroidism")),
                                                                  OR
                                                                    (Any
                                                                       [Singlet
                                                                          (MedicalCondition
                                                                             (ICD
                                                                                { Code =
                                                                                        "Z79.5"
                                                                                  Description =
                                                                                               "Long term (current) use of steroids" }));
                                                                        Singlet
                                                                          (MedicalCondition
                                                                             (ICD
                                                                                { Code =
                                                                                        "Z79.811"
                                                                                  Description =
                                                                                               "Long term (current) use of aromatase inhibitors" }));
                                                                        Singlet
                                                                          (MedicalCondition
                                                                             (ICD
                                                                                { Code =
                                                                                        "Z79.818"
                                                                                  Description =
                                                                                               "Long term (current) use of other agents affecting estrogen receptors and estrogen levels" }))],
                                                                     Singlet
                                                                       (MedicalCondition
                                                                          (Other
                                                                             "Personal history of low-trauma fractures")))))
                                              Branches =
                                                        { Yes =
                                                               Rejection NoGrade
                                                          No =
                                                              GuidelineProposal
                                                                (ComposedRecommendation
                                                                   { ID =
                                                                         "OR.00007"
                                                                     Title =
                                                                            "Osteoporosis"
                                                                     OneLiner =
                                                                               "In the United States, the estimated prevalence of osteoporosis among the community-dwelling population 50 years and older in 2010 was 10.3% (10.2 million adults), based on National Health and Nutrition Examination Survey data."
                                                                     Importance =
                                                                                 WellBeing
                                                                     Description =
                                                                                  "These are the most common bone measurement screening tests for osteoporosis. Advantages of each one are presented in their description."
                                                                     Relation =
                                                                               OR
                                                                     RecommendationsList =
                                                                                          [SimpleRecommendation
                                                                                             { ID =
                                                                                                   "R.00032"
                                                                                               Title =
                                                                                                      "Central DXA"
                                                                                               OneLiner =
                                                                                                         "21% to 30% of patients who experience a hip fracture die within 1 year"
                                                                                               Category =
                                                                                                         Screening
                                                                                               Importance =
                                                                                                           WellBeing
                                                                                               Description =
                                                                                                            "Osteoporosis is a health condition that weakens bones, making them fragile and more likely to break. It develops slowly over several years and is often only diagnosed when a fall or sudden impact causes a bone to break (fracture). The most common injuries in people with osteoporosis are: broken wrist, broken hip, and broken spinal bones (vertebrae).
However, breaks can also happen in other bones, such as in the arm or pelvis. Sometimes a cough or sneeze can cause a broken rib or the partial collapse of one of the bones of the spine.
Osteoporosis is not usually painful until a bone is broken, but broken bones in the spine are a common cause of long-term pain."
                                                                                               Why =
                                                                                                    "This recommendation applies to older adults without a history of low-trauma fractures and without conditions that may cause secondary osteoporosis (such as metabolic bone disease or untreated hyperthyroidism) and patients without conditions that may increase their risk of falls. This recommendation does not apply to persons who take long-term medications that may cause secondary osteoporosis (eg, glucocorticoids, aromatase inhibitors, or gonadotropin-releasing hormone agonists)."
                                                                                               What =
                                                                                                     "Central Dual-energy X-ray
Absorptiometry (DXA) of the hip and lumbar spine. DXA is the most commonly used test, and compared to other tests, provides measurement of bone mineral density (BMD). Most treatment guidelines use central DXA to define osteoporosis and the threshold at which to start drug therapies to prevent osteoporotic fractures."
                                                                                               ScreeningRisks =
                                                                                                               ""
                                                                                               ScreeningBenefits =
                                                                                                                  "Screening does not seem to impact anxiety and quality of life. Additional potential harms of screening for osteoporosis include false-positive test results, which can lead to unnecessary treatment, and false-negative test results."
                                                                                               Grade =
                                                                                                      GradeB
                                                                                               Periodicity =
                                                                                                            Nothing
                                                                                               ICD =
                                                                                                    None };
                                                                                           SimpleRecommendation
                                                                                             { ID =
                                                                                                   "R.00033"
                                                                                               Title =
                                                                                                      "Peripheral DXA"
                                                                                               OneLiner =
                                                                                                         "21% to 30% of patients who experience a hip fracture die within 1 year"
                                                                                               Category =
                                                                                                         Screening
                                                                                               Importance =
                                                                                                           WellBeing
                                                                                               Description =
                                                                                                            "Osteoporosis is a health condition that weakens bones, making them fragile and more likely to break. It develops slowly over several years and is often only diagnosed when a fall or sudden impact causes a bone to break (fracture). The most common injuries in people with osteoporosis are: broken wrist, broken hip, and broken spinal bones (vertebrae).
However, breaks can also happen in other bones, such as in the arm or pelvis. Sometimes a cough or sneeze can cause a broken rib or the partial collapse of one of the bones of the spine.
Osteoporosis is not usually painful until a bone is broken, but broken bones in the spine are a common cause of long-term pain."
                                                                                               Why =
                                                                                                    "This recommendation applies to older adults without a history of low-trauma fractures and without conditions that may cause secondary osteoporosis (such as metabolic bone disease or untreated hyperthyroidism) and patients without conditions that may increase their risk of falls. This recommendation does not apply to persons who take long-term medications that may cause secondary osteoporosis (eg, glucocorticoids, aromatase inhibitors, or gonadotropin-releasing hormone agonists)."
                                                                                               What =
                                                                                                     "Peripheral Dual-energy X-ray Absorptiometry (DXA). Peripheral DXA measures BMD at the lower forearm and heel. While having similar accuracy to that of central DXA, peripheral DXA is measured
with portable devices and may be less costly and more accessible than central DXA measurement."
                                                                                               ScreeningRisks =
                                                                                                               ""
                                                                                               ScreeningBenefits =
                                                                                                                  "Screening does not seem to impact anxiety and quality of life. Additional potential harms of screening for osteoporosis include false-positive test results, which can lead to unnecessary treatment, and false-negative test results."
                                                                                               Grade =
                                                                                                      GradeB
                                                                                               Periodicity =
                                                                                                            Nothing
                                                                                               ICD =
                                                                                                    None };
                                                                                           SimpleRecommendation
                                                                                             { ID =
                                                                                                   "R.00034"
                                                                                               Title =
                                                                                                      "QUS"
                                                                                               OneLiner =
                                                                                                         "21% to 30% of patients who experience a hip fracture die within 1 year"
                                                                                               Category =
                                                                                                         Screening
                                                                                               Importance =
                                                                                                           WellBeing
                                                                                               Description =
                                                                                                            "Osteoporosis is a health condition that weakens bones, making them fragile and more likely to break. It develops slowly over several years and is often only diagnosed when a fall or sudden impact causes a bone to break (fracture). The most common injuries in people with osteoporosis are: broken wrist, broken hip, and broken spinal bones (vertebrae).
However, breaks can also happen in other bones, such as in the arm or pelvis. Sometimes a cough or sneeze can cause a broken rib or the partial collapse of one of the bones of the spine.
Osteoporosis is not usually painful until a bone is broken, but broken bones in the spine are a common cause of long-term pain."
                                                                                               Why =
                                                                                                    "This recommendation applies to older adults without a history of low-trauma fractures and without conditions that may cause secondary osteoporosis (such as metabolic bone disease or untreated hyperthyroidism) and patients without conditions that may increase their risk of falls. This recommendation does not apply to persons who take long-term medications that may cause secondary osteoporosis (eg, glucocorticoids, aromatase inhibitors, or gonadotropin-releasing hormone agonists)."
                                                                                               What =
                                                                                                     "Quantitative Ultrasound (QUS). QUS evaluates peripheral bone sites (most commonly, the calcaneus) and has similar accuracy in predicting fracture risk as DXA, while avoiding the risk of radiation exposure. However, it does not measure bone mineral density (BMD), and cannot be routinely used to initiate treatment without further DXA measurement. QUS is measured with portable devices and may be less costly and more accessible
than central DXA measurement."
                                                                                               ScreeningRisks =
                                                                                                               ""
                                                                                               ScreeningBenefits =
                                                                                                                  "Screening does not seem to impact anxiety and quality of life. Additional potential harms of screening for osteoporosis include false-positive test results, which can lead to unnecessary treatment, and false-negative test results."
                                                                                               Grade =
                                                                                                      GradeB
                                                                                               Periodicity =
                                                                                                            Nothing
                                                                                               ICD =
                                                                                                    None }] }) } }
                                     No =
                                         Decision
                                           { LogicalRules =
                                                           Singlet
                                                             (MedicalCondition
                                                                (ICD
                                                                   { Code =
                                                                           "N95.1"
                                                                     Description =
                                                                                  "Menopausal and female climacteric states" }))
                                             Branches =
                                                       { Yes =
                                                              Decision
                                                                { LogicalRules =
                                                                                OR
                                                                                  (Singlet
                                                                                     (MedicalCondition
                                                                                        (Other
                                                                                           "Parental history of hip fracture")),
                                                                                   OR
                                                                                     (Singlet
                                                                                        (MedicalCondition
                                                                                           (ICD
                                                                                              { Code =
                                                                                                      "F10.10"
                                                                                                Description =
                                                                                                             "Alcohol abuse, uncomplicated" })),
                                                                                      OR
                                                                                        (Singlet
                                                                                           (MedicalCondition
                                                                                              (ICD
                                                                                                 { Code =
                                                                                                         "F17.200"
                                                                                                   Description =
                                                                                                                "Nicotine dependence, unspecified, uncomplicated" })),
                                                                                         Singlet
                                                                                           (Score
                                                                                              (BMI,
                                                                                               LowerThanOrEqual,
                                                                                               18.5M)))))
                                                                  Branches =
                                                                            { Yes =
                                                                                   Decision
                                                                                     { LogicalRules =
                                                                                                     OR
                                                                                                       (AND
                                                                                                          (OR
                                                                                                             (Singlet
                                                                                                                (MedicalCondition
                                                                                                                   (ICD
                                                                                                                      { Code =
                                                                                                                              "Z79.890"
                                                                                                                        Description =
                                                                                                                                     "Current estrogen use" })),
                                                                                                              Not
                                                                                                                (Singlet
                                                                                                                   (MedicalCondition
                                                                                                                      (ICD
                                                                                                                         { Code =
                                                                                                                                 "Z79.890"
                                                                                                                           Description =
                                                                                                                                        "Current estrogen use" })))),
                                                                                                           Singlet
                                                                                                             (Score
                                                                                                                (ORAI,
                                                                                                                 GreaterThanOrEqual,
                                                                                                                 9M))),
                                                                                                        OR
                                                                                                          (AND
                                                                                                             (OR
                                                                                                                (Singlet
                                                                                                                   (MedicalCondition
                                                                                                                      (Other
                                                                                                                         "Prior low-impact fracture")),
                                                                                                                 Not
                                                                                                                   (Singlet
                                                                                                                      (MedicalCondition
                                                                                                                         (Other
                                                                                                                            "Prior low-impact fracture")))),
                                                                                                              Singlet
                                                                                                                (Score
                                                                                                                   (OSIRIS,
                                                                                                                    LowerThan,
                                                                                                                    1M))),
                                                                                                           OR
                                                                                                             (AND
                                                                                                                (OR
                                                                                                                   (Singlet
                                                                                                                      (MedicalCondition
                                                                                                                         (Other
                                                                                                                            "Black")),
                                                                                                                    Not
                                                                                                                      (Singlet
                                                                                                                         (MedicalCondition
                                                                                                                            (Other
                                                                                                                               "Black")))),
                                                                                                                 AND
                                                                                                                   (OR
                                                                                                                      (Singlet
                                                                                                                         (MedicalCondition
                                                                                                                            (ICD
                                                                                                                               { Code =
                                                                                                                                       "M06.9"
                                                                                                                                 Description =
                                                                                                                                              "Rheumatoid arthritis, unspecified" })),
                                                                                                                       Not
                                                                                                                         (Singlet
                                                                                                                            (MedicalCondition
                                                                                                                               (ICD
                                                                                                                                  { Code =
                                                                                                                                          "M06.9"
                                                                                                                                    Description =
                                                                                                                                                 "Rheumatoid arthritis, unspecified" })))),
                                                                                                                    AND
                                                                                                                      (OR
                                                                                                                         (Singlet
                                                                                                                            (MedicalCondition
                                                                                                                               (Other
                                                                                                                                  "Z79.890 Ever estrogen use")),
                                                                                                                          Not
                                                                                                                            (Singlet
                                                                                                                               (MedicalCondition
                                                                                                                                  (Other
                                                                                                                                     "Z79.890 Ever estrogen use")))),
                                                                                                                       AND
                                                                                                                         (Singlet
                                                                                                                            (Biometric
                                                                                                                               (Specified
                                                                                                                                  "Nontraumatic rib/wrist/hip fractures",
                                                                                                                                GreaterThanOrEqual,
                                                                                                                                { Value =
                                                                                                                                         0M
                                                                                                                                  UoM =
                                                                                                                                       None })),
                                                                                                                          Singlet
                                                                                                                            (Score
                                                                                                                               (SCORE,
                                                                                                                                GreaterThanOrEqual,
                                                                                                                                6M)))))),
                                                                                                              OR
                                                                                                                (Singlet
                                                                                                                   (Score
                                                                                                                      (OST,
                                                                                                                       LowerThan,
                                                                                                                       2M)),
                                                                                                                 Singlet
                                                                                                                   (MedicalCondition
                                                                                                                      (Other
                                                                                                                         "FRAX greater than or equal to 9.3"))))))
                                                                                       Branches =
                                                                                                 { Yes =
                                                                                                        Decision
                                                                                                          { LogicalRules =
                                                                                                                          OR
                                                                                                                            (Singlet
                                                                                                                               (MedicalCondition
                                                                                                                                  (Other
                                                                                                                                     "Metabolic bone disease")),
                                                                                                                             OR
                                                                                                                               (Singlet
                                                                                                                                  (MedicalCondition
                                                                                                                                     (Other
                                                                                                                                        "Untreated hyperthyroidism")),
                                                                                                                                OR
                                                                                                                                  (Any
                                                                                                                                     [Singlet
                                                                                                                                        (MedicalCondition
                                                                                                                                           (ICD
                                                                                                                                              { Code =
                                                                                                                                                      "Z79.5"
                                                                                                                                                Description =
                                                                                                                                                             "Long term (current) use of steroids" }));
                                                                                                                                      Singlet
                                                                                                                                        (MedicalCondition
                                                                                                                                           (ICD
                                                                                                                                              { Code =
                                                                                                                                                      "Z79.811"
                                                                                                                                                Description =
                                                                                                                                                             "Long term (current) use of aromatase inhibitors" }));
                                                                                                                                      Singlet
                                                                                                                                        (MedicalCondition
                                                                                                                                           (ICD
                                                                                                                                              { Code =
                                                                                                                                                      "Z79.818"
                                                                                                                                                Description =
                                                                                                                                                             "Long term (current) use of other agents affecting estrogen receptors and estrogen levels" }))],
                                                                                                                                   Singlet
                                                                                                                                     (MedicalCondition
                                                                                                                                        (Other
                                                                                                                                           "Personal history of low-trauma fractures")))))
                                                                                                            Branches =
                                                                                                                      { Yes =
                                                                                                                             Rejection
                                                                                                                               NoGrade
                                                                                                                        No =
                                                                                                                            GuidelineProposal
                                                                                                                              (ComposedRecommendation
                                                                                                                                 { ID =
                                                                                                                                       "OR.00007"
                                                                                                                                   Title =
                                                                                                                                          "Osteoporosis"
                                                                                                                                   OneLiner =
                                                                                                                                             "In the United States, the estimated prevalence of osteoporosis among the community-dwelling population 50 years and older in 2010 was 10.3% (10.2 million adults), based on National Health and Nutrition Examination Survey data."
                                                                                                                                   Importance =
                                                                                                                                               WellBeing
                                                                                                                                   Description =
                                                                                                                                                "These are the most common bone measurement screening tests for osteoporosis. Advantages of each one are presented in their description."
                                                                                                                                   Relation =
                                                                                                                                             OR
                                                                                                                                   RecommendationsList =
                                                                                                                                                        [SimpleRecommendation
                                                                                                                                                           { ID =
                                                                                                                                                                 "R.00032"
                                                                                                                                                             Title =
                                                                                                                                                                    "Central DXA"
                                                                                                                                                             OneLiner =
                                                                                                                                                                       "21% to 30% of patients who experience a hip fracture die within 1 year"
                                                                                                                                                             Category =
                                                                                                                                                                       Screening
                                                                                                                                                             Importance =
                                                                                                                                                                         WellBeing
                                                                                                                                                             Description =
                                                                                                                                                                          "Osteoporosis is a health condition that weakens bones, making them fragile and more likely to break. It develops slowly over several years and is often only diagnosed when a fall or sudden impact causes a bone to break (fracture). The most common injuries in people with osteoporosis are: broken wrist, broken hip, and broken spinal bones (vertebrae).
However, breaks can also happen in other bones, such as in the arm or pelvis. Sometimes a cough or sneeze can cause a broken rib or the partial collapse of one of the bones of the spine.
Osteoporosis is not usually painful until a bone is broken, but broken bones in the spine are a common cause of long-term pain."
                                                                                                                                                             Why =
                                                                                                                                                                  "This recommendation applies to older adults without a history of low-trauma fractures and without conditions that may cause secondary osteoporosis (such as metabolic bone disease or untreated hyperthyroidism) and patients without conditions that may increase their risk of falls. This recommendation does not apply to persons who take long-term medications that may cause secondary osteoporosis (eg, glucocorticoids, aromatase inhibitors, or gonadotropin-releasing hormone agonists)."
                                                                                                                                                             What =
                                                                                                                                                                   "Central Dual-energy X-ray
Absorptiometry (DXA) of the hip and lumbar spine. DXA is the most commonly used test, and compared to other tests, provides measurement of bone mineral density (BMD). Most treatment guidelines use central DXA to define osteoporosis and the threshold at which to start drug therapies to prevent osteoporotic fractures."
                                                                                                                                                             ScreeningRisks =
                                                                                                                                                                             ""
                                                                                                                                                             ScreeningBenefits =
                                                                                                                                                                                "Screening does not seem to impact anxiety and quality of life. Additional potential harms of screening for osteoporosis include false-positive test results, which can lead to unnecessary treatment, and false-negative test results."
                                                                                                                                                             Grade =
                                                                                                                                                                    GradeB
                                                                                                                                                             Periodicity =
                                                                                                                                                                          Nothing
                                                                                                                                                             ICD =
                                                                                                                                                                  None };
                                                                                                                                                         SimpleRecommendation
                                                                                                                                                           { ID =
                                                                                                                                                                 "R.00033"
                                                                                                                                                             Title =
                                                                                                                                                                    "Peripheral DXA"
                                                                                                                                                             OneLiner =
                                                                                                                                                                       "21% to 30% of patients who experience a hip fracture die within 1 year"
                                                                                                                                                             Category =
                                                                                                                                                                       Screening
                                                                                                                                                             Importance =
                                                                                                                                                                         WellBeing
                                                                                                                                                             Description =
                                                                                                                                                                          "Osteoporosis is a health condition that weakens bones, making them fragile and more likely to break. It develops slowly over several years and is often only diagnosed when a fall or sudden impact causes a bone to break (fracture). The most common injuries in people with osteoporosis are: broken wrist, broken hip, and broken spinal bones (vertebrae).
However, breaks can also happen in other bones, such as in the arm or pelvis. Sometimes a cough or sneeze can cause a broken rib or the partial collapse of one of the bones of the spine.
Osteoporosis is not usually painful until a bone is broken, but broken bones in the spine are a common cause of long-term pain."
                                                                                                                                                             Why =
                                                                                                                                                                  "This recommendation applies to older adults without a history of low-trauma fractures and without conditions that may cause secondary osteoporosis (such as metabolic bone disease or untreated hyperthyroidism) and patients without conditions that may increase their risk of falls. This recommendation does not apply to persons who take long-term medications that may cause secondary osteoporosis (eg, glucocorticoids, aromatase inhibitors, or gonadotropin-releasing hormone agonists)."
                                                                                                                                                             What =
                                                                                                                                                                   "Peripheral Dual-energy X-ray Absorptiometry (DXA). Peripheral DXA measures BMD at the lower forearm and heel. While having similar accuracy to that of central DXA, peripheral DXA is measured
with portable devices and may be less costly and more accessible than central DXA measurement."
                                                                                                                                                             ScreeningRisks =
                                                                                                                                                                             ""
                                                                                                                                                             ScreeningBenefits =
                                                                                                                                                                                "Screening does not seem to impact anxiety and quality of life. Additional potential harms of screening for osteoporosis include false-positive test results, which can lead to unnecessary treatment, and false-negative test results."
                                                                                                                                                             Grade =
                                                                                                                                                                    GradeB
                                                                                                                                                             Periodicity =
                                                                                                                                                                          Nothing
                                                                                                                                                             ICD =
                                                                                                                                                                  None };
                                                                                                                                                         SimpleRecommendation
                                                                                                                                                           { ID =
                                                                                                                                                                 "R.00034"
                                                                                                                                                             Title =
                                                                                                                                                                    "QUS"
                                                                                                                                                             OneLiner =
                                                                                                                                                                       "21% to 30% of patients who experience a hip fracture die within 1 year"
                                                                                                                                                             Category =
                                                                                                                                                                       Screening
                                                                                                                                                             Importance =
                                                                                                                                                                         WellBeing
                                                                                                                                                             Description =
                                                                                                                                                                          "Osteoporosis is a health condition that weakens bones, making them fragile and more likely to break. It develops slowly over several years and is often only diagnosed when a fall or sudden impact causes a bone to break (fracture). The most common injuries in people with osteoporosis are: broken wrist, broken hip, and broken spinal bones (vertebrae).
However, breaks can also happen in other bones, such as in the arm or pelvis. Sometimes a cough or sneeze can cause a broken rib or the partial collapse of one of the bones of the spine.
Osteoporosis is not usually painful until a bone is broken, but broken bones in the spine are a common cause of long-term pain."
                                                                                                                                                             Why =
                                                                                                                                                                  "This recommendation applies to older adults without a history of low-trauma fractures and without conditions that may cause secondary osteoporosis (such as metabolic bone disease or untreated hyperthyroidism) and patients without conditions that may increase their risk of falls. This recommendation does not apply to persons who take long-term medications that may cause secondary osteoporosis (eg, glucocorticoids, aromatase inhibitors, or gonadotropin-releasing hormone agonists)."
                                                                                                                                                             What =
                                                                                                                                                                   "Quantitative Ultrasound (QUS). QUS evaluates peripheral bone sites (most commonly, the calcaneus) and has similar accuracy in predicting fracture risk as DXA, while avoiding the risk of radiation exposure. However, it does not measure bone mineral density (BMD), and cannot be routinely used to initiate treatment without further DXA measurement. QUS is measured with portable devices and may be less costly and more accessible
than central DXA measurement."
                                                                                                                                                             ScreeningRisks =
                                                                                                                                                                             ""
                                                                                                                                                             ScreeningBenefits =
                                                                                                                                                                                "Screening does not seem to impact anxiety and quality of life. Additional potential harms of screening for osteoporosis include false-positive test results, which can lead to unnecessary treatment, and false-negative test results."
                                                                                                                                                             Grade =
                                                                                                                                                                    GradeB
                                                                                                                                                             Periodicity =
                                                                                                                                                                          Nothing
                                                                                                                                                             ICD =
                                                                                                                                                                  None }] }) } }
                                                                                                   No =
                                                                                                       Rejection
                                                                                                         NoGrade } }
                                                                              No =
                                                                                  Rejection
                                                                                    NoGrade } }
                                                         No = Rejection NoGrade } } } }
                No = Rejection GradeI } }