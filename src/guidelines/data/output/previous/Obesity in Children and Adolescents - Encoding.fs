Decision
  { LogicalRules =
                  AND
                    (Singlet (Age (GreaterThanOrEqual, Years 6M)),
                     Singlet (Age (LowerThan, Years 18M)))
    Branches =
              { Yes =
                     Decision
                       { LogicalRules =
                                       Singlet
                                         (MedicalCondition
                                            (ICD
                                               { Code = "E66.9"
                                                 Description =
                                                              "Obesity, unspecified" }))
                         Branches =
                                   { Yes =
                                          GuidelineProposal
                                            (SimpleRecommendation
                                               { ID = "R.00051"
                                                 Title = "Obesity in Youth"
                                                 OneLiner =
                                                           "Approximately 17%of children and adolescents aged 2 to 19 years in the United States have obesity, and almost 32%of children and adolescents are overweight or have obesity. <i>CDC</i>."
                                                 Category = Behavior
                                                 Importance = WellBeing
                                                 Description =
                                                              "Obesity in children and adolescents is associated with morbidity such as mental health and psychological issues, asthma, obstructive sleep apnea, orthopedic problems, and adverse cardiovascular and metabolic outcomes (eg, high blood pressure, abnormal lipid levels, and insulin resistance). Children and adolescents may also experience teasing and bullying behaviors based on their weight. Obesity in childhood and adolescence may continue into adulthood and lead to adverse cardiovascular outcomes or other obesity-related morbidity, such as type 2 diabetes."
                                                 Why =
                                                      "This recommendation applies to children and adolescents 6 years and older."
                                                 What =
                                                       "Intensive behavioral interventions consisting of multiple components. The inteventions frequently include sessions targeting both the parent and child (separately, together, or both); provide information about healthy eating, safe exercising, and reading food labels; encourage the use of stimulus control (eg, limiting access to tempting foods and limiting screen time), goal setting, self-monitoring, contingent rewards, and problem solving; and include supervised physical activity sessions. Intensive interventions involving 52 or more contact hours rarely take place in primary care settings but rather in settings to which primary care clinicians could refer patients. These types of interventions can be delivered by multidisciplinary teams, including pediatricians, exercise physiologists or physical therapists, dietitians or diet assistants, psychologists or social workers, or other behavioral specialists."
                                                 ScreeningRisks =
                                                                 "Comprehensive, intensive behavioral interventions (:26 contact hours) in children and adolescents 6 years and older who have obesity can result in improvements in weight status for up to 12 months. Behavioral interventions with a total of 52 contact hours or more demonstrated greater weight loss and some improvements in cardiovascular and metabolic risk factors."
                                                 ScreeningBenefits =
                                                                    "The harms of screening and comprehensive, intensive behavioral interventions for obesity in children and adolescents are small to none, based on the likely minimal harms of using BMI as a screening tool, the absence of reported harms in the evidence on behavioral interventions, and the noninvasive nature of the interventions."
                                                 Grade = GradeB
                                                 Periodicity = Nothing
                                                 ICD = None })
                                     No = Rejection NoGrade } }
                No = Rejection NoGrade } }