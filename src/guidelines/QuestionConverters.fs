namespace Guidelines

open System
open System.Collections.Generic
open Questions
open FSharpPlus
open FSharpPlus.Data
open Guidelines.Types
open BaseConverters
open Logger

(* TO Converters: Convert from Types TO Firestore
FROM Converters: Convert FROM Firestore to Types *)

module QuestionConverters =
    
    let K_Min = "Min"
    let K_Max = "Max"
    let K_QuestionTitle = "QuestionTitle"
    let K_QuestionContent = "QuestionContent"
    let K_Content = "Content"
    let K_Explanation = "Explanation"
    let K_SourceQuestionId = "SourceQuestionId"
    let K_SourceGuidelineId = "SourceGuidelineId"
    let K_BiometricRules = "BiometricRules"
    let K_QuestionType = "QuestionType"
    let K_AnswerType = "AnswerType"
    let K_UoMs = "UoMs"
    let K_SelectOptions = "SelectOptions"
    let K_Validation = "Validation"
    let K_AnswerRecipient = "AnswerRecipient"
    
    type SimpleQuestionToConverter() =
        inherit BaseToConverter()
        
        let logger = Logger.Logger("SimpleQuestionToConverter")
        
        // TODO: Move the converters and keyNames in the Types as members?
        member this.convertToValidation (validation: Interval list) =                    
            let extractInterval (interval : Interval) =
                let extractedInterval = Dictionary<string, Object>( )
                extractedInterval.Add(K_UoM, interval.UoM)
                extractedInterval.Add(K_Min, interval.Min)
                extractedInterval.Add(K_Max, interval.Max)
                
                extractedInterval
            
            List.map extractInterval validation
            
        member this.addConvertedAnswerContent (dict: Dictionary<string, Object>) (answerContent: AnswerContent) =
            let contentKey = K_Content
            match answerContent with
            | NA (s) -> dict.Add(contentKey, s)
            | Bool (b) -> dict.Add(contentKey, b)
            | Float (f) -> dict.Add(contentKey, f)
            | Count (c) -> dict.Add(contentKey, c)
            | SingleSelect (v) -> dict.Add(contentKey, v)
            | MultipleSelect (list) -> dict.Add(contentKey, list) 
            
        member this.convertToAnswerRecipient (simpleQuestion: SimpleQuestion) =
            
            let answer = simpleQuestion.AnswerRecipient
            
            let convertedAnswer = Dictionary<string, Object>( )
            convertedAnswer.Add(K_Id, answer.Id)
            convertedAnswer.Add(K_SourceQuestionId, simpleQuestion.Id)
            convertedAnswer.Add(K_LastMod, answer.LastMod)
            this.addConvertedAnswerContent convertedAnswer answer.Content
            
            let rawUoM =
                match answer.UoM with
                | Some uom -> uom
                | None -> null
                
            convertedAnswer.Add(K_UoM, rawUoM)
            
            convertedAnswer
            
        member this.convertToQuestionContent (questionContent: QuestionContent) =
            
            let convertedQuestionContent = Dictionary<string, Object>( )
            convertedQuestionContent.Add(K_Content, questionContent.Content)
            convertedQuestionContent.Add(K_Explanation, questionContent.Explanation)
            
            convertedQuestionContent
        
    type SimpleQuestionFromConverter() =
        inherit BaseFromConverter()
        
        let logger = Logger.Logger("SimpleQuestionFromConverter")
        
        member this.convertFromValidation (validations: Object list) =                    
            
            let extractInterval (intervalObject : Object) =
                
                let interval = intervalObject :?> Dictionary<string, Object>
                let extractedInterval =
                    { UoM = interval.[K_UoM] |> string;
                      Min = (this.convertFromNumber interval.[K_Min]) |> float  
                      Max = (this.convertFromNumber interval.[K_Max]) |> float   
                     }
                    
                extractedInterval
            
            validations |> List.map extractInterval
            
        member this.convertFromAnswerContent (content: Object) =
            
            match content with
            | :? bool ->
                let value = content :?> bool;
                Bool value 
            | :? float ->
                logger.debug("convertFromAnswerContent", [], "Float")
                let value = content :?> float;
                Float value 
            | :? int64 ->
                logger.debug("convertFromAnswerContent", [], "int64")
                let value = int32(content :?> int64);
                Count value
            | :? string ->
                let value = content :?> string
                if value = "" then NA value else SingleSelect value
            | :? List<Object> ->
                let values = content :?> List<Object> |> List.ofSeq |> List.map (fun c -> c |> string)
                MultipleSelect values
            | _ ->
                logger.error("convertFromAnswerContent", [content], (sprintf "Error converting %A to AnswerContent" content))
                NA ""
                
        member this.convertFromAnswerUoM(uomRaw: Object) =   
            match uomRaw with
            | null -> None
            | _ -> Some (uomRaw :?> string)
            
        member this.convertFromQuestionContent (dict:Dictionary<string, Object>) =
            let content = dict.[K_Content] :?> string
            let explanation = dict.[K_Explanation] :?> string
            
            {Content = content; Explanation = explanation}

    type SimpleQuestionConverter() =
        let logger = Logger.Logger("SimpleQuestionConverter")
        member private this.fc = SimpleQuestionFromConverter()
        member private this.tc = SimpleQuestionToConverter()
        
        member this.toFirestore simpleQuestion =
            (this :> IFirestoreConverter<SimpleQuestion>).ToFirestore simpleQuestion
            
        member this.questionStoreToFirestore (simpleStoreQuestion: QuestionStore) =
            
            let convertedQuestion = (this :> IFirestoreConverter<SimpleQuestion>).ToFirestore simpleStoreQuestion.Question
            convertedQuestion.Add(K_BiometricRules, simpleStoreQuestion.BiometricRules |> List.map (fun biometric -> biometric.ToString()))
            convertedQuestion.Add(K_SourceGuidelineId, simpleStoreQuestion.SourceGuidelineId)
            convertedQuestion.Add(K_LastMod, simpleStoreQuestion.LastMod)
            
            convertedQuestion
          
        member this.fromFirestore simpleQuestionDict:SimpleQuestion =
            logger.debug("fromFirestore", [simpleQuestionDict], "simpleQuestionDict")
            (this :> IFirestoreConverter<SimpleQuestion>).FromFirestore simpleQuestionDict
            
        member this.questionStoreFromFirestore dict =
            logger.debug("questionStoreFromFirestore()", [dict])
            
            let simpleQuestion = (this :> IFirestoreConverter<SimpleQuestion>).FromFirestore dict
            logger.debug("questionStoreFromFirestore()", [simpleQuestion], "simpleQuestion")
            
            logger.debug("questionStoreFromFirestore()", [dict.[K_BiometricRules]], "K_BiometricRules")
            // Don't have this saved - I need to save one first
            let biometricRules = dict.[K_BiometricRules] :?> ResizeArray<Object> |> Seq.toList |> List.map (fun m -> BiometricRules.FromString (m :?> string))
            let sourceGuidelineId = int(dict.[K_SourceGuidelineId] :?> int64)
            let lastMod = this.fc.convertFromTimestamp dict.[K_LastMod]
            
            logger.debug("questionStoreFromFirestore()", [biometricRules, sourceGuidelineId, lastMod], "biometricRules, sourceGuidelineId, lastMod")
            { QuestionId = simpleQuestion.Id; SourceGuidelineId = sourceGuidelineId; Question = simpleQuestion; BiometricRules = biometricRules; LastMod = lastMod }
            
        interface IFirestoreConverter<SimpleQuestion> with
            member this.ToFirestore simpleQuestion =
                
                let convertedQuestion = Dictionary<string, Object>( )
                convertedQuestion.Add(K_Id, simpleQuestion.Id)
                convertedQuestion.Add(K_QuestionTitle, simpleQuestion.QuestionTitle)
                convertedQuestion.Add(K_QuestionType, simpleQuestion.QuestionType.ToString())
                convertedQuestion.Add(K_QuestionContent, (this.tc.convertToQuestionContent simpleQuestion.QuestionContent))
                convertedQuestion.Add(K_AnswerType, simpleQuestion.AnswerType.ToString())
                convertedQuestion.Add(K_UoMs, simpleQuestion.UoMs)
                convertedQuestion.Add(K_SelectOptions, simpleQuestion.SelectOptions)
                convertedQuestion.Add(K_Validation, (this.tc.convertToValidation simpleQuestion.Validation))
                convertedQuestion.Add(K_AnswerRecipient, (this.tc.convertToAnswerRecipient simpleQuestion))
            
                convertedQuestion
                
            member this.FromFirestore (dict:Dictionary<string, Object>)  =
                
                logger.debug("FromFirestore", [dict.[K_Id], dict], "Question Id, dict")
                
                try
                    let validations = dict.[K_Validation] :?> ResizeArray<Object> |> Seq.toList
                    let uoms = dict.[K_UoMs] :?> ResizeArray<Object> |> Seq.toList |> List.map (fun m -> m :?> string)
                    let selectOptions = dict.[K_SelectOptions] :?> ResizeArray<Object> |> Seq.toList |> List.map (fun m -> m :?> string)
                    let answerRecipient = dict.[K_AnswerRecipient] :?> Dictionary<string, Object>
                    let questionContentDict = dict.[K_QuestionContent] :?> Dictionary<string, Object>
                    
                    let id = dict.[K_Id] :?> string
                    let questionTitle = dict.[K_QuestionTitle] :?> string
                    let questionType = QuestionType.FromString(dict.[K_QuestionType] :?> string)
                    let questionContent = this.fc.convertFromQuestionContent(questionContentDict)
                    let answerType = AnswerType.FromString(dict.[K_AnswerType] :?> string)
                    let validation = this.fc.convertFromValidation validations
                    let answerId = answerRecipient.[K_Id] :?> string
                    let answerLastMod = this.fc.convertFromTimestamp answerRecipient.[K_LastMod]
                    let answerContent = this.fc.convertFromAnswerContent answerRecipient.[K_Content]                  
                    let answerUoM = this.fc.convertFromAnswerUoM answerRecipient.[K_UoM]
                    
                    {
                        Id = id
                        QuestionTitle = questionTitle
                        QuestionType = questionType
                        QuestionContent = questionContent
                        AnswerType = answerType
                        Validation = validation
                        UoMs = uoms
                        SelectOptions = selectOptions
                        AnswerRecipient = 
                            { 
                                Id = answerId
                                SourceQuestionId = id
                                LastMod = answerLastMod
                                Content = answerContent
                                UoM = answerUoM 
                            }
                    } 
                    
                with 
                    | :? Exception as e ->
                        logger.error("FromFirestore", [e, dict], (sprintf "Failed to decode Question from Firestore: %A. \n \n Error: \n %A" dict e))
                        failwith (sprintf "Failed to decode Question from Firestore: %A. \n \n Error: \n %A" dict e)
                                            
                        
                