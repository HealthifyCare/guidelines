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
            let idx = array.FindIndex(MSQ_BACK, fun row -> (row.``Option 1`` = m1.ToString()) &&
                                                           (row.``Option 2`` = m2.ToString()))
            {
                Id = questionId
                QuestionType = QuestionType.MultipleSelect
                Content = MSQ_FRONT.[idx].``Question formulation``
                AnswerType = AnswerType.Count
                Validation = []
                UoMs = []
                SelectOptions = [MSQ_FRONT.[idx].``Option 1``; MSQ_FRONT.[idx].``Option 2``]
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
            let idx = array.FindIndex(MSQ_BACK, fun row -> (row.``Option 1`` = m1.ToString()) &&
                                                           (row.``Option 2`` = m2.ToString()) &&
                                                           (row.``Option 3`` = m3.ToString()))
            {
                Id = questionId
                QuestionType = QuestionType.MultipleSelect
                Content = MSQ_FRONT.[idx].``Question formulation``
                AnswerType = AnswerType.Count
                Validation = []
                UoMs = []
                SelectOptions = [MSQ_FRONT.[idx].``Option 1``; MSQ_FRONT.[idx].``Option 2``; MSQ_FRONT.[idx].``Option 3``]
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
            let idx = array.FindIndex(MSQ_BACK, fun row -> (row.``Option 1`` = m1.ToString()) &&
                                                           (row.``Option 2`` = m2.ToString()) &&
                                                           (row.``Option 3`` = m3.ToString()) &&
                                                           (row.``Option 4`` = m4.ToString()))
            {
                Id = questionId
                QuestionType = QuestionType.MultipleSelect
                Content = MSQ_FRONT.[idx].``Question formulation``
                AnswerType = AnswerType.Count
                Validation = []
                UoMs = []
                SelectOptions = [MSQ_FRONT.[idx].``Option 1``; MSQ_FRONT.[idx].``Option 2``
                                 MSQ_FRONT.[idx].``Option 3``; MSQ_FRONT.[idx].``Option 4``]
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
            let idx = array.FindIndex(MSQ_BACK, fun row -> (row.``Option 1`` = m1.ToString()) &&
                                                           (row.``Option 2`` = m2.ToString()) &&
                                                           (row.``Option 3`` = m3.ToString()) &&
                                                           (row.``Option 4`` = m4.ToString()) &&
                                                           (row.``Option 5`` = m5.ToString()))
            {
                Id = questionId
                QuestionType = QuestionType.MultipleSelect
                Content = MSQ_FRONT.[idx].``Question formulation``
                AnswerType = AnswerType.Count
                Validation = []
                UoMs = []
                SelectOptions = [MSQ_FRONT.[idx].``Option 1``; MSQ_FRONT.[idx].``Option 2``
                                 MSQ_FRONT.[idx].``Option 3``; MSQ_FRONT.[idx].``Option 4``
                                 MSQ_FRONT.[idx].``Option 5``]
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
            let idx = array.FindIndex(MSQ_BACK, fun row -> (row.``Option 1`` = m1.ToString()) &&
                                                           (row.``Option 2`` = m2.ToString()) &&
                                                           (row.``Option 3`` = m3.ToString()) &&
                                                           (row.``Option 4`` = m4.ToString()) &&
                                                           (row.``Option 5`` = m5.ToString()) &&
                                                           (row.``Option 6`` = m6.ToString()))
            {
                Id = questionId
                QuestionType = QuestionType.MultipleSelect
                Content = MSQ_FRONT.[idx].``Question formulation``
                AnswerType = AnswerType.Count
                Validation = []
                UoMs = []
                SelectOptions = [MSQ_FRONT.[idx].``Option 1``; MSQ_FRONT.[idx].``Option 2``
                                 MSQ_FRONT.[idx].``Option 3``; MSQ_FRONT.[idx].``Option 4``
                                 MSQ_FRONT.[idx].``Option 5``; MSQ_FRONT.[idx].``Option 6``]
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
            let idx = array.FindIndex(MSQ_BACK, fun row -> (row.``Option 1`` = m1.ToString()) &&
                                                           (row.``Option 2`` = m2.ToString()) &&
                                                           (row.``Option 3`` = m3.ToString()) &&
                                                           (row.``Option 4`` = m4.ToString()) &&
                                                           (row.``Option 5`` = m5.ToString()) &&
                                                           (row.``Option 6`` = m6.ToString()) &&
                                                           (row.``Option 7`` = m7.ToString()))
            {
                Id = questionId
                QuestionType = QuestionType.MultipleSelect
                Content = MSQ_FRONT.[idx].``Question formulation``
                AnswerType = AnswerType.Count
                Validation = []
                UoMs = []
                SelectOptions = [MSQ_FRONT.[idx].``Option 1``; MSQ_FRONT.[idx].``Option 2``
                                 MSQ_FRONT.[idx].``Option 3``; MSQ_FRONT.[idx].``Option 4``
                                 MSQ_FRONT.[idx].``Option 5``; MSQ_FRONT.[idx].``Option 6``
                                 MSQ_FRONT.[idx].``Option 7``]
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
            let idx = array.FindIndex(MSQ_BACK, fun row -> (row.``Option 1``.Trim() = m1.ToString()) &&
                                                           (row.``Option 2``.Trim() = m2.ToString()) &&
                                                           (row.``Option 3``.Trim() = m3.ToString()) &&
                                                           (row.``Option 4``.Trim() = m4.ToString()) &&
                                                           (row.``Option 5``.Trim() = m5.ToString()) &&
                                                           (row.``Option 6``.Trim() = m6.ToString()) &&
                                                           (row.``Option 7``.Trim() = m7.ToString()) &&
                                                           (row.``Option 8``.Trim() = m8.ToString()))
            {
                Id = questionId
                QuestionType = QuestionType.MultipleSelect
                Content = MSQ_FRONT.[idx].``Question formulation``
                AnswerType = AnswerType.Count
                Validation = []
                UoMs = []
                SelectOptions = [MSQ_FRONT.[idx].``Option 1``; MSQ_FRONT.[idx].``Option 2``
                                 MSQ_FRONT.[idx].``Option 3``; MSQ_FRONT.[idx].``Option 4``
                                 MSQ_FRONT.[idx].``Option 5``; MSQ_FRONT.[idx].``Option 6``
                                 MSQ_FRONT.[idx].``Option 7``; MSQ_FRONT.[idx].``Option 8``]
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
            