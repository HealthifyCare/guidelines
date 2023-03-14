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

// firebase auth
// Solution Hint: https://googleapis.dev/dotnet/Google.Apis.Auth/1.44.1/api/Google.Apis.Auth.OAuth2.GoogleCredential.html#Google_Apis_Auth_OAuth2_GoogleCredential_GetApplicationDefaultAsync_System_Threading_CancellationToken_
let app = FirebaseApp.Create(AppOptions(Credential=GoogleCredential.GetApplicationDefault()))

let apiKey = Environment.GetEnvironmentVariable("X_API_KEY");

let logger = Logger.Logger("Api")

let validateApiKey (ctx : HttpContext) =
    match ctx.TryGetRequestHeader "X-API-Key" with
    | Some key ->
        logger.debug("validateApiKey()", [apiKey, key], "BE Key, FE Key")
        apiKey.Equals key
    | None     -> false
    
// TODO: Firebase storing and getting user state 
// TODO: When debugging for invalid token, it was throwing an exception that matching cases are missing. Check if all | cases are properly treated.

let accessDeniedKey = setStatusCode 401 >=> text "Access Denied - Invalid Key."
let requiresApiKey = authorizeRequest validateApiKey accessDeniedKey
  
let requiresUserId (handleUserState : string -> HttpHandler) =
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
                    | :? FirebaseAuthException as e when e.AuthErrorCode.Value = AuthErrorCode.ExpiredIdToken ->
                        logger.error("getUserId()", [token, e], "Access Denied - Expired ID Token")
                        return! RequestErrors.UNAUTHORIZED "Access Denied" "Healthify" "Expired ID Token" next ctx
                    | :? FirebaseAuthException as e when e.AuthErrorCode.Value = AuthErrorCode.RevokedIdToken ->
                        logger.error("getUserId()", [token, e], "Access Denied - Revoked ID Token")
                        return! RequestErrors.UNAUTHORIZED "Access Denied" "Healthify" "Revoked ID Token" next ctx
                    | :? FirebaseAuthException as e when e.AuthErrorCode.Value = AuthErrorCode.InvalidIdToken ->
                        logger.error("getUserId()", [token, e], "Access Denied - Invalid ID Token")
                        return! RequestErrors.UNAUTHORIZED "Access Denied" "Healthify" "Revoked ID Token" next ctx
                    | :? FirebaseAuthException as e when e.AuthErrorCode.Value = AuthErrorCode.UserNotFound ->
                        logger.error("getUserId()", [token, e], "Access Denied!")
                        return! RequestErrors.UNAUTHORIZED "Access Denied!" "Healthify" e.Message next ctx
                    | :? Exception as e ->
                        // TODO We need to send error to the frontend here
                        logger.error("getUserId()", [e], "Caught Error in Application!!")
                        return! RequestErrors.UNAUTHORIZED "Access Denied!" "Healthify" e.Message next ctx
            | None ->
                logger.error("getUserId()", [], "Authorization Field not present in Header")
                return! RequestErrors.UNAUTHORIZED "Access Denied!" "Healthify" "Authorization Field not present in Header" next ctx
        }

// TODO: Get token only once
let webApp =
    choose [       
        requiresApiKey >=> choose [
                GET >=> choose [route "/isUp" >=> isUpHandler]
                POST >=> choose [route "/nextQuestion" >=> requiresUserId handleNextQuestion]
                POST >=> choose [route "/updateUser" >=> requiresUserId handleUserRegistrationData]
                GET >=> choose [route "/roadmap" >=> requiresUserId handleUserRoadmap]
                GET >=> choose [route "/genericRoadmap" >=> requiresUserId handleGenericRoadmap]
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
    builder.WithOrigins([|"http://localhost:8081"|])
           .AllowAnyMethod()
           .AllowAnyHeader()
           .AllowAnyOrigin()
           |> ignore

let configureApp (app : IApplicationBuilder) =
    let env = app.ApplicationServices.GetService<IHostingEnvironment>()
    
    // Development State can be set via ASPNETCORE_ENVIRONMENT Environment Variable. Checking it here.
    let env_state = env.IsDevelopment() // TODO Check when and how should we set this?
    logger.debug("configureApp()", [env_state], "Environment State, Development:")
    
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