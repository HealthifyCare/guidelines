module Handler

open System
open Guidelines

open Model
open Types
open RandomEntityGenerator
open GuidelinesGlobal
open UserFactory

open Giraffe
open Microsoft.AspNetCore.Http
open FSharp.Control.Tasks

let UserFactory = UserFactory()

// ---------------------------------
// GET Requests
// ---------------------------------

// let handleRandomRoadmap =
//     fun next ctx ->
//         json (generateRandomRoadmap()) next ctx
//
// let handleRealisticRoadmap =
//     fun next ctx ->
//         json (generateRealisticRoadmap()) next ctx

let logger = Logger.Logger("Handlers")

let indexHandler =
    logger.debug("indexHandler()")
    let greetings = sprintf "Welcome to Roadmap Generation API"
    let model     = {| Root = greetings |}
    fun (next : HttpFunc) (ctx : HttpContext) ->
        json model next ctx

let isUpHandler =
    logger.debug("isUpHandler()")
    let greetings = sprintf "Welcome to Roadmap Generation API"
    let model     = {| Status = "Healthify API is up and running!" |}
    fun (next : HttpFunc) (ctx : HttpContext) ->
        json model next ctx

let handleRandomUser =
    logger.debug("handleRandomUser()")
    fun next ctx ->
        json (User.RandomUser()) next ctx

let handleGenerateUserSeed =
    logger.debug("handleGenerateUserSeed()")
    fun next ctx ->
        json (generateUserSeed()) next ctx
        
let handleRetrieveAllUsers =
    logger.debug("handleRetrieveAllUsers()")
    fun next ctx ->
        json (UserFactory.RetrieveAllUsers) next ctx    

let handleGuidelines =
    logger.debug("handleGuidelines()")
    fun next ctx ->
        json (GUIDELINES) next ctx

let handleUserState (guid: string) =
    logger.debug("handleUserState()", [guid], "guid")
    let userState = UserFactory.RetrieveUserState (guid)
    fun next ctx -> json userState next ctx

let handleNextQuestion (guid: string) =
    logger.debug("handleNextQuestion()", [guid], "guid")
    let nextQuestion = UserFactory.NextSimpleQuestion (guid)
    match nextQuestion with
    | Some q -> fun next ctx -> json q next ctx
    | None -> fun next ctx -> json {| RoadmapStatus = "complete" |} next ctx

let handleRoadmap (guid: string) =
    logger.debug("handleRoadmap()", [guid], "guid")    
    let roadmap = UserFactory.RetrieveRoadmap (guid)
    match roadmap with
    | Some r -> fun next ctx -> json r next ctx
    | None -> fun next ctx -> json {| RoadmapStatus = "unavailable" |} next ctx

// ---------------------------------
// POST Requests
// ---------------------------------

let handleNewUser : HttpHandler = 
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {
            // Binds a JSON payload to a User object
            let! user = ctx.BindJsonAsync<UserSeed>()
            logger.debug("handleNewUser()", [user], "Creating user")                

            UserFactory.NewUser user
            let userState = UserFactory.RetrieveUserState user.Id

            return! Successful.OK (userState.Value) next ctx
        }
    
let handleDeleteUser : HttpHandler = 
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {
            // Binds a JSON payload to a User object
            let! userId = ctx.BindJsonAsync<UserID>() 
            
            logger.debug("handleDeleteUser()", [userId], "Requested to delete user with userId")    
            printfn "Requested to delete user with userId = %A" userId  

            UserFactory.DeleteUser userId
            return! Successful.OK ("User Successfully Deleted!") next ctx
        }
        
let handleUpdateUser : HttpHandler = 
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {
            // Binds a JSON payload to a User object
            let! user = ctx.BindJsonAsync<UserSeed>()
            logger.debug("handleUpdateUser()", [user], "Updating user with")    

            UserFactory.UpdateUser user
            let userState = UserFactory.RetrieveUserState user.Id

            return! Successful.OK (userState.Value) next ctx
        }