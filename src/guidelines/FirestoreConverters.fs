namespace Guidelines

open FSharpPlus
open FSharpPlus.Data

module FirestoreConverters =    
    open System
    open System.Collections.Generic
    open Questions
    
    [<Interface>]
    type IFirestoreConverter<'T> =
        abstract member ToFirestore: 'T -> Dictionary<string, Object>
        abstract member FromFirestore: Dictionary<string, Object> -> 'T
        
    type SimpleQuestionConverter() =
        
        member this.convertToValidation (validation: Interval list) =                    
            let extractInterval (interval : Interval) =
                let extractedInterval = Dictionary<string, Object>( )
                extractedInterval.Add("UoM", interval.UoM)
                extractedInterval.Add("Min", interval.Min)
                extractedInterval.Add("Max", interval.Max)
                
                extractedInterval
            
            List.map extractInterval validation
            
        member this.convertFromValidation (validations: Object list) =                    
            
            let extractInterval (intervalObject : Object) =
                
                let interval = intervalObject :?> Dictionary<string, Object>
                let extractedInterval =
                    { UoM = interval.["UoM"] |> string;
                      Min = interval.["Min"] :?> float;
                      Max = interval.["Max"]:?> float;
                     }
                    
                extractedInterval
            
            validations |> List.map extractInterval
            
        member this.addConvertedAnswerContent (dict: Dictionary<string, Object>) (answerContent: AnswerContent) =
            let contentKey = "Content"
            match answerContent with
            | NA (s) -> dict.Add(contentKey, s)
            | Bool (b) -> dict.Add(contentKey, b)
            | Float (f) -> dict.Add(contentKey, f)
            | Count (c) -> dict.Add(contentKey, c)
            | SingleSelect (v) -> dict.Add(contentKey, v)
            | MultipleSelect (list) -> dict.Add(contentKey, list) 
            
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
            
        member this.convertToAnswerRecipient (simpleQuestion: SimpleQuestion) =
            
            let answer = simpleQuestion.AnswerRecipient
            
            let convertedAnswer = Dictionary<string, Object>( )
            convertedAnswer.Add("Id", answer.Id)
            convertedAnswer.Add("SourceQuestionId", simpleQuestion.Id)
            convertedAnswer.Add("LastMod", answer.LastMod)
            this.addConvertedAnswerContent convertedAnswer answer.Content
            convertedAnswer.Add("UoM", answer.UoM)
            
            convertedAnswer
        
        member this.toFirestore simpleQuestion =
            (this :> IFirestoreConverter<SimpleQuestion>).ToFirestore simpleQuestion
            
        member this.fromFirestore dictionary =
            (this :> IFirestoreConverter<SimpleQuestion>).FromFirestore dictionary
        
        interface IFirestoreConverter<SimpleQuestion> with
            member this.ToFirestore simpleQuestion =
                
                let convertedQuestion = Dictionary<string, Object>( )
                convertedQuestion.Add("Id", simpleQuestion.Id)
                convertedQuestion.Add("QuestionType", simpleQuestion.QuestionType.ToString())
                convertedQuestion.Add("Content", simpleQuestion.Content)
                convertedQuestion.Add("AnswerType", simpleQuestion.AnswerType.ToString())
                convertedQuestion.Add("UoMs", simpleQuestion.UoMs)
                convertedQuestion.Add("SelectOptions", simpleQuestion.SelectOptions)
                convertedQuestion.Add("Validation", (this.convertToValidation simpleQuestion.Validation))

                convertedQuestion.Add("AnswerRecipient", (this.convertToAnswerRecipient simpleQuestion))
            
                convertedQuestion
                
            member this.FromFirestore (dict:Dictionary<string, Object>)  =
                
                printf "Dictionary Values %A \n \n" dict.["Id"]
                
                let validations = dict.["Validation"] :?> ResizeArray<Object> |> Seq.toList
                let uoms = dict.["UoMs"] :?> ResizeArray<Object> |> Seq.toList |> List.map (fun m -> m :?> string)
                let selectOptions = dict.["SelectOptions"] :?> ResizeArray<Object> |> Seq.toList |> List.map (fun m -> m :?> string)
                let answerRecipient = dict.["AnswerRecipient"] :?> Dictionary<string, Object>
                
                let question = {
                    Id = dict.["Id"] :?> string
                    QuestionType = QuestionType.FromString(dict.["QuestionType"] :?> string)
                    Content = dict.["Content"] :?> string
                    AnswerType = AnswerType.FromString(dict.["AnswerType"] :?> string)
                    Validation = this.convertFromValidation validations
                    UoMs = uoms
                    SelectOptions = selectOptions
                    AnswerRecipient = 
                        { 
                            Id = answerRecipient.["Id"] :?> string
                            SourceQuestionId = dict.["Id"] :?> string
                            LastMod = answerRecipient.["LastMod"] :?> int64
                            Content = this.convertFromAnswerContent answerRecipient.["Content"]
                            UoM = Some (answerRecipient.["UoM"] :?> string) 
                        }
                } 
                
                question