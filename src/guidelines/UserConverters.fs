namespace Guidelines

open System
open System.Collections.Generic
open FlowTypes
open Logger
open TypesUtils
open FSharpPlus
open FSharpPlus.Data
open Guidelines.Types
open BaseConverters

(* TO Converters: Convert from Types TO Firestore
FROM Converters: Convert FROM Firestore to Types *)

module UserConverters =
    
    let K_MedicalCondition = "MedicalCondition"
    let K_RejectedMedicalCondition = "RejectedMedicalCondition"
    let K_ScoreMeasure = "ScoreMeasure"
    let K_ScoreType = "ScoreType"
    let K_LastProcessedGuidelineId = "LastProcessedGuidelineId"
    let K_RoadmapStatus = "RoadmapStatus"
    let K_Biometrics = "Biometrics"
    let K_Height = "Height"
    let K_Weight = "Weight"
    let K_MedicalConditions = "MedicalConditions"
    let K_RejectedMedicalConditions = "RejectedMedicalConditions"
    let K_Scores = "Scores"
    let K_DateOfBirth = "DateOfBirth"
    let K_SexAtBirth = "SexAtBirth"
    let K_Country = "Country"
    
                
    type UserToConverter() =
        inherit BaseToConverter()
        
        let logger = Logger.Logger("UserToConverter")
        
        member this.convertToMedicalConditions (medicalConditions: MedicalConditionStore list ) =
            logger.debug("convertToMedicalConditions()", [medicalConditions], "medicalConditions")
            
            let convertToMedicalCondition (medicalCondition: MedicalConditionStore) =
                let convertedMedicalCondition = Dictionary<string, Object>( )
                convertedMedicalCondition.Add(K_LastMod, medicalCondition.LastMod)
                convertedMedicalCondition.Add(K_MedicalCondition, medicalCondition.MedicalCondition.ToString())
                
                convertedMedicalCondition
                
            medicalConditions |> List.map convertToMedicalCondition
                 
        member this.convertToRejectedMedicalConditions (medicalConditions: RejectedMedicalConditionStore list ) =
            logger.debug("convertToRejectedMedicalConditions()", [medicalConditions], "medicalConditions")
            
            let convertToRejectedMedicalCondition (medicalCondition: RejectedMedicalConditionStore) =
                let convertedMedicalCondition = Dictionary<string, Object>( )
                convertedMedicalCondition.Add(K_LastMod, medicalCondition.LastMod)
                convertedMedicalCondition.Add(K_RejectedMedicalCondition, medicalCondition.RejectedMedicalCondition.ToString())
                
                convertedMedicalCondition
                
            medicalConditions |> List.map convertToRejectedMedicalCondition
            
        member this.convertToScores (scores: ScoreStore list) =
            logger.debug("convertToScores()", [scores], "scores")
            
            let convertToScore (score: ScoreStore ) =
                let convertedScore = Dictionary<string, Object>( )
                convertedScore.Add(K_LastMod, score.LastMod)
                convertedScore.Add(K_ScoreMeasure, score.ScoreMeasure |> float)
                convertedScore.Add(K_ScoreType, score.ScoreType.ToString())
                
                convertedScore
                
            scores |> List.map convertToScore
                
    type UserFromConverter() =
        inherit BaseFromConverter()
        
        let logger = Logger.Logger("UserFromConverter")
        
        member this.convertFromMedicalConditions (medicalConditions: Object list) =                    
            logger.debug("convertFromMedicalConditions()", [medicalConditions], "medicalConditions")
            
            let extractMedicalCondition (medicalConditionObject : Object) =
                
                let medicalConditionDict = medicalConditionObject :?> Dictionary<string, Object>
                let medicalConditionDescription = MedicalCondition.FromString (medicalConditionDict.[K_MedicalCondition] :?> string)
                let medicalConditionTimeStamp = this.convertFromTimestamp medicalConditionDict.[K_LastMod]
                
                let extractedMedicalCondition =
                    {
                       LastMod = medicalConditionTimeStamp
                       MedicalCondition = medicalConditionDescription
                    }

                extractedMedicalCondition
            
            medicalConditions |> List.map extractMedicalCondition
            
        member this.convertFromRejectedMedicalConditions (medicalConditions: Object list) =
            logger.debug("convertFromRejectedMedicalConditions()", [medicalConditions], "medicalConditions")
            
            let extractMedicalCondition (medicalConditionObject : Object) =
                
                let medicalConditionDict = medicalConditionObject :?> Dictionary<string, Object>
                let medicalConditionDescription = MedicalCondition.FromString (medicalConditionDict.[K_RejectedMedicalCondition] :?> string)
                let medicalConditionTimeStamp = this.convertFromTimestamp medicalConditionDict.[K_LastMod]
                
                let extractedMedicalCondition =
                    {
                       RejectedMedicalCondition = medicalConditionDescription
                       LastMod = medicalConditionTimeStamp
                    }
  
                extractedMedicalCondition
            
            medicalConditions |> List.map extractMedicalCondition
            
        member this.convertFromScores (scores: Object list) =
            logger.debug("convertFromScores()", [scores], "scores")
            
            let extractScore (scoreObject : Object) =
                
                let scoreDict = scoreObject :?> Dictionary<string, Object>
                let scoreMeasure = scoreDict.[K_ScoreMeasure] :?> double
                let scoreType = scoreDict.[K_ScoreType] :?> string
                let scoreLastMod = this.convertFromTimestamp scoreDict.[K_LastMod]
                
                let extractedScore =
                    {
                       ScoreType = ScoreType.FromString scoreType
                       ScoreMeasure = Decimal scoreMeasure
                       LastMod = scoreLastMod
                    }
  
                extractedScore
            
            scores |> List.map extractScore
                
    type UserConverter() =
        
        let logger = Logger.Logger("UserConverter")
        
        member private this.fc = UserFromConverter()
        member private this.tc = UserToConverter()
        
        member this.toFirestore simpleQuestion =
            logger.debug("toFirestore()", [simpleQuestion], "simpleQuestion")
            (this :> IFirestoreConverter<User>).ToFirestore simpleQuestion
            
        member this.fromFirestore (dictionary:Dictionary<string, Object>) =
            logger.debug("fromFirestore()", [dictionary], "dictionary")
            (this :> IFirestoreConverter<User>).FromFirestore dictionary
            
        member this.fromFirestore (dictionary: Result<Dictionary<string, Object>, string>) =
            logger.debug("fromFirestore()", [dictionary], "resultWithDictionary")
            
            match dictionary with
            | FlowTypes.Success dict -> 
                 (this :> IFirestoreConverter<User>).FromFirestore dict
            | FlowTypes.Failure f ->
                logger.error("fromFirestore()", [f], "Could not process user dictionary:")
                failwith "fromFirestore - Could not process user dictionary."
                   
        interface IFirestoreConverter<User> with
            member this.ToFirestore user =
                logger.debug("IFirestoreConverter.ToFirestore()", [user], "user")
                
                let convertedUser = Dictionary<string, Object>( )
                convertedUser.Add(K_LastProcessedGuidelineId, int64(user.LastProcessedGuidelineId))
                convertedUser.Add(K_LastMod, this.tc.convertToTimestamp user.LastMod)
                convertedUser.Add(K_RoadmapStatus, user.RoadmapStatus.ToString())
                convertedUser.Add(K_Biometrics, this.tc.convertToBiometrics user.Biometrics)
                convertedUser.Add(K_Height, this.tc.convertToBiometricMeasure user.Height)
                convertedUser.Add(K_MedicalConditions, this.tc.convertToMedicalConditions user.MedicalConditions)
                convertedUser.Add(K_RejectedMedicalConditions, this.tc.convertToRejectedMedicalConditions user.RejectedMedicalConditions)
                convertedUser.Add(K_Scores, this.tc.convertToScores user.Scores)
                convertedUser.Add(K_Weight, this.tc.convertToBiometricMeasure user.Weight)
                convertedUser.Add(K_DateOfBirth, this.tc.convertToTimestamp (DateTimeOffset(user.DateBirth).ToUnixTimeSeconds()))
                convertedUser.Add(K_SexAtBirth, user.Sex.ToString())
                convertedUser.Add(K_Country, user.Country)
                convertedUser.Add(K_Id, user.Id)
                
                convertedUser
                
            member this.FromFirestore (dict:Dictionary<string, Object>)  =
                logger.debug("IFirestoreConverter.FromFirestore()", [dict], "dict")
                
                try     
                    let dateOfBirthOffset = DateTimeOffset.FromUnixTimeSeconds (this.fc.convertFromTimestamp dict.[K_DateOfBirth])
                    let dateBirth = dateOfBirthOffset.DateTime
                    let weight = dict.[K_Weight] :?> Dictionary<string, Object>
                    let height = dict.[K_Height] :?> Dictionary<string, Object>
                    let medicalConditions = dict.[K_MedicalConditions] :?> ResizeArray<Object> |> Seq.toList
                    let rejectedMedicalConditions = dict.[K_RejectedMedicalConditions] :?> ResizeArray<Object> |> Seq.toList
                    let scores = dict.[K_Scores] :?> ResizeArray<Object> |> Seq.toList
                    let biometrics = dict.[K_Biometrics] :?> ResizeArray<Object> |> Seq.toList
                    
                    let id = dict.[K_Id] :?> string;
                    let country = dict.[K_Country] :?> string;
                    let sex = SexMeasure.FromString(dict.[K_SexAtBirth] :?> string);
                    let weight = this.fc.convertFromBiometricMeasure weight
                    let height = this.fc.convertFromBiometricMeasure height
                    let roadmapStatus = RoadmapStatus.FromString(dict.[K_RoadmapStatus] :?> string);
                    let lastProcessedGuidelineId = int (dict.[K_LastProcessedGuidelineId] :?> int64);
                    let lastMod = this.fc.convertFromTimestamp dict.[K_LastMod]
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
                        logger.error("IFirestoreConverter.FromFirestore()", [dict, e], "Failed to decode User from Firestore")
                        failwith (sprintf "Failed to decode User from Firestore: %A. \n \n Error: \n %A" dict e)                     