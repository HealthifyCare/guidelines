module ProcessorHandler

open Giraffe
open Guidelines
open Questions
open GuidelinesGlobal
open RequestProcessor
open FSharp.Control.Tasks.V2.ContextInsensitive
open Microsoft.AspNetCore.Http
open FlowTypes

let Processor = ProcessorPool(10)

let isUpHandler =
    let greetings = sprintf "Welcome to Roadmap Generation API"         
    let model     = {| Status = "Healthify API is up and running!" |}
    fun (next : HttpFunc) (ctx : HttpContext) ->
        Giraffe.ResponseWriters.json model next ctx

let handleGuidelines =
    fun next ctx ->
        Giraffe.ResponseWriters.json (GUIDELINES) next ctx

let handleNextQuestion (guid: string) : HttpHandler = 
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {
            // Retrieving User from Firestore
            let userResult = Processor.getWorker.ReadUser guid
            
            // Continue only if user exists
            match userResult with
            | Success userState ->
                // Check if Question Answer was sent
                if ctx.Request.Body.Length > int64 10 then
                    // Bind question
                    let! simpleQuestion = ctx.BindJsonAsync<SimpleQuestion>()
                    // Updated user based on answer
                    let updatedUserResult = Processor.getWorker.PostAnsweredSimpleQuestion userState simpleQuestion
                    match updatedUserResult with
                    | Some updatedUser ->
                        // Generate Next Question
                        let nextQuestion = Processor.getWorker.NextSimpleQuestion (updatedUser)
                        match nextQuestion with
                        | Some q -> return! json q next ctx
                        | None -> return! json {| RoadmapStatus = "Complete" |} next ctx
                    | _ ->
                        return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to update user with GUID: %A" guid) next ctx
                else
                    // Generate Next Question
                    let nextQuestion = Processor.getWorker.NextSimpleQuestion (userState)
                    match nextQuestion with
                    | Some q -> return! json q next ctx
                    | None -> return! json {| RoadmapStatus = "Complete" |} next ctx
            | Failure (f) ->
                return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to retrieve user with GUID: %A" guid) next ctx
            
        }