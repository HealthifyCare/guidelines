module Tests.RequestProcessorIntegration

open System
open Guidelines.RequestProcessor
open Xunit
open Xunit.Abstractions

open Guidelines
open Questions
open TypesUtils
open Firestore
open Types
open FlowTypes

[<Trait("Category", "FirestoreIntegrationTest")>]
type RequestProcessorIntegrationTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let firestoreConnector = FirestoreConnector().useEmulator()
    let userConnector = UserConnector(firestoreConnector)
    let questionConnector = QuestionsConnector(firestoreConnector)
    let requestProcessor = RequestProcessor(userConnector, questionConnector)
    
    let clearDB (userId: string option) =
        firestoreConnector.clearEmulator() |> ignore        
        match userId with
        | Some userId -> 
            userConnector.deleteUser userId |> ignore
            
    [<Fact(Skip = "Iterating Question - Answer Flow")>]    
    let ``RequestProcessor Integration Testing - William Oanta`` () =
        
        // User After Sign Up
        let mutable userState = {
            Id = "WilliamRichardOanta"
            DateOfBirth = DateTime.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime()
            Country = "Romania";
            Age = getAge(DateTime.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime());
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false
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
            let (|ConditionPhrase|_|) (s:string) (content:string) =
                let truthValue = sprintf "Is the following condition true in your case? Condition: %s" s
                if content = truthValue then
                    Some truthValue
                else
                    None
            
            let answerString =
                match questionStore.Question.QuestionContent.Content with
                | ConditionPhrase "Ever smoker" content -> "Bool true"
                | ConditionPhrase "Pregnant state, incidental" content -> "Bool false"
                | ConditionPhrase "Essential (primary ) hypertension" content-> "Bool true"
                | ConditionPhrase "Woman after birth" content-> "Bool false"
                | ConditionPhrase "Lynch Syndrome" content-> "Bool true"
                | ConditionPhrase "Family history of diabetes mellitus" content-> "Bool true"
                | ConditionPhrase "Obesity, unspecified" content-> "Bool false"
                | ConditionPhrase "Interested and ready to make behavioral changes" content-> "Bool true"
                | ConditionPhrase "Nicotine dependence, unspecified, uncomplicated"content -> "Bool true"
                | "Please indicate your most recent value for systolic blood pressure readings." -> "Float 135.0"
                | ConditionPhrase "Elevated blood-presure reading, without diagnosis of hypertension" content-> "Bool false"
                | ConditionPhrase "Human immunodeficiency virus (HIV) disease" content -> "Bool true"
                | ConditionPhrase "Limitation of activities due to disability" content -> "Bool false"
                | ConditionPhrase "Liver disease, unspecified" content -> "Bool true"
                | ConditionPhrase "Adolescent" content -> "Bool false"
                | ConditionPhrase "sexually transmitted infections" content -> "Bool true"
                    
            let answer = {questionStore.Question.AnswerRecipient with Content = AnswerContent.FromString answerString}
            {questionStore with Question = {questionStore.Question with AnswerRecipient = answer} }
                
                
        let saveReadCompareUser (userState:User) =
            // Save User to Firestore
            let savedUser = userConnector.saveUser userState
            // Read User from Firestore
            let firestoreUserStateResult = userConnector.readUser userState.Id
            // Compare Users
            match firestoreUserStateResult with
            | Success firestoreUserState ->
                Assert.True((savedUser = firestoreUserState))
            | Failure f ->
                failwith "Could not read Firestore User"
        
        // Save Read Compare User
        saveReadCompareUser userState
        
        while userState.RoadmapStatus = Incomplete do
            // Get Next Question 
            let nextQuestionResponseResult = requestProcessor.NextSimpleQuestion userState
            match nextQuestionResponseResult with
            | Success nextQuestionResponse ->
                // Get Question Response
                match nextQuestionResponse.NextQuestionStore with
                | Some nextQuestionStore ->
                    
                    output.WriteLine (sprintf "Next Question \n \n %A \n" nextQuestionStore.Question)
                    
                    let questionResponse = respondToQuestion nextQuestionStore
                    let updatedUserResult = requestProcessor.PostAnsweredSimpleQuestion (nextQuestionResponse.UserState.Value, questionResponse)
                    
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