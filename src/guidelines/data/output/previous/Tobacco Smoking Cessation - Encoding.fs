Decision
  { LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 18M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (MedicalCondition
                                            (ICD
                                               { Code = "F17.21"
                                                 Description =
                                                              "Nicotine dependence, cigarettes" }))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            Singlet (Sex Female)
                                              Branches =
                                                        { Yes =
                                                               Decision
                                                                 { LogicalRules =
                                                                                 Singlet
                                                                                   (MedicalCondition
                                                                                      (ICD
                                                                                         { Code =
                                                                                                 "Z33.1"
                                                                                           Description =
                                                                                                        "Pregnant state, incidental" }))
                                                                   Branches =
                                                                             { Yes =
                                                                                    GuidelineProposal
                                                                                      (SimpleRecommendation
                                                                                         { ID =
                                                                                               "Z71.6"
                                                                                           Title =
                                                                                                  "Smoking Cessation"
                                                                                           OneLiner =
                                                                                                     "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                           Category =
                                                                                                     Behavior
                                                                                           Importance =
                                                                                                       LifeSaving
                                                                                           Description =
                                                                                                        "Tobacco use is the leading preventable cause of disease, disability, and death in the US. Smoking during pregnancy can increase the risk of numerous adverse pregnancy outcomes (eg, miscarriage and congenital anomalies) and complications in the offspring (including sudden infant death syndrome and impaired lung function in childhood). Although smoking cessation at any point during pregnancy yields substantial health benefits for the expectant mother and infant, quitting early in pregnancy provides the greatest benefit to the fetus."
                                                                                           Why =
                                                                                                "This recommendation statement applies to adults 18 years or older, including pregnant persons."
                                                                                           What =
                                                                                                 "Behavioral interventions for smoking cessation. The intervention type most often used in pregnant persons who smoke is counseling. Behavioral
interventions are more effective when they provide more intensive counseling, are augmented with messages and self help materials tailored for pregnant persons, and include messages about the effects of smoking on both maternal and fetal health and strong advice to quit as soon as possible. Here are some useful resources from the <a href="https://www.cdc.gov/tobacco/campaign/tips/partners/health/
index.html" target="_blank">CDC</a>, the <a href="http://women.smokefree.gov/pregnancy-motherhood" target="_blank">US Department of Health and Human Services</a>, <a href="https://millionhearts.hhs.gov/tools-protocols/tools/tobaccouse.
html" target="_blank">Million Hearts</a>, the <a href="https://www.cdc.gov/tobacco/stateandcommunity/index.htm" target="_blank">CDC</a>, the <a href="https://www.mentalhealth.va.gov/quit-tobacco/docs/IB_10-565-
Primary-Care-Smoking-Handbook-PROVIDERS-508.pdf" target="_blank">US Department of Veterans Affairs</a>, the <a href="http://www.who.int/tobacco/publications/smoking_cessation/
9789241506953/en/" target="_blank">WHO</a>."
                                                                                           ScreeningRisks =
                                                                                                           "Behavioral counseling interventions in pregnant women were effective at improving rates of smoking cessation as well as some perinatal health outcomes."
                                                                                           ScreeningBenefits =
                                                                                                              ""
                                                                                           Grade =
                                                                                                  GradeA
                                                                                           Periodicity =
                                                                                                        Nothing
                                                                                           ICD =
                                                                                                Some
                                                                                                  { Code =
                                                                                                          "Z71.6"
                                                                                                    Description =
                                                                                                                 "Behavioral Intervention - Tobacco abuse counseling" } })
                                                                               No =
                                                                                   GuidelineProposal
                                                                                     (NestedRecommendation
                                                                                        { ID =
                                                                                              "NR.00003"
                                                                                          Title =
                                                                                                 "Smoking Cessation"
                                                                                          OneLiner =
                                                                                                    "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                          Importance =
                                                                                                      LifeSaving
                                                                                          Description =
                                                                                                       "Combining behavioral and pharmacotherapy interventions has been shown to increase tobacco smoking cessation rates compared with either usual care/brief cessation interventions alone or pharmacotherapy alone."
                                                                                          NestedRelations =
                                                                                                           [{ ParentId =
                                                                                                                        "NR.00003"
                                                                                                              FirstId =
                                                                                                                       "Z71.6B"
                                                                                                              SecondId =
                                                                                                                        "OR.00010"
                                                                                                              Relation =
                                                                                                                        AND }]
                                                                                          RecommendationsList =
                                                                                                               [SimpleRecommendation
                                                                                                                  { ID =
                                                                                                                        "Z71.6B"
                                                                                                                    Title =
                                                                                                                           "Behavioral Intervention"
                                                                                                                    OneLiner =
                                                                                                                              "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                                                    Category =
                                                                                                                              Behavior
                                                                                                                    Importance =
                                                                                                                                LifeSaving
                                                                                                                    Description =
                                                                                                                                 "Tobacco use is the leading preventable cause of disease, disability, and death in the US. Smoking during pregnancy can increase the risk of numerous adverse pregnancy outcomes (eg, miscarriage and congenital anomalies) and complications in the offspring (including sudden infant death syndrome and impaired lung function in childhood)."
                                                                                                                    Why =
                                                                                                                         "This recommendation statement applies to adults 18 years or older, including pregnant persons."
                                                                                                                    What =
                                                                                                                          "Behavioral interventions for smoking cessation. Most combination interventions include behavioral counseling involving several sessions (>=4), with planned total contact time usually ranging from 90 to 300 minutes. Effective behavioral interventions
include physician advice, nurse advice, individual counseling with a
cessation specialist, group behavioral interventions, telephone
counseling, and mobile phone–based interventions. Here are some useful resources from the <a href="https://www.cdc.gov/tobacco/campaign/tips/partners/health/
index.html" target="_blank">CDC</a>, the <a href="https://smokefree.gov/help-others-quit/health-professionals" target="_blank">US Department of Health and Human Services</a>, <a href="https://millionhearts.hhs.gov/tools-protocols/tools/tobaccouse.
html" target="_blank">Million Hearts</a>, the <a href="https://www.cdc.gov/tobacco/stateandcommunity/index.htm" target="_blank">CDC</a>, the <a href="https://www.mentalhealth.va.gov/quit-tobacco/docs/IB_10-565-
Primary-Care-Smoking-Handbook-PROVIDERS-508.pdf" target="_blank">US Department of Veterans Affairs</a>, the <a href="http://www.who.int/tobacco/publications/smoking_cessation/
9789241506953/en/" target="_blank">WHO</a>."
                                                                                                                    ScreeningRisks =
                                                                                                                                    "Physician advice, nurse advice, individual counseling with a cessation specialist, group behavioral interventions, telephone counseling, and mobile phone - based interventions have all been found to be effective to increase cessation of cigarette smoking."
                                                                                                                    ScreeningBenefits =
                                                                                                                                       ""
                                                                                                                    Grade =
                                                                                                                           GradeA
                                                                                                                    Periodicity =
                                                                                                                                 Nothing
                                                                                                                    ICD =
                                                                                                                         Some
                                                                                                                           { Code =
                                                                                                                                   "Z71.6B"
                                                                                                                             Description =
                                                                                                                                          "Behavioral Intervention - Tobacco abuse counseling" } };
                                                                                                                ComposedRecommendation
                                                                                                                  { ID =
                                                                                                                        "OR.00010"
                                                                                                                    Title =
                                                                                                                           "Pharmacotherapy"
                                                                                                                    OneLiner =
                                                                                                                              "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                                                    Importance =
                                                                                                                                LifeSaving
                                                                                                                    Description =
                                                                                                                                 "These are the current pharmacotherapy interventions approved
by the FDA for the treatment of tobacco smoking dependence in adults. All 3 types of pharmacotherapy increase tobacco smoking cessation rates."
                                                                                                                    Relation =
                                                                                                                              OR
                                                                                                                    RecommendationsList =
                                                                                                                                         [SimpleRecommendation
                                                                                                                                            { ID =
                                                                                                                                                  "HZ80"
                                                                                                                                              Title =
                                                                                                                                                     "Nicotine Replacement"
                                                                                                                                              OneLiner =
                                                                                                                                                        "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                                                                              Category =
                                                                                                                                                        Treatment
                                                                                                                                              Importance =
                                                                                                                                                          LifeSaving
                                                                                                                                              Description =
                                                                                                                                                           "Tobacco use is the leading preventable cause of disease, disability, and death in the US. Smoking during pregnancy can increase the risk of numerous adverse pregnancy outcomes (eg, miscarriage and congenital anomalies) and complications in the offspring (including sudden infant death syndrome and impaired lung function in childhood)."
                                                                                                                                              Why =
                                                                                                                                                   "This recommendation statement applies to adults 18 years or older."
                                                                                                                                              What =
                                                                                                                                                    "Nicotine Replacement Therapy (NRT), including nicotine transdermal patches, lozenges, gum, inhalers, or nasal spray. Using a combination of NRT products (in particular, combining short-acting plus long-acting formsof NRT) has been found to be more effective than using a single form of NRT. NRTdoesnot containmany harmful substances, such ashydrogen cyanideandcarbonmonoxide, that are present in cigarette smoke."
                                                                                                                                              ScreeningRisks =
                                                                                                                                                              "All 3 types of pharmacotherapy increase tobacco smoking cessation rates, with or without behavioral counseling interventions."
                                                                                                                                              ScreeningBenefits =
                                                                                                                                                                 "Harms of NRT include irritation at nicotine exposure site, chest pain, arrhythmia, and minor cardiovascular events such as palpitations and bradycardia."
                                                                                                                                              Grade =
                                                                                                                                                     GradeA
                                                                                                                                              Periodicity =
                                                                                                                                                           Nothing
                                                                                                                                              ICD =
                                                                                                                                                   Some
                                                                                                                                                     { Code =
                                                                                                                                                             "HZ80"
                                                                                                                                                       Description =
                                                                                                                                                                    "Nicotine Replacement" } };
                                                                                                                                          SimpleRecommendation
                                                                                                                                            { ID =
                                                                                                                                                  "HZ87"
                                                                                                                                              Title =
                                                                                                                                                     "Bupropion"
                                                                                                                                              OneLiner =
                                                                                                                                                        "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                                                                              Category =
                                                                                                                                                        Treatment
                                                                                                                                              Importance =
                                                                                                                                                          LifeSaving
                                                                                                                                              Description =
                                                                                                                                                           "Tobacco use is the leading preventable cause of disease, disability, and death in the US. Smoking during pregnancy can increase the risk of numerous adverse pregnancy outcomes (eg, miscarriage and congenital anomalies) and complications in the offspring (including sudden infant death syndrome and impaired lung function in childhood)."
                                                                                                                                              Why =
                                                                                                                                                   "This recommendation statement applies to adults 18 years or older."
                                                                                                                                              What =
                                                                                                                                                    "Bupropion sustained-release."
                                                                                                                                              ScreeningRisks =
                                                                                                                                                              "All 3 types of pharmacotherapy increase tobacco smoking cessation rates, with or without behavioral counseling interventions."
                                                                                                                                              ScreeningBenefits =
                                                                                                                                                                 "A statistically nonsignificant increase in severe adverse events was found with bupropion SR, but no difference in study withdrawals due to adverse events was seen and no increased risk of cardiovascular events (any or major) was seen with bupropion SR."
                                                                                                                                              Grade =
                                                                                                                                                     GradeA
                                                                                                                                              Periodicity =
                                                                                                                                                           Nothing
                                                                                                                                              ICD =
                                                                                                                                                   Some
                                                                                                                                                     { Code =
                                                                                                                                                             "HZ87"
                                                                                                                                                       Description =
                                                                                                                                                                    "Bupropion" } };
                                                                                                                                          SimpleRecommendation
                                                                                                                                            { ID =
                                                                                                                                                  "R.00012"
                                                                                                                                              Title =
                                                                                                                                                     "Varenicline"
                                                                                                                                              OneLiner =
                                                                                                                                                        "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                                                                              Category =
                                                                                                                                                        Treatment
                                                                                                                                              Importance =
                                                                                                                                                          LifeSaving
                                                                                                                                              Description =
                                                                                                                                                           "Tobacco use is the leading preventable cause of disease, disability, and death in the US. Smoking during pregnancy can increase the risk of numerous adverse pregnancy outcomes (eg, miscarriage and congenital anomalies) and complications in the offspring (including sudden infant death syndrome and impaired lung function in childhood)."
                                                                                                                                              Why =
                                                                                                                                                   "This recommendation statement applies to adults 18 years or older."
                                                                                                                                              What =
                                                                                                                                                    "Varenicline. Based on a smaller number of studies,varenicline appears tobemore effective than NRT or bupropion SR."
                                                                                                                                              ScreeningRisks =
                                                                                                                                                              "All 3 types of pharmacotherapy increase tobacco smoking cessation rates, with or without behavioral counseling interventions."
                                                                                                                                              ScreeningBenefits =
                                                                                                                                                                 "Use of varenicline was not associated with cardiovascular or neuropsychiatric adverse events but may be associated with an increased risk of general severe adverse events."
                                                                                                                                              Grade =
                                                                                                                                                     GradeA
                                                                                                                                              Periodicity =
                                                                                                                                                           Nothing
                                                                                                                                              ICD =
                                                                                                                                                   None }] }] }) } }
                                                          No =
                                                              GuidelineProposal
                                                                (NestedRecommendation
                                                                   { ID =
                                                                         "NR.00003"
                                                                     Title =
                                                                            "Smoking Cessation"
                                                                     OneLiner =
                                                                               "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                     Importance =
                                                                                 LifeSaving
                                                                     Description =
                                                                                  "Combining behavioral and pharmacotherapy interventions has been shown to increase tobacco smoking cessation rates compared with either usual care/brief cessation interventions alone or pharmacotherapy alone."
                                                                     NestedRelations =
                                                                                      [{ ParentId =
                                                                                                   "NR.00003"
                                                                                         FirstId =
                                                                                                  "Z71.6B"
                                                                                         SecondId =
                                                                                                   "OR.00010"
                                                                                         Relation =
                                                                                                   AND }]
                                                                     RecommendationsList =
                                                                                          [SimpleRecommendation
                                                                                             { ID =
                                                                                                   "Z71.6B"
                                                                                               Title =
                                                                                                      "Behavioral Intervention"
                                                                                               OneLiner =
                                                                                                         "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                               Category =
                                                                                                         Behavior
                                                                                               Importance =
                                                                                                           LifeSaving
                                                                                               Description =
                                                                                                            "Tobacco use is the leading preventable cause of disease, disability, and death in the US. Smoking during pregnancy can increase the risk of numerous adverse pregnancy outcomes (eg, miscarriage and congenital anomalies) and complications in the offspring (including sudden infant death syndrome and impaired lung function in childhood)."
                                                                                               Why =
                                                                                                    "This recommendation statement applies to adults 18 years or older, including pregnant persons."
                                                                                               What =
                                                                                                     "Behavioral interventions for smoking cessation. Most combination interventions include behavioral counseling involving several sessions (>=4), with planned total contact time usually ranging from 90 to 300 minutes. Effective behavioral interventions
include physician advice, nurse advice, individual counseling with a
cessation specialist, group behavioral interventions, telephone
counseling, and mobile phone–based interventions. Here are some useful resources from the <a href="https://www.cdc.gov/tobacco/campaign/tips/partners/health/
index.html" target="_blank">CDC</a>, the <a href="https://smokefree.gov/help-others-quit/health-professionals" target="_blank">US Department of Health and Human Services</a>, <a href="https://millionhearts.hhs.gov/tools-protocols/tools/tobaccouse.
html" target="_blank">Million Hearts</a>, the <a href="https://www.cdc.gov/tobacco/stateandcommunity/index.htm" target="_blank">CDC</a>, the <a href="https://www.mentalhealth.va.gov/quit-tobacco/docs/IB_10-565-
Primary-Care-Smoking-Handbook-PROVIDERS-508.pdf" target="_blank">US Department of Veterans Affairs</a>, the <a href="http://www.who.int/tobacco/publications/smoking_cessation/
9789241506953/en/" target="_blank">WHO</a>."
                                                                                               ScreeningRisks =
                                                                                                               "Physician advice, nurse advice, individual counseling with a cessation specialist, group behavioral interventions, telephone counseling, and mobile phone - based interventions have all been found to be effective to increase cessation of cigarette smoking."
                                                                                               ScreeningBenefits =
                                                                                                                  ""
                                                                                               Grade =
                                                                                                      GradeA
                                                                                               Periodicity =
                                                                                                            Nothing
                                                                                               ICD =
                                                                                                    Some
                                                                                                      { Code =
                                                                                                              "Z71.6B"
                                                                                                        Description =
                                                                                                                     "Behavioral Intervention - Tobacco abuse counseling" } };
                                                                                           ComposedRecommendation
                                                                                             { ID =
                                                                                                   "OR.00010"
                                                                                               Title =
                                                                                                      "Pharmacotherapy"
                                                                                               OneLiner =
                                                                                                         "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                               Importance =
                                                                                                           LifeSaving
                                                                                               Description =
                                                                                                            "These are the current pharmacotherapy interventions approved
by the FDA for the treatment of tobacco smoking dependence in adults. All 3 types of pharmacotherapy increase tobacco smoking cessation rates."
                                                                                               Relation =
                                                                                                         OR
                                                                                               RecommendationsList =
                                                                                                                    [SimpleRecommendation
                                                                                                                       { ID =
                                                                                                                             "HZ80"
                                                                                                                         Title =
                                                                                                                                "Nicotine Replacement"
                                                                                                                         OneLiner =
                                                                                                                                   "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                                                         Category =
                                                                                                                                   Treatment
                                                                                                                         Importance =
                                                                                                                                     LifeSaving
                                                                                                                         Description =
                                                                                                                                      "Tobacco use is the leading preventable cause of disease, disability, and death in the US. Smoking during pregnancy can increase the risk of numerous adverse pregnancy outcomes (eg, miscarriage and congenital anomalies) and complications in the offspring (including sudden infant death syndrome and impaired lung function in childhood)."
                                                                                                                         Why =
                                                                                                                              "This recommendation statement applies to adults 18 years or older."
                                                                                                                         What =
                                                                                                                               "Nicotine Replacement Therapy (NRT), including nicotine transdermal patches, lozenges, gum, inhalers, or nasal spray. Using a combination of NRT products (in particular, combining short-acting plus long-acting formsof NRT) has been found to be more effective than using a single form of NRT. NRTdoesnot containmany harmful substances, such ashydrogen cyanideandcarbonmonoxide, that are present in cigarette smoke."
                                                                                                                         ScreeningRisks =
                                                                                                                                         "All 3 types of pharmacotherapy increase tobacco smoking cessation rates, with or without behavioral counseling interventions."
                                                                                                                         ScreeningBenefits =
                                                                                                                                            "Harms of NRT include irritation at nicotine exposure site, chest pain, arrhythmia, and minor cardiovascular events such as palpitations and bradycardia."
                                                                                                                         Grade =
                                                                                                                                GradeA
                                                                                                                         Periodicity =
                                                                                                                                      Nothing
                                                                                                                         ICD =
                                                                                                                              Some
                                                                                                                                { Code =
                                                                                                                                        "HZ80"
                                                                                                                                  Description =
                                                                                                                                               "Nicotine Replacement" } };
                                                                                                                     SimpleRecommendation
                                                                                                                       { ID =
                                                                                                                             "HZ87"
                                                                                                                         Title =
                                                                                                                                "Bupropion"
                                                                                                                         OneLiner =
                                                                                                                                   "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                                                         Category =
                                                                                                                                   Treatment
                                                                                                                         Importance =
                                                                                                                                     LifeSaving
                                                                                                                         Description =
                                                                                                                                      "Tobacco use is the leading preventable cause of disease, disability, and death in the US. Smoking during pregnancy can increase the risk of numerous adverse pregnancy outcomes (eg, miscarriage and congenital anomalies) and complications in the offspring (including sudden infant death syndrome and impaired lung function in childhood)."
                                                                                                                         Why =
                                                                                                                              "This recommendation statement applies to adults 18 years or older."
                                                                                                                         What =
                                                                                                                               "Bupropion sustained-release."
                                                                                                                         ScreeningRisks =
                                                                                                                                         "All 3 types of pharmacotherapy increase tobacco smoking cessation rates, with or without behavioral counseling interventions."
                                                                                                                         ScreeningBenefits =
                                                                                                                                            "A statistically nonsignificant increase in severe adverse events was found with bupropion SR, but no difference in study withdrawals due to adverse events was seen and no increased risk of cardiovascular events (any or major) was seen with bupropion SR."
                                                                                                                         Grade =
                                                                                                                                GradeA
                                                                                                                         Periodicity =
                                                                                                                                      Nothing
                                                                                                                         ICD =
                                                                                                                              Some
                                                                                                                                { Code =
                                                                                                                                        "HZ87"
                                                                                                                                  Description =
                                                                                                                                               "Bupropion" } };
                                                                                                                     SimpleRecommendation
                                                                                                                       { ID =
                                                                                                                             "R.00012"
                                                                                                                         Title =
                                                                                                                                "Varenicline"
                                                                                                                         OneLiner =
                                                                                                                                   "In 2014, it was estimated that 480 000 deaths annually are attributed to cigarette smoking, including second hand smoke exposure."
                                                                                                                         Category =
                                                                                                                                   Treatment
                                                                                                                         Importance =
                                                                                                                                     LifeSaving
                                                                                                                         Description =
                                                                                                                                      "Tobacco use is the leading preventable cause of disease, disability, and death in the US. Smoking during pregnancy can increase the risk of numerous adverse pregnancy outcomes (eg, miscarriage and congenital anomalies) and complications in the offspring (including sudden infant death syndrome and impaired lung function in childhood)."
                                                                                                                         Why =
                                                                                                                              "This recommendation statement applies to adults 18 years or older."
                                                                                                                         What =
                                                                                                                               "Varenicline. Based on a smaller number of studies,varenicline appears tobemore effective than NRT or bupropion SR."
                                                                                                                         ScreeningRisks =
                                                                                                                                         "All 3 types of pharmacotherapy increase tobacco smoking cessation rates, with or without behavioral counseling interventions."
                                                                                                                         ScreeningBenefits =
                                                                                                                                            "Use of varenicline was not associated with cardiovascular or neuropsychiatric adverse events but may be associated with an increased risk of general severe adverse events."
                                                                                                                         Grade =
                                                                                                                                GradeA
                                                                                                                         Periodicity =
                                                                                                                                      Nothing
                                                                                                                         ICD =
                                                                                                                              None }] }] }) } }
                                     No = Rejection NoGrade } }
                No = Rejection NoGrade } }