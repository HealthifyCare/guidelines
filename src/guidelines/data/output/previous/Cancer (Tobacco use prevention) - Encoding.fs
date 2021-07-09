Decision
  { LogicalRules = Singlet (Age (LowerThan, Years 18M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (MedicalCondition (Other "ever smoker"))
                         Branches =
                                   { Yes = Rejection GradeI
                                     No =
                                         GuidelineProposal
                                           (SimpleRecommendation
                                              { ID = "R.00015"
                                                Title = "Tobacco Prevention"
                                                OneLiner =
                                                          "If smoking continues at current rates, 5.6 million - or 1 out of every 13 - of today’s children will ultimately die prematurely from a smoking-related illness."
                                                Category = Behavior
                                                Importance = WellBeing
                                                Description =
                                                             "Tobacco use is the leading cause of preventable death in the US. An estimated annual 480.000 deaths are attributable to tobacco use in adults, including secondhand smoke. It is estimated that every day about 1600 youth aged 12 to 17 years smoke their first cigarette and that about 5.6 million adolescents alive today will die prematurely of a smoking-related illness. Although conventional cigarette use has gradually declined among children in the US since the late 1990s, tobacco use via electronic cigarettes (e-cigarettes) is quickly rising and is now more common among youth than cigarette smoking. e-Cigarette products usually contain nicotine, which is addictive, raising concerns about e-cigarette use and nicotine addiction in children. More <a href="https://www.cdc.gov/tobacco/data_statistics/fact_sheets/youth_data/tobacco_use/index.htm" target="_blank">info</a>."
                                                Why =
                                                     "School-aged children and adolescents who have not started to use tobacco. Nearly 9 out of 10 adults who smoke cigarettes daily first try smoking by age 18."
                                                What =
                                                      "There are different interventions for tobacco use prevention. Interventions for children aged 7 to 10 years tend to be print-based materials, whereas face-toface counseling and telephone- and computer- based interventions typically target children older than 10 years. Interventions targeting parents tend to be print- or telephone- based."
                                                ScreeningRisks =
                                                                "National, state, and local program activities have been shown to reduce and prevent youth tobacco product use when implemented together."
                                                ScreeningBenefits = ""
                                                Grade = GradeB
                                                Periodicity = Nothing
                                                ICD = None }) } }
                No = Rejection NoGrade } }