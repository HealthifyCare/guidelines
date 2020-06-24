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
    
    
    type StringQuestion = {
        Id: string
        QuestionType: string
        AnswerType: string
        ValidInterval: string
    }