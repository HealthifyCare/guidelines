module Api

open System
open System.IO
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Cors.Infrastructure
open Microsoft.AspNetCore.Hosting
open Microsoft.Extensions.Logging
open Microsoft.Extensions.DependencyInjection
open Microsoft.AspNetCore.Cors
open Giraffe
open Giraffe.Serialization
open Newtonsoft.Json
open FirebaseAdmin
open FirebaseAdmin.Auth

open Guidelines
open Model
open Types
open RandomEntityGenerator
open GuidelinesGlobal
open RoadmapGenerator
open Microsoft.AspNetCore.Http
open FSharp.Control.Tasks
open Google.Apis.Auth.OAuth2

// firbase auth
// Solution Hint: https://googleapis.dev/dotnet/Google.Apis.Auth/1.44.1/api/Google.Apis.Auth.OAuth2.GoogleCredential.html#Google_Apis_Auth_OAuth2_GoogleCredential_GetApplicationDefaultAsync_System_Threading_CancellationToken_
let app = FirebaseApp.Create(AppOptions(Credential=GoogleCredential.GetApplicationDefault()))

// ---------------------------------
// Models
// ---------------------------------

type Message =
    {
        Text : string
    }

// ---------------------------------
// Views
// ---------------------------------

module Views =
    open GiraffeViewEngine

    let layout (content: XmlNode list) =
        html [] [
            head [] [
                title []  [ encodedText "guidelines_api" ]
                link [ _rel  "stylesheet"
                       _type "text/css"
                       _href "/main.css" ]
            ]
            body [] content
        ]

    let partial () =
        h1 [] [ encodedText "guidelines_api" ]

    let index (model : Message) =
        [
            partial()
            p [] [ encodedText model.Text ]
        ] |> layout

// ---------------------------------
// Web app
// ---------------------------------

let UserFactory = UserFactory()

let indexHandler =
    let greetings = sprintf "Welcome to Roadmap Generation API"
    let model     = {| Root = greetings |}
    fun next ctx ->
        json model next ctx

let isUpHandler =
    let greetings = sprintf "Welcome to Roadmap Generation API"
    let model     = {| Status = "Healthify API is up and running!" |}
    fun next ctx ->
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

// let handleRandomRoadmap =
//     fun next ctx ->
//         json (generateRandomRoadmap()) next ctx

// let handleRealisticRoadmap =
//     fun next ctx ->
//         json (generateRealisticRoadmap()) next ctx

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
        
let apiKey = "some-secret-key-1234"

let validateApiKey (ctx : HttpContext) =
    match ctx.TryGetRequestHeader "X-API-Key" with
    | Some key -> apiKey.Equals key
    | None     -> false

let validateToken (ctx: HttpContext) =
    match ctx.TryGetRequestHeader "Authorization" with
    | Some token -> 
        try 
            async { 
                let! token = FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(token, true) |> Async.AwaitTask 
                return true
            } 
            |> Async.RunSynchronously           
        with 
            | :? FirebaseAuthException as e when e.AuthErrorCode.Value = AuthErrorCode.RevokedIdToken -> false
            | _ -> false
    //TODO: When debugging for invalid token, it was throwing an exception that matching cases are missing. Check if all | cases are properly treated.
        //let id = decodedToken.

let accessDeniedKey   = setStatusCode 401 >=> text "Access Denied - invalid key"

(** Commented for testing locally without requiring Custom Token or User Login **)
//let accessDeniedToken   = setStatusCode 401 >=> text "Access Denied - invalid token"
//let requiresValidToken = authorizeRequest validateToken accessDeniedToken
(** Commented for testing locally without requiring Custom Token or User Login **)

let requiresApiKey = authorizeRequest validateApiKey accessDeniedKey

let webApp =
    choose [
        
       (** Commented for testing locally without requiring Custom Token or User Login **)
        // GET >=> requiresApiKey >=> requiresValidToken >=>
       (** Commented for testing locally without requiring Custom Token or User Login **)
       
        GET >=> requiresApiKey >=>
            choose [
                route "/" >=> indexHandler                
                route "/isup" >=> isUpHandler
                route "/sample/randomuser" >=> handleRandomUser
                route "/sample/userseed" >=> handleGenerateUserSeed   
                routef "/user/state/%O" handleUserState
                routef "/nextquestion/%O" handleNextQuestion
                routef "/roadmap/%O" handleRoadmap                
                route "/guidelines" >=> handleGuidelines              
                route "/users" >=> handleRetrieveAllUsers
            ]
        POST >=> requiresApiKey >=>
            choose [
                route "/user/create" >=> handleNewUser
                route "/user/delete" >=> handleDeleteUser
                route "/user/update" >=> handleUpdateUser
            ]
        setStatusCode 404 >=> text "Not Found" ]

// ---------------------------------
// Error handler
// ---------------------------------

let errorHandler (ex : Exception) (logger : ILogger) =
    logger.LogError(ex, "An unhandled exception has occurred while executing the request.")
    clearResponse >=> setStatusCode 500 >=> text ex.Message

// ---------------------------------
// Config and Main
// ---------------------------------

let configureCors (builder : CorsPolicyBuilder) =
    builder.WithOrigins([|"http://localhost:8080"; "http://localhost:80"; "localhost:4600"|])
           .AllowAnyMethod()
           .AllowAnyHeader()
           .AllowAnyOrigin()
           |> ignore

let configureApp (app : IApplicationBuilder) =
    let env = app.ApplicationServices.GetService<IHostingEnvironment>()
    
    // Development State can be set via ASPNETCORE_ENVIRONMENT Environment Variable. Checking it here.
    let env_state = env.IsDevelopment()
    printfn "Environment State = Development: %b" env_state
    
    (match env.IsDevelopment() with
    | true  -> app.UseDeveloperExceptionPage()
    | false -> app.UseGiraffeErrorHandler errorHandler)
        .UseHttpsRedirection()
        .UseCors(configureCors)
        .UseStaticFiles()
        .UseGiraffe(webApp)

let configureServices (services : IServiceCollection) =
    services.AddCors()    |> ignore
    services.AddGiraffe() |> ignore

let configureLogging (builder : ILoggingBuilder) =
    builder.AddFilter(fun l -> l.Equals LogLevel.Error)
           .AddConsole()
           .AddDebug() |> ignore

[<EntryPoint>]
let main _ =
    let contentRoot = Directory.GetCurrentDirectory()
    let webRoot     = Path.Combine(contentRoot, "WebRoot")
    WebHostBuilder()
        .UseKestrel()
        .UseContentRoot(contentRoot)
        .UseIISIntegration()
        .UseWebRoot(webRoot)        
        .UseUrls("http://0.0.0.0:8080")
        .Configure(Action<IApplicationBuilder> configureApp)
        .ConfigureServices(configureServices)
        .ConfigureLogging(configureLogging)
        .Build()
        .Run()
    0