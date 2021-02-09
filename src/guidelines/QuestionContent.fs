namespace Guidelines

module QuestionContent =
    
    open Types
    open GuidelinesGlobal
    open Questions
    open System
    open Types
    open RoadmapGeneratorUtils
    open RandomEntityGenerator
    
    let contentMedicalConditionICD icd description =
        match icd with
        | _ -> "Is the following condition true in your case? Condition: " + description