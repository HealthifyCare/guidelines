namespace Guidelines

open System
open System.Collections.Generic
open FSharpPlus
open FSharpPlus.Data
open FlowTypes
open Questions
open FirestoreConverters


module Firestore =
    open Google.Cloud.Firestore

    type FirestoreConnector() =    
        let projectId = "healthify-care-dev"
        
        member this.db = FirestoreDb.Create(projectId)
    
    type QuestionsConnector() =
        inherit FirestoreConnector()
        
        let C_GENERICS = "generics"
        let D_QUESTIONS = "questions"
    
        member this.questionConverter = SimpleQuestionConverter()
        member this.documentReference = this.db.Collection(C_GENERICS).Document(D_QUESTIONS)
        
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