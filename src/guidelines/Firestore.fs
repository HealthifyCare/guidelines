namespace Guidelines

open System
open System.Collections.Generic
open FSharpPlus
open FSharpPlus.Data
open FlowTypes
open Types
open Questions
open QuestionConverters
open UserConverters


module Firestore =
    open Google.Cloud.Firestore

    type FirestoreConnector() =    
        static member private PROJECT_ID = "healthify-care-dev"
        
        static member inline C_USERS = "users"
        
        member this.db = FirestoreDb.Create(FirestoreConnector.PROJECT_ID)
        
        member this.snapshotToDictionary (snapshot:DocumentSnapshot) =
            if snapshot.Exists then
                Success (snapshot.ToDictionary())
            else
                Failure (sprintf "Snapshot %A does not exist." snapshot)
    
    type QuestionsConnector() =
        inherit FirestoreConnector()
    
        static member private C_USER_QUESTIONS = "answeredQuestions"
        static member private GENERICS = "generics"
        static member private QUESTIONS = "questions"
        
        member private this.documentReference = this.db.Collection(QuestionsConnector.GENERICS).Document(QuestionsConnector.QUESTIONS)
        
        member private this.questionConverter = SimpleQuestionConverter()
        
        member this.saveQuestionsStore (userId:string, questionsList: QuestionStore list) =

            let questions = questionsList |> Seq.map (fun q -> q.QuestionId, q |> this.questionConverter.questionStoreToFirestore) |> Map.ofSeq
            
            let collectionReference = this.db.Collection(FirestoreConnector.C_USERS).Document(userId).Collection(QuestionsConnector.C_USER_QUESTIONS)
            
            let setDocumentReference key value =
                collectionReference.Document(key).SetAsync(value, SetOptions.MergeAll)
                |> Async.AwaitTask |> Async.RunSynchronously
            
            questions |> Map.map setDocumentReference 
            
        member this.saveQuestions (questionsList: SimpleQuestion list) =
            let questions =  questionsList |> Seq.map (fun q -> q.Id, q |> this.questionConverter.toFirestore) |> dict
   
            this.documentReference.SetAsync(questions, SetOptions.MergeAll)
            |> Async.AwaitTask |> Async.RunSynchronously
        
        member this.readQuestions =
            let questionsDocumentSnapshot = this.documentReference.GetSnapshotAsync()
                                            |> Async.AwaitTask |> Async.RunSynchronously
                                            
            let snapshotToDictionary (snapshot:DocumentSnapshot) =
                if snapshot.Exists then
                    Success (snapshot.ToDictionary())
                else
                    Failure (sprintf "Snapshot %A does not exist." snapshot)

            let processFirestoreQuestion (q:KeyValuePair<string, Object>) =
                printfn "Processing Question --> %A \n" q.Value
                this.questionConverter.fromFirestore (q.Value :?> Dictionary<string, Object>)
            
            match snapshotToDictionary questionsDocumentSnapshot with
            | Success questions ->
                let convertedQuestions = questions |> Seq.toList |> List.map (fun q -> processFirestoreQuestion q)
                Success convertedQuestions
            | Failure f -> 
                printfn "Failure: %s" f
                Failure f
                
        member private this.processQuestionDict questionDict =

            match questionDict with
            | Success question ->
                printfn "Processing Question --> %A \n" question
                let answeredQuestions = this.questionConverter.questionStoreFromFirestore question
                Some answeredQuestions
            | Failure f -> 
                printfn "Failure: %s" f
                None 
            
        member this.readQuestionsStore userId =
            
            let collectionReference = this.db.Collection(FirestoreConnector.C_USERS).Document(userId).Collection(QuestionsConnector.C_USER_QUESTIONS)
            let collectionSnapshot = collectionReference.GetSnapshotAsync()
                                        |> Async.AwaitTask |> Async.RunSynchronously
                                        
            let questionsDict = collectionSnapshot.Documents |> List.ofSeq
                                |> List.map this.snapshotToDictionary
                                
            let questions = questionsDict |> List.map this.processQuestionDict
            questions 
         
    
    type UserConnector() =
        inherit FirestoreConnector()
        
        member private this.userConverter = UserConverter()
        member private this.questionConnector = QuestionsConnector()
        
        member this.saveUser (user: User) : User =
            
            let convertedUser = this.userConverter.toFirestore user
   
            let documentReference = this.db.Collection(FirestoreConnector.C_USERS).Document(user.Id)
            
            let userDataWriteResult = documentReference.SetAsync(convertedUser, SetOptions.MergeAll)
                                    |> Async.AwaitTask |> Async.RunSynchronously
                                    
            let questionStoreWriteResult = this.questionConnector.saveQuestionsStore (user.Id, user.QuestionsStore)
            
            // TODO 1. Update LastSeedMod in ALL places
            {user with LastSeedMod = userDataWriteResult.UpdateTime.ToDateTimeOffset().ToUnixTimeSeconds()}

        member private this.readUserData userDocumentSnapshot =
            match this.snapshotToDictionary userDocumentSnapshot with
            | Success userData ->
                let convertedUser = userData |> this.userConverter.fromFirestore
                Success convertedUser
            | Failure f -> 
                printfn "Failure: %s" f
                Failure f
            
        member this.readUser userId =
            let documentReference = this.db.Collection(FirestoreConnector.C_USERS).Document(userId)
            let userDocumentSnapshot = documentReference.GetSnapshotAsync()
                                            |> Async.AwaitTask |> Async.RunSynchronously
                                            
            let userData = this.readUserData userDocumentSnapshot
            
            printfn "%A" userData
            let userQuestionsOptions = this.questionConnector.readQuestionsStore userId
            let userQuestions = userQuestionsOptions |> List.choose id
            
            match userData with
            | Success d -> 
                Success {d with QuestionsStore = userQuestions }
            | Failure f ->
                printf "Failure to readUser with Id: %s; Error Message: %A" userId f 
                Failure f