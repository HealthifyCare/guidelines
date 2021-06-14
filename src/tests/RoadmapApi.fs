module Tests.RoadmapApi

open System
open System.Net
open FSharp.Data
open System.Net.Http
open System.IO
open System.Text
open Guidelines
open Guidelines.Types
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Hosting
open Microsoft.AspNetCore.TestHost
open Microsoft.Extensions.DependencyInjection
open FSharp.Control.Tasks.V2.ContextInsensitive
open Xunit
open Xunit.Abstractions
open Fleece.Newtonsoft
open Logger
open TypesUtils
open Firestore

type FirestoreTokenResponse = JsonProvider<""" {
                                                  "kind": "identitytoolkit#VerifyPasswordResponse",
                                                  "localId": "xOivH997vkM4IVVL3VML4aetvjE3",
                                                  "email": "ovidiusps@gmail.com",
                                                  "displayName": "Ovidiu Savencu",
                                                  "idToken": "a",
                                                  "registered": true,
                                                  "refreshToken": "",
                                                  "expiresIn": "3600"
                                                } """>
let logger = Logger.Logger("testRequest")

[<Trait("Category", "ApiTests")>]
type RoadmapApiTests(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual result was:%A" result)
    let writeExpected result = output.WriteLine (sprintf "Expected result was:%A" result)
    let firestoreConnector = FirestoreConnector()
    let userConnector = UserConnector(firestoreConnector)
    let makeRequest (client : HttpClient) request =
        request |> client.SendAsync
    let createTestHost() =
        WebHostBuilder()
            .UseTestServer()
            .UseContentRoot(Directory.GetCurrentDirectory())
            .Configure(Action<IApplicationBuilder> Api.Program.configureApp)
            .ConfigureServices(Action<IServiceCollection> Api.Program.configureServices)
    
    let testRequest (request : HttpRequestMessage) =
        logger.debug("testRequest", [request])
        
        let resp = task {
            use server = new TestServer(createTestHost())
            use client = server.CreateClient()
            let! response = makeRequest client request
            return response
        }
        resp.Result
    let createEnvironmentVariables = 
        Environment.SetEnvironmentVariable("FIREBASE_API_KEY", "AIzaSyBFlsyr3qp9O_aqH7Hti0QSNGtobQiOdxw")
        Environment.SetEnvironmentVariable("X_API_KEY", "some-secret-key-1234")
        Environment.SetEnvironmentVariable("EMAIL", "ovidiusps@gmail.com")
        Environment.SetEnvironmentVariable("PASSWORD", "Busbambim2080!")
        
    let _ = createEnvironmentVariables
    let firebaseApiKey = Environment.GetEnvironmentVariable("FIREBASE_API_KEY")
    let applicationApiKey = Environment.GetEnvironmentVariable("X_API_KEY")
    let email = Environment.GetEnvironmentVariable("EMAIL")
    let password = Environment.GetEnvironmentVariable("PASSWORD")
    let url = sprintf "https://www.googleapis.com/identitytoolkit/v3/relyingparty/verifyPassword?key=%s" firebaseApiKey
    
    let getFirestoreToken =
        let request = HttpWebRequest.Create(url) :?> HttpWebRequest
        request.Headers.Add("Content-Type", "application/json")
        request.Method <- "POST"
        request.ContentType <- "application/json"
        let postBytes = Encoding.ASCII.GetBytes(sprintf """{"email":"%s","password":"%s","returnSecureToken":true}""" email password)
        request.ContentLength <- int64 postBytes.Length
        
        let requestStream = request.GetRequestStream() 
        requestStream.Write(postBytes, 0, postBytes.Length);
        requestStream.Close()
        
        let response = request.GetResponse() 
        let responseStream = response.GetResponseStream() 
        let streamReader = new StreamReader(responseStream) 
        let token = streamReader.ReadToEnd()
        
        let jsonToken = FirestoreTokenResponse.Parse token
        
        jsonToken.IdToken.ToString()
        
    let userSeed = {
                    Id = "yUViWZldgSMrSLHM5AK5wPaOVnS2";
                    DateBirth = DateTime.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();
                    Country = "Romania";
                    Age = getAge (DateTime.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime());
                    Sex = Male;
                    Weight = {Value = Decimal 100; UoM = Some "kg"};
                    Height = {Value = Decimal 193; UoM = Some "cm"};
                    LastMod = DateTimeOffset.Now.ToUnixTimeSeconds();
                    RoadmapStatus = Incomplete;
                    LastProcessedGuidelineId = 0;
                    QuestionsStore = [];
                    MedicalConditions = [];
                    RejectedMedicalConditions = [];
                    Scores = [];
                    Biometrics = [];
                   }
    
    [<Fact>]
    let ``Testing - /roadmap - Status Incomplete`` () =
        let request = new HttpRequestMessage(Http.HttpMethod.Get, "/roadmap")
        request.Headers.Add("X-API-KEY", applicationApiKey)
        request.Headers.Add("Authorization", "Bearer " + getFirestoreToken)
        
        let savedUser = userConnector.saveUser userSeed
        
        let response = testRequest request
        let content = cleanSpace (response.Content.ReadAsStringAsync().Result)
        writeActual content
        
        Assert.True((content.Contains("Failed to Retrieve Roadmap for User")))
        Assert.True((content.Contains("User Roadmap Status is Incomplete")))
        
    [<Fact>]
    let ``Testing - /roadmap - Status Complete`` () =
        let linesFromFile (filepath: string) =
            seq { use reader = File.OpenText filepath
                  while not reader.EndOfStream
                    do yield reader.ReadLine() } |> Seq.toList
            
        let text2strip = "\"When\":"
        let f = fun (x: string) -> not (x.Contains(text2strip))
        
        let request = new HttpRequestMessage(Http.HttpMethod.Get, "/roadmap")
        request.Headers.Add("X-API-KEY", applicationApiKey)
        request.Headers.Add("Authorization", "Bearer " + getFirestoreToken)
        
        let user1 = {userSeed with RoadmapStatus = Complete}
        let savedUser = userConnector.saveUser user1
        
        let response = testRequest request
        let content = response.Content.ReadAsStringAsync().Result
        let contentList = content.Split("\r\n") |> Seq.toList
        let actualResult = contentList |> List.filter f
        
        writeActual actualResult
        
        let pathToFile = DATADIR + "TestRoadmapAPIcallResult.txt"
        let readLines = linesFromFile pathToFile
        let expectedResult = readLines |> List.filter f
        
        writeExpected expectedResult
        
        Assert.True((actualResult = expectedResult))
    
        
        