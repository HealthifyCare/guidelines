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
    | Delay
    | ScreeningICD of ICD 
    | Screening of string
    | InterventionICD of ICD
    | Intervention of string
    | EveryXYears of Recommendation * int
    | WithGrade of Grade * Recommendation
    | SelectOne of Recommendation list
    | Multiples of Recommendation list
    | Other of string

type Comparator =
    | GT of BiometricType * BiometricMeasure
    | LT of BiometricType * BiometricMeasure
    | GTE of BiometricType * BiometricMeasure
    | LTE of BiometricType * BiometricMeasure
    | EQ of BiometricType * BiometricMeasure

type Rules =
    | AND of Rules * Rules
    | OR of Rules * Rules
    | MedicalConditionRule of MedicalCondition
    | Comparison of Comparator
    | IfElse of Rules * Rules * Rules
    | Recommendation of Recommendation
    | PositiveRecommendationResult of Recommendation
    | NegativeRecommendationResult of Recommendation
    | Multiple of Rules list

