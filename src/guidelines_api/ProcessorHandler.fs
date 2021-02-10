module ProcessorHandler

open Giraffe
open Guidelines
open Guidelines.Types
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
        
let handleNextQuestion (guid: UserId) : HttpHandler = 
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {    
        // Check if Question Answer was sent
        // TODO implement entire algorithm for questions generation if previous question answered.
        if ctx.Request.Body.Length > int64 10 then
            // Bind question
            let! questionStore = ctx.BindJsonAsync<QuestionStore>()
            // Update user based on answer
            let updatedUserResult = Processor.getWorker.PostAnsweredSimpleQuestion (guid, questionStore)
            match updatedUserResult with
            | Success updatedUser ->
                // Generate Next Question
                let nextQuestionAndUserResult = Processor.getWorker.NextSimpleQuestion updatedUser
                match nextQuestionAndUserResult with
                | Success nextQuestionResponse ->
                    match nextQuestionResponse.NextQuestionStore with
                    // Send Next Question and Updated User
                    | Some _ ->
                        match nextQuestionResponse.UpdatedUser with
                            | Some _ ->                     
                                return! json nextQuestionResponse next ctx
                            | None ->
                                return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Retrieve User with Next Question: %s" guid) next ctx
                    // Send User with Roadmap Complete
                    | None ->
                        match nextQuestionResponse.UpdatedUser with
                            | Some _ ->                     
                                return! json nextQuestionResponse next ctx
                            | None ->
                                return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Update User after Roadmap Completed: %s" guid) next ctx
                | Failure f ->
                    return! ServerErrors.INTERNAL_ERROR (f) next ctx
            | Failure f ->
                return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Update User from Question Answer: %s \n \n %s" guid f) next ctx
        else
            // Generate Next Question and Updated User
            let nextQuestionResponseResult = Processor.getWorker.NextSimpleQuestion guid
            match nextQuestionResponseResult with
            | Success nextQuestionResponse ->
                match nextQuestionResponse.NextQuestionStore with
                // Send Next Question and Updated User
                | Some _ ->
                    match nextQuestionResponse.UpdatedUser with
                        | Some _ ->                     
                            return! json nextQuestionResponse next ctx
                        | None ->
                            return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Retrieve User with Next Question: %s" guid) next ctx
                // Send User with Roadmap Complete
                | None ->
                    match nextQuestionResponse.UpdatedUser with
                        | Some _ ->                     
                            return! json nextQuestionResponse next ctx
                        | None ->
                            return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Update User with Roadmap Complete: %s" guid) next ctx
            | Failure f ->
                return! ServerErrors.INTERNAL_ERROR (f) next ctx
        }
        
let getRoadmapForUser (guid: UserId) : HttpHandler =
    fun (next : HttpFunc) (ctx : HttpContext) ->
        next ctx