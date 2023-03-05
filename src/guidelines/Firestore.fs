namespace Guidelines

open System
open System.Collections.Generic
open System.Net.Http
open FSharp.Control
open FSharpPlus
open FSharpPlus.Data
open FlowTypes
open Google.Api.Gax
open Types
open Questions
open QuestionConverters
open UserConverters

open Logger

module Firestore =
    open Google.Cloud.Firestore
    
    // TODO: Treat all ERRORS in communication with Firestore!!
    // TODO: Add Logging while in Dev mode.
    type FirestoreConnector() =
        
        let logger = Logger.Logger("FirestoreConnector")
        
        static member private PROJECT_ID = "healthify-care-dev"
//        static member private PROJECT_ID = "healthify-production"
        static member private EMU_ENDPOINT_NAME = "FIRESTORE_EMULATOR_HOST"
        static member private EMU_ENDPOINT_VAL = "localhost:8080"
        
        static member private CLEAR_DB_URL =
            sprintf "http://%s/emulator/v1/projects/%s/databases/(default)/documents" FirestoreConnector.EMU_ENDPOINT_VAL FirestoreConnector.PROJECT_ID
        static member inline C_USERS = "users"
        
        static member private createEmulator() =
            Environment.SetEnvironmentVariable(FirestoreConnector.EMU_ENDPOINT_NAME, FirestoreConnector.EMU_ENDPOINT_VAL)
            let emuBuilder = FirestoreDbBuilder()
            emuBuilder.ProjectId <- FirestoreConnector.PROJECT_ID
            emuBuilder.EmulatorDetection <- EmulatorDetection.EmulatorOnly 
            emuBuilder.Build()
            
        member val private prod = FirestoreDb.Create(FirestoreConnector.PROJECT_ID)
        
        member val private emu = FirestoreConnector.createEmulator() 

        member val private db = FirestoreDb.Create(FirestoreConnector.PROJECT_ID) with get, set
        
        member this.getDB =
            this.db
            
        member this.useEmulator() =
            this.db <- this.emu
            logger.debug("useEmulator", [FirestoreConnector.EMU_ENDPOINT_VAL], "Using Emulator")
            this
        
        member this.useProduction() =
            this.db <- this.prod
            logger.debug("useProduction", [FirestoreConnector.EMU_ENDPOINT_VAL], "Using Production Environment")
            this
            
        member this.snapshotToDictionary (snapshot:DocumentSnapshot) =
            if snapshot.Exists then
                Success (snapshot.ToDictionary())
            else
                logger.error("snapshotToDictionary", [snapshot], "Snapshot does not exist.")
                Failure (sprintf "Snapshot %A does not exist." snapshot)
        
        member this.clearEmulator() =      
            let client = new HttpClient()
            client.DeleteAsync(FirestoreConnector.CLEAR_DB_URL)
            
    type QuestionsConnector(firestoreConnector: FirestoreConnector) =
        
        let logger = Logger.Logger("QuestionsConnector")
        
        static member private C_USER_QUESTIONS = "answeredQuestions"
        static member private GENERICS = "generics"
        static member private QUESTIONS = "questions"
        
        member private this.fc = firestoreConnector
        
        member private this.documentReference = this.fc.getDB.Collection(QuestionsConnector.GENERICS).Document(QuestionsConnector.QUESTIONS)
        
        member private this.questionConverter = SimpleQuestionConverter()
        
        member this.useEmulator() =
            this.fc.useEmulator() |> ignore
            this
        
        member this.useProduction() =
            this.fc.useProduction() |> ignore
            this 
    
        (* Saving to /root/generics/questions *)        
        member this.saveGenericQuestions (questionsList: SimpleQuestion list) =
            let questions =  questionsList |> Seq.map (fun q -> q.Id, q |> this.questionConverter.toFirestore) |> dict
   
            this.documentReference.SetAsync(questions, SetOptions.MergeAll)
            |> Async.AwaitTask |> Async.RunSynchronously
        
        (* Reading from /root/generics/questions *)        
        member this.readGenericQuestions =
            let questionsDocumentSnapshot = this.documentReference.GetSnapshotAsync()
                                            |> Async.AwaitTask |> Async.RunSynchronously
                                            
            let snapshotToDictionary (snapshot:DocumentSnapshot) =
                if snapshot.Exists then
                    Success (snapshot.ToDictionary())
                else
                    logger.error("readGenericQuestions", [snapshot], "Snapshot does not exist.")
                    Failure (sprintf "Snapshot %A does not exist." snapshot)

            let processFirestoreQuestion (q:KeyValuePair<string, Object>) =
                logger.debug("processFirestoreQuestion", [], "Processing Question")
                this.questionConverter.fromFirestore (q.Value :?> Dictionary<string, Object>)
            
            match snapshotToDictionary questionsDocumentSnapshot with
            | Success questions ->
                let convertedQuestions = questions |> Seq.toList |> List.map (fun q -> processFirestoreQuestion q)
                Success convertedQuestions
            | Failure f ->
                logger.error("readGenericQuestions", [f], "Failure")
                Failure f
                
        member private this.processQuestionDict questionDict=

            match questionDict with
            | Success question ->
                logger.debug("processQuestionDict()", [], "Before Conversion")
                let answeredQuestions = this.questionConverter.questionStoreFromFirestore question
                logger.debug("processQuestionDict()", [], "After Conversion")
                Some answeredQuestions
            | Failure f ->
                logger.error("processQuestionDict", [f], "Failure")
                None 
            
        (* Saving MANY to /root/users/userId/answeredQuestions *)                
        member this.saveUserQuestions (userId:string) (questionsList: QuestionStore list) =

            let questions = questionsList |> Seq.map (fun q -> q.QuestionId, q |> this.questionConverter.questionStoreToFirestore) |> Map.ofSeq
            
            let collectionReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(userId).Collection(QuestionsConnector.C_USER_QUESTIONS)
            
            // Currently commented synchronous because we do not use it and it takes a lot of time
            let setDocumentReference key value =
                collectionReference.Document(key).SetAsync(value, SetOptions.MergeAll)
