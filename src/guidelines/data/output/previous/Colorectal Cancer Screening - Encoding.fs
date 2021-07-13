Decision
  { LogicalRules =
                  OR
                    (Any
                       [Singlet (MedicalCondition (Other "Lynch Syndrome"));
                        Singlet
                          (MedicalCondition
                             (ICD
                                { Code = "D12"
                                  Description =
                                               "Benign neoplasm of colon, rectum, anus and anal canal" }));
                        Singlet
                          (MedicalCondition
                             (ICD
                                { Code = "Z85.03"
                                  Description =
                                               "Personal history of malignant neoplasm of large intestine" }));
                        Singlet
                          (MedicalCondition
                             (ICD
                                { Code = "Z85.04"
                                  Description =
                                               "Personal history of malignant neoplasm of rectum, rectosigmoid junction, and anus" }));
                        Singlet
                          (MedicalCondition
                             (ICD
                                { Code = "C18"
                                  Description = "Malignant neoplasm of colon" }));
                        Singlet
                          (MedicalCondition
                             (ICD
                                { Code = "C19"
                                  Description =
                                               "Malignant neoplasm of rectosigmoid junction" }));
                        Singlet
                          (MedicalCondition
                             (ICD
                                { Code = "C20"
                                  Description = "Malignant neoplasm of rectum" }));
                        Singlet
                          (MedicalCondition
                             (ICD
                                { Code = "C21"
                                  Description =
                                               "Malignant neoplasm of anus and anal canal" }))],
                     OR
                       (Any
                          [Singlet
                             (MedicalCondition
                                (Other
                                   "Family history of Lynch Syndrome or Familial adenomatous polyposis"));
                           Singlet
                             (MedicalCondition
                                (Other "Family history of colorectal cancer"))],
                        Any
                          [Singlet
                             (MedicalCondition
                                (ICD { Code = "K50"
                                       Description = "Crohn's disease" }));
                           Singlet
                             (MedicalCondition
                                (ICD { Code = "K51"
                                       Description = "Ulcerative colitis" }))]))
    Branches =
              { Yes = Rejection NoGrade
                No =
                    Decision
                      { LogicalRules =
                                      AND
                                        (Singlet
                                           (Age (GreaterThanOrEqual, Years 50M)),
                                         Singlet
                                           (Age (LowerThanOrEqual, Years 85M)))
                        Branches =
                                  { Yes =
                                         Decision
                                           { LogicalRules =
                                                           Singlet
                                                             (Age
                                                                (GreaterThan,
                                                                 Years 75M))
                                             Branches =
                                                       { Yes =
                                                              GuidelineProposal
                                                                (SimpleRecommendation
                                                                   { ID =
                                                                         "R.00008"
                                                                     Title =
                                                                            "Colorectal Cancer"
                                                                     OneLiner =
                                                                               "Colorectal cancer screening saves lives."
                                                                     Category =
                                                                               Screening
                                                                     Importance =
                                                                                 LifeSaving
                                                                     Description =
                                                                                  "Colorectal cancer is cancer that occurs in the colon or rectum. Sometimes it is called colon cancer, for short. The colon is the large intestine or large bowel. The rectum is the passageway that connects the colon to the anus.
Sometimes abnormal growths, called polyps, form in the colon or rectum. Over time, some polyps may turn into cancer."
                                                                     Why =
                                                                          "The decision to screen for colorectal cancer in adults aged 76 to 85 years should be an individual one, taking into account the patient’s overall health and prior screening history."
                                                                     What =
                                                                           "Adults age 76 to 85 are recommended to ask their doctor if they should be screened."
                                                                     ScreeningRisks =
                                                                                     "Screening tests can find polyps so they can be removed before turning into cancer. Screening also helps find colorectal cancer at an early stage, when treatment works best."
                                                                     ScreeningBenefits =
                                                                                        "The majority of harms result from the use of colonoscopy, either as the screening test or as follow-up for positive findings detected by other screening tests. The rate of serious adverse events from colorectal cancer screening increases with age."
                                                                     Grade =
                                                                            GradeC
                                                                     Periodicity =
                                                                                  Nothing
                                                                     ICD = None })
                                                         No =
                                                             GuidelineProposal
                                                               (ComposedRecommendation
                                                                  { ID =
                                                                        "OR.00002"
                                                                    Title =
                                                                           "Colorectal Cancer"
                                                                    OneLiner =
                                                                              "Colorectal cancer is the second leading cause of cancer death in the US."
                                                                    Importance =
                                                                                LifeSaving
                                                                    Description =
                                                                                 "Below are various screening tests for colorectal cancer. Talk to your care provider to see which is best for you."
                                                                    Relation =
                                                                              OR
                                                                    RecommendationsList =
                                                                                         [SimpleRecommendation
                                                                                            { ID =
                                                                                                  "R.00002"
                                                                                              Title =
                                                                                                     "gFOBT"
                                                                                              OneLiner =
                                                                                                        "Colorectal cancer screening saves lives."
                                                                                              Category =
                                                                                                        Screening
                                                                                              Importance =
                                                                                                          LifeSaving
                                                                                              Description =
                                                                                                           "Colorectal cancer is cancer that occurs in the colon or rectum. Sometimes it is called colon cancer, for short. The colon is the large intestine or large bowel. The rectum is the passageway that connects the colon to the anus.
Sometimes abnormal growths, called polyps, form in the colon or rectum. Over time, some polyps may turn into cancer."
                                                                                              Why =
                                                                                                   "This recommendation applies to asymptomatic adults 50 years and older who are at average risk of colorectal cancer and who do not have a family history of known genetic disorders that predispose them to a high lifetime risk of colorectalcancer (such as Lynch syndrome or familial adenomatouspolyposis), a personal history of inflammatory bowel disease, a previous adenomatous polyp, or previous colorectal cancer."
                                                                                              What =
                                                                                                    "The guaiac-based fecal occult blood test (gFOBT). It uses the chemical guaiac to detect blood in the stool. It is done once a year. For this test, you receive a test kit from your health care provider. At home, you use a stick or brush to obtain a small amount of stool. You return the test kit to the doctor or a lab, where the stool samples are checked for the presence of blood. It is important to know that if your test result is positive or abnormal, a colonoscopy test is needed to complete the screening process."
                                                                                              ScreeningRisks =
                                                                                                              "Screening tests can find polyps so they can be removed before turning into cancer. Screening also helps find colorectal cancer at an early stage, when treatment works best."
                                                                                              ScreeningBenefits =
                                                                                                                 "No screening test is 100% reliable. There's a chance a cancer could be missed, meaning you might be falsely reassured.
There's also a small risk that the colonoscopy test you might have if screening finds something unusual could damage your bowel, but this is rare."
                                                                                              Grade =
                                                                                                     GradeA
                                                                                              Periodicity =
                                                                                                           Nothing
                                                                                              ICD =
                                                                                                   None };
                                                                                          SimpleRecommendation
                                                                                            { ID =
                                                                                                  "R.00003"
                                                                                              Title =
                                                                                                     "FIT"
                                                                                              OneLiner =
                                                                                                        "Colorectal cancer screening saves lives."
                                                                                              Category =
                                                                                                        Screening
                                                                                              Importance =
                                                                                                          LifeSaving
                                                                                              Description =
                                                                                                           "Colorectal cancer is cancer that occurs in the colon or rectum. Sometimes it is called colon cancer, for short. The colon is the large intestine or large bowel. The rectum is the passageway that connects the colon to the anus.
Sometimes abnormal growths, called polyps, form in the colon or rectum. Over time, some polyps may turn into cancer."
                                                                                              Why =
                                                                                                   "This recommendation applies to asymptomatic adults 50 years and older who are at average risk of colorectal cancer and who do not have a family history of known genetic disorders that predispose them to a high lifetime risk of colorectalcancer (such as Lynch syndrome or familial adenomatouspolyposis), a personal history of inflammatory bowel disease, a previous adenomatous polyp, or previous colorectal cancer."
                                                                                              What =
                                                                                                    "The fecal immunochemical test (FIT) uses antibodies to detect blood in the stool. It is done once a year. For this test, you receive a test kit from your health care provider. At home, you use a stick or brush to obtain a small amount of stool. You return the test kit to the doctor or a lab, where the stool samples are checked for the presence of blood. It is important to know that if your test result is positive or abnormal, a colonoscopy test is needed to complete the screening process."
                                                                                              ScreeningRisks =
                                                                                                              "Screening tests can find polyps so they can be removed before turning into cancer. Screening also helps find colorectal cancer at an early stage, when treatment works best."
                                                                                              ScreeningBenefits =
                                                                                                                 "No screening test is 100% reliable. There's a chance a cancer could be missed, meaning you might be falsely reassured.
There's also a small risk that the colonoscopy test you might have if screening finds something unusual could damage your bowel, but this is rare."
                                                                                              Grade =
                                                                                                     GradeA
                                                                                              Periodicity =
                                                                                                           Nothing
                                                                                              ICD =
                                                                                                   None };
                                                                                          SimpleRecommendation
                                                                                            { ID =
                                                                                                  "R.00004"
                                                                                              Title =
                                                                                                     "FIT-DNA"
                                                                                              OneLiner =
                                                                                                        "Colorectal cancer screening saves lives."
                                                                                              Category =
                                                                                                        Screening
                                                                                              Importance =
                                                                                                          LifeSaving
                                                                                              Description =
                                                                                                           "Colorectal cancer is cancer that occurs in the colon or rectum. Sometimes it is called colon cancer, for short. The colon is the large intestine or large bowel. The rectum is the passageway that connects the colon to the anus.
Sometimes abnormal growths, called polyps, form in the colon or rectum. Over time, some polyps may turn into cancer."
                                                                                              Why =
                                                                                                   "This recommendation applies to asymptomatic adults 50 years and older who are at average risk of colorectal cancer and who do not have a family history of known genetic disorders that predispose them to a high lifetime risk of colorectalcancer (such as Lynch syndrome or familial adenomatouspolyposis), a personal history of inflammatory bowel disease, a previous adenomatous polyp, or previous colorectal cancer."
                                                                                              What =
                                                                                                    "The FIT-DNA test (also referred to as the stool DNA test) combines the fecal immunochemical test (FIT) with a test that detects altered DNA in the stool. For this test, you collect an entire bowel movement and send it to a lab, where it is checked for cancer cells. It is done once every three years."
                                                                                              ScreeningRisks =
                                                                                                              "Screening tests can find polyps so they can be removed before turning into cancer. Screening also helps find colorectal cancer at an early stage, when treatment works best."
                                                                                              ScreeningBenefits =
                                                                                                                 "No screening test is 100% reliable. There's a chance a cancer could be missed, meaning you might be falsely reassured.
There's also a small risk that the colonoscopy test you might have if screening finds something unusual could damage your bowel, but this is rare."
                                                                                              Grade =
                                                                                                     GradeA
                                                                                              Periodicity =
                                                                                                           Nothing
                                                                                              ICD =
                                                                                                   None };
                                                                                          SimpleRecommendation
                                                                                            { ID =
                                                                                                  "R.00005"
                                                                                              Title =
                                                                                                     "Flexible Sigmoidoscopy"
                                                                                              OneLiner =
                                                                                                        "Colorectal cancer screening saves lives."
                                                                                              Category =
                                                                                                        Screening
                                                                                              Importance =
                                                                                                          LifeSaving
                                                                                              Description =
                                                                                                           "Colorectal cancer is cancer that occurs in the colon or rectum. Sometimes it is called colon cancer, for short. The colon is the large intestine or large bowel. The rectum is the passageway that connects the colon to the anus.
Sometimes abnormal growths, called polyps, form in the colon or rectum. Over time, some polyps may turn into cancer."
                                                                                              Why =
                                                                                                   "This recommendation applies to asymptomatic adults 50 years and older who are at average risk of colorectal cancer and who do not have a family history of known genetic disorders that predispose them to a high lifetime risk of colorectalcancer (such as Lynch syndrome or familial adenomatouspolyposis), a personal history of inflammatory bowel disease, a previous adenomatous polyp, or previous colorectal cancer."
                                                                                              What =
                                                                                                    "Flexible Sigmoidoscopy. For this test, the doctor puts a short, thin, flexible, lighted tube into your rectum. The doctor checks for polyps or cancer inside the rectum and lower third of the colon. It is done once every 5 years, or every 10 years with a FIT every year. It is important to know that if your test result is positive or abnormal, a colonoscopy test is needed to complete the screening process."
                                                                                              ScreeningRisks =
                                                                                                              "Screening tests can find polyps so they can be removed before turning into cancer. Screening also helps find colorectal cancer at an early stage, when treatment works best."
                                                                                              ScreeningBenefits =
                                                                                                                 "No screening test is 100% reliable. There's a chance a cancer could be missed, meaning you might be falsely reassured.
There's also a small risk that the colonoscopy test you might have if screening finds something unusual could damage your bowel, but this is rare. Potential harms are colonic perforation (1/10.000 examinations) and bleeding(2 major bleeding episodes/10.000 examinations)"
                                                                                              Grade =
                                                                                                     GradeA
                                                                                              Periodicity =
                                                                                                           Nothing
                                                                                              ICD =
                                                                                                   None };
                                                                                          SimpleRecommendation
                                                                                            { ID =
                                                                                                  "R.00006"
                                                                                              Title =
                                                                                                     "Colonoscopy"
                                                                                              OneLiner =
                                                                                                        "“My fear of colonoscopies was nothing compared to my fear of dying from colorectal cancer!”"
                                                                                              Category =
                                                                                                        Screening
                                                                                              Importance =
                                                                                                          LifeSaving
                                                                                              Description =
                                                                                                           "Colorectal cancer is cancer that occurs in the colon or rectum. Sometimes it is called colon cancer, for short. The colon is the large intestine or large bowel. The rectum is the passageway that connects the colon to the anus.
Sometimes abnormal growths, called polyps, form in the colon or rectum. Over time, some polyps may turn into cancer."
                                                                                              Why =
                                                                                                   "This recommendation applies to asymptomatic adults 50 years and older who are at average risk of colorectal cancer and who do not have a family history of known genetic disorders that predispose them to a high lifetime risk of colorectalcancer (such as Lynch syndrome or familial adenomatouspolyposis), a personal history of inflammatory bowel disease, a previous adenomatous polyp, or previous colorectal cancer."
                                                                                              What =
                                                                                                    "Colonoscopy. This is similar to flexible sigmoidoscopy, except the doctor uses a longer, thin, flexible, lighted tube to check for polyps or cancer inside the rectum and the entire colon. During the test, the doctor can find and remove most polyps and some cancers. Colonoscopy also is used as a follow-up test if anything unusual is found during one of the other screening tests."
                                                                                              ScreeningRisks =
                                                                                                              "Screening tests can find polyps so they can be removed before turning into cancer. Screening also helps find colorectal cancer at an early stage, when treatment works best."
                                                                                              ScreeningBenefits =
                                                                                                                 "Bowel preparation is necesary, which is unpleasant, and involves dehydration and electrolyte imbalances. The procedure is done under sedation which involves risks for cardiovascular events. Other potential harms include infection, colon perforation (4/10.000 screening colonoscopies), and bleeding (8 major bleeding episodes/10.000screening colonoscopies)."
                                                                                              Grade =
                                                                                                     GradeA
                                                                                              Periodicity =
                                                                                                           Nothing
                                                                                              ICD =
                                                                                                   None };
                                                                                          SimpleRecommendation
                                                                                            { ID =
                                                                                                  "R.00007"
                                                                                              Title =
                                                                                                     "CT Colonography"
                                                                                              OneLiner =
                                                                                                        "Colorectal cancer screening saves lives."
                                                                                              Category =
                                                                                                        Screening
                                                                                              Importance =
                                                                                                          LifeSaving
                                                                                              Description =
                                                                                                           "Colorectal cancer is cancer that occurs in the colon or rectum. Sometimes it is called colon cancer, for short. The colon is the large intestine or large bowel. The rectum is the passageway that connects the colon to the anus.
Sometimes abnormal growths, called polyps, form in the colon or rectum. Over time, some polyps may turn into cancer."
                                                                                              Why =
                                                                                                   "This recommendation applies to asymptomatic adults 50 years and older who are at average risk of colorectal cancer and who do not have a family history of known genetic disorders that predispose them to a high lifetime risk of colorectalcancer (such as Lynch syndrome or familial adenomatouspolyposis), a personal history of inflammatory bowel disease, a previous adenomatous polyp, or previous colorectal cancer."
                                                                                              What =
                                                                                                    "Computed tomography (CT) colonography, also called a virtual colonoscopy, uses X-rays and computers to produce images of the entire colon, which are displayed on a computer screen for the doctor to analyze. It is done once every 5 years."
                                                                                              ScreeningRisks =
                                                                                                              "Screening tests can find polyps so they can be removed before turning into cancer. Screening also helps find colorectal cancer at an early stage, when treatment works best."
                                                                                              ScreeningBenefits =
                                                                                                                 "No screening test is 100% reliable. There's a chance a cancer could be missed, meaning you might be falsely reassured.
There's also a small risk that the colonoscopy test you might have if screening finds something unusual could damage your bowel, but this is rare."
                                                                                              Grade =
                                                                                                     GradeA
                                                                                              Periodicity =
                                                                                                           Nothing
                                                                                              ICD =
                                                                                                   None }] }) } }
                                    No = Rejection NoGrade } } } }