namespace Guidelines
module Types =
    open System

    type ICD = {
        Code: string
        Description: string
    }

    type ScreeningTest = {
        Description: string
        OneTime: bool
        Periodicity: int option
        ICD: ICD option
    }

    type Intervention = {
        Description: string
    }

    type Grade =
        | GradeA
        | GradeB
        | GradeC
        | GradeD
        | GradeI
        | NoGrade

    type Recommendation =
        | Intervention of {| Grade: Grade; Intervention: Intervention |}
        | Screening of {| Grade: Grade; ScreeningTest: ScreeningTest |}

    type Comparator =
        | GreaterThan
        | LowerThan
        | LowerThanOrEqual
        | GreaterThanOrEqual
        | EqualTo    


    type MedicalCondition =
        | ICD of ICD
        | Other of string
        
    type ScoreType =
        | BMI

    type BiometricType =
        | SBP
        | DBP
        | Glycemia
        | Specified of string
        
    type ScoreMeasure = decimal
    type BiometricMeasure = {
        Value: decimal
        UoM: string option
    }

    type AgeMeasure =
        | Years of decimal
        | Months of decimal
        | Weeks of decimal
        
    type SexMeasure =
        | Female
        | Male
        | Other of string
        
    type BiometricRules =
        | Age of Comparator * AgeMeasure
        | Glycemia of Comparator * BiometricMeasure
        | Biometric of BiometricType * Comparator * BiometricMeasure
        | Sex of SexMeasure
        | MedicalCondition of MedicalCondition
        | Score of ScoreType * Comparator * ScoreMeasure
        
    type LogicalRules =
        | AND of LogicalRules * LogicalRules
        | OR of LogicalRules * LogicalRules
        | Any of LogicalRules list
        | All of LogicalRules list
        | Not of LogicalRules
        | Singlet of BiometricRules
        
    type SelectionRules =
        | Decision of LogicalRules * {| Yes: SelectionRules; No: SelectionRules |}
        | Rejection
        | RejectionWithGrade of Grade
        | Recommendation of Recommendation

    type User = {
        Id: string
        Age: AgeMeasure
        Sex: SexMeasure
        Weight: BiometricMeasure
        Height: BiometricMeasure
    }

