namespace Guidelines
module Questions =
    open System
    open Newtonsoft.Json
    open Fleece.Newtonsoft

    type QuestionType =
        | YesNo
        | Numerical
        | Count
        | SingleSelect

    type AnswerType =
        | Float
        | Count
        | Bool
        | Integer
    
    
    type StringQuestion = {
        Id: string
        QuestionType: QuestionType
        AnswerType: string
        ValidInterval: string
    }