//                |> Async.AwaitTask |> Async.RunSynchronously
            
            questions |> Map.map setDocumentReference
            
        (* Saving ONE to /root/users/userId/answeredQuestions *)        
        member this.saveUserQuestion (userId:string) (q: QuestionStore ) =
            
            let question = q |> this.questionConverter.questionStoreToFirestore
            
            let collectionReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(userId).Collection(QuestionsConnector.C_USER_QUESTIONS)
            let questionDocumentReference = collectionReference.Document(q.QuestionId)
            
            // Currently commented synchronous because we do not use it and it takes a lot of time
            questionDocumentReference.SetAsync(question, SetOptions.MergeAll)
//                |> Async.AwaitTask |> Async.RunSynchronously
            
        (* Reading ALL from /root/users/userId/answeredQuestions *)            
        member this.readUserQuestions userId =
            
            logger.debug("readUserQuestions()", [userId], "User Id")
            let collectionReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(userId).Collection(QuestionsConnector.C_USER_QUESTIONS)
            let collectionSnapshot = collectionReference.GetSnapshotAsync()
                                        |> Async.AwaitTask |> Async.RunSynchronously
                                        
            let questionsDict = collectionSnapshot.Documents |> List.ofSeq
                                |> List.map this.fc.snapshotToDictionary
            
            logger.debug("readUserQuestions()", [], "Question Dictionary")
            let questions = questionsDict |> List.map this.processQuestionDict
            
            logger.debug("readUserQuestions()", [], "Processed Questions")
            questions
        
        (* Reading ONE from /root/users/userId/answeredQuestions *)          
        member this.readUserQuestion userId questionId =
            
            logger.debug("readUserQuestion()", [userId, questionId], "User Id and Question Id")
            let collectionReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(userId).Collection(QuestionsConnector.C_USER_QUESTIONS)
            let questionDocumentReference = collectionReference.Document(questionId)
            
            let questionDocumentSnapshot = questionDocumentReference.GetSnapshotAsync()
                                        |> Async.AwaitTask |> Async.RunSynchronously
                                        
            let question = questionDocumentSnapshot |> this.fc.snapshotToDictionary  |> this.processQuestionDict
                            
            logger.debug("readUserQuestion()", [], "After processing snapshot")                                  
            question
            
        (* Deleting ALL from /root/users/userId/answeredQuestions *)     
        member this.deleteUserQuestions userId =
            logger.debug("deleteUserQuestions()", [userId], "User Id")
            let collectionReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(userId).Collection(QuestionsConnector.C_USER_QUESTIONS)
            let enumerator = collectionReference.ListDocumentsAsync().GetAsyncEnumerator()
            
            let mutable currentResult = true
            
            let deleteResults = Dictionary<string, WriteResult>()
            while currentResult do
                let nextDocument = enumerator.MoveNextAsync().Result 
                currentResult <- nextDocument
                if nextDocument then
                    let deleteResult = enumerator.Current.DeleteAsync() |> Async.AwaitTask |> Async.RunSynchronously
                    deleteResults.Add(enumerator.Current.Id, deleteResult)
            
            deleteResults |> Seq.map (|KeyValue|) |> Map.ofSeq
            
        (* Deleting ONE from /root/users/userId/answeredQuestions *)     
        member this.deleteUserQuestion userId questionId =
            logger.debug("deleteUserQuestions()", [userId, questionId], "User Id, questionId")
            let collectionReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(userId).Collection(QuestionsConnector.C_USER_QUESTIONS)
            let questionDocumentReference = collectionReference.Document(questionId)
            
            let deleteResult = questionDocumentReference.DeleteAsync()
                                        |> Async.AwaitTask |> Async.RunSynchronously
                                        
            deleteResult
                
    type UserConnector(firestoreConnector: FirestoreConnector) =
        
        let logger = Logger.Logger("UserConnector")
        member private this.fc = firestoreConnector
        member private this.userConverter = UserConverter()
        member private this.questionConnector = QuestionsConnector(this.fc)
        
        
        member this.useEmulator() =
            this.fc.useEmulator() |> ignore
            this
        
        member this.useProduction() =
            this.fc.useProduction() |> ignore
            this
            
        member private this.readUserData userDocumentSnapshot =
            match this.fc.snapshotToDictionary userDocumentSnapshot with
            | Success userData ->
                let convertedUser = userData |> this.userConverter.fromFirestore
                Success convertedUser
            | Failure f ->
                logger.error("readUserData", [f], "Failure")
                Failure f
        
        (* Save USER to /root/users/userId *)     
        member this.saveUser (user: User) =
            logger.debug("saveUser()", [user.Id], "userId")
            // TODO 1. Update LastSeedMod in ALL places
            let savedUser = {user with LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()}
            let convertedUser = this.userConverter.toFirestore savedUser
   
            let documentReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(user.Id)
            
            // You need to check if writes are a success - maybe with Transactions?
            let userDataWriteResult = documentReference.SetAsync(convertedUser, SetOptions.MergeAll)
                                    |> Async.AwaitTask |> Async.RunSynchronously
                                    
            let questionStoreWriteResult = this.questionConnector.saveUserQuestions user.Id user.QuestionsStore
            
            savedUser
        
        (* Read USER from /root/users/userId *)    
        member this.readUser userId =
            let documentReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(userId)
            let userDocumentSnapshot = documentReference.GetSnapshotAsync()
                                            |> Async.AwaitTask |> Async.RunSynchronously
                                            
            logger.debug("readUser()", [userId])
            
            let userData = this.readUserData userDocumentSnapshot
            
            logger.debug("readUser()", [userId], "Read User")        
            
            // Un-commenting this features so the tests can pass, although it is not used yet, I believe
            let userQuestionsOptions = this.questionConnector.readUserQuestions userId
            let userQuestions = userQuestionsOptions |> List.choose id
            
            logger.debug("readUser()", [userId], "Read Questions")
            
            match userData with
            | Success user -> 
                Success {user with QuestionsStore = userQuestions }
            | Failure f ->
                logger.error("readUser()", [userId], sprintf "Failure to readUser with Id: %s; Error Message: %A" userId f)
                Failure f
                
        (* Delete USER from /root/users/userId *)                
        member this.deleteUser userId =
            logger.debug("deleteUser()", [userId], "userId")
            // Deleting questionStore
            this.questionConnector.deleteUserQuestions userId |> ignore
            
            // Deleting userData
            let documentReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(userId)
            let deleteResult = documentReference.DeleteAsync()
                                            |> Async.AwaitTask |> Async.RunSynchronously
                                            
            deleteResult
            
    // TODO: To be refactored using functionality from UserConnector and QuestionConnector
    type BackupConnector(firestoreConnector: FirestoreConnector) =
        
        let logger = Logger.Logger("BackupConnector")
        
        static member inline C_STATE_BACKUP = "stateBackup"
        static member private C_USER_QUESTIONS_BACKUP = "questionsStoreBackup"
        
        member private this.fc = firestoreConnector
        member private this.userConverter = UserConverter()
        member private this.questionConverter = SimpleQuestionConverter()
        
        member this.useEmulator() =
            this.fc.useEmulator() |> ignore
            this
        
        member this.useProduction() =
            this.fc.useProduction() |> ignore
            this
        
        member private this.backupFromFirestore (backupDict:Dictionary<string, Object>) =
            logger.debug("backupFromFirestore()")
            
            let userState = this.userConverter.fromFirestore (backupDict.["UserState"] :?> Dictionary<string, Object>)
            let questionStore = this.questionConverter.questionStoreFromFirestore (backupDict.["QuestionStore"] :?> Dictionary<string, Object>)
            let dateAdded = backupDict.["DateAdded"] :?> int64
            
            Success {DateAdded = dateAdded; QuestionStore = questionStore; UserState = userState;}
        
        member private this.readBackupDict backupDocumentSnapshot =
            logger.debug("readBackupDict()")
            match this.fc.snapshotToDictionary backupDocumentSnapshot with
            | Success backupDict ->
                this.backupFromFirestore backupDict
            | Failure f ->
                logger.error("readBackupDict()", [f], "Failure")
                Failure f
                
        (* Saving ONE to /root/users/userId/stateBackup *)        
        member this.saveStateBackup (user: User) (questionStore: QuestionStore) (dateAdded: int64) =
            logger.debug("saveStateBackup()")
            // Saving User State First
            let convertedStateBackup = user |> this.userConverter.toFirestore
            let convertedQuestionStoreBackup = questionStore |> this.questionConverter.questionStoreToFirestore
            
            let collectionReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(user.Id).Collection(BackupConnector.C_STATE_BACKUP)
            let userStateBackupDocumentReference = collectionReference.Document(dateAdded.ToString())
            
            let convertedBackup = Dictionary<string, Object>()
            convertedBackup.Add("DateAdded", dateAdded)
            convertedBackup.Add("QuestionStore", convertedQuestionStoreBackup)
            convertedBackup.Add("UserState", convertedStateBackup)
   
            userStateBackupDocumentReference.SetAsync(convertedBackup, SetOptions.MergeAll)
                |> Async.AwaitTask |> Async.RunSynchronously |> ignore
                
            // Saving User Questions Store Second    
            let questionsBackup = user.QuestionsStore |> Seq.map (fun q -> q.QuestionId, q |> this.questionConverter.questionStoreToFirestore) |> Map.ofSeq
            
            let collectionReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS)
                                          .Document(user.Id).Collection(BackupConnector.C_STATE_BACKUP)
                                          .Document(dateAdded.ToString()).Collection(BackupConnector.C_USER_QUESTIONS_BACKUP)
            
            let setDocumentReference key value =
                collectionReference.Document(key).SetAsync(value, SetOptions.MergeAll)
                |> Async.AwaitTask |> Async.RunSynchronously
            
            questionsBackup |> Map.map setDocumentReference
            
        member private this.processQuestionDict questionDict =
            logger.debug("processQuestionDict()")
            match questionDict with
            | Success question ->
                let answeredQuestions = this.questionConverter.questionStoreFromFirestore question
                Some answeredQuestions
            | Failure f ->
                logger.error("processQuestionDict()", [f], "Failure")
                None                 

        (* Read ONE from /root/users/userId/stateBackup *)        
        member this.readStateBackup (userId:string) (dateAdded: int64) =
            logger.debug("readStateBackup()")
            
            // Get Questions Store First
            let questionsStoreCollectionReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS)
                                                        .Document(userId).Collection(BackupConnector.C_STATE_BACKUP)
                                                        .Document(dateAdded.ToString()).Collection(BackupConnector.C_USER_QUESTIONS_BACKUP)            
            
            let collectionSnapshot = questionsStoreCollectionReference.GetSnapshotAsync()
                                        |> Async.AwaitTask |> Async.RunSynchronously
                                        
            let questionsDict = collectionSnapshot.Documents |> List.ofSeq
                                |> List.map this.fc.snapshotToDictionary
                                
            let questions = questionsDict |> List.map this.processQuestionDict |> List.choose id
            
            // Get User State Second
            let collectionReference = this.fc.getDB.Collection(FirestoreConnector.C_USERS).Document(userId).Collection(BackupConnector.C_STATE_BACKUP)
            let documentReference = collectionReference.Document(dateAdded.ToString())
            let documentSnapshot = documentReference.GetSnapshotAsync()
                                            |> Async.AwaitTask |> Async.RunSynchronously
                                            
            let partialUserBackupResult = documentSnapshot |> this.readBackupDict
            
            match partialUserBackupResult with
            | Success partialUserBackup ->
                Success {DateAdded = partialUserBackup.DateAdded
                         QuestionStore = partialUserBackup.QuestionStore
                         UserState = {partialUserBackup.UserState with QuestionsStore = questions;}}
            | Failure f ->
                logger.error("readStateBackup()", [f], "Failure")
                Failure f          