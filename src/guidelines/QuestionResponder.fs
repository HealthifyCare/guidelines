namespace Guidelines

open Guidelines
open Guidelines.Questions
open Types
open GuidelineUtils

module QuestionResponder =
    
    type QuestionResponder() =
        member this.respondToQuestion (userState:User) (questionStore:QuestionStore):QuestionStore =
            match questionStore.BiometricRules with 
            | [Score (scoreType, _, _)] ->
                match scoreType with
                | BMI _ ->
                    let bmi = calculateBMI userState.Weight userState.Height
                    {questionStore with Question =
                            {questionStore.Question with AnswerRecipient =
                                {questionStore.Question.AnswerRecipient with Content = AnswerContent.Float(float bmi)}
                            }
                    }
                | ScoreType.Other _ -> failwith (sprintf "CurrentQuestionStore not supported: %A" questionStore)
                
            | _ ->
                failwith (sprintf "Only Score Biometric Rules are AutoSolved: %A" questionStore.BiometricRules)