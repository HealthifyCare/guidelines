Decision
  { LogicalRules = Singlet (Sex Female)
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (MedicalCondition
                                            (ICD
                                               { Code = "Z90.710"
                                                 Description =
                                                              "Acquired absence of both cervix and uterus" }))
                         Branches =
                                   { Yes = Rejection GradeD
                                     No =
                                         Decision
                                           { LogicalRules =
                                                           AND
                                                             (Singlet
                                                                (Age
                                                                   (GreaterThanOrEqual,
                                                                    Years 21M)),
                                                              Singlet
                                                                (Age
                                                                   (LowerThanOrEqual,
                                                                    Years 29M)))
                                             Branches =
                                                       { Yes =
                                                              Decision
                                                                { LogicalRules =
                                                                                OR
                                                                                  (Singlet
                                                                                     (MedicalCondition
                                                                                        (ICD
                                                                                           { Code =
                                                                                                   "D84.9"
                                                                                             Description =
                                                                                                          "Immunodeficiency, unspecified" })),
                                                                                   Singlet
                                                                                     (MedicalCondition
                                                                                        (Other
                                                                                           "Diethylstilbestrol treatment")))
                                                                  Branches =
                                                                            { Yes =
                                                                                   GuidelineProposal
                                                                                     (SimpleRecommendation
                                                                                        { ID =
                                                                                              "R.00008"
                                                                                          Title =
                                                                                                 "Cervical Cancer"
                                                                                          OneLiner =
                                                                                                    "Cervical screening is one of the best ways to protect yourself from cervical cancer."
                                                                                          Category =
                                                                                                    Screening
                                                                                          Importance =
                                                                                                      LifeSaving
                                                                                          Description =
                                                                                                       "Cervical cancer develops in a woman's cervix (the entrance to the womb from the vagina). Almost all cases of cervical cancer are caused by HPV, which is a very common virus that can be passed on through any type of sexual contact with a man or a woman.<br> Cancer of the cervix often has no symptoms in its early stages. If you do have symptoms, the most common is abnormal vaginal bleeding, which can occur during or after sex, in between periods, or new bleeding after you have been through the menopause.<br> Abnormal bleeding does not mean you have cervical cancer, but you should see a doctor as soon as possible to get it checked out."
                                                                                          Why =
                                                                                               "In cases when women had an in utero exposure to diethylstilbestrol or have a compromised immune system, it is recommended to see the doctor for a personalized recommendation."
                                                                                          What =
                                                                                                "Check with the doctor for an individualized recommendation."
                                                                                          ScreeningRisks =
                                                                                                          "Finding early cell changes on the cervix that might become cervical cancer, or certain types of human papillomavirus (HPV) means that you can be monitored and treated to prevent cervical cancer."
                                                                                          ScreeningBenefits =
                                                                                                             "You may have some light bleeding or spotting after cervical screening. This should stop within a few hours. If abnormal cells are found and you need treatment, there are some risks, such as:
treating cells that may have gone back to normal on their own, bleeding or an infection, you may be more likely to have a baby early if you get pregnant in the future, but this is rare."
                                                                                          Grade =
                                                                                                 NoGrade
                                                                                          Periodicity =
                                                                                                       Nothing
                                                                                          ICD =
                                                                                               None })
                                                                              No =
                                                                                  GuidelineProposal
                                                                                    (SimpleRecommendation
                                                                                       { ID =
                                                                                             "R.00043"
                                                                                         Title =
                                                                                                "Pap Test"
                                                                                         OneLiner =
                                                                                                   "Cervical screening is one of the best ways to protect yourself from cervical cancer."
                                                                                         Category =
                                                                                                   Screening
                                                                                         Importance =
                                                                                                     LifeSaving
                                                                                         Description =
                                                                                                      "Cervical cancer develops in a woman's cervix (the entrance to the womb from the vagina). Almost all cases of cervical cancer are caused by HPV, which is a very common virus that can be passed on through any type of sexual contact with a man or a woman.<br> Cancer of the cervix often has no symptoms in its early stages. If you do have symptoms, the most common is abnormal vaginal bleeding, which can occur during or after sex, in between periods, or new bleeding after you have been through the menopause.<br> Abnormal bleeding does not mean you have cervical cancer, but you should see a doctor as soon as possible to get it checked out."
                                                                                         Why =
                                                                                              "This recommendation applies to all asymptomatic individuals with a cervix, regardless of their sexual history. It does not apply to women who
have been diagnosed with a high-grade precancerous cervical lesion or cervical cancer, women with in utero exposure to diethylstilbestrol, or women who have a compromised immune system."
                                                                                         What =
                                                                                               "Cervical cytology, also known as Pap test/smear. During the Pap test, the doctor will use a plastic or metal instrument, called a speculum, to widen your vagina. This helps the doctor examine the vagina and the cervix, and collect a few cells and mucus from the cervix and the area around it. The cells are sent to a laboratory to be checked to see if they look normal. If your result is normal, your doctor may tell you that you can wait three years until your next screening test if you take the Pap test alone, or five years if it is part of a cotesting strategy."
                                                                                         ScreeningRisks =
                                                                                                         "The Pap test (or Pap smear) looks for precancers, cell changes on the cervix that might become cervical cancer if they are not treated appropriately. Finding these changes early means that you can be monitored and treated so they do not get a chance to turn into cervical cancer."
                                                                                         ScreeningBenefits =
                                                                                                            "You may have some light bleeding or spotting after cervical screening. This should stop within a few hours. If abnormal cells are found and you need treatment, there are some risks, such as:
treating cells that may have gone back to normal on their own, bleeding or an infection, you may be more likely to have a baby early if you get pregnant in the future, but this is rare."
                                                                                         Grade =
                                                                                                GradeA
                                                                                         Periodicity =
                                                                                                      EveryXYears
                                                                                                        3
                                                                                         ICD =
                                                                                              None }) } }
                                                         No =
                                                             Decision
                                                               { LogicalRules =
                                                                               AND
                                                                                 (Singlet
                                                                                    (Age
                                                                                       (GreaterThanOrEqual,
                                                                                        Years
                                                                                          30M)),
                                                                                  Singlet
                                                                                    (Age
                                                                                       (LowerThanOrEqual,
                                                                                        Years
                                                                                          65M)))
                                                                 Branches =
                                                                           { Yes =
                                                                                  Decision
                                                                                    { LogicalRules =
                                                                                                    OR
                                                                                                      (Singlet
                                                                                                         (MedicalCondition
                                                                                                            (ICD
                                                                                                               { Code =
                                                                                                                       "D84.9"
                                                                                                                 Description =
                                                                                                                              "Immunodeficiency, unspecified" })),
                                                                                                       Singlet
                                                                                                         (MedicalCondition
                                                                                                            (Other
                                                                                                               "Diethylstilbestrol treatment")))
                                                                                      Branches =
                                                                                                { Yes =
                                                                                                       GuidelineProposal
                                                                                                         (SimpleRecommendation
                                                                                                            { ID =
                                                                                                                  "R.00008"
                                                                                                              Title =
                                                                                                                     "Cervical Cancer"
                                                                                                              OneLiner =
                                                                                                                        "Cervical screening is one of the best ways to protect yourself from cervical cancer."
                                                                                                              Category =
                                                                                                                        Screening
                                                                                                              Importance =
                                                                                                                          LifeSaving
                                                                                                              Description =
                                                                                                                           "Cervical cancer develops in a woman's cervix (the entrance to the womb from the vagina). Almost all cases of cervical cancer are caused by HPV, which is a very common virus that can be passed on through any type of sexual contact with a man or a woman.<br> Cancer of the cervix often has no symptoms in its early stages. If you do have symptoms, the most common is abnormal vaginal bleeding, which can occur during or after sex, in between periods, or new bleeding after you have been through the menopause.<br> Abnormal bleeding does not mean you have cervical cancer, but you should see a doctor as soon as possible to get it checked out."
                                                                                                              Why =
                                                                                                                   "In cases when women had an in utero exposure to diethylstilbestrol or have a compromised immune system, it is recommended to see the doctor for a personalized recommendation."
                                                                                                              What =
                                                                                                                    "Check with the doctor for an individualized recommendation."
                                                                                                              ScreeningRisks =
                                                                                                                              "Finding early cell changes on the cervix that might become cervical cancer, or certain types of human papillomavirus (HPV) means that you can be monitored and treated to prevent cervical cancer."
                                                                                                              ScreeningBenefits =
                                                                                                                                 "You may have some light bleeding or spotting after cervical screening. This should stop within a few hours. If abnormal cells are found and you need treatment, there are some risks, such as:
treating cells that may have gone back to normal on their own, bleeding or an infection, you may be more likely to have a baby early if you get pregnant in the future, but this is rare."
                                                                                                              Grade =
                                                                                                                     NoGrade
                                                                                                              Periodicity =
                                                                                                                           Nothing
                                                                                                              ICD =
                                                                                                                   None })
                                                                                                  No =
                                                                                                      GuidelineProposal
                                                                                                        (NestedRecommendation
                                                                                                           { ID =
                                                                                                                 "NR.00001"
                                                                                                             Title =
                                                                                                                    "Cervical Cancer"
                                                                                                             OneLiner =
                                                                                                                       "The number of deaths from cervical cancer in the US has decreased substantially since the implementation of widespread cervical cancer screening and has declined from 2.8 to 2.3 deaths per 100,000 women from 2000 to 2015."
                                                                                                             Importance =
                                                                                                                         LifeSaving
                                                                                                             Description =
                                                                                                                          "Screening with Pap test alone, hrHPV testing alone, and cotesting offer a reasonable balance between benefits and harms for women aged 30 to 65 years. Women in this age group should discuss with their health care professional which testing strategy is best for them."
                                                                                                             NestedRelations =
                                                                                                                              [{ ParentId =
                                                                                                                                           "NR.00001"
                                                                                                                                 FirstId =
                                                                                                                                          "R.00043"
                                                                                                                                 SecondId =
                                                                                                                                           "R.00044"
                                                                                                                                 Relation =
                                                                                                                                           OR };
                                                                                                                               { ParentId =
                                                                                                                                           "NR.00001"
                                                                                                                                 FirstId =
                                                                                                                                          "R.00044"
                                                                                                                                 SecondId =
                                                                                                                                           "AR.00004"
                                                                                                                                 Relation =
                                                                                                                                           OR }]
                                                                                                             RecommendationsList =
                                                                                                                                  [SimpleRecommendation
                                                                                                                                     { ID =
                                                                                                                                           "R.00043"
                                                                                                                                       Title =
                                                                                                                                              "Pap Test"
                                                                                                                                       OneLiner =
                                                                                                                                                 "Cervical screening is one of the best ways to protect yourself from cervical cancer."
                                                                                                                                       Category =
                                                                                                                                                 Screening
                                                                                                                                       Importance =
                                                                                                                                                   LifeSaving
                                                                                                                                       Description =
                                                                                                                                                    "Cervical cancer develops in a woman's cervix (the entrance to the womb from the vagina). Almost all cases of cervical cancer are caused by HPV, which is a very common virus that can be passed on through any type of sexual contact with a man or a woman.<br> Cancer of the cervix often has no symptoms in its early stages. If you do have symptoms, the most common is abnormal vaginal bleeding, which can occur during or after sex, in between periods, or new bleeding after you have been through the menopause.<br> Abnormal bleeding does not mean you have cervical cancer, but you should see a doctor as soon as possible to get it checked out."
                                                                                                                                       Why =
                                                                                                                                            "This recommendation applies to all asymptomatic individuals with a cervix, regardless of their sexual history. It does not apply to women who
have been diagnosed with a high-grade precancerous cervical lesion or cervical cancer, women with in utero exposure to diethylstilbestrol, or women who have a compromised immune system."
                                                                                                                                       What =
                                                                                                                                             "Cervical cytology, also known as Pap test/smear. During the Pap test, the doctor will use a plastic or metal instrument, called a speculum, to widen your vagina. This helps the doctor examine the vagina and the cervix, and collect a few cells and mucus from the cervix and the area around it. The cells are sent to a laboratory to be checked to see if they look normal. If your result is normal, your doctor may tell you that you can wait three years until your next screening test if you take the Pap test alone, or five years if it is part of a cotesting strategy."
                                                                                                                                       ScreeningRisks =
                                                                                                                                                       "The Pap test (or Pap smear) looks for precancers, cell changes on the cervix that might become cervical cancer if they are not treated appropriately. Finding these changes early means that you can be monitored and treated so they do not get a chance to turn into cervical cancer."
                                                                                                                                       ScreeningBenefits =
                                                                                                                                                          "You may have some light bleeding or spotting after cervical screening. This should stop within a few hours. If abnormal cells are found and you need treatment, there are some risks, such as:
treating cells that may have gone back to normal on their own, bleeding or an infection, you may be more likely to have a baby early if you get pregnant in the future, but this is rare."
                                                                                                                                       Grade =
                                                                                                                                              GradeA
                                                                                                                                       Periodicity =
                                                                                                                                                    EveryXYears
                                                                                                                                                      3
                                                                                                                                       ICD =
                                                                                                                                            None };
                                                                                                                                   SimpleRecommendation
                                                                                                                                     { ID =
                                                                                                                                           "R.00044"
                                                                                                                                       Title =
                                                                                                                                              "Primary hrHPV Testing"
                                                                                                                                       OneLiner =
                                                                                                                                                 "Cervical screening is one of the best ways to protect yourself from cervical cancer."
                                                                                                                                       Category =
                                                                                                                                                 Screening
                                                                                                                                       Importance =
                                                                                                                                                   LifeSaving
                                                                                                                                       Description =
                                                                                                                                                    "Cervical cancer develops in a woman's cervix (the entrance to the womb from the vagina). Almost all cases of cervical cancer are caused by HPV, which is a very common virus that can be passed on through any type of sexual contact with a man or a woman.<br> Cancer of the cervix often has no symptoms in its early stages. If you do have symptoms, the most common is abnormal vaginal bleeding, which can occur during or after sex, in between periods, or new bleeding after you have been through the menopause.<br> Abnormal bleeding does not mean you have cervical cancer, but you should see a doctor as soon as possible to get it checked out."
                                                                                                                                       Why =
                                                                                                                                            "This recommendation applies to all asymptomatic individuals with a cervix, regardless of their sexual history. It does not apply to women who
have been diagnosed with a high-grade precancerous cervical lesion or cervical cancer, women with in utero exposure to diethylstilbestrol, or women who have a compromised immune system."
                                                                                                                                       What =
                                                                                                                                             "Primary HPV testing. If your result is normal, your doctor may tell you that you can wait five years until your next screening test."
                                                                                                                                       ScreeningRisks =
                                                                                                                                                       "Cervical screening checks a sample of cells from your cervix for certain types of human papillomavirus (HPV). These types of HPV can cause abnormal changes to the cells in your cervix and are called "high risk" types of HPV. If these types of HPV are found during screening (an HPV positive result), the sample of cells is then checked for abnormal changes. If abnormal cells are not treated, they may turn into cervical cancer."
                                                                                                                                       ScreeningBenefits =
                                                                                                                                                          "You may have some light bleeding or spotting after cervical screening. This should stop within a few hours. If abnormal cells are found and you need treatment, there are some risks, such as:
treating cells that may have gone back to normal on their own, bleeding or an infection, you may be more likely to have a baby early if you get pregnant in the future, but this is rare."
                                                                                                                                       Grade =
                                                                                                                                              GradeA
                                                                                                                                       Periodicity =
                                                                                                                                                    EveryXYears
                                                                                                                                                      5
                                                                                                                                       ICD =
                                                                                                                                            None };
                                                                                                                                   ComposedRecommendation
                                                                                                                                     { ID =
                                                                                                                                           "AR.00004"
                                                                                                                                       Title =
                                                                                                                                              "Cotesting"
                                                                                                                                       OneLiner =
                                                                                                                                                 "Cervical screening is one of the best ways to protect yourself from cervical cancer."
                                                                                                                                       Importance =
                                                                                                                                                   LifeSaving
                                                                                                                                       Description =
                                                                                                                                                    "In the cotesting strategy, the recommendation is to repeat the tests every 5 years."
                                                                                                                                       Relation =
                                                                                                                                                 AND
                                                                                                                                       RecommendationsList =
                                                                                                                                                            [SimpleRecommendation
                                                                                                                                                               { ID =
                                                                                                                                                                     "R.00044"
                                                                                                                                                                 Title =
                                                                                                                                                                        "Primary hrHPV Testing"
                                                                                                                                                                 OneLiner =
                                                                                                                                                                           "Cervical screening is one of the best ways to protect yourself from cervical cancer."
                                                                                                                                                                 Category =
                                                                                                                                                                           Screening
                                                                                                                                                                 Importance =
                                                                                                                                                                             LifeSaving
                                                                                                                                                                 Description =
                                                                                                                                                                              "Cervical cancer develops in a woman's cervix (the entrance to the womb from the vagina). Almost all cases of cervical cancer are caused by HPV, which is a very common virus that can be passed on through any type of sexual contact with a man or a woman.<br> Cancer of the cervix often has no symptoms in its early stages. If you do have symptoms, the most common is abnormal vaginal bleeding, which can occur during or after sex, in between periods, or new bleeding after you have been through the menopause.<br> Abnormal bleeding does not mean you have cervical cancer, but you should see a doctor as soon as possible to get it checked out."
                                                                                                                                                                 Why =
                                                                                                                                                                      "This recommendation applies to all asymptomatic individuals with a cervix, regardless of their sexual history. It does not apply to women who
have been diagnosed with a high-grade precancerous cervical lesion or cervical cancer, women with in utero exposure to diethylstilbestrol, or women who have a compromised immune system."
                                                                                                                                                                 What =
                                                                                                                                                                       "Primary HPV testing. If your result is normal, your doctor may tell you that you can wait five years until your next screening test."
                                                                                                                                                                 ScreeningRisks =
                                                                                                                                                                                 "Cervical screening checks a sample of cells from your cervix for certain types of human papillomavirus (HPV). These types of HPV can cause abnormal changes to the cells in your cervix and are called "high risk" types of HPV. If these types of HPV are found during screening (an HPV positive result), the sample of cells is then checked for abnormal changes. If abnormal cells are not treated, they may turn into cervical cancer."
                                                                                                                                                                 ScreeningBenefits =
                                                                                                                                                                                    "You may have some light bleeding or spotting after cervical screening. This should stop within a few hours. If abnormal cells are found and you need treatment, there are some risks, such as:
treating cells that may have gone back to normal on their own, bleeding or an infection, you may be more likely to have a baby early if you get pregnant in the future, but this is rare."
                                                                                                                                                                 Grade =
                                                                                                                                                                        GradeA
                                                                                                                                                                 Periodicity =
                                                                                                                                                                              EveryXYears
                                                                                                                                                                                5
                                                                                                                                                                 ICD =
                                                                                                                                                                      None };
                                                                                                                                                             SimpleRecommendation
                                                                                                                                                               { ID =
                                                                                                                                                                     "R.00043"
                                                                                                                                                                 Title =
                                                                                                                                                                        "Pap Test"
                                                                                                                                                                 OneLiner =
                                                                                                                                                                           "Cervical screening is one of the best ways to protect yourself from cervical cancer."
                                                                                                                                                                 Category =
                                                                                                                                                                           Screening
                                                                                                                                                                 Importance =
                                                                                                                                                                             LifeSaving
                                                                                                                                                                 Description =
                                                                                                                                                                              "Cervical cancer develops in a woman's cervix (the entrance to the womb from the vagina). Almost all cases of cervical cancer are caused by HPV, which is a very common virus that can be passed on through any type of sexual contact with a man or a woman.<br> Cancer of the cervix often has no symptoms in its early stages. If you do have symptoms, the most common is abnormal vaginal bleeding, which can occur during or after sex, in between periods, or new bleeding after you have been through the menopause.<br> Abnormal bleeding does not mean you have cervical cancer, but you should see a doctor as soon as possible to get it checked out."
                                                                                                                                                                 Why =
                                                                                                                                                                      "This recommendation applies to all asymptomatic individuals with a cervix, regardless of their sexual history. It does not apply to women who
have been diagnosed with a high-grade precancerous cervical lesion or cervical cancer, women with in utero exposure to diethylstilbestrol, or women who have a compromised immune system."
                                                                                                                                                                 What =
                                                                                                                                                                       "Cervical cytology, also known as Pap test/smear. During the Pap test, the doctor will use a plastic or metal instrument, called a speculum, to widen your vagina. This helps the doctor examine the vagina and the cervix, and collect a few cells and mucus from the cervix and the area around it. The cells are sent to a laboratory to be checked to see if they look normal. If your result is normal, your doctor may tell you that you can wait three years until your next screening test if you take the Pap test alone, or five years if it is part of a cotesting strategy."
                                                                                                                                                                 ScreeningRisks =
                                                                                                                                                                                 "The Pap test (or Pap smear) looks for precancers, cell changes on the cervix that might become cervical cancer if they are not treated appropriately. Finding these changes early means that you can be monitored and treated so they do not get a chance to turn into cervical cancer."
                                                                                                                                                                 ScreeningBenefits =
                                                                                                                                                                                    "You may have some light bleeding or spotting after cervical screening. This should stop within a few hours. If abnormal cells are found and you need treatment, there are some risks, such as:
treating cells that may have gone back to normal on their own, bleeding or an infection, you may be more likely to have a baby early if you get pregnant in the future, but this is rare."
                                                                                                                                                                 Grade =
                                                                                                                                                                        GradeA
                                                                                                                                                                 Periodicity =
                                                                                                                                                                              EveryXYears
                                                                                                                                                                                5
                                                                                                                                                                 ICD =
                                                                                                                                                                      None }] }] }) } }
                                                                             No =
                                                                                 Rejection
                                                                                   GradeD } } } } } }
                No = Rejection NoGrade } }