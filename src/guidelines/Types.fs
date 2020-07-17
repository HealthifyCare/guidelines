namespace Guidelines
module Types =
    open System

    type ICD = {
        Code: string
        Description: string
    }

    type RecommendationType =
        | Screening
        | Behavior
        | Treatment
        | Test
        | Genetic 
    with
        override this.ToString() =  
            match this with
            | Screening -> "screening"
            | Behavior -> "behavior"
            | Treatment -> "treatment"
            | Test -> "test"
            | Genetic -> "genetic"
    
    type Grade =
        | GradeA
        | GradeB
        | GradeC
        | GradeD
        | GradeI
        | NoGrade
    
    type Periodicity =
        | Nothing
        | OneTime
        | Periodical
        | Repeated
        | EveryXYears of int
    
    type Recommendation = {
        Type: RecommendationType
        Grade: Grade
        Description: string
        Periodicity: Periodicity
        ICD: ICD option
    }    

    type GuidelineRecommendation =
        | Recommendation of Recommendation
        | Multiple of Recommendation list
        | Single of Recommendation list
        | Raw of {| Grade: Grade; Text: string |}            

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
        | Other of string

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
        | Decision of {| LogicalRules: LogicalRules; Branches :  {| Yes: SelectionRules; No: SelectionRules |} |}
        | Rejection
        | Delay
        | RejectionWithGrade of Grade
        | GuidelineRecommendation of GuidelineRecommendation
        | Multiple of SelectionRules list

    type UserSeed = {
        Id: string
        DateBirth: DateTime
        Country: string
        Sex: SexMeasure
        Weight: BiometricMeasure
        Height: BiometricMeasure
        LastSeedMod: int64
    }
    
    type User = {
        Id: string
        DateBirth: DateTime
        Country: string
        Age: AgeMeasure
        Sex: SexMeasure
        Weight: BiometricMeasure
        Height: BiometricMeasure
        LastSeedMod: int64
        MedicalConditions: {| MedicalCondition: MedicalCondition; LastMod: int64 |} list
        RejectedMedicalConditions: {| RejectedMedicalCondition: MedicalCondition; LastMod: int64 |} list
        Scores: {| ScoreType: ScoreType; ScoreMeasure: ScoreMeasure; LastMod: int64 |} list
        Biometrics: {| BiometricType: BiometricType; BiometricMeasure: BiometricMeasure; LastMod: int64 |} list
    }

    type UserRecommendation = {
        ScreeningId: string
        RecommendationId: string
        Importance: string
        Type: string
        Name: string
        Why: string
        What: string
        When: DateTime
        Where: {| Longitue: float; Latitude: float |}
        Description: string
        Risks: string list
    }

    type Roadmap = {
        UserId: string
        UserRecommendations: UserRecommendation list
    }

    type GuidelineInfo = {
        Name: string
        Link: string
        Description: string
        Multistage: bool
        Stages: string list
    }
    
    type GuidelineData = {
        Info: GuidelineInfo
        Guideline: SelectionRules
        PotentialRecommendations: GuidelineRecommendation list
    }

