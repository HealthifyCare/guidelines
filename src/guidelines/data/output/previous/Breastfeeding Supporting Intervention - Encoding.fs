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
                                          Singlet
                                            (MedicalCondition
                                               (Other "Woman after birth")))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            OR
                                                              (Singlet
                                                                 (MedicalCondition
                                                                    (Other
                                                                       "Breastfeeding contraindications")),
                                                               OR
                                                                 (Singlet
                                                                    (MedicalCondition
                                                                       (Other
                                                                          "Child with Metabolic condition")),
                                                                  Singlet
                                                                    (MedicalCondition
                                                                       (ICD
                                                                          { Code =
                                                                                  "P07.30"
                                                                            Description =
                                                                                         "Preterm newborn, unspecified weeks of gestation" }))))
                                              Branches =
                                                        { Yes =
                                                               Rejection NoGrade
                                                          No =
                                                              GuidelineProposal
                                                                (SimpleRecommendation
                                                                   { ID =
                                                                         "R.00040"
                                                                     Title =
                                                                            "Breastfeeding Support"
                                                                     OneLiner =
                                                                               "It's never too early to start thinking about how you're going to feed your baby. But you do not have to make up your mind until your baby is born."
                                                                     Category =
                                                                               Screening
                                                                     Importance =
                                                                                 WellBeing
                                                                     Description =
                                                                                  "Other benefits of breastfeeding are that your breast milk is perfectly designed for your baby, and it is available for your baby whenever your baby needs it. Breastfeeding can also build a strong emotional bond between you and your baby.
Formula milk does not provide the same protection from illness and does not give you any health benefits. More <a href="https://www.cdc.gov/breastfeeding/" target="_blank">info</a>."
                                                                     Why =
                                                                          "This recommendation applies to pregnant women, new mothers, and their infants and children, and does not apply to circumstances in which there are contraindications to breastfeeding (eg, certain maternal medical conditions or infant metabolic disorders, such as galactosemia), or preterm infants."
                                                                     What =
                                                                           "Interventions to support breastfeeding. Primary care clinicians can support women before and after childbirth by providing interventions directly or through referral to help them make an informed choice about how to feed their infants and to be successful in their choice. Interventions include promoting the benefits of breastfeeding, providing practical advice and direct support on how to breastfeed, and providing psychological support. The CDC provides <a href="https://www.cdc.gov/breastfeeding/pdf/bf-guide-508.pdf" target="_blank">information</a> on different breastfeeding intervention strategies, including program examples and resources."
                                                                     ScreeningRisks =
                                                                                     "Breastfeeding can help to reduce your baby's risk of infections, diarrhoea and vomiting, sudden infant death syndrome (SIDS), obesity, and cardiovascular disease in adulthood. Breastfeeding and making breast milk also has health benefits for you, lowering your risk of breast cancer, ovarian cancer, osteoporosis (weak bones), cardiovascular disease, and obesity."
                                                                     ScreeningBenefits =
                                                                                        ""
                                                                     Grade =
                                                                            GradeB
                                                                     Periodicity =
                                                                                  Nothing
                                                                     ICD = None }) } }
                                     No = Rejection NoGrade } }
                No = Rejection NoGrade } }