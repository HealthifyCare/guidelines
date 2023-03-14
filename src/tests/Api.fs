module Tests.Api

open System
open System.Net
open FSharp.Data
open System.Net.Http
open System.IO
open System.Text
open Guidelines
open Guidelines.Firestore
open Guidelines.Types
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Hosting
open Microsoft.AspNetCore.TestHost
open Microsoft.Extensions.DependencyInjection
open FSharp.Control.Tasks.V2.ContextInsensitive
open Xunit
open Xunit.Abstractions
open Fleece.Newtonsoft
open TypesUtils

type FirestoreTokenResponse = JsonProvider<""" {
  "kind": "identitytoolkit#VerifyPasswordResponse",
  "localId": "xOivH997vkM4IVVL3VML4aetvjE3",
  "email": "oantawilliam@gmail.com",
  "displayName": "William Oanta",
  "idToken": "a",
  "registered": true,
  "refreshToken": "",
  "expiresIn": "3600"
} """>

[<Trait("Category", "ApiTests")>]
type JsonTests(output: ITestOutputHelper) =
    
    let writeActual result = output.WriteLine (sprintf "Actual result was %A" result)
    let writeExpected result = output.WriteLine (sprintf "Expected result was %A" result)

    let createTestHost() =
        WebHostBuilder()
            .UseTestServer()
            .UseContentRoot(Directory.GetCurrentDirectory())
            .Configure(Action<IApplicationBuilder> Api.Program.configureApp)
            .ConfigureServices(Action<IServiceCollection> Api.Program.configureServices)
            
    let get (client : HttpClient) (path : string) =
        path |> client.GetAsync
    
    let createRequest (method : HttpMethod) (path : string) =
        let url = "http://127.0.0.1" + path
        new HttpRequestMessage(method, url)
    
    let addCookiesFromResponse (response : HttpResponseMessage) (request  : HttpRequestMessage) =
        request.Headers.Add("Cookie", response.Headers.GetValues("Set-Cookie"))
        request
    
    let makeRequest (client : HttpClient) request =
        request |> client.SendAsync

    let isStatus (code : HttpStatusCode) (response : HttpResponseMessage) =
        Assert.Equal(code, response.StatusCode)
        response

    let isOfType (contentType : string) (response : HttpResponseMessage) =
        Assert.Equal(contentType, response.Content.Headers.ContentType.MediaType)
        response

    let readText (response : HttpResponseMessage) =
        response.Content.ReadAsStringAsync()

    let shouldEqual expected actual =
        Assert.Equal(expected, actual)
        
        
    let testRequest (request : HttpRequestMessage) =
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
        Environment.SetEnvironmentVariable("EMAIL", "contact@healthify.care")
        Environment.SetEnvironmentVariable("PASSWORD", "LKSAJDHCAS3922as!")
    
    let _ = createEnvironmentVariables
    let firebaseApiKey = Environment.GetEnvironmentVariable("FIREBASE_API_KEY")
    let applicationApiKey = Environment.GetEnvironmentVariable("X_API_KEY")
    let email = Environment.GetEnvironmentVariable("EMAIL")
    let password = Environment.GetEnvironmentVariable("PASSWORD")
    
    let url = sprintf "https://www.googleapis.com/identitytoolkit/v3/relyingparty/verifyPassword?key=%s" firebaseApiKey
    
    let firestoreConnector = FirestoreConnector()
    let userConnector = UserConnector(firestoreConnector)
    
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
                    DateOfBirth = DateTime.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();
                    Country = "Romania";
                    Age = getAge (DateTime.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime());
                    SexAtBirth = Male
                    State = "State";
                    EthnicBackground = "EthnicBackground";
                    Education = "Education";
                    Occupation = "Occupation";
                    Nationality = "Nationality";
                    SexualOrientation = "SexualOrientation";
                    RelationshipStatus = "RelationshipStatus";
                    Children = 3;
                    Phone = 123123123 |> int64;
                    Email = "Email";
                    RegistrationCompleted = false;                        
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
    let ``Testing - /isUp`` () =
        let request = new HttpRequestMessage(Http.HttpMethod.Get, "/isUp")
        request.Headers.Add("X-API-KEY", applicationApiKey)
        request.Headers.Add("Authorization", "Bearer " + getFirestoreToken)
        
        let response = testRequest request
        let content = cleanSpace (response.Content.ReadAsStringAsync().Result)
        let expected = cleanSpace """{"status":"Healthify API is up and running!"}"""
        Assert.Equal(response.StatusCode, HttpStatusCode.OK)
        Assert.Equal(expected, content)
        
    let unwrapResult result =
        match result with
        | Ok result -> result
        | Error e -> failwith (e.ToString())
        
    [<Fact>]
    let ``Testing - /nextQuestion`` () =
        let request = new HttpRequestMessage(Http.HttpMethod.Post, "/nextQuestion")
        request.Headers.Add("X-API-KEY", applicationApiKey)
        request.Headers.Add("Authorization", "Bearer " + getFirestoreToken)
        let response = testRequest request
        let content = cleanSpace  (response.Content.ReadAsStringAsync().Result)
        Assert.Equal(HttpStatusCode.OK, response.StatusCode)
        
        let actual = unwrapResult (parseJson<NextQuestionPayload> content)
        
        let expectedJson = cleanSpace """{"NextQuestionStore": {
                          "QuestionId": "vGJt6f3RmpsShB2L2AfjVCnpg6rS",
                          "SourceGuidelineId": 0,
                          "Question": {
                            "Id": "vGJt6f3RmpsShB2L2AfjVCnpg6rS",
                            "QuestionType": "YesNo",
                            "Content": "Is the following condition true in your case? Condition: Ever smoker",
                            "AnswerType": "Bool",
                            "Validation": [],
                            "UoMs": [],
                            "SelectOptions": [],
                            "AnswerRecipient": {
                              "Id": "4p0gGgHCoSe2hxluK6DeP7mK9x8V",
                              "SourceQuestionId": "vGJt6f3RmpsShB2L2AfjVCnpg6rS",
                              "LastMod": 1619435870,
                              "Content": {
                                "NA": ""
                              },
                              "UoM": "NA"
                            }
                          },
                          "BiometricRules": [
                            {
                              "MedicalCondition": {
                                "Other": "Ever smoker"
                              }
                            }
                          ],
                          "LastMod": 1619435870
                        },
                        "UserState": {
                          "Id": "xOivH997vkM4IVVL3VML4aetvjE3",
                          "DateOfBirth": "1990-04-21T22:00:00.000Z",
                          "Country": "Romania",
                          "Age": "31.01 Years",
                          "SexAtBirth": "Male",
                          "Weight": {
                            "Value": 80.0,
                            "UoM": "kg"
                          },
                          "Height": {
                            "Value": 182.0,
                            "UoM": "cm"
                          },
                          "LastMod": 1618696800,
                          "RoadmapStatus": "Incomplete",
                          "LastProcessedGuidelineId": 0,
                          "QuestionsStore": [],
                          "MedicalConditions": [],
                          "RejectedMedicalConditions": [],
                          "Scores": [],
                          "Biometrics": []
                        }
                      }"""
        
        let expectedRaw = unwrapResult (parseJson<NextQuestionPayload> expectedJson)
        
        let syncedAnswerRecipient = {expectedRaw.NextQuestionStore.Value.Question.AnswerRecipient with
                                     Id = actual.NextQuestionStore.Value.Question.AnswerRecipient.Id
                                     SourceQuestionId = actual.NextQuestionStore.Value.Question.AnswerRecipient.SourceQuestionId
                                     LastMod = actual.NextQuestionStore.Value.Question.AnswerRecipient.LastMod}
        
        let syncedQuestion = {expectedRaw.NextQuestionStore.Value.Question with
                              Id = actual.NextQuestionStore.Value.Question.Id
                              AnswerRecipient = syncedAnswerRecipient}
        
        let syncedQuestionStore = {expectedRaw.NextQuestionStore.Value with
                              QuestionId = actual.NextQuestionStore.Value.QuestionId
                              LastMod = actual.NextQuestionStore.Value.LastMod
                              Question = syncedQuestion}
        
        let expected = {expectedRaw with NextQuestionStore = Some syncedQuestionStore}
        
        writeExpected expected
        writeActual actual
        
        Assert.Equal(expected, actual)        

    [<Fact>]
    let ``Testing - /roadmap - Status Incomplete`` () =
        let request = new HttpRequestMessage(Http.HttpMethod.Get, "/roadmap")
        request.Headers.Add("X-API-KEY", applicationApiKey)
        request.Headers.Add("Authorization", "Bearer " + getFirestoreToken)
        
        userConnector.saveUser userSeed |> ignore
        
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
        userConnector.saveUser user1 |> ignore
        
        let response = testRequest request
        let content = response.Content.ReadAsStringAsync().Result
        let contentList = content.Split("\r\n") |> Seq.toList
        let actualResult = contentList |> List.filter f
        
        writeActual actualResult
        
        let pathToFile = DATA_DIR + "TestRoadmapAPIcallResult.txt"
        let readLines = linesFromFile pathToFile
        let expectedResult = readLines |> List.filter f
        
        writeExpected expectedResult
        
        Assert.True((actualResult = expectedResult))        