namespace Guidelines

open System
open Logger

module Questions =
    
    open FSharpPlus
    open Fleece.Newtonsoft.Operators
    
    let logger = Logger.Logger("Questions")

    type QuestionType =
        | YesNo
        | Numerical
        | Count
        | SingleSelect
        | MultipleSelect
        | Complex
        | AutoSolve
    with 
        static member FromString s =
            match s with
            | "YesNo" -> YesNo
            | "Numerical" -> Numerical
            | "Count" -> Count
            | "SingleSelect" -> SingleSelect
            | "MultipleSelect" -> MultipleSelect
            | "Complex" -> Complex
            | "AutoSolve" -> AutoSolve
            | _ ->
                logger.error("QuestionType |> FromString", [s], "Question Type Invalid! Value:")
                failwith ("Question Type Invalid! Value: " + s)
        override this.ToString() = 
            match this with
            | YesNo -> "YesNo"
            | Numerical -> "Numerical"
            | Count -> "Count"
            | SingleSelect -> "SingleSelect"
            | MultipleSelect -> "MultipleSelect"
            | Complex -> "Complex"
            | AutoSolve -> "AutoSolve"

    type AnswerType =
        | Float
        | Count
        | Bool
        | Integer
        | SingleSelect
        | MultipleSelect
        | Score
    with
        static member FromString s =
            match s with
            | "Float" -> Float
            | "Count" -> Count
            | "Bool" -> Bool
            | "Integer" -> Integer
            | "SingleSelect" -> SingleSelect
            | "MultipleSelect" -> MultipleSelect
            | "Score" -> Score
            | _ ->
                logger.error("AnswerType |> FromString", [s], "AnswerType Invalid! Value:")
                "Invalid AnswerType. Value: " + s |> failwith
        override this.ToString() =
            match this with
            | Float -> "Float"
            | Count -> "Count"
            | Bool -> "Bool"
            | Integer -> "Integer"
            | SingleSelect -> "SingleSelect"
            | MultipleSelect -> "MultipleSelect"
            | Score -> "Score"

    type Interval = {
        UoM: string
        Min: float
        Max: float
    } with 
        static member JsonObjCodec =
            fun uim mi ma -> {
                UoM = uim
                Min = mi
                Max = ma
            }
            <!> jreq "UoM" (Some << fun x -> x.UoM)
            <*> jreq "Min" (Some << fun x -> x.Min)
            <*> jreq "Max" (Some << fun x -> x.Max)
    
    type AnswerContent =
        | NA of string
        | Bool of bool
        | Float of float
        | Count of int
        | SingleSelect of string
        | MultipleSelect of string list
    with
    
        static member splitToken = " | "
        override this.ToString() =
            match this with
            | NA s -> "NA " + s
            | Bool b -> "Bool " + b.ToString()
            | Float f -> "Float " + f.ToString()
            | Count c -> "Count " + c.ToString()
            | SingleSelect v -> "SingleSelect " + v
            | MultipleSelect strings ->
                let values = strings |> List.fold (fun r s -> r + s + AnswerContent.splitToken) AnswerContent.splitToken
                "MultipleSelect " + values
                
        static member JsonObjCodec =
            Bool <!> jreq "Bool" (function Bool(v) -> Some v | _ -> None)            
            <|> (Count <!> jreq "Count" (function Count v -> Some v | _ -> None))            
            <|> (Float <!> jreq "Float" (function Float v -> Some v | _ -> None))
            <|> (SingleSelect <!> jreq "SingleSelect" (function SingleSelect s -> Some s | _ -> None))
            <|> (MultipleSelect <!> jreq "MultipleSelect" (function MultipleSelect xs -> Some xs | _ -> None))
            <|> (NA <!> jreq "NA" (function NA s -> Some s | s -> None))
    
        static member FromString (s:string) =
            match toTitleCase s with
            | _ when s.StartsWith("NA") -> NA (s.Replace("NA ", "")) 
            | _ when s.StartsWith("Bool") -> Bool (Boolean.Parse (s.Replace("Bool ", "")))
            | _ when s.StartsWith("Float") -> Float (Double.Parse(s.Replace("Float ", "")))
            | _ when s.StartsWith("Count") -> Count (Int32.Parse(s.Replace("Count ", "")))
            | _ when s.StartsWith("SingleSelect") -> SingleSelect (s.Replace("SingleSelect ", ""))
            | _ when s.StartsWith("MultipleSelect") ->
                let valuesList = List.ofArray(s.Replace("MultipleSelect ", "").Split(AnswerContent.splitToken))
                let filteredList = valuesList |> List.filter (fun s -> s.Length > 0)
                MultipleSelect (filteredList)
            | _ ->
                logger.error("AnswerContent |> FromString", [s], "AnswerContent Invalid! Value:")
                "Invalid AnswerContent Case: " + s |> failwith

    
    type Answer = {
        Id: string
        SourceQuestionId: string
        LastMod: int64
        Content: AnswerContent
        UoM: string option
    } with
        static member JsonObjCodec =
            fun id sqi dm co uom -> {
                Id = id
                SourceQuestionId = sqi
                LastMod = dm
                Content = co
                UoM = if uom = "NA" then None else Some uom
            }
            <!> jreq "Id" (Some << fun x -> x.Id)
            <*> jreq "SourceQuestionId" (Some << fun x -> x.SourceQuestionId)
            <*> jreq "LastMod" (Some << fun x -> x.LastMod)
            <*> jreq "Content" (Some << fun x -> x.Content)
            <*> jreq "UoM" (Some << fun x -> if x.UoM.IsNone then "NA" else x.UoM.Value)

    type QuestionContent = {
        Content: string
        Explanation: string
    } with
        static member JsonObjCodec =
            fun content explanation -> {
                Content = content
                Explanation = explanation
            }
            <!> jreq "Content" (Some << fun x -> x.Content)
            <*> jreq "Explanation" (Some << fun x -> x.Explanation)
    
    type SimpleQuestion = {        
        Id: string
        QuestionTitle: string
        QuestionType: QuestionType
        QuestionContent: QuestionContent
        AnswerType: AnswerType
        Validation: Interval list
        UoMs: string list
        SelectOptions: string list
        AnswerRecipient: Answer
    } with
        static member JsonObjCodec =
            fun id qt qty qc at vi uom so ans -> { 
                Id = id
                QuestionTitle = qt
                QuestionType = qty |> QuestionType.FromString
                QuestionContent = qc 
                AnswerType = at |> AnswerType.FromString
                Validation = vi 
                UoMs = uom
                SelectOptions = so
                AnswerRecipient = ans
            }
            <!> jreq "Id" (Some << fun x -> x.Id)          
            <*> jreq "QuestionTitle"  (Some << fun x -> string x.QuestionTitle)
            <*> jreq "QuestionType"  (Some << fun x -> string x.QuestionType)
            <*> jreq "QuestionContent" (Some << fun x -> x.QuestionContent)
            <*> jreq "AnswerType" (Some << fun x -> string x.AnswerType)
            <*> jreq "Validation" (Some << fun x -> x.Validation)
            <*> jreq "UoMs" (Some << fun v -> v.UoMs)
            <*> jreq "SelectOptions" (Some << fun x -> x.SelectOptions)
            <*> jreq "AnswerRecipient" (Some << fun x -> x.AnswerRecipient)

    type ComplexQuestion = {
        Id: string
        QuestionTitle: string
        DecisionId: string
        QuestionType: QuestionType
        Content: string
        SubQuestions: SimpleQuestion list
    } with
        static member JsonObjCodec =
            fun id qt di qty co sq -> {
                Id = id
                QuestionTitle = qt
                DecisionId = di
                QuestionType = qty |> QuestionType.FromString
                Content = co
                SubQuestions = sq
            }
            <!> jreq "Id" (Some << fun x -> x.Id)
            <*> jreq "QuestionTitle" (Some << fun x -> x.QuestionTitle)
            <*> jreq "DecisionId" (Some << fun x -> x.DecisionId)
            <*> jreq "QuestionType" (Some << fun x -> x.QuestionType |> string)
            <*> jreq "Content" (Some << fun x -> x.Content)
            <*> jreq "SubQuestions" (Some << fun x -> x.SubQuestions)

    type Question =
        | Simple of SimpleQuestion
        | Complex of ComplexQuestion
    with
        static member JsonObjCodec =
            Simple <!> jreq "SimpleQuestion" (function Simple (v) -> Some v | _ -> None)
            <|> (Complex <!> jreq "ComplexQuestion" (function Complex v -> Some v | _ -> None))
    
    