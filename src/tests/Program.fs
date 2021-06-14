open System
open System.Collections.Generic
open Guidelines
open Guidelines.Firestore
open Guidelines.Questions
open Guidelines.RequestProcessor
open TypesUtils
open Types
open QuestionGenerator
open FlowTypes
open Xunit
open System.Net.Http
open System.IO
open System.Text
open System.Net
open Fleece.Newtonsoft
open FSharp.Data
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Hosting
open Microsoft.AspNetCore.TestHost
open Microsoft.Extensions.DependencyInjection
open FSharp.Control.Tasks.V2.ContextInsensitive

module Program =    
    let test =
        printfn "Test Runs Here!"
    let firestoreConnector = FirestoreConnector().useProduction()
    let userConnector = UserConnector(firestoreConnector)
    let printResult = printfn "Result was: %A"
    type FirestoreTokenResponse = JsonProvider<""" {
                                                  "kind": "identitytoolkit#VerifyPasswordResponse",
                                                  "localId": "xOivH997vkM4IVVL3VML4aetvjE3",
                                                  "email": "ovidiusps@yahoo.com",
                                                  "displayName": "Ovidiu Savencu",
                                                  "idToken": "a",
                                                  "registered": true,
                                                  "refreshToken": "",
                                                  "expiresIn": "3600"
                                                } """>
    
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
    
//    let createTestUser numberOfQuestions =
//        let id = "rVYmRLJKWCo1wFYUc6oHL4L9gghz"
//        // TODO Check why does it need UTC transform
//        let dateOfBirth = DateTime.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime()
//        let country = "Romania"
//        let age = getAge dateOfBirth
//        let sex = Male
//        let weight = {Value = Decimal 82; UoM = Some "kg"}
//        let height = {Value = Decimal 182; UoM = Some "cm"}
//        let lastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
//        let roadmapStatus = Incomplete
//        let lastProcessedGuidelineId = 0
//        
//        let medicalConditions = [{ MedicalCondition = ICD({Code = "Z80.3";
//                                                           Description =  "Family history of malignant neoplasm of breast"});
//                                                           LastMod = lastMod};
//                                { MedicalCondition = MedicalCondition.Other "family history of peritoneal cancer";
//                                                           LastMod = lastMod};
//                                { MedicalCondition = MedicalCondition.Other "family history of  BRCA 1/2 gene mutations";
//                                                           LastMod = lastMod}]
//        let rejectedMedicalConditions = [{ RejectedMedicalCondition = ICD({Code = "I10";
//                                                           Description = "Essential (primary) hypertension"});
//                                                           LastMod = lastMod};
//                                         { RejectedMedicalCondition = ICD ({ Code = "E78.5";
//                                                                     Description = "Hyperlipidemia, unspecified"});
//                                                                     LastMod = lastMod};
//                                         { RejectedMedicalCondition = MedicalCondition.Other "E08-E13 Diabetes mellitus";
//                                                           LastMod = lastMod};]
//        
//        let scores = [{ScoreType = BMI; ScoreMeasure = Decimal 100; LastMod = lastMod; };
//                      {ScoreType = ScoreType.Other "Other"; ScoreMeasure = Decimal 120; LastMod = lastMod; }]
//        
//        let biometrics = [{BiometricType = SBP; BiometricMeasure = {Value = Decimal 120; UoM = Some "mmHg"}; LastMod = lastMod};
//                          {BiometricType = DBP; BiometricMeasure = {Value = Decimal 70; UoM = Some "mmHg"}; LastMod = lastMod}
//                          {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = Decimal 5; UoM = Some "mmol/L"}; LastMod = lastMod};
//                          {BiometricType = Specified "SPECIFIED"; BiometricMeasure = {Value = Decimal 100; UoM = Some "SpecifiedUnit "}; LastMod = lastMod}]
//        
//        let user = {
//            Id = id;
//            DateBirth = dateOfBirth;
//            Country = country;
//            Age = age;
//            Sex = sex;
//            Weight = weight;
//            Height = height;
//            LastMod = lastMod;
//            RoadmapStatus = roadmapStatus;
//            LastProcessedGuidelineId = lastProcessedGuidelineId;
//            QuestionsStore = [];
//            MedicalConditions = medicalConditions;
//            RejectedMedicalConditions = rejectedMedicalConditions;
//            Scores = scores;
//            Biometrics = biometrics;
//        }
    
    [<EntryPoint>]
    let main argv =
        
        let request = new HttpRequestMessage(Http.HttpMethod.Get, "/roadmap")
        request.Headers.Add("X-API-KEY", applicationApiKey)
        request.Headers.Add("Authorization", "Bearer " + getFirestoreToken)
        
        let response = testRequest request
        let content = cleanSpace (response.Content.ReadAsStringAsync().Result)
        
        printResult content
        0
        
