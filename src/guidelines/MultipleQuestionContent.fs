namespace Guidelines

module MultipleQuestionContent =
    
    open Types
    open Questions
    open System
    open RandomEntityGenerator
    open GuidelinesGlobal
    open Logger
    
    let logger = Logger.Logger("MultipleQuestionContent")
            
    let biometricRuleToMultipleQuestion questionId (biometricRules: BiometricRules list) =
        
        logger.debug("biometricRuleToMultipleQuestion()", [questionId, biometricRules])
        
        let idx, options = getIndexAndQuestionOptions biometricRules
        
        logger.debug("biometricRuleToMultipleQuestion()", [idx, options], "idx, options")
        {
            Id = questionId
            QuestionTitle = toTitleCase MultiSelectQuestions_Backend.[idx].``Question formulation``
            QuestionType = QuestionType.MultipleSelect
            QuestionContent = {Content = MultiSelectQuestions_Frontend.[idx].``Question formulation``; Explanation = MultiSelectQuestions_Frontend.[idx].``Explanation``};
            AnswerType = AnswerType.MultipleSelect
            Validation = []
            UoMs = []
            SelectOptions = options
            AnswerRecipient = 
                {
                    Id = generateRandomID() |> string
                    SourceQuestionId = questionId
                    LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                    Content = NA ""
                    UoM = None
                }
        }
            