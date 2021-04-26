module Api.Json
    
open Giraffe
open System.Text
open FSharp.Control.Tasks.V2.ContextInsensitive
open Fleece.Newtonsoft
open Guidelines.Types
open Microsoft.AspNetCore.Http

let inline json (dataObj ) : HttpHandler =
    fun (_ : HttpFunc) (ctx : HttpContext) ->
        ctx.SetContentType "application/json; charset=utf-8"
        toJson dataObj 
        |> string 
        |> Encoding.UTF8.GetBytes
        |> ctx.WriteBytesAsync

let inline bindNextQuestionPayloadAsync (ctx : HttpContext) =
    task {
        let! body = ctx.ReadBodyFromRequestAsync()
        return parseJson<NextQuestionPayload> body
    }