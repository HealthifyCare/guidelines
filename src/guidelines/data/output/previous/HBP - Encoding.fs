Decision
  { LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 18M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (Age (GreaterThanOrEqual, Years 40M))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            AND
                                                              (Singlet
                                                                 (Biometric
                                                                    (SBP,
                                                                     GreaterThanOrEqual,
                                                                     { Value =
                                                                              120M
                                                                       UoM =
                                                                            Some
                                                                              "mmHg" })),
                                                               AND
                                                                 (Singlet
                                                                    (Biometric
                                                                       (SBP,
                                                                        LowerThanOrEqual,
                                                                        { Value =
                                                                                 129M
                                                                          UoM =
                                                                               Some
                                                                                 "mmHg" })),
                                                                  Not
                                                                    (Singlet
                                                                       (MedicalCondition
                                                                          (ICD
                                                                             { Code =
                                                                                     "I10"
                                                                               Description =
                                                                                            "Essential (primary) hypertension" })))))
                                              Branches =
                                                        { Yes =
                                                               GuidelineProposal
                                                                 (ComposedRecommendation
                                                                    { ID =
                                                                          "OR.00004"
                                                                      Title =
                                                                             "High Blood Pressure"
                                                                      OneLiner =
                                                                                "High blood pressure increases the risk for heart disease and stroke, two leading causes of death for Americans. <a href="https://www.cdc.gov/bloodpressure/" target="_blank"><i>CDC</i></a>."
                                                                      Importance =
                                                                                  LifeSaving
                                                                      Description =
                                                                                   "Ambulatory and home blood pressure monitoring can be used to confirm a diagnosis of hypertension after initial screening at the doctor's office."
                                                                      Relation =
                                                                                OR
                                                                      RecommendationsList =
                                                                                           [SimpleRecommendation
                                                                                              { ID =
                                                                                                    "R.00026"
                                                                                                Title =
                                                                                                       "Ambulatory BP Monitoring"
                                                                                                OneLiner =
                                                                                                          "High blood pressure rarely has noticeable symptoms, but if untreated, it increases your risk of serious problems such as heart attacks and strokes."
                                                                                                Category =
                                                                                                          Screening
                                                                                                Importance =
                                                                                                            LifeSaving
                                                                                                Description =
                                                                                                             "Blood pressure is recorded with 2 numbers. The systolic pressure (higher number) is the force at which your heart pumps blood around your body.
The diastolic pressure (lower number) is the resistance to the blood flow in the blood vessels. They're both measured in millimetres of mercury (mmHg).
As a general guide: high blood pressure is considered to be 140/90 mmHg or higher (or 150/90mmHg or higher if you're over the age of 80); ideal blood pressure is usually considered to be between 90/60 mmHg and 120/80 mmHg.  Blood pressure readings between 120/80mmHg and 140/90mmHg could mean you're at risk of developing high blood pressure if you do not take steps to keep your blood pressure under control.
Everyone's blood pressure will be slightly different. What's considered low or high for you may be normal for someone else."
                                                                                                Why =
                                                                                                     "This recommendation applies to adults aged 18
years or older without known hypertension. Persons at increased risk for high blood pressure are those who have high-normal blood pressure (130–139/85–89 mm Hg), those who are overweight or obese, and African Americans."
                                                                                                What =
                                                                                                      "In addition to office blood pressure measurement, ambulatory blood pressure monitoring may be used to confirm a diagnosis of hypertension after initial screening. Ambulatory blood pressure monitoring devices are small, portable machines that record blood pressure at regular intervals over 12 to 24 hours while patients go about their normal activities and while they are sleeping. Measurements are typically taken at 20- to 30-minute intervals."
                                                                                                ScreeningRisks =
                                                                                                                "There is good evidence that screening for and treatment of high blood pressure in  adults substantially reduces the incidence of cardiovascular events. Elevated 24-hour ambulatory systolic blood pressure was consistently and significantly associated with stroke and other cardiovascular outcomes, independent of office blood pressure and with greater predictive value. Because of its large evidence base, ambulatory blood pressure measurement is considered the best confirmatory test for hypertension."
                                                                                                ScreeningBenefits =
                                                                                                                   "The harms of screening may be relatively minor and short-term in nature. Four studies addressed harms associated with ambulatory blood pressure measurement and found that use of the monitoring device was associated with sleep disturbances, discomfort, and restrictions in daily activities."
                                                                                                Grade =
                                                                                                       GradeA
                                                                                                Periodicity =
                                                                                                             EveryXYears
                                                                                                               1
                                                                                                ICD =
                                                                                                     None };
                                                                                            SimpleRecommendation
                                                                                              { ID =
                                                                                                    "R.00027"
                                                                                                Title =
                                                                                                       "Home BP Monitoring"
                                                                                                OneLiner =
                                                                                                          "High blood pressure rarely has noticeable symptoms, but if untreated, it increases your risk of serious problems such as heart attacks and strokes."
                                                                                                Category =
                                                                                                          Screening
                                                                                                Importance =
                                                                                                            LifeSaving
                                                                                                Description =
                                                                                                             "Blood pressure is recorded with 2 numbers. The systolic pressure (higher number) is the force at which your heart pumps blood around your body.
The diastolic pressure (lower number) is the resistance to the blood flow in the blood vessels. They're both measured in millimetres of mercury (mmHg).
As a general guide: high blood pressure is considered to be 140/90 mmHg or higher (or 150/90mmHg or higher if you're over the age of 80); ideal blood pressure is usually considered to be between 90/60 mmHg and 120/80 mmHg.  Blood pressure readings between 120/80mmHg and 140/90mmHg could mean you're at risk of developing high blood pressure if you do not take steps to keep your blood pressure under control.
Everyone's blood pressure will be slightly different. What's considered low or high for you may be normal for someone else."
                                                                                                Why =
                                                                                                     "This recommendation applies to adults aged 18
years or older without known hypertension. Persons at increased risk for high blood pressure are those who have high-normal blood pressure (130–139/85–89 mm Hg), those who are overweight or obese, and African Americans."
                                                                                                What =
                                                                                                      "In addition to office blood pressure measurement, home blood pressure measurement. may be used to confirm a diagnosis of hypertension after initial screening. Home blood pressure monitoring may also be a reasonable confirmatory method for high blood pressure but has less evidence to support its use, compared to the ambulatory measurement. The devices that can be used are fully automated oscillometric devices that record measurements taken from the patient's brachial artery. More <a href="https://www.cdc.gov/bloodpressure/measure.htm" target="_blank">info</a>."
                                                                                                ScreeningRisks =
                                                                                                                "There is good evidence that screening for and treatment of high blood pressure in  adults substantially reduces the incidence of cardiovascular events.   Four studies found that elevated blood pressure with home blood pressure monitoring showed a significant association with increased risk for cardiovascular outcomes."
                                                                                                ScreeningBenefits =
                                                                                                                   "The harms of screening may be relatively minor and short-term in nature. Four studies addressed harms associated with ambulatory blood pressure measurement and found that use of the monitoring device was associated with sleep disturbances, discomfort, and restrictions in daily activities."
                                                                                                Grade =
                                                                                                       GradeA
                                                                                                Periodicity =
                                                                                                             EveryXYears
                                                                                                               1
                                                                                                ICD =
                                                                                                     None }] })
                                                          No = Rejection NoGrade } }
                                     No =
                                         Decision
                                           { LogicalRules =
                                                           OR
                                                             (Singlet
                                                                (Biometric
                                                                   (SBP,
                                                                    GreaterThanOrEqual,
                                                                    { Value =
                                                                             130M
                                                                      UoM =
                                                                           Some
                                                                             "mmHg" })),
                                                              OR
                                                                (Singlet
                                                                   (Biometric
                                                                      (DBP,
                                                                       GreaterThanOrEqual,
                                                                       { Value =
                                                                                85M
                                                                         UoM =
                                                                              Some
                                                                                "mmHg" })),
                                                                 OR
                                                                   (Singlet
                                                                      (Score
                                                                         (BMI,
                                                                          GreaterThan,
                                                                          25M)),
                                                                    Singlet
                                                                      (MedicalCondition
                                                                         (Other
                                                                            "Black")))))
                                             Branches =
                                                       { Yes =
                                                              Decision
                                                                { LogicalRules =
                                                                                AND
                                                                                  (Singlet
                                                                                     (Biometric
                                                                                        (SBP,
                                                                                         GreaterThanOrEqual,
                                                                                         { Value =
                                                                                                  120M
                                                                                           UoM =
                                                                                                Some
                                                                                                  "mmHg" })),
                                                                                   AND
                                                                                     (Singlet
                                                                                        (Biometric
                                                                                           (SBP,
                                                                                            LowerThanOrEqual,
                                                                                            { Value =
                                                                                                     129M
                                                                                              UoM =
                                                                                                   Some
                                                                                                     "mmHg" })),
                                                                                      Not
                                                                                        (Singlet
                                                                                           (MedicalCondition
                                                                                              (ICD
                                                                                                 { Code =
                                                                                                         "I10"
                                                                                                   Description =
                                                                                                                "Essential (primary) hypertension" })))))
                                                                  Branches =
                                                                            { Yes =
                                                                                   GuidelineProposal
                                                                                     (ComposedRecommendation
                                                                                        { ID =
                                                                                              "OR.00004"
                                                                                          Title =
                                                                                                 "High Blood Pressure"
                                                                                          OneLiner =
                                                                                                    "High blood pressure increases the risk for heart disease and stroke, two leading causes of death for Americans. <a href="https://www.cdc.gov/bloodpressure/" target="_blank"><i>CDC</i></a>."
                                                                                          Importance =
                                                                                                      LifeSaving
                                                                                          Description =
                                                                                                       "Ambulatory and home blood pressure monitoring can be used to confirm a diagnosis of hypertension after initial screening at the doctor's office."
                                                                                          Relation =
                                                                                                    OR
                                                                                          RecommendationsList =
                                                                                                               [SimpleRecommendation
                                                                                                                  { ID =
                                                                                                                        "R.00026"
                                                                                                                    Title =
                                                                                                                           "Ambulatory BP Monitoring"
                                                                                                                    OneLiner =
                                                                                                                              "High blood pressure rarely has noticeable symptoms, but if untreated, it increases your risk of serious problems such as heart attacks and strokes."
                                                                                                                    Category =
                                                                                                                              Screening
                                                                                                                    Importance =
                                                                                                                                LifeSaving
                                                                                                                    Description =
                                                                                                                                 "Blood pressure is recorded with 2 numbers. The systolic pressure (higher number) is the force at which your heart pumps blood around your body.
The diastolic pressure (lower number) is the resistance to the blood flow in the blood vessels. They're both measured in millimetres of mercury (mmHg).
As a general guide: high blood pressure is considered to be 140/90 mmHg or higher (or 150/90mmHg or higher if you're over the age of 80); ideal blood pressure is usually considered to be between 90/60 mmHg and 120/80 mmHg.  Blood pressure readings between 120/80mmHg and 140/90mmHg could mean you're at risk of developing high blood pressure if you do not take steps to keep your blood pressure under control.
Everyone's blood pressure will be slightly different. What's considered low or high for you may be normal for someone else."
                                                                                                                    Why =
                                                                                                                         "This recommendation applies to adults aged 18
years or older without known hypertension. Persons at increased risk for high blood pressure are those who have high-normal blood pressure (130–139/85–89 mm Hg), those who are overweight or obese, and African Americans."
                                                                                                                    What =
                                                                                                                          "In addition to office blood pressure measurement, ambulatory blood pressure monitoring may be used to confirm a diagnosis of hypertension after initial screening. Ambulatory blood pressure monitoring devices are small, portable machines that record blood pressure at regular intervals over 12 to 24 hours while patients go about their normal activities and while they are sleeping. Measurements are typically taken at 20- to 30-minute intervals."
                                                                                                                    ScreeningRisks =
                                                                                                                                    "There is good evidence that screening for and treatment of high blood pressure in  adults substantially reduces the incidence of cardiovascular events. Elevated 24-hour ambulatory systolic blood pressure was consistently and significantly associated with stroke and other cardiovascular outcomes, independent of office blood pressure and with greater predictive value. Because of its large evidence base, ambulatory blood pressure measurement is considered the best confirmatory test for hypertension."
                                                                                                                    ScreeningBenefits =
                                                                                                                                       "The harms of screening may be relatively minor and short-term in nature. Four studies addressed harms associated with ambulatory blood pressure measurement and found that use of the monitoring device was associated with sleep disturbances, discomfort, and restrictions in daily activities."
                                                                                                                    Grade =
                                                                                                                           GradeA
                                                                                                                    Periodicity =
                                                                                                                                 EveryXYears
                                                                                                                                   1
                                                                                                                    ICD =
                                                                                                                         None };
                                                                                                                SimpleRecommendation
                                                                                                                  { ID =
                                                                                                                        "R.00027"
                                                                                                                    Title =
                                                                                                                           "Home BP Monitoring"
                                                                                                                    OneLiner =
                                                                                                                              "High blood pressure rarely has noticeable symptoms, but if untreated, it increases your risk of serious problems such as heart attacks and strokes."
                                                                                                                    Category =
                                                                                                                              Screening
                                                                                                                    Importance =
                                                                                                                                LifeSaving
                                                                                                                    Description =
                                                                                                                                 "Blood pressure is recorded with 2 numbers. The systolic pressure (higher number) is the force at which your heart pumps blood around your body.
The diastolic pressure (lower number) is the resistance to the blood flow in the blood vessels. They're both measured in millimetres of mercury (mmHg).
As a general guide: high blood pressure is considered to be 140/90 mmHg or higher (or 150/90mmHg or higher if you're over the age of 80); ideal blood pressure is usually considered to be between 90/60 mmHg and 120/80 mmHg.  Blood pressure readings between 120/80mmHg and 140/90mmHg could mean you're at risk of developing high blood pressure if you do not take steps to keep your blood pressure under control.
Everyone's blood pressure will be slightly different. What's considered low or high for you may be normal for someone else."
                                                                                                                    Why =
                                                                                                                         "This recommendation applies to adults aged 18
years or older without known hypertension. Persons at increased risk for high blood pressure are those who have high-normal blood pressure (130–139/85–89 mm Hg), those who are overweight or obese, and African Americans."
                                                                                                                    What =
                                                                                                                          "In addition to office blood pressure measurement, home blood pressure measurement. may be used to confirm a diagnosis of hypertension after initial screening. Home blood pressure monitoring may also be a reasonable confirmatory method for high blood pressure but has less evidence to support its use, compared to the ambulatory measurement. The devices that can be used are fully automated oscillometric devices that record measurements taken from the patient's brachial artery. More <a href="https://www.cdc.gov/bloodpressure/measure.htm" target="_blank">info</a>."
                                                                                                                    ScreeningRisks =
                                                                                                                                    "There is good evidence that screening for and treatment of high blood pressure in  adults substantially reduces the incidence of cardiovascular events.   Four studies found that elevated blood pressure with home blood pressure monitoring showed a significant association with increased risk for cardiovascular outcomes."
                                                                                                                    ScreeningBenefits =
                                                                                                                                       "The harms of screening may be relatively minor and short-term in nature. Four studies addressed harms associated with ambulatory blood pressure measurement and found that use of the monitoring device was associated with sleep disturbances, discomfort, and restrictions in daily activities."
                                                                                                                    Grade =
                                                                                                                           GradeA
                                                                                                                    Periodicity =
                                                                                                                                 EveryXYears
                                                                                                                                   1
                                                                                                                    ICD =
                                                                                                                         None }] })
                                                                              No =
                                                                                  Rejection
                                                                                    NoGrade } }
                                                         No =
                                                             Decision
                                                               { LogicalRules =
                                                                               AND
                                                                                 (Singlet
                                                                                    (Biometric
                                                                                       (SBP,
                                                                                        GreaterThanOrEqual,
                                                                                        { Value =
                                                                                                 120M
                                                                                          UoM =
                                                                                               Some
                                                                                                 "mmHg" })),
                                                                                  AND
                                                                                    (Singlet
                                                                                       (Biometric
                                                                                          (SBP,
                                                                                           LowerThanOrEqual,
                                                                                           { Value =
                                                                                                    129M
                                                                                             UoM =
                                                                                                  Some
                                                                                                    "mmHg" })),
                                                                                     Not
                                                                                       (Singlet
                                                                                          (MedicalCondition
                                                                                             (ICD
                                                                                                { Code =
                                                                                                        "I10"
                                                                                                  Description =
                                                                                                               "Essential (primary) hypertension" })))))
                                                                 Branches =
                                                                           { Yes =
                                                                                  GuidelineProposal
                                                                                    (ComposedRecommendation
                                                                                       { ID =
                                                                                             "OR.00004"
                                                                                         Title =
                                                                                                "High Blood Pressure"
                                                                                         OneLiner =
                                                                                                   "High blood pressure increases the risk for heart disease and stroke, two leading causes of death for Americans. <a href="https://www.cdc.gov/bloodpressure/" target="_blank"><i>CDC</i></a>."
                                                                                         Importance =
                                                                                                     LifeSaving
                                                                                         Description =
                                                                                                      "Ambulatory and home blood pressure monitoring can be used to confirm a diagnosis of hypertension after initial screening at the doctor's office."
                                                                                         Relation =
                                                                                                   OR
                                                                                         RecommendationsList =
                                                                                                              [SimpleRecommendation
                                                                                                                 { ID =
                                                                                                                       "R.00026"
                                                                                                                   Title =
                                                                                                                          "Ambulatory BP Monitoring"
                                                                                                                   OneLiner =
                                                                                                                             "High blood pressure rarely has noticeable symptoms, but if untreated, it increases your risk of serious problems such as heart attacks and strokes."
                                                                                                                   Category =
                                                                                                                             Screening
                                                                                                                   Importance =
                                                                                                                               LifeSaving
                                                                                                                   Description =
                                                                                                                                "Blood pressure is recorded with 2 numbers. The systolic pressure (higher number) is the force at which your heart pumps blood around your body.
The diastolic pressure (lower number) is the resistance to the blood flow in the blood vessels. They're both measured in millimetres of mercury (mmHg).
As a general guide: high blood pressure is considered to be 140/90 mmHg or higher (or 150/90mmHg or higher if you're over the age of 80); ideal blood pressure is usually considered to be between 90/60 mmHg and 120/80 mmHg.  Blood pressure readings between 120/80mmHg and 140/90mmHg could mean you're at risk of developing high blood pressure if you do not take steps to keep your blood pressure under control.
Everyone's blood pressure will be slightly different. What's considered low or high for you may be normal for someone else."
                                                                                                                   Why =
                                                                                                                        "This recommendation applies to adults aged 18
years or older without known hypertension. Persons at increased risk for high blood pressure are those who have high-normal blood pressure (130–139/85–89 mm Hg), those who are overweight or obese, and African Americans."
                                                                                                                   What =
                                                                                                                         "In addition to office blood pressure measurement, ambulatory blood pressure monitoring may be used to confirm a diagnosis of hypertension after initial screening. Ambulatory blood pressure monitoring devices are small, portable machines that record blood pressure at regular intervals over 12 to 24 hours while patients go about their normal activities and while they are sleeping. Measurements are typically taken at 20- to 30-minute intervals."
                                                                                                                   ScreeningRisks =
                                                                                                                                   "There is good evidence that screening for and treatment of high blood pressure in  adults substantially reduces the incidence of cardiovascular events. Elevated 24-hour ambulatory systolic blood pressure was consistently and significantly associated with stroke and other cardiovascular outcomes, independent of office blood pressure and with greater predictive value. Because of its large evidence base, ambulatory blood pressure measurement is considered the best confirmatory test for hypertension."
                                                                                                                   ScreeningBenefits =
                                                                                                                                      "The harms of screening may be relatively minor and short-term in nature. Four studies addressed harms associated with ambulatory blood pressure measurement and found that use of the monitoring device was associated with sleep disturbances, discomfort, and restrictions in daily activities."
                                                                                                                   Grade =
                                                                                                                          GradeA
                                                                                                                   Periodicity =
                                                                                                                                EveryXYears
                                                                                                                                  3
                                                                                                                   ICD =
                                                                                                                        None };
                                                                                                               SimpleRecommendation
                                                                                                                 { ID =
                                                                                                                       "R.00027"
                                                                                                                   Title =
                                                                                                                          "Home BP Monitoring"
                                                                                                                   OneLiner =
                                                                                                                             "High blood pressure rarely has noticeable symptoms, but if untreated, it increases your risk of serious problems such as heart attacks and strokes."
                                                                                                                   Category =
                                                                                                                             Screening
                                                                                                                   Importance =
                                                                                                                               LifeSaving
                                                                                                                   Description =
                                                                                                                                "Blood pressure is recorded with 2 numbers. The systolic pressure (higher number) is the force at which your heart pumps blood around your body.
The diastolic pressure (lower number) is the resistance to the blood flow in the blood vessels. They're both measured in millimetres of mercury (mmHg).
As a general guide: high blood pressure is considered to be 140/90 mmHg or higher (or 150/90mmHg or higher if you're over the age of 80); ideal blood pressure is usually considered to be between 90/60 mmHg and 120/80 mmHg.  Blood pressure readings between 120/80mmHg and 140/90mmHg could mean you're at risk of developing high blood pressure if you do not take steps to keep your blood pressure under control.
Everyone's blood pressure will be slightly different. What's considered low or high for you may be normal for someone else."
                                                                                                                   Why =
                                                                                                                        "This recommendation applies to adults aged 18
years or older without known hypertension. Persons at increased risk for high blood pressure are those who have high-normal blood pressure (130–139/85–89 mm Hg), those who are overweight or obese, and African Americans."
                                                                                                                   What =
                                                                                                                         "In addition to office blood pressure measurement, home blood pressure measurement. may be used to confirm a diagnosis of hypertension after initial screening. Home blood pressure monitoring may also be a reasonable confirmatory method for high blood pressure but has less evidence to support its use, compared to the ambulatory measurement. The devices that can be used are fully automated oscillometric devices that record measurements taken from the patient's brachial artery. More <a href="https://www.cdc.gov/bloodpressure/measure.htm" target="_blank">info</a>."
                                                                                                                   ScreeningRisks =
                                                                                                                                   "There is good evidence that screening for and treatment of high blood pressure in  adults substantially reduces the incidence of cardiovascular events.   Four studies found that elevated blood pressure with home blood pressure monitoring showed a significant association with increased risk for cardiovascular outcomes."
                                                                                                                   ScreeningBenefits =
                                                                                                                                      "The harms of screening may be relatively minor and short-term in nature. Four studies addressed harms associated with ambulatory blood pressure measurement and found that use of the monitoring device was associated with sleep disturbances, discomfort, and restrictions in daily activities."
                                                                                                                   Grade =
                                                                                                                          GradeA
                                                                                                                   Periodicity =
                                                                                                                                EveryXYears
                                                                                                                                  3
                                                                                                                   ICD =
                                                                                                                        None }] })
                                                                             No =
                                                                                 Rejection
                                                                                   NoGrade } } } } } }
                No = Rejection NoGrade } }