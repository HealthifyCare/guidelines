namespace Guidelines

open Guidelines
open Guidelines.Questions
open Types
open GuidelineUtils
open Logger

module QuestionResponder =
    
    let logger = Logger.Logger("QuestionResponder")
    
    type QuestionResponder() =
        member this.respondToQuestion (userState:User) (questionStore:QuestionStore):QuestionStore =
            logger.debug("respondToQuestion()", [userState, questionStore])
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
                | OST _ ->
                    let ost = osteoporosisSelfAssessmentTool userState.Age userState.Weight
                    {questionStore with Question =
                        {questionStore.Question with AnswerRecipient =
                            {questionStore.Question.AnswerRecipient with Content = AnswerContent.Float(float ost)}
                        }
                    }
                | _ | ScoreType.Other _ ->
                    logger.error("respondToQuestion()", [questionStore.BiometricRules], "CurrentQuestionStore not supported")
                    failwith (sprintf "CurrentQuestionStore not supported: %A" questionStore)
                
            | _ ->
                logger.error("respondToQuestion()", [questionStore.BiometricRules], "Only Score Biometric Rules are AutoSolved:")
                failwith (sprintf "Only Score Biometric Rules are AutoSolved: %A" questionStore.BiometricRules)