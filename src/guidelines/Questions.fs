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
            <!> jreq "uom" (Some << fun x -> x.UoM)
            <*> jreq "min" (Some << fun x -> x.Min)
            <*> jreq "max" (Some << fun x -> x.Max)
    
    
    type AnswerContent =
        | NA of string
        | Bool of bool
        | Float of float
        | Count of int
        | SingleSelect of string
        | MultipleSelect of string list
    with
        static member JsonObjCodec =
            Bool <!> jreq "answer" (function Bool(v) -> Some v | _ -> None)            
            <|> (Count <!> jreq "answer" (function Count v -> Some v | _ -> None))            
            <|> (Float <!> jreq "answer" (function Float v -> Some v | _ -> None))
            <|> (SingleSelect <!> jreq "answer" (function SingleSelect s -> Some s | _ -> None))
            <|> (MultipleSelect <!> jreq "answer" (function MultipleSelect xs -> Some xs | _ -> None))
            <|> (NA <!> jreq "answer" (function NA _ -> Some "NA" | _ -> None))
    
    type Answer = {
        Id: string
        SourceQuestionId: string
        LastMod: int64
        Content: AnswerContent
    } with
        static member JsonObjCodec =
            fun id sqi dm co -> {
                Id = id
                SourceQuestionId = sqi
                LastMod = dm
                Content = co
            }
            <!> jreq "id" (Some << fun x -> x.Id)
            <*> jreq "source_question_id" (Some << fun x -> x.SourceQuestionId)
            <*> jreq "last_mod" (Some << fun x -> x.LastMod)
            <*> jreq "content" (Some << fun x -> x.Content)

    
    type SimpleQuestion = {        
        Id: string
        QuestionType: QuestionType
        Content: string
        AnswerType: AnswerType
        Validation: Interval list
        SelectOptions: string list
        AnswerRecipient: Answer
    } with
        static member JsonObjCodec =
            fun id qt co at vi so ans -> { 
                Id = id                 
                QuestionType = qt |> QuestionType.FromString
                Content = co 
                AnswerType = at |> AnswerType.FromString
                Validation = vi 
                SelectOptions = so
                AnswerRecipient = ans
            }
            <!> jreq "id" (Some << fun x -> x.Id)          
            <*> jreq "question_type"  (Some << fun x -> string x.QuestionType)
            <*> jreq "content" (Some << fun x -> x.Content)
            <*> jreq "answer_type" (Some << fun x -> string x.AnswerType)
            <*> jreq "validation" (Some << fun x -> x.Validation)
            <*> jreq "selections" (Some << fun x -> x.SelectOptions)
            <*> jreq "answer_recipient" (Some << fun x -> x.AnswerRecipient)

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
            <!> jreq "id" (Some << fun x -> x.Id)
            <*> jreq "decision_id" (Some << fun x -> x.DecisionId)
            <*> jreq "question_type" (Some << fun x -> x.QuestionType |> string)
            <*> jreq "content" (Some << fun x -> x.Content)
            <*> jreq "sub_questions" (Some << fun x -> x.SubQuestions)

    type Question =
        | Simple of SimpleQuestion
        | Complex of ComplexQuestion
    with
        static member JsonObjCodec =
            Simple <!> jreq "question" (function Simple (v) -> Some v | _ -> None)
            <|> (Complex <!> jreq "question" (function Complex v -> Some v | _ -> None))
    
    