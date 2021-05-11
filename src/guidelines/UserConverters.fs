namespace Guidelines

open System
open System.Collections.Generic
open FlowTypes
open Utils
open TypesUtils
open FSharpPlus
open FSharpPlus.Data
open Guidelines.Types
open BaseConverters

(* TO Converters: Convert from Types TO Firestore
FROM Converters: Convert FROM Firestore to Types *)

module UserConverters =    
                
    type UserToConverter() =
        inherit BaseToConverter()
        
        member this.convertToMedicalConditions (medicalConditions: MedicalConditionStore list ) =
            
            let convertToMedicalCondition (medicalCondition: MedicalConditionStore) =
                let convertedMedicalCondition = Dictionary<string, Object>( )
                convertedMedicalCondition.Add("LastMod", medicalCondition.LastMod)
                convertedMedicalCondition.Add("MedicalCondition", medicalCondition.MedicalCondition.ToString())
                
                convertedMedicalCondition
                
            medicalConditions |> List.map convertToMedicalCondition
                 
        member this.convertToRejectedMedicalConditions (medicalConditions: RejectedMedicalConditionStore list ) =
            
            let convertToRejectedMedicalCondition (medicalCondition: RejectedMedicalConditionStore) =
                let convertedMedicalCondition = Dictionary<string, Object>( )
                convertedMedicalCondition.Add("LastMod", medicalCondition.LastMod)
                convertedMedicalCondition.Add("RejectedMedicalCondition", medicalCondition.RejectedMedicalCondition.ToString())
                
                convertedMedicalCondition
                
            medicalConditions |> List.map convertToRejectedMedicalCondition
            
        member this.convertToScores (scores: ScoreStore list) =
            
            let convertToScore (score: ScoreStore ) =
                let convertedScore = Dictionary<string, Object>( )
                convertedScore.Add("LastMod", score.LastMod)
                convertedScore.Add("ScoreMeasure", score.ScoreMeasure |> float)
                convertedScore.Add("ScoreType", score.ScoreType.ToString())
                
                convertedScore
                
            scores |> List.map convertToScore
                
    type UserFromConverter() =
        inherit BaseFromConverter()
        
         member this.convertFromMedicalConditions (medicalConditions: Object list) =                    
            
            let extractMedicalCondition (medicalConditionObject : Object) =
                
                let medicalConditionDict = medicalConditionObject :?> Dictionary<string, Object>
                let medicalConditionDescription = MedicalCondition.FromString (medicalConditionDict.["MedicalCondition"] :?> string)
                let medicalConditionTimeStamp = this.convertFromTimestamp medicalConditionDict.["LastMod"]
                
                let extractedMedicalCondition =
                    {
                       LastMod = medicalConditionTimeStamp
                       MedicalCondition = medicalConditionDescription
                    }
  
                extractedMedicalCondition
            
            medicalConditions |> List.map extractMedicalCondition
            
        member this.convertFromRejectedMedicalConditions (medicalConditions: Object list) =                    
            
            let extractMedicalCondition (medicalConditionObject : Object) =
                
                let medicalConditionDict = medicalConditionObject :?> Dictionary<string, Object>
                let medicalConditionDescription = MedicalCondition.FromString (medicalConditionDict.["RejectedMedicalCondition"] :?> string)
                let medicalConditionTimeStamp = this.convertFromTimestamp medicalConditionDict.["LastMod"]
                
                let extractedMedicalCondition =
                    {
                       RejectedMedicalCondition = medicalConditionDescription
                       LastMod = medicalConditionTimeStamp
                    }
  
                extractedMedicalCondition
            
            medicalConditions |> List.map extractMedicalCondition
            
        member this.convertFromScores (scores: Object list) =                    
            
            let extractScore (scoreObject : Object) =
                
                let scoreDict = scoreObject :?> Dictionary<string, Object>
                let scoreMeasure = scoreDict.["ScoreMeasure"] :?> double
                let scoreType = scoreDict.["ScoreType"] :?> string
                let scoreLastMod = this.convertFromTimestamp scoreDict.["LastMod"]
                
                let extractedScore =
                    {
                       ScoreType = ScoreType.FromString scoreType
                       ScoreMeasure = Decimal scoreMeasure
                       LastMod = scoreLastMod
                    }
  
                extractedScore
            
            scores |> List.map extractScore
                
    type UserConverter() =
        
        member private this.fc = UserFromConverter()
        member private this.tc = UserToConverter()
        
        member this.toFirestore simpleQuestion =
            (this :> IFirestoreConverter<User>).ToFirestore simpleQuestion
            
        member this.fromFirestore (dictionary:Dictionary<string, Object>) =
            (this :> IFirestoreConverter<User>).FromFirestore dictionary
            
        member this.fromFirestore (dictionary: Result<Dictionary<string, Object>, string>) =            
            match dictionary with
            | FlowTypes.Success dict -> 
                 (this :> IFirestoreConverter<User>).FromFirestore dict
            | FlowTypes.Failure f -> failwith "fromFirestore - Could not process user dictionary."
                   
        interface IFirestoreConverter<User> with
            member this.ToFirestore user =
                
                let convertedUser = Dictionary<string, Object>( )
                convertedUser.Add("diLastProcessedGuidelineId", int64(user.LastProcessedGuidelineId))
                convertedUser.Add("diLastMod", this.tc.convertToTimestamp user.LastMod)
                convertedUser.Add("diRoadmapStatus", user.RoadmapStatus.ToString())
                convertedUser.Add("hiBiometrics", this.tc.convertToBiometrics user.Biometrics)
                convertedUser.Add("hiHeight", this.tc.convertToBiometricMeasure user.Height)
                convertedUser.Add("hiMedicalConditions", this.tc.convertToMedicalConditions user.MedicalConditions)
                convertedUser.Add("hiRejectedMedicalConditions", this.tc.convertToRejectedMedicalConditions user.RejectedMedicalConditions)
                convertedUser.Add("hiScores", this.tc.convertToScores user.Scores)
                convertedUser.Add("hiWeight", this.tc.convertToBiometricMeasure user.Weight)
                convertedUser.Add("piDateOfBirth", this.tc.convertToTimestamp (DateTimeOffset(user.DateBirth).ToUnixTimeSeconds()))
                convertedUser.Add("piSexAtBirth", user.Sex.ToString())
                convertedUser.Add("piCountry", user.Country)
                convertedUser.Add("uid", user.Id)
                convertedUser
                
            member this.FromFirestore (dict:Dictionary<string, Object>)  =
                
                printf "UserConverter From Firestore: User Id %A \n \n" dict.["uid"]
                
                try     
                    let dateOfBirthOffset = DateTimeOffset.FromUnixTimeSeconds (this.fc.convertFromTimestamp dict.["piDateOfBirth"])
                    let dateBirth = dateOfBirthOffset.DateTime
                    let weight = dict.["hiWeight"] :?> Dictionary<string, Object>
                    let height = dict.["hiHeight"] :?> Dictionary<string, Object>
                    let medicalConditions = dict.["hiMedicalConditions"] :?> ResizeArray<Object> |> Seq.toList
                    let rejectedMedicalConditions = dict.["hiRejectedMedicalConditions"] :?> ResizeArray<Object> |> Seq.toList
                    let scores = dict.["hiScores"] :?> ResizeArray<Object> |> Seq.toList
                    let biometrics = dict.["hiBiometrics"] :?> ResizeArray<Object> |> Seq.toList
                    
                    let id = dict.["uid"] :?> string;
                    let country = dict.["piCountry"] :?> string;
                    let sex = SexMeasure.FromString(dict.["piSexAtBirth"] :?> string);
                    let weight = this.fc.convertFromBiometricMeasure weight
                    let height = this.fc.convertFromBiometricMeasure height
                    let roadmapStatus = RoadmapStatus.FromString(dict.["diRoadmapStatus"] :?> string);
                    let lastProcessedGuidelineId = int (dict.["diLastProcessedGuidelineId"] :?> int64);
                    let lastMod = this.fc.convertFromTimestamp dict.["diLastMod"]
                    let age = getAge dateBirth;
                    let medicalConditions = this.fc.convertFromMedicalConditions medicalConditions;
                    let rejectedMedicalConditions = this.fc.convertFromRejectedMedicalConditions rejectedMedicalConditions;
                    let scores = this.fc.convertFromScores scores;
                    let biometrics = this.fc.convertFromBiometrics biometrics
                    
                    {
                        Id = id
                        DateBirth = dateBirth;
                        Country = country
                        Sex = sex
                        Weight = weight
                        Height = height
                        RoadmapStatus = roadmapStatus
                        LastProcessedGuidelineId = lastProcessedGuidelineId
                        QuestionsStore = []
                        LastMod = lastMod
                        Age = age
                        MedicalConditions = medicalConditions
                        RejectedMedicalConditions = rejectedMedicalConditions
                        Scores = scores
                        Biometrics = biometrics
                    }
                
                with
                | :? Exception as e ->
                        failwith (sprintf "Failed to decode User from Firestore: %A. \n \n Error: \n %A" dict e)                     