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

let indexHandler =
    let greetings = sprintf "Welcome to Roadmap Generation API"
    let model     = {| Root = greetings |}
    fun (next : HttpFunc) (ctx : HttpContext) ->
        json model next ctx

let isUpHandler =
    let greetings = sprintf "Welcome to Roadmap Generation API"
    let model     = {| Status = "Healthify API is up and running!" |}
    fun (next : HttpFunc) (ctx : HttpContext) ->
        json model next ctx

let handleRandomUser =
    fun next ctx ->
        json (User.RandomUser()) next ctx

let handleGenerateUserSeed =
    fun next ctx ->
        json (generateUserSeed()) next ctx
        
let handleRetrieveAllUsers =
    fun next ctx ->
        json (UserFactory.RetrieveAllUsers) next ctx    

let handleGuidelines =
    fun next ctx ->
        json (GUIDELINES) next ctx

let handleUserState (guid: Guid) =
    let userState = UserFactory.RetrieveUserState (guid.ToString())
    fun next ctx -> json userState next ctx

let handleNextQuestion (guid: Guid) =
    let nextQuestion = UserFactory.NextSimpleQuestion (guid.ToString())
    match nextQuestion with
    | Some q -> fun next ctx -> json q next ctx
    | None -> fun next ctx -> json {| RoadmapStatus = "complete" |} next ctx

let handleRoadmap (guid: Guid) =
    let roadmap = UserFactory.RetrieveRoadmap (guid.ToString())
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
            printfn "Creating user %A" user 

            UserFactory.NewUser user
            let userState = UserFactory.RetrieveUserState user.Id

            return! Successful.OK (userState.Value) next ctx
        }
    
let handleDeleteUser : HttpHandler = 
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {
            // Binds a JSON payload to a User object
            let! userId = ctx.BindJsonAsync<UserID>() 
            
            printfn "Requested to delete user with userId = %A" userId  

            UserFactory.DeleteUser userId
            return! Successful.OK ("User Successfully Deleted!") next ctx
        }
        
let handleUpdateUser : HttpHandler = 
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {
            // Binds a JSON payload to a User object
            let! user = ctx.BindJsonAsync<UserSeed>()            
            printfn "Updating user with /n %A" user 

            UserFactory.UpdateUser user
            let userState = UserFactory.RetrieveUserState user.Id

            return! Successful.OK (userState.Value) next ctx
        }