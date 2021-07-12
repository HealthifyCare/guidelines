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
                     GuidelineProposal
                       (SimpleRecommendation
                          { ID = "R.00016"
                            Title = "Preeclampsia"
                            OneLiner =
                                      "Preeclampsia affects approximately 4% of pregnancies in the United States."
                            Category = Screening
                            Importance = LifeSaving
                            Description =
                                         "Preeclampsia is a condition that affects some pregnant women, usually during the second half of pregnancy (from around 20 weeks) or soon after their baby is delivered. It has multiple subtypes and potentially serious, even fatal health outcomes. Preeclampsia can lead to poor health outcomes in both the mother and infant. It is the second leading cause of maternal mortality worldwide and may also lead to other serious maternal complications, including stroke, eclampsia, and organ failure. Adverse perinatal
outcomes for the fetus and newborn include intrauterine growth restriction, low birth weight, and stillbirth. Many of the complications associated with preeclampsia lead to early induction of labor or cesarean delivery and subsequent preterm birth. More <a href="https://medlineplus.gov/ency/article/000898.htm" target="_blank">info</a>."
                            Why =
                                 "All pregnant women are at risk for preeclampsia and should be screened."
                            What =
                                  "Blood pressure measurements are routinely used as a screening tool for preeclampsia. Sphygmomanometry is the recommended
method for blood pressure measurement during pregnancy. The patient should be relaxed prior to measurement. After 5 minutes has elapsed, the patient’s blood pressure should be read while she is in a sitting position, with her legs uncrossedandher back supported.The patient’s arm should be at the level of the right atrium of the heart. If the patient’s upper arm circumference is 33 cm or greater, a large blood pressure cuff should be used. Clinicians should avoid measuring blood pressure in the upper arm in the left lateral position because this position falsely lowers blood pressure readings. Blood pressure measurements should be obtained during each prenatal care visit throughout pregnancy."
                            ScreeningRisks = ""
                            ScreeningBenefits = ""
                            Grade = GradeB
                            Periodicity =
                                         Repeated
                                           "Blood pressure measurements should be obtained during each prenatal
care visit throughout pregnancy."
                            ICD = None })
                No = Rejection NoGrade } }