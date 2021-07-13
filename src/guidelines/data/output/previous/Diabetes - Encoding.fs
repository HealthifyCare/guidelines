Decision
  { LogicalRules =
                  AND
                    (Singlet (Age (GreaterThanOrEqual, Years 40M)),
                     AND
                       (Singlet (Age (LowerThanOrEqual, Years 70M)),
                        AND
                          (Singlet (Score (BMI, GreaterThanOrEqual, 25M)),
                           Not
                             (Singlet
                                (MedicalCondition
                                   (ICD { Code = "E08-E13"
                                          Description = "Diabetes mellitus" }))))))
    Branches =
              { Yes =
                     GuidelineProposal
                       (ComposedRecommendation
                          { ID = "OR.00003"
                            Title = "Diabetes"
                            OneLiner =
                                      "More than 34 million people in the United States have diabetes, and 1 in 5 of them don’t know they have it. <a href="https://www.cdc.gov/diabetes/basics/quick-facts.html" target="_blank"><i>CDC</i></a>."
                            Importance = WellBeing
                            Description =
                                         "Glucose abnormalities can be detected by measuring hemoglobin A1c or fasting plasma glucose or with an oral glucose tolerance test. The diagnosis of glucose abnormalities or type 2 diabetes should be confirmed. Repeated testing with the same test on a different day is the preferred method of confirmation."
                            Relation = OR
                            RecommendationsList =
                                                 [SimpleRecommendation
                                                    { ID = "R.00057"
                                                      Title = "Hemoglobin A1c"
                                                      OneLiner =
                                                                "34.2 million people have diabetes (10.5% of the US population)."
                                                      Category = Screening
                                                      Importance = WellBeing
                                                      Description =
                                                                   "Diabetes is a lifelong condition that causes a person's blood sugar level to become too high.
There are 2 main types of diabetes:
type 1 diabetes – where the body's immune system attacks and destroys the cells that produce insulin
type 2 diabetes – where the body does not produce enough insulin, or the body's cells do not react to insulin. There are no lifestyle changes you can make to lower your risk of type 1 diabetes.
You can help manage type 2 diabetes through healthy eating, regular exercise and achieving a healthy body weight."
                                                      Why =
                                                           "This recommendation applies to adults aged 40 to 70 years seen in primary care settings who do not have symptoms of diabetes and are overweight or obese."
                                                      What =
                                                            "Hemoglobin A1c. The A1C test measures your average blood sugar level over the past 2 or 3 months. An A1C below 5.7% is normal, between 5.7 and 6.4% indicates you have prediabetes, and 6.5% or higher indicates you have diabetes. It does not require fasting."
                                                      ScreeningRisks =
                                                                      "Measuring blood glucose does not seem to lead to improvements in mortality or cardiovascular morbidity. However, there are benefits of bahvioral interventions, such as reductions in blood
pressure, glucose and lipid levels, and obesity and an
increase in physical activity."
                                                      ScreeningBenefits =
                                                                         "Measuring blood glucose is
associated with short-term anxiety but not long-term
psychological harms. The harms of lifestyle interventions to reduce the incidence of diabetes are small to none. The harms of drug therapy for the prevention of diabetes are small to moderate, depending on the drug and dosage used."
                                                      Grade = GradeB
                                                      Periodicity =
                                                                   EveryXYears 3
                                                      ICD = None };
                                                  SimpleRecommendation
                                                    { ID = "R.00058"
                                                      Title =
                                                             "Fasting Blood Sugar Test"
                                                      OneLiner =
                                                                "34.2 million people have diabetes (10.5% of the US population)."
                                                      Category = Screening
                                                      Importance = WellBeing
                                                      Description =
                                                                   "Diabetes is a lifelong condition that causes a person's blood sugar level to become too high.
There are 2 main types of diabetes:
type 1 diabetes – where the body's immune system attacks and destroys the cells that produce insulin
type 2 diabetes – where the body does not produce enough insulin, or the body's cells do not react to insulin. There are no lifestyle changes you can make to lower your risk of type 1 diabetes.
You can help manage type 2 diabetes through healthy eating, regular exercise and achieving a healthy body weight."
                                                      Why =
                                                           "This recommendation applies to adults aged 40 to 70 years seen in primary care settings who do not have symptoms of diabetes and are overweight or obese."
                                                      What =
                                                            "Fasting Blood Sugar Test. This measures your blood sugar after an overnight fast (not eating). A fasting blood sugar level of 99 mg/dL or lower is normal, 100 to 125 mg/dL indicates you have prediabetes, and 126 mg/dL or higher indicates you have diabetes."
                                                      ScreeningRisks =
                                                                      "Measuring blood glucose does not seem to lead to improvements in mortality or cardiovascular morbidity. However, there are benefits of bahvioral interventions, such as reductions in blood
pressure, glucose and lipid levels, and obesity and an
increase in physical activity."
                                                      ScreeningBenefits =
                                                                         "Measuring blood glucose is
associated with short-term anxiety but not long-term
psychological harms. The harms of lifestyle interventions to reduce the incidence of diabetes are small to none. The harms of drug therapy for the prevention of diabetes are small to moderate, depending on the drug and dosage used."
                                                      Grade = GradeB
                                                      Periodicity =
                                                                   EveryXYears 3
                                                      ICD = None };
                                                  SimpleRecommendation
                                                    { ID = "R.00045"
                                                      Title =
                                                             "Oral Glucose Tolerance Test"
                                                      OneLiner =
                                                                "34.2 million people have diabetes (10.5% of the US population)."
                                                      Category = Screening
                                                      Importance = WellBeing
                                                      Description =
                                                                   "Diabetes is a lifelong condition that causes a person's blood sugar level to become too high.
There are 2 main types of diabetes:
type 1 diabetes – where the body's immune system attacks and destroys the cells that produce insulin
type 2 diabetes – where the body does not produce enough insulin, or the body's cells do not react to insulin. There are no lifestyle changes you can make to lower your risk of type 1 diabetes.
You can help manage type 2 diabetes through healthy eating, regular exercise and achieving a healthy body weight."
                                                      Why =
                                                           "This recommendation applies to adults aged 40 to 70 years seen in primary care settings who do not have symptoms of diabetes and are overweight or obese."
                                                      What =
                                                            "The oral glucose tolerance test. This measures your blood sugar before and after you drink a liquid that contains glucose. You’ll fast (not eat) overnight before the test and have your blood drawn to determine your fasting blood sugar level. Then you’ll drink the liquid and have your blood sugar level checked 1 hour, 2 hours, and possibly 3 hours afterward. At 2 hours, a blood sugar level of 140 mg/dL or lower is considered normal, 140 to 199 mg/dL indicates you have prediabetes, and 200 mg/dL or higher indicates you have diabetes."
                                                      ScreeningRisks =
                                                                      "Measuring blood glucose does not seem to lead to improvements in mortality or cardiovascular morbidity. However, there are benefits of bahvioral interventions, such as reductions in blood
pressure, glucose and lipid levels, and obesity and an
increase in physical activity."
                                                      ScreeningBenefits =
                                                                         "Measuring blood glucose is
associated with short-term anxiety but not long-term
psychological harms. The harms of lifestyle interventions to reduce the incidence of diabetes are small to none. The harms of drug therapy for the prevention of diabetes are small to moderate, depending on the drug and dosage used."
                                                      Grade = GradeB
                                                      Periodicity =
                                                                   EveryXYears 3
                                                      ICD = None }] })
                No =
                    Decision
                      { LogicalRules =
                                      OR
                                        (Singlet
                                           (MedicalCondition
                                              (ICD
                                                 { Code = "Z83.3"
                                                   Description =
                                                                "Family history of diabetes mellitus" })),
                                         OR
                                           (Any
                                              [Singlet
                                                 (MedicalCondition
                                                    (ICD
                                                       { Code = "Z86.32"
                                                         Description =
                                                                      "Personal history of gestational diabetes" }));
                                               Singlet
                                                 (MedicalCondition
                                                    (ICD
                                                       { Code = "E28.2"
                                                         Description =
                                                                      "Polycystic ovarian syndrome" }))],
                                            Any
                                              [Singlet
                                                 (MedicalCondition
                                                    (Other "Black"));
                                               Singlet
                                                 (MedicalCondition
                                                    (Other "American Indian"));
                                               Singlet
                                                 (MedicalCondition
                                                    (Other "Alaskan Native"));
                                               Singlet
                                                 (MedicalCondition
                                                    (Other "Asian American"));
                                               Singlet
                                                 (MedicalCondition
                                                    (Other "Hispanic"));
                                               Singlet
                                                 (MedicalCondition
                                                    (Other
                                                       "Native Hawaiian or Pacific Islander"))]))
                        Branches =
                                  { Yes =
                                         GuidelineProposal
                                           (SimpleRecommendation
                                              { ID = "R.00056"
                                                Title = "Diabetes"
                                                OneLiner =
                                                          "34.2 million people have diabetes (10.5% of the US population)."
                                                Category = Screening
                                                Importance = WellBeing
                                                Description =
                                                             "Diabetes is a lifelong condition that causes a person's blood sugar level to become too high.
There are 2 main types of diabetes:
type 1 diabetes – where the body's immune system attacks and destroys the cells that produce insulin
type 2 diabetes – where the body does not produce enough insulin, or the body's cells do not react to insulin. There are no lifestyle changes you can make to lower your risk of type 1 diabetes.
You can help manage type 2 diabetes through healthy eating, regular exercise and achieving a healthy body weight."
                                                Why =
                                                     "Persons who have a family history of diabetes,
have a history of gestational diabetes or polycystic
ovarian syndrome, or are members of certain racial/
ethnic groups (that is, African Americans, American Indians or Alaskan Natives, Asian Americans, Hispanics or Latinos, or Native Hawaiians or Pacific Islanders) may be at increased risk for diabetes at a younger age or at a lower body mass index."
                                                What =
                                                      "Talk to your doctor to see whether you need to test for blood glucose. Given your background, you may be at increased risk for diabetes"
                                                ScreeningRisks =
                                                                "Measuring blood glucose does not seem to lead to improvements in mortality or cardiovascular morbidity. However, there are benefits of bahvioral interventions, such as reductions in blood
pressure, glucose and lipid levels, and obesity and an
increase in physical activity."
                                                ScreeningBenefits =
                                                                   "Measuring blood glucose is
associated with short-term anxiety but not long-term
psychological harms. The harms of lifestyle interventions to reduce the incidence of diabetes are small to none. The harms of drug therapy for the prevention of diabetes are small to moderate, depending on the drug and dosage used."
                                                Grade = NoGrade
                                                Periodicity = Nothing
                                                ICD = None })
                                    No = Rejection NoGrade } } } }