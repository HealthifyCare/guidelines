namespace Guidelines

module QuestionGenerator =
    
    open System
    open Types
    open GuidelinesGlobal
    open SingleQuestionContent
    open MultipleQuestionContent
    open GeneratorsUtils
    open RandomEntityGenerator
            
    let rec getNextQuestionTopicOrAnswer (user: User) (logicalRules: LogicalRules) =
        match logicalRules with
        | Singlet biometricRule ->
            match compareBiometricRule user biometricRule with
            | None -> { NextQuestionTopic = Some [biometricRule]; NextQuestionAnswer = None }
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
            
        | OR(firstLogicalRule, secondLogicalRule) ->   
            let firstTopicOrAnswerOption = getNextQuestionTopicOrAnswer user firstLogicalRule
            match firstTopicOrAnswerOption with
            | topicOrAnswer_1 when topicOrAnswer_1.NextQuestionAnswer.IsNone -> topicOrAnswer_1
            | topicOrAnswer_1 when topicOrAnswer_1.NextQuestionAnswer.IsSome && topicOrAnswer_1.NextQuestionAnswer.Value -> topicOrAnswer_1
            | topicOrAnswer_1 when topicOrAnswer_1.NextQuestionAnswer.IsSome && not topicOrAnswer_1.NextQuestionAnswer.Value -> getNextQuestionTopicOrAnswer user secondLogicalRule
            | topicOrAnswer_1 -> topicOrAnswer_1

        // TODO: Don't ask same option multiple times. Try to filter biometricRules first.  
        | Any logicalRulesList ->
            let biometricRules = logicalRulesList |> List.map (fun (Singlet singletLogicalRule) -> singletLogicalRule)
            let biometricsInUserOption = biometricRules |> List.map (compareBiometricRule user)

            let hasTrue = biometricsInUserOption |> List.contains (Some true)
            
            match hasTrue with
            | true -> { NextQuestionTopic = None; NextQuestionAnswer = Some true }
            | false ->
                let hasNone = biometricsInUserOption |> List.contains None
                match hasNone with
                | true -> { NextQuestionTopic = Some biometricRules; NextQuestionAnswer = None }
                | false -> { NextQuestionTopic = None; NextQuestionAnswer = Some false }
                
        | Single logicalRulesList -> 
            let biometricRules = logicalRulesList |> List.map (fun (Singlet singletLogicalRule) -> singletLogicalRule)
            let biometricsInUserOption = biometricRules |> List.map (compareBiometricRule user)

            let hasTrue = biometricsInUserOption |> List.contains (Some true)
            
            match hasTrue with
            | true -> { NextQuestionTopic = None; NextQuestionAnswer = Some true }
            | false -> { NextQuestionTopic = Some biometricRules; NextQuestionAnswer = None }
            
        | All logicalRulesList -> 
            let biometricRules = logicalRulesList |> List.map (fun (Singlet singletLogicalRule) -> singletLogicalRule)
            let biometricsInUserOption = biometricRules |> List.map (compareBiometricRule user)

            let allTrue = biometricsInUserOption |> List.forall (fun biometricOption -> biometricOption = Some true)
            
            match allTrue with
            | true -> { NextQuestionTopic = None; NextQuestionAnswer = Some true }
            | false ->
                let allFalse = biometricsInUserOption |> List.forall (fun biometricOption -> biometricOption = Some false)
                match allFalse with
                | true -> { NextQuestionTopic = None; NextQuestionAnswer = Some false }
                | false -> { NextQuestionTopic = Some biometricRules; NextQuestionAnswer = None }
         
    let rec getNextQuestionStore (guidelineId: int) (user: User) (selectionRules: SelectionRules) =
        match selectionRules with
        // TODO: Shouldn't we use Delay in the Processing ?.
        | Decision decision ->
            let nextQuestionTopicOrAnswerOption = getNextQuestionTopicOrAnswer user decision.LogicalRules
            match nextQuestionTopicOrAnswerOption with
            | topicOrAnswer when topicOrAnswer.NextQuestionAnswer.IsSome && topicOrAnswer.NextQuestionAnswer.Value -> getNextQuestionStore guidelineId user decision.Branches.Yes 
            | topicOrAnswer when topicOrAnswer.NextQuestionAnswer.IsSome && not topicOrAnswer.NextQuestionAnswer.Value -> getNextQuestionStore guidelineId user decision.Branches.No 
            | topicOrAnswer ->
                
                match topicOrAnswer.NextQuestionTopic.Value with
                | [biometricRule] -> 
                    // TODO: Where do we generate these?
                    let qid = generateRandomID() |> string
                    Some 
                        {   QuestionId = qid
                            SourceGuidelineId = guidelineId
                            Question = biometricRule |> biometricRuleToSingleQuestion qid
                            BiometricRules = [biometricRule]
                            LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
                        }
                | biometricRules ->
                    // TODO: Where do we generate these?
                    let qid = generateRandomID() |> string
                    Some 
                        {   QuestionId = qid
                            SourceGuidelineId = guidelineId
                            Question = biometricRules |> biometricRuleToMultipleQuestion qid
                            BiometricRules = biometricRules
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