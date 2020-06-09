using Unitful
using LightGraphs
using CSV
using Base

export Terminal, IntermediateResult, Decision, MedicalCondition, Logical


abstract type BiometricType end
abstract type BiometricMeasure end
abstract type Condition end
abstract type Recommendation end
abstract type Grade end
abstract type Comparator end
abstract type LogicalOperator end
abstract type Rule end


struct GradeA <: Grade end
struct GradeB <: Grade end
struct GradeC <: Grade end
struct GradeI <: Grade end   
struct NoGrade <: Grade end 

struct GT <: Comparator end
struct LT <: Comparator end
struct GTE <: Comparator end
struct LTE <: Comparator end
struct EQ <: Comparator end

struct AND <: LogicalOperator end
struct OR <: LogicalOperator end

struct Age <: BiometricType end
struct SBP <: BiometricType end
struct DBP <: BiometricType end
struct BP <: BiometricType end
struct Glycemia <: BiometricType end
struct BMI <: BiometricType end

struct ICD
    Code::String
    Description::String
end


struct Screening <: Recommendation
    Description::String
    Periodicity::Union{Missing, String}
    Extra::Union{Missing, String}
    Grade::Grade
end

struct Intervention <: Recommendation
    Description::String
    Extra::String
    Grade::Grade
end

struct Rejection <:Recommendation 
    Grade::Grade
end

struct Comparison <: Condition
    Operation::Comparator
    BiometricType::BiometricType
    Value::Number
    UoM::Union{Symbol,String,Missing}
end

struct Logical <: Condition
    Operation::LogicalOperator
    Left::Condition
    Right::Condition
end

struct Negation <: Condition
    Condition::Condition
end

struct MedicalCondition <: Condition
    Value::Union{ICD, String, Symbol}
end

struct Decision <: Rule
    Condition::Condition
    Yes::Rule
    No::Rule
end

struct IntermediateResult <: Rule
    Test::Union{String, Symbol}
    Positive::Rule
    Negative::Rule
end

struct Terminal <: Rule
    Value::Recommendation
end