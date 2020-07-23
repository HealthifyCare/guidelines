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

open Guidelines
open Model
open RandomEntityGenerator
open GuidelinesGlobal
open Microsoft.AspNetCore.Http
open FSharp.Control.Tasks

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

let indexHandler =
    let greetings = sprintf "Welcome to Roadmap Generation API"
    let model     = {| Root = greetings |}
    fun next ctx ->
        json model next ctx

let handleRandomUser =
    fun next ctx ->
        json (User.RandomUser()) next ctx

let handleGuidelines =
    fun next ctx ->
        json (GUIDELINES) next ctx

// let handleRandomRoadmap =
//     fun next ctx ->
//         json (generateRandomRoadmap()) next ctx

// let handleRealisticRoadmap =
//     fun next ctx ->
//         json (generateRealisticRoadmap()) next ctx

let handlerNewUser : HttpHandler = 
    fun (next : HttpFunc) (ctx : HttpContext) ->
        task {
            // Binds a JSON payload to a User object
            let! user = ctx.BindJsonAsync<User>()            
            printfn "%A" user 

            // Sends the object back to the client
            return! Successful.OK user next ctx
        }

let webApp =
    choose [
        GET >=>
            choose [
                route "/" >=> indexHandler                
                route "/randomuser" >=> handleRandomUser
                //route "/randomroadmap" >=> handleRandomRoadmap
                //route "/realisticroadmap" >=> handleRealisticRoadmap
                route "/guidelines" >=> handleGuidelines                
            ]
        POST >=>
            choose [
                route "/newuser" >=> handlerNewUser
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
        .UseUrls("http://0.0.0.0:80")
        .Configure(Action<IApplicationBuilder> configureApp)
        .ConfigureServices(configureServices)
        .ConfigureLogging(configureLogging)
        .Build()
        .Run()
    0