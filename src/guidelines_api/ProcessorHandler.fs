module Api.ProcessorHandler

open System
open Giraffe
open Guidelines
open Guidelines.Types
open GuidelinesGlobal
open Microsoft.AspNetCore.Http
open RequestProcessor
open FSharp.Control.Tasks.V2.ContextInsensitive
open FlowTypes
open Api.Json
open Fleece.Newtonsoft
open Logger

let Processor = ProcessorPool(10)

let logger = Logger.Logger("ProcessorHandler")

let isUpHandler: HttpHandler =
    let greetings = sprintf "Welcome to Roadmap Generation API"         
    let model     = {| Status = "Healthify API is up and running!" |}
    fun (next : HttpFunc) (ctx : HttpContext) ->    
        task {
            return! ctx.WriteJsonAsync model
        }

let handleGuidelines =
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {
            return! ctx.WriteJsonAsync GUIDELINES
        }
        
let handleNextQuestion (guid: UserId) : HttpHandler = 
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {    
        // Check if Question Answer was sent
        // TODO implement entire algorithm for questions generation if previous question answered.
        
        let! requestBody = ctx.ReadBodyFromRequestAsync()
        
        if requestBody.Length > 0 then
            try
                match parseJson requestBody with
                | Ok (nextQuestionPayload: NextQuestionPayload) ->
                    // Update user based on answer
                    let updatedUserResult = Processor.getWorker.PostAnsweredSimpleQuestion (guid, Option.get nextQuestionPayload.NextQuestionStore)
                    match updatedUserResult with
                    | Success updatedUser ->
                        // Generate Next Question
                        let nextQuestionAndUserResult = Processor.getWorker.NextSimpleQuestion updatedUser
                        match nextQuestionAndUserResult with
                        | Success nextQuestionResponse ->
                            match nextQuestionResponse.NextQuestionStore with
                            // Send Next Question and Updated User
                            | Some _ ->
                                match nextQuestionResponse.UserState with
                                    | Some _ ->                     
                                        return! json nextQuestionResponse next ctx
                                    | None ->
                                        logger.error("handleNextQuestion()", [guid], "Failed to Retrieve User with Next Question:")
                                        return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Retrieve User with Next Question: %s" guid) next ctx
                            // Send User with Roadmap Complete
                            | None ->
                                match nextQuestionResponse.UserState with
                                    | Some _ ->                     
                                        return! json nextQuestionResponse next ctx
                                    | None ->
                                        logger.error("handleNextQuestion()", [guid], "Failed to Update User after Roadmap Completed:")
                                        return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Update User after Roadmap Completed: %s" guid) next ctx
                        | Failure f ->
                            logger.error("handleNextQuestion()", [f], "Failed to retrieve nextQuestionAndUserResult")
                            return! ServerErrors.INTERNAL_ERROR (f) next ctx
                    | Failure f ->
                        logger.error("handleNextQuestion()", [guid, f], "Failed to Update User from Question Answer:")
                        return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Update User from Question Answer: %s \n \n %s" guid f) next ctx
                | Result.Error e ->
                    logger.error("handleNextQuestion()", [e], "Error reading Payload:")
                    return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to read body: %s \n" guid) next ctx                        
            with
            | :? Exception as e ->
                logger.error("handleNextQuestion()", [e, guid], "Failed to decode NextQuestionPayload from REST for Guid:")
                return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to decode NextQuestionPayload from REST for Guid: %s" guid) next ctx
        else
            // Generate Next Question and Updated User
            let nextQuestionResponseResult = Processor.getWorker.NextSimpleQuestion guid
            match nextQuestionResponseResult with
            | Success nextQuestionResponse ->
                match nextQuestionResponse.NextQuestionStore with
                // Send Next Question and Updated User
                | Some _ ->
                    match nextQuestionResponse.UserState with
                        | Some _ ->           
                            return! json nextQuestionResponse next ctx
                        | None ->
                            logger.error("handleNextQuestion()", [guid], "Failed to Retrieve User with Next Question:")
                            return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Retrieve User with Next Question: %s" guid) next ctx
                // Send User with Roadmap Complete
                | None ->
                    match nextQuestionResponse.UserState with
                        | Some _ ->                     
                            return! json nextQuestionResponse next ctx
                        | None ->
                            logger.error("handleNextQuestion()", [guid], "Failed to Update User with Roadmap Complete:")
                            return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Update User with Roadmap Complete: %s" guid) next ctx
            | Failure f ->
                logger.error("handleNextQuestion()", [f], "f")
                return! ServerErrors.INTERNAL_ERROR (f) next ctx
        }
        
let handleUserRoadmap (guid: UserId) : HttpHandler =
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {    
            let roadmapResult = Processor.getWorker.RetrieveRoadmap (guid, true)
            match roadmapResult with
            | Success roadmap ->
                return! json roadmap next ctx
            | Failure f ->
                logger.error("handleUserRoadmap()", [guid, f], "Failed to Retrieve User Roadmap for User:")
                return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Retrieve User Roadmap for User: %s \n \n %s" guid f) next ctx
        }
        
let handleGenericRoadmap (guid: UserId) : HttpHandler =
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {    
            let roadmapResult = Processor.getWorker.RetrieveRoadmap (guid, false)
            match roadmapResult with
            | Success roadmap ->
                return! json roadmap next ctx
            | Failure f ->
                logger.error("handleUserRoadmap()", [guid, f], "Failed to Retrieve Generic Roadmap for User:")
                return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Retrieve Generic Roadmap for User: %s \n \n %s" guid f) next ctx
        }
        
let handleUserRegistrationData (guid: UserId) : HttpHandler =
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {
            
            let! requestBody = ctx.ReadBodyFromRequestAsync()
            
            if requestBody.Length > 0 then
                try
                    match parseJson requestBody with
                    | Ok (user: User) ->
                        logger.debug("handleUserRegistrationData()", [user], "user")
                        
                        let userUpdatedStatusResponse = Processor.getWorker.SaveRegistrationData user
                        match userUpdatedStatusResponse with
                        | Success updatedUser ->     
                            return! json updatedUser next ctx
                        | Failure f ->
                            logger.error("handleUserRegistrationData()", [guid], "Failed to Save User with Registration Derived Medical Data: ")
                            return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Save User with Registration Derived Medical Data: %s" guid) next ctx
                    | Error e ->
                        return! ServerErrors.INTERNAL_ERROR (e.ToString()) next ctx
                        
                with
                | :? Exception as e ->
                    logger.error("handleUpdateUser()", [e, guid], "Failed to Save User with Registration Derived Medical Data for Guid:")
                    return! ServerErrors.INTERNAL_ERROR (sprintf "Failed to Save User with Registration Derived Medical Data: %s" guid) next ctx
            else
                logger.error("handleNextQuestion()", [requestBody.Length], "Request Body length is <= 0")
                return! ServerErrors.INTERNAL_ERROR (sprintf "Request Body length is <= 0 for user id: %s" guid) next ctx
        }     