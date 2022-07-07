namespace Guidelines

open System
open System.Collections.Generic
open DBKeys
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
       
    type UserToConverter() =
        inherit BaseToConverter()
        
        let logger = Logger.Logger("UserToConverter")
        
        member this.convertToMedicalConditions (medicalConditions: MedicalConditionStore list ) =
            logger.debug("convertToMedicalConditions()", [], "medicalConditions")
            
            let convertToMedicalCondition (medicalCondition: MedicalConditionStore) =
                let convertedMedicalCondition = Dictionary<string, Object>( )
                convertedMedicalCondition.Add(K_LastMod, medicalCondition.LastMod)
                convertedMedicalCondition.Add(K_MedicalCondition, medicalCondition.MedicalCondition.ToString())
                
                convertedMedicalCondition
                
            medicalConditions |> List.map convertToMedicalCondition
                 
        member this.convertToRejectedMedicalConditions (medicalConditions: RejectedMedicalConditionStore list ) =
            logger.debug("convertToRejectedMedicalConditions()", [], "medicalConditions")
            
            let convertToRejectedMedicalCondition (medicalCondition: RejectedMedicalConditionStore) =
                let convertedMedicalCondition = Dictionary<string, Object>( )
                convertedMedicalCondition.Add(K_LastMod, medicalCondition.LastMod)
                convertedMedicalCondition.Add(K_RejectedMedicalCondition, medicalCondition.RejectedMedicalCondition.ToString())
                
                convertedMedicalCondition
                
            medicalConditions |> List.map convertToRejectedMedicalCondition
            
        member this.convertToScores (scores: ScoreStore list) =
            logger.debug("convertToScores()", [], "scores")
            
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
            logger.debug("convertFromMedicalConditions()", [], "medicalConditions")
            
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
            logger.debug("convertFromRejectedMedicalConditions()", [], "medicalConditions")
            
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
            logger.debug("convertFromScores()", [], "scores")
            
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
            logger.debug("toFirestore()")
            (this :> IFirestoreConverter<User>).ToFirestore simpleQuestion
            
        member this.fromFirestore (dictionary:Dictionary<string, Object>) =
            logger.debug("fromFirestore()")
            (this :> IFirestoreConverter<User>).FromFirestore dictionary
            
        member this.fromFirestore (dictionary: Result<Dictionary<string, Object>, string>) =
            logger.debug("fromFirestore()")
            
            match dictionary with
            | FlowTypes.Success dict -> 
                 (this :> IFirestoreConverter<User>).FromFirestore dict
            | FlowTypes.Failure f ->
                logger.error("fromFirestore()", [f], "Could not process user dictionary")
                failwith "fromFirestore - Could not process user dictionary."
                   
        interface IFirestoreConverter<User> with
            member this.ToFirestore user =
                logger.debug("IFirestoreConverter.ToFirestore()", [user.Id], "userId")
                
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
                convertedUser.Add(K_DateOfBirth, this.tc.convertToTimestamp (DateTimeOffset(user.DateOfBirth).ToUnixTimeSeconds()))
                convertedUser.Add(K_SexAtBirth, user.SexAtBirth.ToString())
                convertedUser.Add(K_Country, user.Country)
                convertedUser.Add(K_State, user.State)
                convertedUser.Add(K_EthnicBackground, user.EthnicBackground)
                convertedUser.Add(K_Education, user.Education)
                convertedUser.Add(K_Occupation, user.Occupation)
                convertedUser.Add(K_Nationality, user.Nationality)
                convertedUser.Add(K_SexualOrientation, user.SexualOrientation)
                convertedUser.Add(K_RelationshipStatus, user.RelationshipStatus)
                convertedUser.Add(K_Children, int64(user.Children))
                convertedUser.Add(K_Phone, int64(user.Phone))
                convertedUser.Add(K_Email, user.Email)
                convertedUser.Add(K_RegistrationCompleted, user.RegistrationCompleted)
                convertedUser.Add(K_Id, user.Id)
                
                convertedUser
                
            member this.FromFirestore (dict:Dictionary<string, Object>)  =
                logger.debug("IFirestoreConverter.FromFirestore()", [], "dict")
                
                try     
                    let dateOfBirthOffset = DateTimeOffset.FromUnixTimeSeconds (this.fc.convertFromTimestamp dict.[K_DateOfBirth])
                    let dateBirth = dateOfBirthOffset.DateTime
                    let weight = dict.[K_Weight] :?> Dictionary<string, Object>
                    let height = dict.[K_Height] :?> Dictionary<string, Object>
                    let medicalConditions = dict.[K_MedicalConditions] :?> ResizeArray<Object> |> Seq.toList
                    let rejectedMedicalConditions = dict.[K_RejectedMedicalConditions] :?> ResizeArray<Object> |> Seq.toList
                    let scores = dict.[K_Scores] :?> ResizeArray<Object> |> Seq.toList
                    let biometrics = dict.[K_Biometrics] :?> ResizeArray<Object> |> Seq.toList
                    
                    let id = dict.[K_Id] :?> string
                    let country = dict.[K_Country] :?> string;
                    let state = dict.[K_State] :?> string
                    let ethnicBackground = dict.[K_EthnicBackground] :?> string
                    let education = dict.[K_Education] :?> string
                    let occupation = dict.[K_Occupation] :?> string
                    let nationality = dict.[K_Nationality] :?> string
                    let sexualOrientation = dict.[K_SexualOrientation] :?> string
                    let relationshipStatus = dict.[K_RelationshipStatus] :?> string
                    let children = int (dict.[K_Children] :?> int64)
                    let phone = dict.[K_Phone] :?> int64
                    let email = dict.[K_Email] :?> string
                    let registrationCompleted = dict.[K_RegistrationCompleted] :?> bool
                    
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
                        DateOfBirth = dateBirth;
                        Country = country
                        State = state
                        SexAtBirth = sex
                        EthnicBackground = ethnicBackground
                        Education = education
                        Occupation = occupation
                        Nationality = nationality
                        SexualOrientation = sexualOrientation
                        RelationshipStatus = relationshipStatus
                        Children = children
                        Phone = phone
                        Email = email
                        RegistrationCompleted = registrationCompleted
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