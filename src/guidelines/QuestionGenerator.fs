namespace Guidelines

module QuestionGenerator =
    
    open System
    open Types
    open GuidelinesGlobal
    open QuestionContent
    open Questions
    open GeneratorsUtils
    open RandomEntityGenerator
    
    
    (* Hack 1.1 *) 
    let MULTIPLE_SELECT_TOKEN = "|MS|"
    let SINGLE_SELECT_TOKEN = "|SS|"

    let biometricRuleToQuestion questionId (biometricRules: BiometricRules) =
        
        match biometricRules with
        | Age _ ->             
            {
                Id = questionId
                QuestionType = QuestionType.Count
                Content = "How old are you?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.Count
                Validation = [ {UoM = "years"; Min = 0.0; Max = 130.0} ]
                UoMs = [ "years" ]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | Glycemia _ ->            
            {
                Id = questionId
                QuestionType = QuestionType.Numerical
                Content = "What is your blood glucose level?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.Float
                Validation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]
                UoMs = ["mg/dL"; "mmol/L"]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | Sex _ ->             
            {
                Id = questionId
                QuestionType = QuestionType.SingleSelect
                Content = "What was your sex at birth?"//QUESTIONS.[rnd.Next(QUESTIONS.Length)]
                AnswerType = AnswerType.SingleSelect
                Validation = [ ]
                UoMs = []
                SelectOptions = [ "Female"; "Male" ] //Nici Babylon nu are alte optiuni
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | Biometric(biometricType, _, _) when biometricType = BiometricType.SBP ->             
            {
                Id = questionId
                QuestionType = QuestionType.Numerical
                Content = "Please indicate your most recent value for systolic blood pressure readings."
                AnswerType = AnswerType.Float
                Validation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 }]
                UoMs = ["mmHg"]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            } 
        | Biometric(biometricType, _, _) when biometricType = BiometricType.DBP ->             
            {
                Id = questionId
                QuestionType = QuestionType.Numerical
                Content = "Please indicate your most recent value for diastolic blood pressure readings."
                AnswerType = AnswerType.Float
                Validation = [ { UoM = "mmHg"; Min = 30.0; Max = 370.0 }]
                UoMs = ["mmHg"]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | Biometric(Specified s, _, biometricMeasure) ->             
            {
                Id = questionId
                QuestionType = QuestionType.Numerical
                Content = sprintf "Please indicate your most recent value for %s." s
                AnswerType = AnswerType.Float
                UoMs = if biometricMeasure.UoM.IsSome then [biometricMeasure.UoM.Value] else []
                Validation = [ ]
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
            
        (* Hack 1.2 *)     
        | MedicalCondition(MedicalCondition.Other singleSelectDescription) when singleSelectDescription.StartsWith(SINGLE_SELECT_TOKEN) ->             
            {
                Id = questionId
                QuestionType = QuestionType.SingleSelect
                Content = "TBD"
                AnswerType = AnswerType.SingleSelect
                Validation = []
                UoMs = []
                SelectOptions = ["firstOption"; "secondOption"]
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        (* Hack 1.3 *) 
        | MedicalCondition(MedicalCondition.Other multipleSelectDescription) when multipleSelectDescription.StartsWith(MULTIPLE_SELECT_TOKEN) ->             
            {
                Id = questionId
                QuestionType = QuestionType.MultipleSelect
                Content = "TBD"
                AnswerType = AnswerType.MultipleSelect
                Validation = []
                UoMs = []
                SelectOptions = ["firstOption"; "secondOption"]
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | MedicalCondition(ICD{Code = code; Description = desc}) ->            
            {
                Id = questionId
                QuestionType = QuestionType.YesNo
                Content = contentMedicalConditionICD code desc
                AnswerType = AnswerType.Bool
                Validation = []
                UoMs = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | MedicalCondition(MedicalCondition.Other description) ->             
            {
                Id = questionId
                QuestionType = QuestionType.YesNo
                Content = "Is the following condition true in your case? Condition: " + description
                AnswerType = AnswerType.Bool
                Validation = []
                UoMs = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }
        | BiometricRules.Score _ ->            
            {
                Id = questionId
                QuestionType = QuestionType.AutoSolve
                Content = "This question is solved by the algorithm!"
                AnswerType = AnswerType.Score
                Validation = []
                UoMs = []
                SelectOptions = []
                AnswerRecipient = 
                    { 
                        Id = generateRandomID() |> string
                        SourceQuestionId = questionId
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        Content = NA ""
                        UoM = None
                    }
            }  

    let rec getNextQuestionTopicOrAnswer (user: User) (logicalRules: LogicalRules) =
        match logicalRules with
        | Singlet biometricRule ->
            match compareBiometricRule user biometricRule with
            | None -> { NextQuestionTopic = Some biometricRule; NextQuestionAnswer = None }
            | Some b -> { NextQuestionTopic = None; NextQuestionAnswer = Some b }
            
        | Not logicalRules -> 
            let topicOrAnswerOption = getNextQuestionTopicOrAnswer user logicalRules
            match topicOrAnswerOption with
            | topicOrAnswer when topicOrAnswer.NextQuestionAnswer.IsSome -> { topicOrAnswer with NextQuestionAnswer = Some (not topicOrAnswer.NextQuestionAnswer.Value) }
            | _ -> topicOrAnswerOption
            
        | AND(firstLogicalRule, secondLogicalRule) -> 
            let firstTopicOrAnswerOption = getNextQuestionTopicOrAnswer user firstLogicalRule
            match firstTopicOrAnswerOption with
            | topicOrAnswer when topicOrAnswer.NextQuestionAnswer.IsSome && topicOrAnswer.NextQuestionAnswer.Value -> getNextQuestionTopicOrAnswer user secondLogicalRule
            | topicOrAnswer when topicOrAnswer.NextQuestionAnswer.IsSome && not topicOrAnswer.NextQuestionAnswer.Value -> topicOrAnswer
            | topicOrAnswer -> topicOrAnswer

//            | topicOrAnswer when topicOrAnswer.NextQuestionAnswer.IsSome && not topicOrAnswer.NextQuestionAnswer.Value -> topicOrAnswer
//            | topicOrAnswer when topicOrAnswer.NextQuestionAnswer.IsSome -> getNextQuestionTopicOrAnswer user secondLogicalRule
//            | topicOrAnswer -> topicOrAnswer
            
        | OR(firstLogicalRule, secondLogicalRule) ->   
            let firstTopicOrAnswerOption = getNextQuestionTopicOrAnswer user firstLogicalRule
            match firstTopicOrAnswerOption with
            | topicOrAnswer_1 when topicOrAnswer_1.NextQuestionAnswer.IsNone -> topicOrAnswer_1
            | topicOrAnswer_1 when topicOrAnswer_1.NextQuestionAnswer.IsSome && topicOrAnswer_1.NextQuestionAnswer.Value -> topicOrAnswer_1
            | topicOrAnswer_1 when topicOrAnswer_1.NextQuestionAnswer.IsSome && not topicOrAnswer_1.NextQuestionAnswer.Value -> getNextQuestionTopicOrAnswer user secondLogicalRule
            | topicOrAnswer_1 -> topicOrAnswer_1

        | Any logicalRulesList -> 
            let topicOrAnswerList = logicalRulesList |> List.map (getNextQuestionTopicOrAnswer user)
            let firstTrueTopicOrAnswerOption = topicOrAnswerList |> List.tryFind (fun topicOrAnswer -> topicOrAnswer.NextQuestionAnswer.IsSome && topicOrAnswer.NextQuestionAnswer.Value)
            match firstTrueTopicOrAnswerOption with
            | Some firstTrueTopicOrAnswer -> firstTrueTopicOrAnswer
            | None -> 
                let firstNextQuestionTopicOption = topicOrAnswerList |> List.tryFind (fun topicOrAnswer -> topicOrAnswer.NextQuestionTopic.IsSome)
                match firstNextQuestionTopicOption with
                | Some firstNextQuestionTopic -> firstNextQuestionTopic
                // Case when all topicOrAnswer.NextQuestionAnswer.Value are false.
                | None -> topicOrAnswerList.[0]  
                
        | All logicalRulesList ->
            let topicOrAnswerList = logicalRulesList |> List.map (getNextQuestionTopicOrAnswer user)

            let allAnswersTrue = topicOrAnswerList |> List.forall (fun topicOrAnswer -> topicOrAnswer.NextQuestionAnswer.IsSome && topicOrAnswer.NextQuestionAnswer.Value)
            
            match allAnswersTrue with
            | true -> topicOrAnswerList.[0]
            | false ->
                let hasFalseAnswer = topicOrAnswerList |> List.exists (fun topicOrAnswer -> topicOrAnswer.NextQuestionAnswer.IsSome && not topicOrAnswer.NextQuestionAnswer.Value)
                match hasFalseAnswer with
                | true -> { topicOrAnswerList.[0] with NextQuestionAnswer = Some false }
                | false -> 
                    let firstNextQuestionTopicOption = topicOrAnswerList |> List.tryFind (fun topicOrAnswer -> topicOrAnswer.NextQuestionTopic.IsSome)
                    match firstNextQuestionTopicOption with
                    | Some topicOrAnswer -> topicOrAnswer
                    | None -> { topicOrAnswerList.[0] with NextQuestionAnswer = Some false }        
         
    let rec getNextQuestionStore (guidelineId: int) (user: User) (selectionRules: SelectionRules) =
        match selectionRules with
        // TODO: Shouldn't we use Delay in the Processing ?.
        | Decision decision ->
            let nextQuestionTopicOrAnswerOption = getNextQuestionTopicOrAnswer user decision.LogicalRules
            match nextQuestionTopicOrAnswerOption with
            | topicOrAnswer when topicOrAnswer.NextQuestionAnswer.IsSome && topicOrAnswer.NextQuestionAnswer.Value -> getNextQuestionStore guidelineId user decision.Branches.Yes 
            | topicOrAnswer when topicOrAnswer.NextQuestionAnswer.IsSome && not topicOrAnswer.NextQuestionAnswer.Value -> getNextQuestionStore guidelineId user decision.Branches.No 
            | topicOrAnswer ->
                // TODO: Where do we generate these?
                let qid = generateRandomID() |> string
                Some 
                    {   QuestionId = qid
                        SourceGuidelineId = guidelineId
                        Question = (topicOrAnswer.NextQuestionTopic.Value) |> biometricRuleToQuestion qid
                        BiometricRules = topicOrAnswer.NextQuestionTopic.Value
                        LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                    }
        // Multiple Selection Rules: Returns the first questionStore generated using a selectionRule from the list.
        | Manifold selectionRulesList -> selectionRulesList |> List.tryPick (getNextQuestionStore guidelineId user)
        | _ -> None

    let rec getNextQuestionStoreContext (user: User) (guidelineId: int) =
        match guidelineId with
        // All Guidelines Were Processed
        | _ when guidelineId >= GUIDELINES_DATA.Length -> None
        | _ -> 
            let nextQuestionStoreOption = getNextQuestionStore guidelineId user GUIDELINES_DATA.[guidelineId].Guideline
            match nextQuestionStoreOption with
            // No more Questions in Guideline with guidelineId. Try Next Guideline.
            | None -> getNextQuestionStoreContext user (guidelineId + 1)
            // New Question Generated
            | Some nextQuestionStore -> Some { NextQuestionStore = nextQuestionStore; CurrentGuidelineId = guidelineId }   