namespace Guidelines

open FSharpPlus.Control

module MultipleQuestionContent =
    
    open Types
    open Questions
    open System
    open RandomEntityGenerator
    open GuidelinesGlobal
    
    let biometricRuleToMultipleQuestion questionId (biometricRules: BiometricRules list) = 
        match biometricRules with
        | [m1; m2] -> 
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim() = m1.ToString()) &&
                                                           (row.``Option 2``.Trim() = m2.ToString()))
            {
                Id = questionId
                QuestionTitle = toTitleCase MultiSelectQuestions_Backend.[idx].``Question formulation``
                QuestionType = QuestionType.MultipleSelect
                QuestionContent = {Content = MultiSelectQuestions_Frontend.[idx].``Question formulation``; Explanation = ""};
                AnswerType = AnswerType.MultipleSelect
                Validation = []
                UoMs = []
                SelectOptions = [MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()]
                AnswerRecipient = 
                    {
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | [m1; m2; m3]  ->
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim() = m1.ToString()) &&
                                                           (row.``Option 2``.Trim() = m2.ToString()) &&
                                                           (row.``Option 3``.Trim() = m3.ToString()))
            {
                Id = questionId
                QuestionTitle = toTitleCase MultiSelectQuestions_Backend.[idx].``Question formulation``
                QuestionType = QuestionType.MultipleSelect
                QuestionContent = {Content = MultiSelectQuestions_Frontend.[idx].``Question formulation``; Explanation = ""}
                AnswerType = AnswerType.MultipleSelect
                Validation = []
                UoMs = []
                SelectOptions = [MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim()]
                AnswerRecipient = 
                    {
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | [m1; m2; m3; m4]  ->
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim() = m1.ToString()) &&
                                                           (row.``Option 2``.Trim() = m2.ToString()) &&
                                                           (row.``Option 3``.Trim() = m3.ToString()) &&
                                                           (row.``Option 4``.Trim() = m4.ToString()))
            {
                Id = questionId
                QuestionTitle = toTitleCase MultiSelectQuestions_Backend.[idx].``Question formulation``
                QuestionType = QuestionType.MultipleSelect
                QuestionContent = {Content = MultiSelectQuestions_Frontend.[idx].``Question formulation``; Explanation = ""}
                AnswerType = AnswerType.MultipleSelect
                Validation = []
                UoMs = []
                SelectOptions = [MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim()]
                AnswerRecipient = 
                    {
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | [m1; m2; m3; m4; m5]  ->
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim() = m1.ToString()) &&
                                                           (row.``Option 2``.Trim() = m2.ToString()) &&
                                                           (row.``Option 3``.Trim() = m3.ToString()) &&
                                                           (row.``Option 4``.Trim() = m4.ToString()) &&
                                                           (row.``Option 5``.Trim() = m5.ToString()))
            {
                Id = questionId
                QuestionTitle = toTitleCase MultiSelectQuestions_Backend.[idx].``Question formulation``
                QuestionType = QuestionType.MultipleSelect
                QuestionContent = {Content = MultiSelectQuestions_Frontend.[idx].``Question formulation``; Explanation = ""}
                AnswerType = AnswerType.MultipleSelect
                Validation = []
                UoMs = []
                SelectOptions = [MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim()]
                AnswerRecipient = 
                    {
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | [m1; m2; m3; m4; m5; m6]  ->
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim() = m1.ToString()) &&
                                                           (row.``Option 2``.Trim() = m2.ToString()) &&
                                                           (row.``Option 3``.Trim() = m3.ToString()) &&
                                                           (row.``Option 4``.Trim() = m4.ToString()) &&
                                                           (row.``Option 5``.Trim() = m5.ToString()) &&
                                                           (row.``Option 6``.Trim() = m6.ToString()))
            {
                Id = questionId
                QuestionTitle = toTitleCase MultiSelectQuestions_Backend.[idx].``Question formulation``
                QuestionType = QuestionType.MultipleSelect
                QuestionContent = {Content = MultiSelectQuestions_Frontend.[idx].``Question formulation``; Explanation = ""}
                AnswerType = AnswerType.MultipleSelect
                Validation = []
                UoMs = []
                SelectOptions = [MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim()]
                AnswerRecipient = 
                    {
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | [m1; m2; m3; m4; m5; m6; m7]  ->
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim() = m1.ToString()) &&
                                                           (row.``Option 2``.Trim() = m2.ToString()) &&
                                                           (row.``Option 3``.Trim() = m3.ToString()) &&
                                                           (row.``Option 4``.Trim() = m4.ToString()) &&
                                                           (row.``Option 5``.Trim() = m5.ToString()) &&
                                                           (row.``Option 6``.Trim() = m6.ToString()) &&
                                                           (row.``Option 7``.Trim() = m7.ToString()))
            {
                Id = questionId
                QuestionTitle = toTitleCase MultiSelectQuestions_Backend.[idx].``Question formulation``
                QuestionType = QuestionType.MultipleSelect
                QuestionContent = {Content = MultiSelectQuestions_Frontend.[idx].``Question formulation``; Explanation = ""}
                AnswerType = AnswerType.MultipleSelect
                Validation = []
                UoMs = []
                SelectOptions = [MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim()]
                AnswerRecipient = 
                    {
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | [m1; m2; m3; m4; m5; m6; m7; m8]  ->
            
            
            let idx = array.FindIndex(MultiSelectQuestions_Backend, fun row -> (row.``Option 1``.Trim() = m1.ToString()) &&
                                                           (row.``Option 2``.Trim() = m2.ToString()) &&
                                                           (row.``Option 3``.Trim() = m3.ToString()) &&
                                                           (row.``Option 4``.Trim() = m4.ToString()) &&
                                                           (row.``Option 5``.Trim() = m5.ToString()) &&
                                                           (row.``Option 6``.Trim() = m6.ToString()) &&
                                                           (row.``Option 7``.Trim() = m7.ToString()) &&
                                                           (row.``Option 8``.Trim() = m8.ToString()))
            {
                Id = questionId
                QuestionTitle = toTitleCase MultiSelectQuestions_Backend.[idx].``Question formulation``
                QuestionType = QuestionType.MultipleSelect
                QuestionContent = {Content = MultiSelectQuestions_Frontend.[idx].``Question formulation``; Explanation = ""}
                AnswerType = AnswerType.MultipleSelect
                Validation = []
                UoMs = []
                SelectOptions = [MultiSelectQuestions_Frontend.[idx].``Option 1``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 2``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 3``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 4``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 5``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 6``.Trim()
                                 MultiSelectQuestions_Frontend.[idx].``Option 7``.Trim(); MultiSelectQuestions_Frontend.[idx].``Option 8``.Trim()]
                AnswerRecipient = 
                    {
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | _ ->
            failwith (sprintf "Invalid Biometric Rule: %A" biometricRules)
            