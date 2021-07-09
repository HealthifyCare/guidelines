Decision
  { LogicalRules = Singlet (Age (GreaterThanOrEqual, Years 18M))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (Age (GreaterThanOrEqual, Years 65M))
                         Branches =
                                   { Yes =
                                          GuidelineProposal
                                            (SimpleRecommendation
                                               { ID = "R.00052"
                                                 Title = "Depression"
                                                 OneLiner =
                                                           "Depression is among the leading causes of disability in persons 15 years and older."
                                                 Category = Screening
                                                 Importance = LifeSaving
                                                 Description =
                                                              "Some people think depression is trivial and not a genuine health condition. They're wrong – it is a real illness with real symptoms. Depression is not a sign of weakness or something you can "snap out of" by "pulling yourself together". The good news is that with the right treatment and support, most people with depression can make a full recovery."
                                                 Why =
                                                      "Women, young and middle-aged adults, and nonwhite persons have higher rates of depression, as do persons who are undereducated, previously married, or unemployed. Persons with chronic illnesses, other mental health disorders, or a family history of psychiatric disorders are also at increased risk."
                                                 What =
                                                       "Geriatric Depression Scale or another test according to the doctor's recommendation. Positive screening results should lead to additional assessment that considers severity of depression and comorbid psychological problems, alternate diagnoses, and medical conditions."
                                                 ScreeningRisks =
                                                                 "There is convincing evidence that screening improves the accurate identification of adult patients with depression in primary care settings, including pregnant and postpartum women."
                                                 ScreeningBenefits = ""
                                                 Grade = GradeB
                                                 Periodicity = Nothing
                                                 ICD = None })
                                     No =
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
                                                                                           { Code =
                                                                                                   "Z33.1"
                                                                                             Description =
                                                                                                          "Pregnant state, incidental" })),
                                                                                   Singlet
                                                                                     (MedicalCondition
                                                                                        (Other
                                                                                           "Woman after birth")))
                                                                  Branches =
                                                                            { Yes =
                                                                                   GuidelineProposal
                                                                                     (SimpleRecommendation
                                                                                        { ID =
                                                                                              "R.00053"
                                                                                          Title =
                                                                                                 "Depression"
                                                                                          OneLiner =
                                                                                                    "Depression is among the leading causes of disability in persons 15 years and older."
                                                                                          Category =
                                                                                                    Screening
                                                                                          Importance =
                                                                                                      LifeSaving
                                                                                          Description =
                                                                                                       "Some people think depression is trivial and not a genuine health condition. They're wrong – it is a real illness with real symptoms. Depression is not a sign of weakness or something you can "snap out of" by "pulling yourself together". The good news is that with the right treatment and support, most people with depression can make a full recovery."
                                                                                          Why =
                                                                                               "Women, young and middle-aged adults, and nonwhite persons have higher rates of depression, as do persons who are undereducated, previously married, or unemployed. Persons with chronic illnesses, other mental health disorders, or a family history of psychiatric disorders are also at increased risk."
                                                                                          What =
                                                                                                "Edinburgh Postnatal Depression Scale or another test according to the doctor's recommendation. Positive screening results should lead to additional assessment that considers severity of depression and comorbid psychological problems, alternate diagnoses, and medical conditions."
                                                                                          ScreeningRisks =
                                                                                                          "There is convincing evidence that screening improves the accurate identification of adult patients with depression in primary care settings, including pregnant and postpartum women."
                                                                                          ScreeningBenefits =
                                                                                                             ""
                                                                                          Grade =
                                                                                                 GradeB
                                                                                          Periodicity =
                                                                                                       Nothing
                                                                                          ICD =
                                                                                               None })
                                                                              No =
                                                                                  GuidelineProposal
                                                                                    (ComposedRecommendation
                                                                                       { ID =
                                                                                             "OR.00001"
                                                                                         Title =
                                                                                                "OR1"
                                                                                         OneLiner =
                                                                                                   "One Liner."
                                                                                         Description =
                                                                                                      "Description."
                                                                                         Relation =
                                                                                                   OR
                                                                                         RecommendationsList =
                                                                                                              [SimpleRecommendation
                                                                                                                 { ID =
                                                                                                                       "R.00054"
                                                                                                                   Title =
                                                                                                                          "Depression"
                                                                                                                   OneLiner =
                                                                                                                             "Depression is among the leading causes of disability in persons 15 years and older."
                                                                                                                   Category =
                                                                                                                             Screening
                                                                                                                   Importance =
                                                                                                                               LifeSaving
                                                                                                                   Description =
                                                                                                                                "Some people think depression is trivial and not a genuine health condition. They're wrong – it is a real illness with real symptoms. Depression is not a sign of weakness or something you can "snap out of" by "pulling yourself together". The good news is that with the right treatment and support, most people with depression can make a full recovery."
                                                                                                                   Why =
                                                                                                                        "Women, young and middle-aged adults, and nonwhite persons have higher rates of depression, as do persons who are undereducated, previously married, or unemployed. Persons with chronic illnesses, other mental health disorders, or a family history of psychiatric disorders are also at increased risk."
                                                                                                                   What =
                                                                                                                         "Patient Health Questionnaire or another test according to the doctor's recommendation. Positive screening results should lead to additional assessment that considers severity of depression and comorbid psychological problems, alternate diagnoses, and medical conditions."
                                                                                                                   ScreeningRisks =
                                                                                                                                   "There is convincing evidence that screening improves the accurate identification of adult patients with depression in primary care settings, including pregnant and postpartum women."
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
                                                                                                                       "R.00055"
                                                                                                                   Title =
                                                                                                                          "Depression"
                                                                                                                   OneLiner =
                                                                                                                             "Depression is among the leading causes of disability in persons 15 years and older."
                                                                                                                   Category =
                                                                                                                             Screening
                                                                                                                   Importance =
                                                                                                                               LifeSaving
                                                                                                                   Description =
                                                                                                                                "Some people think depression is trivial and not a genuine health condition. They're wrong – it is a real illness with real symptoms. Depression is not a sign of weakness or something you can "snap out of" by "pulling yourself together". The good news is that with the right treatment and support, most people with depression can make a full recovery."
                                                                                                                   Why =
                                                                                                                        "Women, young and middle-aged adults, and nonwhite persons have higher rates of depression, as do persons who are undereducated, previously married, or unemployed. Persons with chronic illnesses, other mental health disorders, or a family history of psychiatric disorders are also at increased risk."
                                                                                                                   What =
                                                                                                                         "Hospital Anxiety and Depression Scale or another test according to the doctor's recommendation. Positive screening results should lead to additional assessment that considers severity of depression and comorbid psychological problems, alternate diagnoses, and medical conditions."
                                                                                                                   ScreeningRisks =
                                                                                                                                   "There is convincing evidence that screening improves the accurate identification of adult patients with depression in primary care settings, including pregnant and postpartum women."
                                                                                                                   ScreeningBenefits =
                                                                                                                                      ""
                                                                                                                   Grade =
                                                                                                                          GradeB
                                                                                                                   Periodicity =
                                                                                                                                Nothing
                                                                                                                   ICD =
                                                                                                                        None }] }) } }
                                                         No =
                                                             GuidelineProposal
                                                               (ComposedRecommendation
                                                                  { ID =
                                                                        "OR.00001"
                                                                    Title =
                                                                           "OR1"
                                                                    OneLiner =
                                                                              "One Liner."
                                                                    Description =
                                                                                 "Description."
                                                                    Relation =
                                                                              OR
                                                                    RecommendationsList =
                                                                                         [SimpleRecommendation
                                                                                            { ID =
                                                                                                  "R.00054"
                                                                                              Title =
                                                                                                     "Depression"
                                                                                              OneLiner =
                                                                                                        "Depression is among the leading causes of disability in persons 15 years and older."
                                                                                              Category =
                                                                                                        Screening
                                                                                              Importance =
                                                                                                          LifeSaving
                                                                                              Description =
                                                                                                           "Some people think depression is trivial and not a genuine health condition. They're wrong – it is a real illness with real symptoms. Depression is not a sign of weakness or something you can "snap out of" by "pulling yourself together". The good news is that with the right treatment and support, most people with depression can make a full recovery."
                                                                                              Why =
                                                                                                   "Women, young and middle-aged adults, and nonwhite persons have higher rates of depression, as do persons who are undereducated, previously married, or unemployed. Persons with chronic illnesses, other mental health disorders, or a family history of psychiatric disorders are also at increased risk."
                                                                                              What =
                                                                                                    "Patient Health Questionnaire or another test according to the doctor's recommendation. Positive screening results should lead to additional assessment that considers severity of depression and comorbid psychological problems, alternate diagnoses, and medical conditions."
                                                                                              ScreeningRisks =
                                                                                                              "There is convincing evidence that screening improves the accurate identification of adult patients with depression in primary care settings, including pregnant and postpartum women."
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
                                                                                                  "R.00055"
                                                                                              Title =
                                                                                                     "Depression"
                                                                                              OneLiner =
                                                                                                        "Depression is among the leading causes of disability in persons 15 years and older."
                                                                                              Category =
                                                                                                        Screening
                                                                                              Importance =
                                                                                                          LifeSaving
                                                                                              Description =
                                                                                                           "Some people think depression is trivial and not a genuine health condition. They're wrong – it is a real illness with real symptoms. Depression is not a sign of weakness or something you can "snap out of" by "pulling yourself together". The good news is that with the right treatment and support, most people with depression can make a full recovery."
                                                                                              Why =
                                                                                                   "Women, young and middle-aged adults, and nonwhite persons have higher rates of depression, as do persons who are undereducated, previously married, or unemployed. Persons with chronic illnesses, other mental health disorders, or a family history of psychiatric disorders are also at increased risk."
                                                                                              What =
                                                                                                    "Hospital Anxiety and Depression Scale or another test according to the doctor's recommendation. Positive screening results should lead to additional assessment that considers severity of depression and comorbid psychological problems, alternate diagnoses, and medical conditions."
                                                                                              ScreeningRisks =
                                                                                                              "There is convincing evidence that screening improves the accurate identification of adult patients with depression in primary care settings, including pregnant and postpartum women."
                                                                                              ScreeningBenefits =
                                                                                                                 ""
                                                                                              Grade =
                                                                                                     GradeB
                                                                                              Periodicity =
                                                                                                           Nothing
                                                                                              ICD =
                                                                                                   None }] }) } } } }
                No = Rejection NoGrade } }