namespace Guidelines
module Questions =
    open System
    open FSharpPlus
    open Newtonsoft.Json
    open Fleece.Newtonsoft
    open Fleece.Newtonsoft.Operators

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
            | "yesno" -> YesNo
            | "numerical" -> Numerical
            | "count" -> Count
            | "single_select" -> SingleSelect
            | "multiple_select" -> MultipleSelect
            | "complex" -> Complex
            | "autosolve" -> AutoSolve
            | _ -> failwith ("Question Type Invalid! Value: " + s)
        override this.ToString() = 
            match this with
            | YesNo -> "yesno"
            | Numerical -> "numerical"
            | Count -> "count"
            | SingleSelect -> "single_select"
            | MultipleSelect -> "multiple_select"
            | Complex -> "complex"
            | AutoSolve -> "autosolve"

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
            | "float" -> Float
            | "count" -> Count
            | "bool" -> Bool
            | "integer" -> Integer
            | "single_select" -> SingleSelect
            | "multiple_select" -> MultipleSelect
            | "score" -> Score
            | _ -> "Invalid AnswerType. Value: " + s |> failwith
        override this.ToString() =
            match this with
            | Float -> "float"
            | Count -> "count"
            | Bool -> "bool"
            | Integer -> "integer"
            | SingleSelect -> "single_select"
            | MultipleSelect -> "multiple_select"
            | Score -> "score"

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
        static member JsonObjCodec =
            Bool <!> jreq "Answer" (function Bool(v) -> Some v | _ -> None)            
            <|> (Count <!> jreq "Answer" (function Count v -> Some v | _ -> None))            
            <|> (Float <!> jreq "Answer" (function Float v -> Some v | _ -> None))
            <|> (SingleSelect <!> jreq "Answer" (function SingleSelect s -> Some s | _ -> None))
            <|> (MultipleSelect <!> jreq "Answer" (function MultipleSelect xs -> Some xs | _ -> None))
            <|> (NA <!> jreq "Answer" (function NA _ -> Some "NA" | _ -> None))
    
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

    
    type SimpleQuestion = {        
        Id: string
        QuestionType: QuestionType
        Content: string
        AnswerType: AnswerType
        Validation: Interval list
        UoMs: string list
        SelectOptions: string list
        AnswerRecipient: Answer
    } with
        static member JsonObjCodec =
            fun id qt co at vi uom so ans -> { 
                Id = id                 
                QuestionType = qt |> QuestionType.FromString
                Content = co 
                AnswerType = at |> AnswerType.FromString
                Validation = vi 
                UoMs = uom
                SelectOptions = so
                AnswerRecipient = ans
            }
            <!> jreq "Id" (Some << fun x -> x.Id)          
            <*> jreq "QuestionType"  (Some << fun x -> string x.QuestionType)
            <*> jreq "Content" (Some << fun x -> x.Content)
            <*> jreq "AnswerType" (Some << fun x -> string x.AnswerType)
            <*> jreq "Validation" (Some << fun x -> x.Validation)
            <*> jreq "UoMs" (Some << fun v -> v.UoMs)
            <*> jreq "Selections" (Some << fun x -> x.SelectOptions)
            <*> jreq "AnswerRecipient" (Some << fun x -> x.AnswerRecipient)

    type ComplexQuestion = {
        Id: string
        DecisionId: string
        QuestionType: QuestionType
        Content: string
        SubQuestions: SimpleQuestion list
    } with
        static member JsonObjCodec =
            fun id di qt co sq -> {
                Id = id
                DecisionId = di
                QuestionType = qt |> QuestionType.FromString
                Content = co
                SubQuestions = sq
            }
            <!> jreq "Id" (Some << fun x -> x.Id)
            <*> jreq "DecisionId" (Some << fun x -> x.DecisionId)
            <*> jreq "QuestionType" (Some << fun x -> x.QuestionType |> string)
            <*> jreq "Content" (Some << fun x -> x.Content)
            <*> jreq "SubQuestions" (Some << fun x -> x.SubQuestions)

    type Question =
        | Simple of SimpleQuestion
        | Complex of ComplexQuestion
    with
        static member JsonObjCodec =
            Simple <!> jreq "Question" (function Simple (v) -> Some v | _ -> None)
            <|> (Complex <!> jreq "Question" (function Complex v -> Some v | _ -> None))
    
    