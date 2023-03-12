Decision
  { LogicalRules =
     Singlet
       (MedicalCondition
          (ICD { Code = "C34"
                 Description = "Malignant neoplasm of bronchus and lung" }))
    Branches =
     { Yes = Rejection NoGrade
       No =
        Decision
          { LogicalRules =
             AND
               (Singlet (Age (GreaterThanOrEqual, Years 50M)),
                Singlet (Age (LowerThanOrEqual, Years 80M)))
            Branches =
             { Yes =
                Decision
                  { LogicalRules =
                     Singlet
                       (Biometric
                          (Specified "Pack-year", GreaterThanOrEqual,
                           { Value = 20M
                             UoM = None }))
                    Branches =
                     { Yes =
                        Decision
                          { LogicalRules =
                             OR
                               (Singlet
                                  (MedicalCondition
                                     (ICD
                                        { Code = "F17.200"
                                          Description =
                                           "Nicotine dependence, unspecified, uncomplicated" })),
                                AND
                                  (Singlet
                                     (MedicalCondition
                                        (ICD
                                           { Code = "F17.211"
                                             Description =
                                              "Nicotine dependence, cigarettes, in remission" })),
                                   Singlet
                                     (Biometric
                                        (Specified
                                           "Duration of [f17.211: nicotine dependence, cigarettes, in remission]",
                                         LowerThanOrEqual,
                                         { Value = 15M
                                           UoM = Some "years" }))))
                            Branches =
                             { Yes =
                                GuidelineProposal
                                  (SimpleRecommendation
                                     { ID = "R.00035"
                                       Title = "Lung Cancer"
                                       OneLiner =
                                        "Lung cancer is the second most common cancer and the leading cause of cancer death in the US."
                                       Category = Screening
                                       Importance = LifeSaving
                                       Description =
                                        "Lung cancer is the leading cause of cancer death and the second most diagnosed cancer in both men and women in the United States. After increasing for decades, lung cancer rates are decreasing nationally, as fewer people smoke cigarettes.
Cigarette smoking is the number one cause of lung cancer. Lung cancer also can be caused by using other types of tobacco (such as pipes or cigars), breathing secondhand smoke, being exposed to substances such as asbestos or radon at home or work, and having a family history of lung cancer. <a href="https://www.cdc.gov/cancer/lung/basic_info/" target="_blank"><i>CDC</i></a>."
                                       Why =
                                        "This recommendation applies to adults aged 50 to 80 years who have a 20 pack-year smoking history and currently smoke or have quit within the past 15 years."
                                       What =
                                        "The only recommended screening test for lung cancer is low-dose computed tomography (also called a low-dose CT scan, or LDCT). During an LDCT scan, you lie on a table and an X-ray machine uses a low dose (amount) of radiation to make detailed images of your lungs. The scan only takes a few minutes and is not painful."
                                       ScreeningRisks =
                                        "One study (NLST) focused on the evaluation of lung cancer screening with LDCT reported a relative risk reduction in lung cancer mortality of 20%."
                                       ScreeningBenefits =
                                        "Harms of screening can include false-positive results (positive test when the person actually does not have the disease or condition) leading to unnecessary tests and invasive procedures, overdiagnosis (findings that are less likely to produce any symptoms during one's lifetime), radiation-induced cancer, incidental findings (findings that are not related to the primary purpose of the CT), and increases in distress or anxiety."
                                       Grade = GradeB
                                       Periodicity = EveryXYears 1
                                       ICD = None })
                               No = Rejection NoGrade } }
                       No = Rejection NoGrade } }
               No = Rejection NoGrade } } } }