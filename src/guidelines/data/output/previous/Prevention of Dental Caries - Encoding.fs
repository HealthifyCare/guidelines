Decision
  { LogicalRules =
                  AND
                    (Singlet (MedicalCondition (Other "Have kids")),
                     Singlet
                       (Biometric
                          (Specified "PROGENY AGE", LowerThanOrEqual,
                           { Value = 5M
                             UoM = Some "years" })))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (MedicalCondition
                                            (Other
                                               "water supply deficient in fluoride"))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            Singlet
                                                              (Biometric
                                                                 (Specified
                                                                    "PROGENY AGE",
                                                                  GreaterThan,
                                                                  { Value = 0.5M
                                                                    UoM =
                                                                         Some
                                                                           "years" }))
                                              Branches =
                                                        { Yes =
                                                               Decision
                                                                 { LogicalRules =
                                                                                 Singlet
                                                                                   (MedicalCondition
                                                                                      (Other
                                                                                         "primary tooth eruption"))
                                                                   Branches =
                                                                             { Yes =
                                                                                    GuidelineProposal
                                                                                      (ComposedRecommendation
                                                                                         { ID =
                                                                                               "AR.00007"
                                                                                           Title =
                                                                                                  "Dental Caries"
                                                                                           OneLiner =
                                                                                                     "These recommendations apply to children age 5 years and younger."
                                                                                           Importance =
                                                                                                       WellBeing
                                                                                           Description =
                                                                                                        "Oral fluoride supplementation prevents dental caries in children with inadequate water fluoridation. All children with erupted primary teeth can benefit from the periodic application of fluoride varnish, regardless of the levels of fluoride in their water."
                                                                                           Relation =
                                                                                                     AND
                                                                                           RecommendationsList =
                                                                                                                [SimpleRecommendation
                                                                                                                   { ID =
                                                                                                                         "Z29.3"
                                                                                                                     Title =
                                                                                                                            "Fluoride Supplementation"
                                                                                                                     OneLiner =
                                                                                                                               "Children living in communities with fluoridated tap water have fewer cavities than children whose water is not fluoridated. <a href="https://www.cdc.gov/oralhealth/basics/childrens-oral-health/" target="_blank"><i>CDC</i></a>."
                                                                                                                     Category =
                                                                                                                               Treatment
                                                                                                                     Importance =
                                                                                                                                 WellBeing
                                                                                                                     Description =
                                                                                                                                  "Dental caries is the most common chronic disease in childrenin the United States. According to the 1999–2004 National Health and Nutrition Examination Survey (NHANES), ∼42% of children ages 2 to 11 years have dental caries in their primary teeth. After decreasing from the early 1970s to the mid-1990s, the prevalence of dental caries in children has been increasing, particularly in young children ages 2 to 5 years."
                                                                                                                     Why =
                                                                                                                          "It is recommended that primary care clinicians
prescribe oral fluoride supplementation starting at age 6 months for children whose water supply is deficient in fluoride."
                                                                                                                     What =
                                                                                                                           "Oral fluoride supplementation."
                                                                                                                     ScreeningRisks =
                                                                                                                                     "There is adequate evidence that oral fluoride supplementation, also known as dietary fluoride supplementation, in children who have low levels of fluoride in their water and application of fluoride varnish to the primary teeth of all children can each provide moderate benefit in preventing dental caries."
                                                                                                                     ScreeningBenefits =
                                                                                                                                        ""
                                                                                                                     Grade =
                                                                                                                            GradeB
                                                                                                                     Periodicity =
                                                                                                                                  Nothing
                                                                                                                     ICD =
                                                                                                                          Some
                                                                                                                            { Code =
                                                                                                                                    "Z29.3"
                                                                                                                              Description =
                                                                                                                                           "Encounter for prophylactic fluoride administration" } };
                                                                                                                 SimpleRecommendation
                                                                                                                   { ID =
                                                                                                                         "R.00020"
                                                                                                                     Title =
                                                                                                                            "Fluoride Varnish"
                                                                                                                     OneLiner =
                                                                                                                               "Fluoride varnish can prevent about one-third (33%) of cavities in the primary (baby) teeth. <a href="https://www.cdc.gov/oralhealth/basics/childrens-oral-health/" target="_blank"><i>CDC</i></a>."
                                                                                                                     Category =
                                                                                                                               Treatment
                                                                                                                     Importance =
                                                                                                                                 WellBeing
                                                                                                                     Description =
                                                                                                                                  "Dental caries is the most common chronic disease in childrenin the United States. According to the 1999–2004 National Health and Nutrition Examination Survey (NHANES), ∼42% of children ages 2 to 11 years have dental caries in their primary teeth. After decreasing from the early 1970s to the mid-1990s, the prevalence of dental caries in children has been increasing, particularly in young children ages 2 to 5 years."
                                                                                                                     Why =
                                                                                                                          "It is recommended that primary care clinicians
apply fluoride varnish to the primary teeth of all infants and children starting at the age of primary tooth eruption."
                                                                                                                     What =
                                                                                                                           "Fluoride varnish. The techniques for application are simple and easy to learn, and fluoride varnish does not require specialized equipment or personnel and can be applied quickly."
                                                                                                                     ScreeningRisks =
                                                                                                                                     "Studies found that fluoride varnish was associated with a decreased risk for dental caries after 2 years."
                                                                                                                     ScreeningBenefits =
                                                                                                                                        "There is adequate evidence of a link between early childhood exposure to systemic fluoride and enamel fluorosis, a visible change in the appearance of the enamel due to altered mineralization. No studies specifically reported on the risk for fluorosis with fluoride varnish; however, compared with other topical fluoride interventions, systematic exposure to fluoride is low after varnish application. It is important to consider a child’s overall systemic exposure to fluoride from multiple sources (eg, water fluoridation, toothpaste, supplements, and/or varnish), but in the United States, enamel fluorosis presents as mild cosmetic changes in 0.99% of cases."
                                                                                                                     Grade =
                                                                                                                            GradeB
                                                                                                                     Periodicity =
                                                                                                                                  Repeated
                                                                                                                                    "Periodically, according to the schedule recommended by your care provider."
                                                                                                                     ICD =
                                                                                                                          None }] })
                                                                               No =
                                                                                   GuidelineProposal
                                                                                     (SimpleRecommendation
                                                                                        { ID =
                                                                                              "Z29.3"
                                                                                          Title =
                                                                                                 "Fluoride Supplementation"
                                                                                          OneLiner =
                                                                                                    "Children living in communities with fluoridated tap water have fewer cavities than children whose water is not fluoridated. <a href="https://www.cdc.gov/oralhealth/basics/childrens-oral-health/" target="_blank"><i>CDC</i></a>."
                                                                                          Category =
                                                                                                    Treatment
                                                                                          Importance =
                                                                                                      WellBeing
                                                                                          Description =
                                                                                                       "Dental caries is the most common chronic disease in childrenin the United States. According to the 1999–2004 National Health and Nutrition Examination Survey (NHANES), ∼42% of children ages 2 to 11 years have dental caries in their primary teeth. After decreasing from the early 1970s to the mid-1990s, the prevalence of dental caries in children has been increasing, particularly in young children ages 2 to 5 years."
                                                                                          Why =
                                                                                               "It is recommended that primary care clinicians
prescribe oral fluoride supplementation starting at age 6 months for children whose water supply is deficient in fluoride."
                                                                                          What =
                                                                                                "Oral fluoride supplementation."
                                                                                          ScreeningRisks =
                                                                                                          "There is adequate evidence that oral fluoride supplementation, also known as dietary fluoride supplementation, in children who have low levels of fluoride in their water and application of fluoride varnish to the primary teeth of all children can each provide moderate benefit in preventing dental caries."
                                                                                          ScreeningBenefits =
                                                                                                             ""
                                                                                          Grade =
                                                                                                 GradeB
                                                                                          Periodicity =
                                                                                                       Nothing
                                                                                          ICD =
                                                                                               Some
                                                                                                 { Code =
                                                                                                         "Z29.3"
                                                                                                   Description =
                                                                                                                "Encounter for prophylactic fluoride administration" } }) } }
                                                          No = Rejection NoGrade } }
                                     No =
                                         Decision
                                           { LogicalRules =
                                                           Singlet
                                                             (MedicalCondition
                                                                (Other
                                                                   "primary tooth eruption"))
                                             Branches =
                                                       { Yes =
                                                              GuidelineProposal
                                                                (SimpleRecommendation
                                                                   { ID =
                                                                         "R.00020"
                                                                     Title =
                                                                            "Fluoride Varnish"
                                                                     OneLiner =
                                                                               "Fluoride varnish can prevent about one-third (33%) of cavities in the primary (baby) teeth. <a href="https://www.cdc.gov/oralhealth/basics/childrens-oral-health/" target="_blank"><i>CDC</i></a>."
                                                                     Category =
                                                                               Treatment
                                                                     Importance =
                                                                                 WellBeing
                                                                     Description =
                                                                                  "Dental caries is the most common chronic disease in childrenin the United States. According to the 1999–2004 National Health and Nutrition Examination Survey (NHANES), ∼42% of children ages 2 to 11 years have dental caries in their primary teeth. After decreasing from the early 1970s to the mid-1990s, the prevalence of dental caries in children has been increasing, particularly in young children ages 2 to 5 years."
                                                                     Why =
                                                                          "It is recommended that primary care clinicians
apply fluoride varnish to the primary teeth of all infants and children starting at the age of primary tooth eruption."
                                                                     What =
                                                                           "Fluoride varnish. The techniques for application are simple and easy to learn, and fluoride varnish does not require specialized equipment or personnel and can be applied quickly."
                                                                     ScreeningRisks =
                                                                                     "Studies found that fluoride varnish was associated with a decreased risk for dental caries after 2 years."
                                                                     ScreeningBenefits =
                                                                                        "There is adequate evidence of a link between early childhood exposure to systemic fluoride and enamel fluorosis, a visible change in the appearance of the enamel due to altered mineralization. No studies specifically reported on the risk for fluorosis with fluoride varnish; however, compared with other topical fluoride interventions, systematic exposure to fluoride is low after varnish application. It is important to consider a child’s overall systemic exposure to fluoride from multiple sources (eg, water fluoridation, toothpaste, supplements, and/or varnish), but in the United States, enamel fluorosis presents as mild cosmetic changes in 0.99% of cases."
                                                                     Grade =
                                                                            GradeB
                                                                     Periodicity =
                                                                                  Repeated
                                                                                    "Periodically, according to the schedule recommended by your care provider."
                                                                     ICD = None })
                                                         No = Delay } } } }
                No = Rejection NoGrade } }