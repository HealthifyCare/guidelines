Decision
  { LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 65M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       AND
                                         (Not
                                            (Singlet
                                               (MedicalCondition
                                                  (ICD
                                                     { Code = "E55.9"
                                                       Description =
                                                                    "Vitamin D deficiency, unspecified" }))),
                                          AND
                                            (Not
                                               (Singlet
                                                  (MedicalCondition
                                                     (ICD
                                                        { Code = "M81.0"
                                                          Description =
                                                                       "Age-related osteoporosis without current pathological fracture" }))),
                                             Singlet
                                               (MedicalCondition
                                                  (Other "community-dwelling"))))
                         Branches =
                                   { Yes =
                                          Decision
                                            { LogicalRules =
                                                            OR
                                                              (Singlet
                                                                 (MedicalCondition
                                                                    (ICD
                                                                       { Code =
                                                                               "Z91.81"
                                                                         Description =
                                                                                      "History of falling" })),
                                                               OR
                                                                 (Singlet
                                                                    (MedicalCondition
                                                                       (ICD
                                                                          { Code =
                                                                                  "R26"
                                                                            Description =
                                                                                         "Abnormalities of gait and mobility" })),
                                                                  Singlet
                                                                    (Biometric
                                                                       (Specified
                                                                          "TUG TEST",
                                                                        GreaterThanOrEqual,
                                                                        { Value =
                                                                                 13.5M
                                                                          UoM =
                                                                               None }))))
                                              Branches =
                                                        { Yes =
                                                               GuidelineProposal
                                                                 (NestedRecommendation
                                                                    { ID =
                                                                          "NR.00002"
                                                                      Title =
                                                                             "Falls Prevention"
                                                                      OneLiner =
                                                                                "Falls are the leading cause of injury-related morbidity and mortality among older adults in the US."
                                                                      Importance =
                                                                                  WellBeing
                                                                      Description =
                                                                                   "Studies show that vitamin D supplementation has no benefit in preventing falls in older adults. However, exercise interventions have a moderate benefit in preventing falls and multifactorial
interventions have a small benefit."
                                                                      NestedRelations =
                                                                                       [{ ParentId =
                                                                                                    "NR.00002"
                                                                                          FirstId =
                                                                                                   "R.00037"
                                                                                          SecondId =
                                                                                                    "OR.00008"
                                                                                          Relation =
                                                                                                    AND }]
                                                                      RecommendationsList =
                                                                                           [ComposedRecommendation
                                                                                              { ID =
                                                                                                    "OR.00008"
                                                                                                Title =
                                                                                                       "Exercise and Multifactorial Interventions"
                                                                                                OneLiner =
                                                                                                          "Falls are the leading cause of injury-related morbidity and mortality among older adults in the US."
                                                                                                Importance =
                                                                                                            WellBeing
                                                                                                Description =
                                                                                                             "Exercise interventions are recommended and shown to prevent falls in community-dwelling adults 65 years or older who are at increased risk for falls. Multifactorial interventions should be performed selectively based on the consideration of benefits in your individual case together with your care provider."
                                                                                                Relation =
                                                                                                          OR
                                                                                                RecommendationsList =
                                                                                                                     [SimpleRecommendation
                                                                                                                        { ID =
                                                                                                                              "R.00038"
                                                                                                                          Title =
                                                                                                                                 "Multifactiorial Interventions"
                                                                                                                          OneLiner =
                                                                                                                                    "In 2014, 28.7% of community- dwelling adults 65 years or older reported falling, resulting in 29 million falls, 37.5% of which needed medical treatment or restricted activity."
                                                                                                                          Category =
                                                                                                                                    Behavior
                                                                                                                          Importance =
                                                                                                                                      WellBeing
                                                                                                                          Description =
                                                                                                                                       "In 2014, approximately 2.8 million older adults sought treatment in emergency departments for falls; approximately 800,000 older adults experiencing a fall were hospitalized, and more than 27,000 older adults died from a fall. More than 90% of hip fractures are caused by falls, and 25% of older adults who sustain a hip fracture die within6months.16,17 Risk for falls increases with age; in 2014, 27% of adults aged 65 to 74 years and 37% of adults 85 years or older reported a fall."
                                                                                                                          Why =
                                                                                                                               "This recommendation applies to community-dwelling adults 65 years or older who are not known to have osteoporosis or vitamin D deficiency. The risk factors for falls include age, history of falls, and impairments in mobility, gait, and balance."
                                                                                                                          What =
                                                                                                                                "Multifactiorial interventions. Multifactorial interventions include an initial assessment of modifiable risk factors for falls based on which customized interventioned for each patient are designed. Intervention components vary based on the initial assessment and could include group or individual exercise, psychological interventions (cognitive behavioral therapy), nutrition therapy, education, medication management, urinary incontinence management, environmental modification, physical or occupational therapy, social or community services, and referral to specialists (eg, ophthalmologist, neurologist, or cardiologist)."
                                                                                                                          ScreeningRisks =
                                                                                                                                          "Studies found
reductions in the number of falls among participants who received multifactorial interventions, but not in the number of persons experiencing a fall, or number of persons experiencing an injurious fall."
                                                                                                                          ScreeningBenefits =
                                                                                                                                             ""
                                                                                                                          Grade =
                                                                                                                                 GradeB
                                                                                                                          Periodicity =
                                                                                                                                       Nothing
                                                                                                                          ICD =
                                                                                                                               None };
                                                                                                                      SimpleRecommendation
                                                                                                                        { ID =
                                                                                                                              "R.00036"
                                                                                                                          Title =
                                                                                                                                 "Exercise Interventions"
                                                                                                                          OneLiner =
                                                                                                                                    "In 2014, 28.7% of community- dwelling adults 65 years or older reported falling, resulting in 29 million falls, 37.5% of which needed medical treatment or restricted activity."
                                                                                                                          Category =
                                                                                                                                    Behavior
                                                                                                                          Importance =
                                                                                                                                      WellBeing
                                                                                                                          Description =
                                                                                                                                       "In 2014, approximately 2.8 million older adults sought treatment in emergency departments for falls; approximately 800,000 older adults experiencing a fall were hospitalized, and more than 27,000 older adults died from a fall. More than 90% of hip fractures are caused by falls, and 25% of older adults who sustain a hip fracture die within6months.16,17 Risk for falls increases with age; in 2014, 27% of adults aged 65 to 74 years and 37% of adults 85 years or older reported a fall."
                                                                                                                          Why =
                                                                                                                               "This recommendation applies to community-dwelling adults 65 years or older who are not known to have osteoporosis or vitamin D deficiency. The risk factors for falls include age, history of falls, and impairments in mobility, gait, and balance."
                                                                                                                          What =
                                                                                                                                "Exercise Interventions. Effective exercise interventions include supervised individual and
group classes and physical therapy. One of the most common exercise component is gait, balance,
and functional training, followed by resistance training, flexibility, and endurance training. The most common frequency and duration for exercise interventions in studies is 3 sessions per week for 12 months, although duration of exercise interventions range from 2 to 42 months. The 2008 US Department of Health and Human Services guidelines recommended that older adults get at least 150 minutes per week of moderate-intensity or 75 minutes per week of vigorous intensity aerobic physical activity, as well as muscle-strengthening activities twice per week. It also recommended performing balance training on 3 or more days per week for older adults at risk for falls because of a recent fall or difficulty walking."
                                                                                                                          ScreeningRisks =
                                                                                                                                          "Studies found that exercise improved several fall-related outcomes.
Exercise interventions reduced the number of persons experiencing a fall, and the number of injurious falls experienced by participants undergoing exercise interventions."
                                                                                                                          ScreeningBenefits =
                                                                                                                                             "The most common adverse events include pain or bruising related to exercise."
                                                                                                                          Grade =
                                                                                                                                 GradeB
                                                                                                                          Periodicity =
                                                                                                                                       Nothing
                                                                                                                          ICD =
                                                                                                                               None }] };
                                                                                            SimpleRecommendation
                                                                                              { ID =
                                                                                                    "R.00037"
                                                                                                Title =
                                                                                                       "No Vit D Supplementation"
                                                                                                OneLiner =
                                                                                                          "In 2014, 28.7% of community- dwelling adults 65 years or older reported falling, resulting in 29 million falls, 37.5% of which needed medical treatment or restricted activity."
                                                                                                Category =
                                                                                                          Behavior
                                                                                                Importance =
                                                                                                            WellBeing
                                                                                                Description =
                                                                                                             "In 2014, approximately 2.8 million older adults sought treatment in emergency departments for falls; approximately 800,000 older adults experiencing a fall were hospitalized, and more than 27,000 older adults died from a fall. More than 90% of hip fractures are caused by falls, and 25% of older adults who sustain a hip fracture die within6months.16,17 Risk for falls increases with age; in 2014, 27% of adults aged 65 to 74 years and 37% of adults 85 years or older reported a fall."
                                                                                                Why =
                                                                                                     "This recommendation applies to community-dwelling adults 65 years or older who are not known to have osteoporosis or vitamin D deficiency. The risk factors for falls include age, history of falls, and impairments in mobility, gait, and balance."
                                                                                                What =
                                                                                                      "No Vitamin D Supplementation. Studies showed neither a significant reduction in falls, nor a significant effect on the number of persons experiencing a fall with vitamin D supplementation."
                                                                                                ScreeningRisks =
                                                                                                                ""
                                                                                                ScreeningBenefits =
                                                                                                                   "Five studies on vitamin D supplementation reported no difference in the frequency of harms between intervention and control groups. However, the study using the highest dose of vitamin D (500 000 IU per year) reported an increase in falls, injurious falls, and the number of persons experiencing falls."
                                                                                                Grade =
                                                                                                       GradeB
                                                                                                Periodicity =
                                                                                                             Nothing
                                                                                                ICD =
                                                                                                     None }] })
                                                          No = Rejection NoGrade } }
                                     No = Rejection NoGrade } }
                No = Rejection NoGrade } }