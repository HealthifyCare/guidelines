module Tests.FirestoreIntegration

open System
open System.Collections.Generic
open Xunit
open Xunit.Abstractions

open Guidelines
open Questions
open QuestionGenerator
open TypesUtils
open Firestore
open Types
open FlowTypes
open BasicTypes
open UserDataExtender
// open Fixtures // uncomment when we will use FirestoreEmulatorFixture. 


(* 
These tests require a running Firestore emulator locally.
You need to install, configure and then start the emulator using 'firestore emulators:start' command, before running
the tests.
*)
 
[<Trait("Category", "FirestoreIntegrationTest")>]
type FirestoreIntegrationTests(output: ITestOutputHelper) =
    
    let wait seconds = 
        async {
            do! Async.Sleep(seconds * 1000)
        }
        
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
        
    let firestoreConnector = FirestoreConnector().useEmulator()
    let userConnector = UserConnector(firestoreConnector)
    let questionConnector = QuestionsConnector(firestoreConnector) 
    let backupConnector = BackupConnector(firestoreConnector)
            
    let createTestUser numberOfQuestions =
        let id = "rVYmRLJKWCo1wFYUc6oHL4L9gghz"
        // TODO Check why does it need UTC transform
        let dateOfBirth = DateTime.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime()
        let country = "Romania"
        let age = getAge dateOfBirth
        let sex = Male
        let weight = {Value = Decimal 82; UoM = Some "kg"}
        let height = {Value = Decimal 182; UoM = Some "cm"}
        let lastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        let roadmapStatus = Incomplete
        let lastProcessedGuidelineId = 0
        
        let medicalConditions = [{ MedicalCondition = ICD({Code = "Z80.3";
                                                           Description =  "Family history of malignant neoplasm of breast"});
                                                           LastMod = lastMod};
                                { MedicalCondition = MedicalCondition.Other "Family history of peritoneal cancer";
                                                           LastMod = lastMod};
                                { MedicalCondition = MedicalCondition.Other "Family history of  BRCA 1/2 gene mutations";
                                                           LastMod = lastMod}]
        let rejectedMedicalConditions = [{ RejectedMedicalCondition = ICD({Code = "I10";
                                                           Description = "Essential (primary) hypertension"});
                                                           LastMod = lastMod};
                                         { RejectedMedicalCondition = ICD ({ Code = "E78.5";
                                                                     Description = "Hyperlipidemia, unspecified"});
                                                                     LastMod = lastMod};
                                         { RejectedMedicalCondition = MedicalCondition.Other "E08-E13 Diabetes mellitus";
                                                           LastMod = lastMod};]
        
        let scores = [{ScoreType = BMI; ScoreMeasure = Decimal 100; LastMod = lastMod; };
                      {ScoreType = ScoreType.Other "Other"; ScoreMeasure = Decimal 120; LastMod = lastMod; }]
        
        let biometrics = [{BiometricType = SBP; BiometricMeasure = {Value = Decimal 120; UoM = Some "mmHg"}; LastMod = lastMod};
                          {BiometricType = DBP; BiometricMeasure = {Value = Decimal 70; UoM = Some "mmHg"}; LastMod = lastMod}
                          {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = Decimal 5; UoM = Some "mmol/L"}; LastMod = lastMod};
                          {BiometricType = Specified "SPECIFIED"; BiometricMeasure = {Value = Decimal 100; UoM = Some "SpecifiedUnit "}; LastMod = lastMod}]
        
        let user = {
            Id = id;
            DateOfBirth = dateOfBirth;
            Country = country;
            Age = age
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
            SexAtBirth = sex;
            Weight = weight;
            Height = height;
            LastMod = lastMod;
            RoadmapStatus = roadmapStatus;
            LastProcessedGuidelineId = lastProcessedGuidelineId;
            QuestionsStore = [];
            MedicalConditions = medicalConditions;
            RejectedMedicalConditions = rejectedMedicalConditions;
            Scores = scores;
            Biometrics = biometrics;
        }
        
        let questionStore = List<QuestionStore>()
        
        for i = 0 to numberOfQuestions - 1 do
            let nextQuestion = 
                match getNextQuestionStoreContext user i with
                | Some question -> question.NextQuestionStore
                | None -> failwith "No Question Retrieved!"
            questionStore.Add(nextQuestion)
        
        {user with QuestionsStore = List.sortBy (fun q -> q.QuestionId) (List.ofSeq questionStore) }
        
    let compareLastModError (actualLastMod:UTCTick) (expectedLastMod:UTCTick) =
        (*
        Short hack to support LastMod comparisons until we write custom comparison for User type, which could
        compare LastMod using a small, permissible error range as difference. Because these tests require reading
        and writing from Firestore - which could take seconds, and given that each modification changes the LastMod
        to current time, the initially created LastMod for expected User may be different from actual one.  
        *)
        
        Assert.InRange(actualLastMod, expectedLastMod - int64 1, expectedLastMod + int64 1)

    let compareUsers (actualUserRaw:Result<User,string>) (expectedUser:User) =
        match actualUserRaw with
        | Success actualUser ->
            writeActual actualUser
            writeExpected expectedUser
            
            // First check if LastMod difference is in error range
            (compareLastModError actualUser.LastMod, expectedUser.LastMod) |> ignore
            // Then updated LastMod to be the same for expectedUser, such that we can use Assert.Equal
            let expectedUser = {expectedUser with LastMod = actualUser.LastMod}
            
            Assert.Equal(expectedUser, actualUser)
        | Failure f ->
            Assert.Equal(false, true)
            
    let compareBackups (actualBackupRaw:Result<UserBackup,string>) (expectedBackup:UserBackup) =
        match actualBackupRaw with
        | Success actualBackup ->
            writeActual actualBackup
            writeExpected expectedBackup
            
            // First check if LastMod difference is in error range
            (compareLastModError actualBackup.UserState.LastMod, expectedBackup.UserState.LastMod) |> ignore
            // Then updated LastMod to be the same for expectedUser, such that we can use Assert.Equal
            let expectedBackup = {expectedBackup with UserState = {expectedBackup.UserState with LastMod = actualBackup.UserState.LastMod}}
            
            Assert.Equal(expectedBackup, actualBackup)
            
        | Failure f ->
            Assert.Equal(false, true)            
            
    let clearDB (userId: string option) =
        firestoreConnector.clearEmulator() |> ignore        
        
        match userId with
        | Some userId -> 
            userConnector.deleteUser userId |> ignore
            
    [<Fact>]
    let ``Integration Testing - Firestore.UserConnector: saveUser & readUser `` () =
        
        wait 2 |> ignore
        
        // Pre-Setup
        let expectedUser = createTestUser(1)
        clearDB(Some(expectedUser.Id))
        
        // Save & Read User
        let savedUser = userConnector.saveUser expectedUser
        let actualUserRaw = userConnector.readUser expectedUser.Id
        
        // Compare Users
        compareUsers actualUserRaw {expectedUser with LastMod = savedUser.LastMod}
        
        // Post-Setup
        clearDB(Some(expectedUser.Id))
    
    [<Fact>]        
    let ``Integration Testing - Firestore.QuestionConnector.saveUserQuestion - NEW `` () =
        
        wait 2 |> ignore
        
        // Pre-Setup
        let inputUser = createTestUser(1)
        clearDB(Some(inputUser.Id))
        
        // Save User, Generate New Question, Save New Question, Updated inputUser with New Question
        let savedUser = userConnector.saveUser inputUser
        
        let nextQuestion = 
            match getNextQuestionStoreContext inputUser 1 with
            | Some question -> question.NextQuestionStore
            | None -> failwith "No Question Retrieved!"
            
        questionConnector.saveUserQuestion inputUser.Id nextQuestion |> ignore
        
        let actualUserRaw = userConnector.readUser inputUser.Id 
        
        let expectedUser = {savedUser with QuestionsStore = List.sortBy (fun q -> q.QuestionId) [nextQuestion; inputUser.QuestionsStore.[0]]}
        
        // Compare Users
        compareUsers actualUserRaw expectedUser
        
        // Post-Setup
        clearDB(Some(inputUser.Id))
        
    [<Fact>]        
    let ``Integration Testing - Firestore.QuestionConnector.deleteUserQuestion `` () =
        
        resetConditionsBetweenTests()
        
        wait 2 |> ignore
        
        // Pre-Setup
        let inputUser = createTestUser(2)
        clearDB(Some(inputUser.Id))
        
        // Save User, Delete Question 2, Read New User, Updated inputUser QuestionStore
        userConnector.saveUser inputUser |> ignore
        
        questionConnector.deleteUserQuestion inputUser.Id inputUser.QuestionsStore.[1].QuestionId |> ignore
        
        let actualUserRaw = userConnector.readUser inputUser.Id 
        
        let expectedUser = {inputUser with QuestionsStore = List.sortBy (fun q -> q.QuestionId) [inputUser.QuestionsStore.[0]]}
        
        // Compare Users            
        compareUsers actualUserRaw expectedUser
        
        // Post-Setup
        clearDB(Some(inputUser.Id))
        
    [<Fact>]        
    let ``Integration Testing - Firestore.QuestionConnector.saveUserQuestion - UPDATE `` () =
        
        resetConditionsBetweenTests()
        
        wait 2 |> ignore
        
        // Pre-Setup
        let inputUser = createTestUser(1)
        clearDB(Some(inputUser.Id))
        
        // Save User, Updated Question, Save Updated Question, Read User, Updated inputUser QuestionStore
        let savedUser = userConnector.saveUser inputUser
        
        let currentQuestionStore = inputUser.QuestionsStore.[0]
        let currentQuestion = currentQuestionStore.Question
        let updatedQuestion = {currentQuestion with QuestionContent = {Content = "Updated Content"; Explanation = "Explanation"}}
        let updatedQuestionStore = {currentQuestionStore with Question = updatedQuestion; BiometricRules = [Age(GreaterThanOrEqual, Years(Decimal 30))]}
        
        questionConnector.saveUserQuestion inputUser.Id updatedQuestionStore |> ignore
        
        let actualUserRaw = userConnector.readUser inputUser.Id 
        
        let expectedUser = {inputUser with QuestionsStore = List.sortBy (fun q -> q.QuestionId) [updatedQuestionStore;]; LastMod = savedUser.LastMod}
        
        // Compare Users
        compareUsers actualUserRaw expectedUser
        
        // Post-Setup
        clearDB(Some(inputUser.Id))
        
    [<Fact>]        
    let ``Integration Testing - Firestore.QuestionConnector.readUserQuestion`` () =
        
        resetConditionsBetweenTests()
        
        wait 2 |> ignore
        
        // Pre-Setup
        let inputUser = createTestUser(1)
        clearDB(Some(inputUser.Id))
        
        // Save User, Read Question
        userConnector.saveUser inputUser |> ignore
        
        let actualQuestionRaw = questionConnector.readUserQuestion inputUser.Id inputUser.QuestionsStore.[0].QuestionId
        
        // Compare Questions
        match actualQuestionRaw with
        | Some q ->
            writeActual q
            writeExpected inputUser.QuestionsStore.[0]
            
            Assert.True((inputUser.QuestionsStore.[0] = q))
        | _ -> Assert.Equal(false, true)
        
        // Post-Setup
        clearDB(Some(inputUser.Id))

    [<Fact>]        
    let ``Integration Testing - Firestore.UserConnector: saveStateBackup & readStateBackup`` () =
        
        wait 2 |> ignore
        
        // Pre-Setup
        let inputUser = createTestUser(1)
        clearDB(Some(inputUser.Id))
        
        let dateAdded = DateTimeOffset.Now.ToUnixTimeSeconds()
        
        backupConnector.saveStateBackup inputUser inputUser.QuestionsStore.[0] dateAdded |> ignore
        
        let actualBackupRaw = backupConnector.readStateBackup inputUser.Id dateAdded
        
        let expectedBackup = {DateAdded = dateAdded; QuestionStore = inputUser.QuestionsStore.[0]; UserState = inputUser}
        
        // Compare Users
        compareBackups actualBackupRaw expectedBackup
        
        // Post-Setup
        clearDB(Some(inputUser.Id))
        
    (* TODO: We may use this interface in the future to run pre-test and post-test setups *) 
    // interface IClassFixture<FirestoreSetup.FirestoreEmulatorFixture>        