//        let firestoreConnector = FirestoreConnector().useEmulator()
//        let userConnector = UserConnector(firestoreConnector)
//        let questionConnector = QuestionsConnector(firestoreConnector)
//        let requestProcessor = RequestProcessor(userConnector, questionConnector)
//        
//        let clearDB (userId: string option) =
//            firestoreConnector.clearEmulator() |> ignore        
//            match userId with
//            | Some userId -> 
//                userConnector.deleteUser userId |> ignore
//                
//                // User After Sign Up
//        let mutable userState = {
//            Id = "WilliamRichardOanta"
//            DateBirth = DateTime.Parse("04/22/1990").ToUniversalTime();
//            Country = "Romania";
//            Age = getAge(DateTime.Parse("04/22/1990"));
//            Sex = Male;
//            Weight = {Value = Decimal 82; UoM = Some "kg"};
//            Height = {Value = Decimal 182; UoM = Some "cm"};
//            LastMod = DateTimeOffset.Now.ToUnixTimeSeconds();
//            RoadmapStatus = Incomplete;
//            LastProcessedGuidelineId = 0;
//            QuestionsStore = [];
//            MedicalConditions = [];
//            RejectedMedicalConditions = [];
//            Scores = [];
//            Biometrics = [];
//        }
//        
//        clearDB(Some(userState.Id))
//        
//        let respondToQuestion (questionStore:QuestionStore): QuestionStore =
//            // Respond to each user
//            match questionStore.Question.QuestionContent.Content with
//            | "Is the following condition true in your case? Condition: Ever smoker" ->
//                let answer = {questionStore.Question.AnswerRecipient with Content = AnswerContent.FromString "Bool true"}
//                {questionStore with Question = {questionStore.Question with AnswerRecipient = answer} }
//            | "Is the following condition true in your case? Condition: Pregnant state, incidental" ->
//                let answer = {questionStore.Question.AnswerRecipient with Content = AnswerContent.FromString "Bool false"}
//                {questionStore with Question = {questionStore.Question with AnswerRecipient = answer} }
//            | "This question is solved by the algorithm!" ->
//                questionStore
//                
//        let saveReadCompareUser (userState:User) =
//            // Save User to Firestore
//            userConnector.saveUser userState |> ignore
//            // Read User from Firestore
//            let firestoreUserStateResult = userConnector.readUser userState.Id
//            // Compare Users
//            match firestoreUserStateResult with
//            | Success firestoreUserState ->
//                Assert.True((userState = firestoreUserState))
//            | Failure f ->
//                failwith "Could not read Firestore User"
//        
//        // Save Read Compare User
//        saveReadCompareUser userState
//        
//        let mutable qNo = 0
//        while userState.RoadmapStatus = Incomplete do
//            // Get Next Question 
//            let nextQuestionResponseResult = requestProcessor.NextSimpleQuestion userState
//            match nextQuestionResponseResult with
//            
//            | Success nextQuestionResponse ->
//                // Get Question Response
//                match nextQuestionResponse.NextQuestionStore with
//                | Some nextQuestionStore ->
//                    
//                    match qNo with   
//                    | 0 -> printf("Nothing")
//                    | 1 ->
//                        let actualMedicalConditions = userState.MedicalConditions |> List.map (fun qS -> qS.MedicalCondition)
//                        let expectedMedicalConditions = [MedicalCondition.Other("Ever smoker")]
//                        Assert.True((actualMedicalConditions = expectedMedicalConditions))
//                    | 2 ->
//                        let actualMedicalConditions = userState.MedicalConditions |> List.map (fun qS -> qS.MedicalCondition)
//                        let expectedMedicalConditions = [MedicalCondition.Other("Ever smoker")]
//                        
//                        let actualRejectedMedicalConditions = userState.RejectedMedicalConditions |> List.map (fun qS -> qS.RejectedMedicalCondition)
//                        let expectedRejectedMedicalConditions = [MedicalCondition.ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"})]
//                        
//                        Assert.True((actualMedicalConditions = expectedMedicalConditions))
//                        Assert.True((actualRejectedMedicalConditions = expectedRejectedMedicalConditions))
//                    
//                    let questionResponse = respondToQuestion nextQuestionStore
//                    let updatedUserResult = requestProcessor.PostAnsweredSimpleQuestion (userState, questionResponse)
//                    
//                    qNo <- qNo + 1
//                    
//                    match updatedUserResult with
//                    | Success updatedUser ->
//                        userState <- updatedUser
//                    // Save Read Compare User
//                        saveReadCompareUser userState
//                    | Failure f -> failwith f
//                | None ->
//                    // Update RoadmapStatus
//                    userState <- {userState with RoadmapStatus = Complete}
//                    // Save Read Compare User
//                    saveReadCompareUser userState
//            | Failure f -> failwith f
//        
//        // Post-Setup
//        clearDB(Some(userState.Id)) 
//        0
        
