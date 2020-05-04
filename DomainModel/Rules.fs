module Rules
open System.Drawing
open Types

type Grade =
    | GradeA
    | GradeB
    | GradeC
    | GradeD
    | GradeI
    | Unknown of string
    
type Recommendation =
    | Rejection
    | ScreeningICD of ICD 
    | Screening of string 
    | EveryXYears of Recommendation * int
    | WithGrade of Grade * Recommendation

type Comparator =
    | GT of Biometrics * Biometrics
    | LT of Biometrics * Biometrics
    | GTE of Biometrics * Biometrics
    | LTE of Biometrics * Biometrics
    | EQ of Biometrics * Biometrics  
    
type Rules =
    | AND of Rules * Rules
    | OR of Rules * Rules
    | MedicalConditionRule of MedicalCondition
    | Comparison of Comparator
    | IfElse of Rules * Rules * Rules
    | Recommendation of Recommendation
    | Multiple of Rules list

