namespace Guidelines

module QuestionContent =
    
    let contentMedicalConditionICD icd description =
        match icd with
        | _ -> "Is the following condition true in your case? Condition: " + description