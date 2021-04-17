namespace Guidelines

open System
open System.Collections.Generic
open Questions
open FSharpPlus
open FSharpPlus.Data
open Guidelines.Types
open BaseConverters

(* TO Converters: Convert from Types TO Firestore
FROM Converters: Convert FROM Firestore to Types *)

module QuestionConverters =    
        
    type SimpleQuestionToConverter() =
        inherit BaseToConverter()
        
        // TODO: Move the converters and keyNames in the Types as members?
        member this.convertToValidation (validation: Interval list) =                    
            let extractInterval (interval : Interval) =
                let extractedInterval = Dictionary<string, Object>( )
                extractedInterval.Add("UoM", interval.UoM)
                extractedInterval.Add("Min", interval.Min)
                extractedInterval.Add("Max", interval.Max)
                
                extractedInterval
            
            List.map extractInterval validation
            
        member this.addConvertedAnswerContent (dict: Dictionary<string, Object>) (answerContent: AnswerContent) =
            let contentKey = "Content"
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
            convertedAnswer.Add("Id", answer.Id)
            convertedAnswer.Add("SourceQuestionId", simpleQuestion.Id)
            convertedAnswer.Add("LastMod", answer.LastMod)
            this.addConvertedAnswerContent convertedAnswer answer.Content
            
            let rawUoM =
                match answer.UoM with
                | Some uom -> uom
                | None -> null
                
            convertedAnswer.Add("UoM", rawUoM)
            
            convertedAnswer
        
    type SimpleQuestionFromConverter() =
        inherit BaseFromConverter()
        
        member this.convertFromValidation (validations: Object list) =                    
            
            let extractInterval (intervalObject : Object) =
                
                let interval = intervalObject :?> Dictionary<string, Object>
                let extractedInterval =
                    { UoM = interval.["UoM"] |> string;
                      Min = (this.convertFromNumber interval.["Min"]) |> float  
                      Max = (this.convertFromNumber interval.["Max"]) |> float   
                     }
                    
                extractedInterval
            
            validations |> List.map extractInterval
            
        member this.convertFromAnswerContent (content: Object) =
            
            match content with
            | :? bool ->
                let value = content :?> bool;
                Bool value 
            | :? float ->
                printf "Float"
                let value = content :?> float;
                Float value 
            | :? int64 ->
                printf "int64"
                let value = int32(content :?> int64);
                Count value
            | :? string ->
                let value = content :?> string
                if value = "" then NA value else SingleSelect value
            | :? List<Object> ->
                let values = content :?> List<Object> |> List.ofSeq |> List.map (fun c -> c |> string)
                MultipleSelect values
            | _ ->
                printf "Error converting %A to AnswerContent" content
                NA ""
                
        member this.convertFromAnswerUoM(uomRaw: Object) =   
            match uomRaw with
            | null -> None
            | _ -> Some (uomRaw :?> string)  

    type SimpleQuestionConverter() =
        
        member private this.fc = SimpleQuestionFromConverter()
        member private this.tc = SimpleQuestionToConverter()
        
        member this.toFirestore simpleQuestion =
            (this :> IFirestoreConverter<SimpleQuestion>).ToFirestore simpleQuestion
            
        member this.questionStoreToFirestore (simpleStoreQuestion: QuestionStore) =
            
            let convertedQuestion = (this :> IFirestoreConverter<SimpleQuestion>).ToFirestore simpleStoreQuestion.Question
            convertedQuestion.Add("BiometricRules", simpleStoreQuestion.BiometricRules |> List.map (fun biometric -> biometric.ToString()))
            convertedQuestion.Add("SourceGuidelineId", simpleStoreQuestion.SourceGuidelineId)
            convertedQuestion.Add("LastMod", simpleStoreQuestion.LastMod)
            
            convertedQuestion
          
        member this.fromFirestore dictionary:SimpleQuestion =
            (this :> IFirestoreConverter<SimpleQuestion>).FromFirestore dictionary
            
        member this.questionStoreFromFirestore dict =

            let simpleQuestion = (this :> IFirestoreConverter<SimpleQuestion>).FromFirestore dict
            
            // Don't have this saved - I need to save one first
            let biometricRules = dict.["BiometricRules"] :?> ResizeArray<Object> |> Seq.toList |> List.map (fun m -> BiometricRules.FromString (m :?> string))
            let sourceGuidelineId = int(dict.["SourceGuidelineId"] :?> int64)
            let lastMod = this.fc.convertFromTimestamp dict.["LastMod"]
            
            { QuestionId = simpleQuestion.Id; SourceGuidelineId = sourceGuidelineId; Question = simpleQuestion; BiometricRules = biometricRules; LastMod = lastMod }
            
        interface IFirestoreConverter<SimpleQuestion> with
            member this.ToFirestore simpleQuestion =
                
                let convertedQuestion = Dictionary<string, Object>( )
                convertedQuestion.Add("Id", simpleQuestion.Id)
                convertedQuestion.Add("QuestionType", simpleQuestion.QuestionType.ToString())
                convertedQuestion.Add("Content", simpleQuestion.Content)
                convertedQuestion.Add("AnswerType", simpleQuestion.AnswerType.ToString())
                convertedQuestion.Add("UoMs", simpleQuestion.UoMs)
                convertedQuestion.Add("SelectOptions", simpleQuestion.SelectOptions)
                convertedQuestion.Add("Validation", (this.tc.convertToValidation simpleQuestion.Validation))
                convertedQuestion.Add("AnswerRecipient", (this.tc.convertToAnswerRecipient simpleQuestion))
            
                convertedQuestion
                
            member this.FromFirestore (dict:Dictionary<string, Object>)  =
                
                printf "QuestionConverter From Firestore: User Id  %A \n \n" dict.["Id"]
                
                try
                    let validations = dict.["Validation"] :?> ResizeArray<Object> |> Seq.toList
                    let uoms = dict.["UoMs"] :?> ResizeArray<Object> |> Seq.toList |> List.map (fun m -> m :?> string)
                    let selectOptions = dict.["SelectOptions"] :?> ResizeArray<Object> |> Seq.toList |> List.map (fun m -> m :?> string)
                    let answerRecipient = dict.["AnswerRecipient"] :?> Dictionary<string, Object>
                    
                    let id = dict.["Id"] :?> string
                    let questionType = QuestionType.FromString(dict.["QuestionType"] :?> string)
                    let content = dict.["Content"] :?> string
                    let answerType = AnswerType.FromString(dict.["AnswerType"] :?> string)
                    let validation = this.fc.convertFromValidation validations
                    let answerId = answerRecipient.["Id"] :?> string
                    let answerLastMod = this.fc.convertFromTimestamp answerRecipient.["LastMod"]
                    let answerContent = this.fc.convertFromAnswerContent answerRecipient.["Content"]                  
                    let answerUoM = this.fc.convertFromAnswerUoM answerRecipient.["UoM"]
                    
                    {
                        Id = id
                        QuestionType = questionType
                        Content = content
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
                        failwith (sprintf "Failed to decode Question from Firestore: %A. \n \n Error: \n %A" dict e)
                                            
                        
                