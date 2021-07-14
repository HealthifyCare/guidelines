module Api.Program

open System
open System.IO

open Giraffe
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Cors.Infrastructure
open Microsoft.AspNetCore.Hosting
open Microsoft.Extensions.Logging
open Microsoft.Extensions.DependencyInjection
open Microsoft.AspNetCore.Http
open FSharp.Control.Tasks.V2.ContextInsensitive

open FirebaseAdmin
open FirebaseAdmin.Auth

open Google.Apis.Auth.OAuth2

open ProcessorHandler
open Logger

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

let apiKey = Environment.GetEnvironmentVariable("X_API_KEY");

let logger = Logger.Logger("Api")

let validateApiKey (ctx : HttpContext) =
    match ctx.TryGetRequestHeader "X-API-Key" with
    | Some key -> apiKey.Equals key
    | None     -> false
    
// TODO: Firebase storing and getting user state
// TODO: token only per request. 

let validateToken (ctx: HttpContext) =
    match ctx.TryGetRequestHeader "Authorization" with
    | Some token -> 
        try
            let tokenCode = (token.Split ' ').[1]
            async {
                let! decodedToken = FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(tokenCode, true) |> Async.AwaitTask
                return true
            } 
            |> Async.RunSynchronously           
        with 
            | :? FirebaseAuthException as e when e.AuthErrorCode.Value = AuthErrorCode.RevokedIdToken -> false
            | _ ->
                printf "Failed to retrieve token from Firestore!"
                false
    | _ ->
        printf "validateToken - Authorization Field not present in Header!"
        false
    //TODO: When debugging for invalid token, it was throwing an exception that matching cases are missing. Check if all | cases are properly treated.

let accessDeniedKey   = setStatusCode 401 >=> text "Access Denied - Invalid Key."
let accessDeniedToken   = setStatusCode 401 >=> text "Access Denied - Invalid Firebase Token."

let requiresValidToken = authorizeRequest validateToken accessDeniedToken
let requiresApiKey = authorizeRequest validateApiKey accessDeniedKey
  
let getUserId (handleUserState : string -> HttpHandler) =
    fun (next: HttpFunc) (ctx: HttpContext) ->
        task {
            match ctx.TryGetRequestHeader "Authorization" with
            | Some token -> 
                try
                    logger.debug("getUserId()", [token], "Retrieved token.")
                    let tokenCode = (token.Split ' ').[1]
                    let! decodedToken = FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(tokenCode, true) |> Async.AwaitTask
                    return! handleUserState decodedToken.Uid next ctx 
                with 
                    | :? FirebaseAuthException as e when e.AuthErrorCode.Value = AuthErrorCode.RevokedIdToken ->
                        logger.error("getUserId()", [token], "AuthErrorCode.RevokedIdToken")
                        return None
                    | :? Exception as e ->
                        
                        // TODO We need to send error to the frontend here
                        logger.error("getUserId()", [e.Message], "Caught Error in Application!!")
                        return None
            | None ->
                logger.error("getUserId()", [], "Authorization Field not present in Header")
                return None
        }

// TODO: Get token only once
let webApp =
    choose [       
        requiresApiKey >=> requiresValidToken >=> choose [
                GET >=> choose [route "/isUp" >=> isUpHandler]
                POST >=> choose [route "/nextQuestion" >=> getUserId handleNextQuestion]
                GET >=> choose [route "/roadmap" >=> getUserId handleUserRoadmap]
                GET >=> choose [route "/genericRoadmap" >=> getUserId handleGenericRoadmap]
        ]
        RequestErrors.NOT_FOUND "Not Found" ]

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
    builder.WithOrigins([|"http://localhost:8081"; "http://localhost:80"; "localhost:4600"|])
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
        .UseUrls("http://0.0.0.0:8081")
        .Configure(Action<IApplicationBuilder> configureApp)
        .ConfigureServices(configureServices)
        .ConfigureLogging(configureLogging)
        .Build()
        .Run()
    0