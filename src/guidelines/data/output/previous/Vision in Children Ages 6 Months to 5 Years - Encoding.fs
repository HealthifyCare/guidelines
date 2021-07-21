Decision
  { LogicalRules =
                  AND
                    (Singlet (MedicalCondition (Other "Have kids")),
                     Singlet
                       (MedicalCondition (Other "Have kids between 3 and 5")))
    Branches =
              { Yes =
                     GuidelineProposal
                       (ComposedRecommendation
                          { ID = "AR.00009"
                            Title = "Visual Acuity"
                            OneLiner =
                                      "All kids ages 3 to 5 need to have their vision checked at least once. <a href="https://www.nei.nih.gov/learn-about-eye-health/eye-conditions-and-diseases/amblyopia-lazy-eye" target="_blank"><i>NIH</i></a>."
                            Importance = WellBeing
                            Description =
                                         "Screening tests for vision abnormalities in children include visual acuity tests, ocular alignment tests, and stereoacuity tests. For children younger than 3 years, screeningmay include the fixation and follow test (for visual acuity), the red reflex test (for media opacity), and the corneal light reflex test (for strabismus)."
                            Relation = AND
                            RecommendationsList =
                                                 [SimpleRecommendation
                                                    { ID = "R.00009"
                                                      Title =
                                                             "Visual Acuity Tests"
                                                      OneLiner =
                                                                "Amblyopia (also called Lazy Eye) starts in childhood, and it’s the most common cause of vision loss in kids. Up to 3 out of 100 children have it. <a href="https://www.nei.nih.gov/learn-about-eye-health/eye-conditions-and-diseases/amblyopia-lazy-eye" target="_blank"><i>NIH</i></a>."
                                                      Category = Screening
                                                      Importance = WellBeing
                                                      Description =
                                                                   "One of the most important causes of vision abnormalities in children is amblyopia (also known as “lazy eye”). Amblyopia is an alteration in the visual neural pathway in a child’s developing brain that can lead to permanent vision loss in the affected eye. It usually occurs in 1 eye but can occur in both. Risk factors associated with the development of amblyopia include strabismus (ocular misalignment); vision deprivation caused by media opacity (eg, cataracts); high, uncorrected refractive errors (eg, myopia, hyperopia, and astigmatism); and anisometropia. Among children younger than 6 years, 1% to 6% have amblyopia or its risk factors (strabismus, anisometropia, or both), which, if left untreated, could lead to amblyopia. Early identification of vision abnormalities could prevent the development of amblyopia."
                                                      Why =
                                                           "All children aged 3 to 5 years are at risk of vision abnormalities and should be screened; specific risk factors include strabismus, refractive errors, and media opacity. Additional risk factors associated with amblyopia, strabismus, or refractive errors include family history in a first-degree relative, prematurity, low birth weight, maternal substance abuse, maternal smoking during pregnancy, and low levels of parental education."
                                                      What =
                                                            "Visual acuity tests. These tests screen for visual deficits associated with amblyopia and refractive error."
                                                      ScreeningRisks =
                                                                      "Treatment of amblyopia or its risk factors in children aged 3 to 5 years leads to improved visual acuity."
                                                      ScreeningBenefits =
                                                                         "Vision screening tests in children aged 3 to 5 years, includes higher false-positive rates in low-prevalence populations. False-positive screening results may lead to overdiagnosis or unnecessary treatment."
                                                      Grade = GradeB
                                                      Periodicity = Nothing
                                                      ICD = None };
                                                  SimpleRecommendation
                                                    { ID = "R.00010"
                                                      Title =
                                                             "Ocular alignment tests"
                                                      OneLiner =
                                                                "Amblyopia (also called Lazy Eye) starts in childhood, and it’s the most common cause of vision loss in kids. Up to 3 out of 100 children have it. <a href="https://www.nei.nih.gov/learn-about-eye-health/eye-conditions-and-diseases/amblyopia-lazy-eye" target="_blank"><i>NIH</i></a>."
                                                      Category = Screening
                                                      Importance = WellBeing
                                                      Description =
                                                                   "One of the most important causes of vision abnormalities in children is amblyopia (also known as “lazy eye”). Amblyopia is an alteration in the visual neural pathway in a child’s developing brain that can lead to permanent vision loss in the affected eye. It usually occurs in 1 eye but can occur in both. Risk factors associated with the development of amblyopia include strabismus (ocular misalignment); vision deprivation caused by media opacity (eg, cataracts); high, uncorrected refractive errors (eg, myopia, hyperopia, and astigmatism); and anisometropia. Among children younger than 6 years, 1% to 6% have amblyopia or its risk factors (strabismus, anisometropia, or both), which, if left untreated, could lead to amblyopia. Early identification of vision abnormalities could prevent the development of amblyopia."
                                                      Why =
                                                           "All children aged 3 to 5 years are at risk of vision abnormalities and should be screened; specific risk factors include strabismus, refractive errors, and media opacity. Additional risk factors associated with amblyopia, strabismus, or refractive errors include family history in a first-degree relative, prematurity, low birth weight, maternal substance abuse, maternal smoking during pregnancy, and low levels of parental education."
                                                      What =
                                                            "Ocular alignment tests. These tests screen for strabismus."
                                                      ScreeningRisks =
                                                                      "Treatment of amblyopia or its risk factors in children aged 3 to 5 years leads to improved visual acuity."
                                                      ScreeningBenefits =
                                                                         "Vision screening tests in children aged 3 to 5 years, includes higher false-positive rates in low-prevalence populations. False-positive screening results may lead to overdiagnosis or unnecessary treatment."
                                                      Grade = GradeB
                                                      Periodicity = Nothing
                                                      ICD = None };
                                                  SimpleRecommendation
                                                    { ID = "R.00011"
                                                      Title =
                                                             "Steroacuity Tests"
                                                      OneLiner =
                                                                "Amblyopia (also called Lazy Eye) starts in childhood, and it’s the most common cause of vision loss in kids. Up to 3 out of 100 children have it. <a href="https://www.nei.nih.gov/learn-about-eye-health/eye-conditions-and-diseases/amblyopia-lazy-eye" target="_blank"><i>NIH</i></a>."
                                                      Category = Screening
                                                      Importance = WellBeing
                                                      Description =
                                                                   "One of the most important causes of vision abnormalities in children is amblyopia (also known as “lazy eye”). Amblyopia is an alteration in the visual neural pathway in a child’s developing brain that can lead to permanent vision loss in the affected eye. It usually occurs in 1 eye but can occur in both. Risk factors associated with the development of amblyopia include strabismus (ocular misalignment); vision deprivation caused by media opacity (eg, cataracts); high, uncorrected refractive errors (eg, myopia, hyperopia, and astigmatism); and anisometropia. Among children younger than 6 years, 1% to 6% have amblyopia or its risk factors (strabismus, anisometropia, or both), which, if left untreated, could lead to amblyopia. Early identification of vision abnormalities could prevent the development of amblyopia."
                                                      Why =
                                                           "All children aged 3 to 5 years are at risk of vision abnormalities and should be screened; specific risk factors include strabismus, refractive errors, and media opacity. Additional risk factors associated with amblyopia, strabismus, or refractive errors include family history in a first-degree relative, prematurity, low birth weight, maternal substance abuse, maternal smoking during pregnancy, and low levels of parental education."
                                                      What =
                                                            "Stereoacuity tests. These tests assess depth perception."
                                                      ScreeningRisks =
                                                                      "Treatment of amblyopia or its risk factors in children aged 3 to 5 years leads to improved visual acuity."
                                                      ScreeningBenefits =
                                                                         "Vision screening tests in children aged 3 to 5 years, includes higher false-positive rates in low-prevalence populations. False-positive screening results may lead to overdiagnosis or unnecessary treatment."
                                                      Grade = GradeB
                                                      Periodicity = Nothing
                                                      ICD = None }] })
                No = Rejection GradeI } }