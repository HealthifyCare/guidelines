namespace Guidelines
module Questions =
    open System
    open Newtonsoft.Json
    open Fleece.Newtonsoft

    type StringQuestion = {
        Id: string
        QuestionType: string
        AnswerType: string
        ValidInterval: string
    }