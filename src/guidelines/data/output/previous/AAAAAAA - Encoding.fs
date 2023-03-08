Decision
  { LogicalRules =
     Any
       [Singlet
          (MedicalCondition
             (ICD { Code = "I71.3"
                    Description = "Abdominal aortic aneurysm, ruptured" }));
        Singlet
          (MedicalCondition
             (ICD { Code = "F33"
                    Description = "Major depressive disorder, recurrent" }));
        Singlet
          (MedicalCondition
             (ICD { Code = "C50"
                    Description = "Malignant neoplasm of breast" }));
        Singlet
          (MedicalCondition
             (ICD
                { Code = "C53.9"
                  Description =
                   "Malignant neoplasm of cervix uteri, unspecified" }));
        Singlet
          (MedicalCondition
             (ICD
                { Code = "B18.1"
                  Description = "Chronic viral hepatitis B without delta-agent" }));
        Singlet
          (MedicalCondition
             (ICD { Code = "B20"
                    Description = "Human immunodeficiency virus (HIV) disease" }));
        Singlet
          (MedicalCondition
             (ICD { Code = "C34"
                    Description = "Malignant neoplasm of bronchus and lung" }));
        Singlet
          (MedicalCondition
             (ICD { Code = "C61"
                    Description = "Malignant neoplasm of prostate" }));
        Singlet
          (MedicalCondition (ICD { Code = "A53.9"
                                   Description = "Syphilis, unspecified" }));
        Singlet
          (MedicalCondition
             (ICD { Code = "I10"
                    Description = "Essential (primary) hypertension" }));
        Singlet (MedicalCondition (ICD { Code = "E08-E13"
                                         Description = "Diabetes mellitus" }));
        Singlet
          (MedicalCondition
             (ICD
                { Code = "M81.0"
                  Description =
                   "Age-related osteoporosis without current pathological fracture" }));
        Singlet
          (MedicalCondition (ICD { Code = "B18.2"
                                   Description = "Chronic viral hepatitis C" }))]
    Branches = { Yes = Rejection NoGrade
                 No = Rejection NoGrade } }