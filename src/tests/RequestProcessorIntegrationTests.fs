module RequestProcessorIntegrationTests

open System
open System.Collections.Generic
open Guidelines.RequestProcessor
open Xunit
open Xunit.Abstractions

open Guidelines
open Questions
open QuestionGenerator
open TypesUtils
open Firestore
open Types
open FlowTypes

type RequestProcessorIntegrationTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let userConnector = UserConnector().useEmulator()
    let questionConnector = QuestionsConnector().useEmulator();
    let requestProcessor = RequestProcessor(userConnector, questionConnector)
    
    let clearDB (userId: string option) =
        userConnector.clearEmulator() |> ignore        
        match userId with
        | Some userId -> 
            userConnector.deleteUser userId |> ignore
            
    [<Fact>]        
    let ``RequestProcessor Integration Testing - William Oanta`` () =
        
        // User After Sign Up
        let mutable userState = {
            Id = "WilliamRichardOanta"
            DateBirth = DateTime.Parse("04/22/1990").ToUniversalTime();
            Country = "Romania";
            Age = getAge(DateTime.Parse("04/22/1990"));
            Sex = Male;
            Weight = {Value = Decimal 82; UoM = Some "kg"};
            Height = {Value = Decimal 182; UoM = Some "cm"};
            LastMod = DateTimeOffset.Now.ToUnixTimeSeconds();
            RoadmapStatus = Incomplete;
            LastProcessedGuidelineId = 0;
            QuestionsStore = [];
            MedicalConditions = [];
            RejectedMedicalConditions = [];
            Scores = [];
            Biometrics = [];
        }
        
        clearDB(Some(userState.Id))
        
//        let respondToQuestion (question:SimpleQuestion): SimpleQuestion =
//            // Respond to each user
//            None
        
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
//        while userState.RoadmapStatus = Incomplete do
//            // Get Next Question 
//            let nextQuestionResponseResult = requestProcessor.NextSimpleQuestion userState
//            match nextQuestionResponseResult with
//            | Success nextQuestionResponse ->
//                // Get Question Response
//                let questionResponse = respondToQuestion nextQuestionResponse
//                
//                // Update User
//                let updatedUserResult = requestProcessor.PostAnsweredSimpleQuestion userState questionResponse
//                match updatedUserResult with
//                | Some updatedUser ->
//                    userState <- updatedUser
//                    // Save Read Compare User
//                    saveReadCompareUser userState
//                | None -> failwith "Error"
//            | None ->
//                // Update RoadmapStatus
//                userState <- {userState with RoadmapStatus = Complete}
//                // Save Read Compare User
//                saveReadCompareUser userState
//        
//        // Post-Setup
//        clearDB(Some(userState.Id)) 