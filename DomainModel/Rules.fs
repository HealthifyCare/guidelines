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
    
type RoadmapRecommendation =
    | Rejection
    | Delay
    | ScreeningICD of ICD 
    | Screening of string
    | InterventionICD of ICD
    | Intervention of string
    | EveryXYears of {| Recommendation: RoadmapRecommendation; Interval: Duration |}
    | WithGrade of Grade * RoadmapRecommendation
    | SelectOne of RoadmapRecommendation list
    | Multiples of RoadmapRecommendation list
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
    | NOT of Rules
    | MedicalConditionRule of MedicalCondition
    | Comparison of Comparator
    | IfElse of Rules * Rules * Rules
    | Recommendation of RoadmapRecommendation
    | PositiveRecommendationResult of RoadmapRecommendation
    | NegativeRecommendationResult of RoadmapRecommendation
    | Multiple of Rules list

