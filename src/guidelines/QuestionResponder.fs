namespace Guidelines

open Google.Rpc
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
                | SCORE _ ->
                    let isNotBlack = not (userState.MedicalConditions |> List.exists (fun medicalConditionStore -> medicalConditionStore.MedicalCondition = MedicalCondition.Other "Black"))
                    let hasRheumatoidArthritis = userState.MedicalConditions |> List.exists (fun medicalConditionStore -> medicalConditionStore.MedicalCondition = MedicalCondition.ICD{Code = "M06.9"; Description = "Rheumatoid arthritis, unspecified"} )
                    let neverReceivedEstrogen = not (userState.MedicalConditions |> List.exists (fun medicalConditionStore -> medicalConditionStore.MedicalCondition = MedicalCondition.ICD {Code = "Z79.890"; Description = "Ever estrogen use"}))
                    
                    let findBiometric = userState.Biometrics |> List.tryFind (fun x -> x.BiometricType = Specified "Nontraumatic rib/wrist/hip fractures")
                    let numberOfNonTraumaticFracturesAfter45 =
                        match findBiometric with
                        | None -> failwith "Biometric Specified Nontraumatic rib/wrist/hip fractures not found"
                        | Some biometric -> biometric.BiometricMeasure.Value
                    let numberOfNonTraumaticFracturesAfter45 = System.Convert.ToInt32(numberOfNonTraumaticFracturesAfter45)
                    let score = simpleCalculatedOsteoporosisRiskEstimation userState.Age userState.Weight isNotBlack hasRheumatoidArthritis neverReceivedEstrogen numberOfNonTraumaticFracturesAfter45
                    {questionStore with Question =
                        {questionStore.Question with AnswerRecipient =
                            {questionStore.Question.AnswerRecipient with Content = AnswerContent.Float(float score)}
                        }
                    }
                | ORAI _ ->
                    let noCurrentEstrogenUse = not (userState.MedicalConditions |> List.exists (fun medicalConditionStore -> medicalConditionStore.MedicalCondition = MedicalCondition.ICD{Code = "Z79.890"; Description = "Current estrogen use"} ))
                    let orai = osteoporosisRiskAssessmentInstrument userState.Age userState.Weight noCurrentEstrogenUse
                    {questionStore with Question =
                        {questionStore.Question with AnswerRecipient =
                            {questionStore.Question.AnswerRecipient with Content = AnswerContent.Float(float orai)}
                        }
                    }
                | OSIRIS _ ->
                    let currentEstrogenUse = userState.MedicalConditions |> List.exists (fun medicalConditionStore -> medicalConditionStore.MedicalCondition = MedicalCondition.ICD{Code = "Z79.890"; Description = "Current estrogen use"})
                    let priorLowImpactFracture = userState.MedicalConditions |> List.exists (fun medicalConditionStore -> medicalConditionStore.MedicalCondition = MedicalCondition.Other "Prior low-impact fracture")
                    let osiris = osteoporosisIndexOfRisk userState.Age userState.Weight currentEstrogenUse priorLowImpactFracture
                    {questionStore with Question =
                        {questionStore.Question with AnswerRecipient =
                            {questionStore.Question.AnswerRecipient with Content = AnswerContent.Float(float osiris)}
                        }
                    }
                | _ | ScoreType.Other _ ->
                    logger.error("respondToQuestion()", [questionStore.BiometricRules], "CurrentQuestionStore not supported")
                    failwith (sprintf "CurrentQuestionStore not supported: %A" questionStore)
            | [BiometricRules.MedicalCondition (MedicalCondition.ICD { Code=icd; Description = description})] ->
                match icd with
                | "E66.9" when description = "Obesity, unspecified" ->
                    let bmi = calculateBMI userState.Weight userState.Height
                    let weightStatus = assessWeightStatus bmi userState.Age userState.Sex
                    {questionStore with Question =
                        {questionStore.Question with AnswerRecipient =
                            {questionStore.Question.AnswerRecipient with Content = AnswerContent.Bool(weightStatus.ToString() = "Obese")}
                        }
                    }
            | _ ->
                logger.error("respondToQuestion()", [questionStore.BiometricRules], "Only Score Biometric Rules are AutoSolved:")
                failwith (sprintf "Only Score Biometric Rules are AutoSolved: %A" questionStore.BiometricRules)