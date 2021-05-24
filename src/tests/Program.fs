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

module Program =    
    let test =
        printfn "Test Runs Here!"

    [<EntryPoint>]
    let main argv =
        
        
        let firestoreConnector = FirestoreConnector().useEmulator()
        let userConnector = UserConnector(firestoreConnector)
        let questionConnector = QuestionsConnector(firestoreConnector)
        let requestProcessor = RequestProcessor(userConnector, questionConnector)
        
        let clearDB (userId: string option) =
            firestoreConnector.clearEmulator() |> ignore        
            match userId with
            | Some userId -> 
                userConnector.deleteUser userId |> ignore
                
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
        
        let respondToQuestion (questionStore:QuestionStore): QuestionStore =
            // Respond to each user
            match questionStore.Question.QuestionContent.Content with
            | "Is the following condition true in your case? Condition: Ever smoker" ->
                let answer = {questionStore.Question.AnswerRecipient with Content = AnswerContent.FromString "Bool true"}
                {questionStore with Question = {questionStore.Question with AnswerRecipient = answer} }
            | "Is the following condition true in your case? Condition: Pregnant state, incidental" ->
                let answer = {questionStore.Question.AnswerRecipient with Content = AnswerContent.FromString "Bool false"}
                {questionStore with Question = {questionStore.Question with AnswerRecipient = answer} }
            | "This question is solved by the algorithm!" ->
                questionStore
                
        let saveReadCompareUser (userState:User) =
            // Save User to Firestore
            userConnector.saveUser userState |> ignore
            // Read User from Firestore
            let firestoreUserStateResult = userConnector.readUser userState.Id
            // Compare Users
            match firestoreUserStateResult with
            | Success firestoreUserState ->
                Assert.True((userState = firestoreUserState))
            | Failure f ->
                failwith "Could not read Firestore User"
        
        // Save Read Compare User
        saveReadCompareUser userState
        
        let mutable qNo = 0
        while userState.RoadmapStatus = Incomplete do
            // Get Next Question 
            let nextQuestionResponseResult = requestProcessor.NextSimpleQuestion userState
            match nextQuestionResponseResult with
            
            | Success nextQuestionResponse ->
                // Get Question Response
                match nextQuestionResponse.NextQuestionStore with
                | Some nextQuestionStore ->
                    
                    match qNo with   
                    | 0 -> printf("Nothing")
                    | 1 ->
                        let actualMedicalConditions = userState.MedicalConditions |> List.map (fun qS -> qS.MedicalCondition)
                        let expectedMedicalConditions = [MedicalCondition.Other("Ever smoker")]
                        Assert.True((actualMedicalConditions = expectedMedicalConditions))
                    | 2 ->
                        let actualMedicalConditions = userState.MedicalConditions |> List.map (fun qS -> qS.MedicalCondition)
                        let expectedMedicalConditions = [MedicalCondition.Other("Ever smoker")]
                        
                        let actualRejectedMedicalConditions = userState.RejectedMedicalConditions |> List.map (fun qS -> qS.RejectedMedicalCondition)
                        let expectedRejectedMedicalConditions = [MedicalCondition.ICD({Code = "Z33.1"; Description = "Pregnant state, incidental"})]
                        
                        Assert.True((actualMedicalConditions = expectedMedicalConditions))
                        Assert.True((actualRejectedMedicalConditions = expectedRejectedMedicalConditions))
                    
                    let questionResponse = respondToQuestion nextQuestionStore
                    let updatedUserResult = requestProcessor.PostAnsweredSimpleQuestion (userState, questionResponse)
                    
                    qNo <- qNo + 1
                    
                    match updatedUserResult with
                    | Success updatedUser ->
                        userState <- updatedUser
                    // Save Read Compare User
                        saveReadCompareUser userState
                    | Failure f -> failwith f
                | None ->
                    // Update RoadmapStatus
                    userState <- {userState with RoadmapStatus = Complete}
                    // Save Read Compare User
                    saveReadCompareUser userState
            | Failure f -> failwith f
        
        // Post-Setup
        clearDB(Some(userState.Id)) 
        0
        
