namespace Guidelines

open System
open System.Collections.Generic
open FSharpPlus
open FSharpPlus.Data
open Guidelines.Types
open BasicTypes
open Logger

(* TO Converters: Convert from Types TO Firestore
FROM Converters: Convert FROM Firestore to Types *)

module BaseConverters =
    
    let K_UoM = "UoM"
    let K_Value = "Value"
    let K_BiometricMeasure = "BiometricMeasure"
    let K_BiometricType = "BiometricType"
    let K_LastMod = "LastMod"
    let K_Id = "Id"
    

    [<Interface>]
    type IFirestoreConverter<'T> =
        abstract member ToFirestore: 'T -> Dictionary<string, Object>
        abstract member FromFirestore: Dictionary<string, Object> -> 'T
        
    type BaseToConverter() =
        let logger = Logger.Logger("BaseToConverter()")
        
        member this.convertToBiometricMeasure (biometricMeasure:BiometricMeasure) =
            logger.debug("convertToBiometricMeasure()")
            let extractedBiometric = Dictionary<string, Object>()
            
            match biometricMeasure.UoM with
            | Some value -> extractedBiometric.Add(K_UoM, value)
            | None -> extractedBiometric.Add(K_UoM, None)
            
            extractedBiometric.Add(K_Value, biometricMeasure.Value |> float)
            
            extractedBiometric
            
         member this.convertToTimestamp lastSeedMod =
            let timestamp = Google.Cloud.Firestore.Timestamp.FromDateTimeOffset (DateTimeOffset.FromUnixTimeSeconds lastSeedMod)
            timestamp.ToProto()
            
        member this.convertToBiometrics (biometrics: BiometricStore list) =
            logger.debug("convertToBiometrics()")
            let convertToBiometric (biometric: BiometricStore) =
                let extractedBiometric = Dictionary<string, Object>( )
                extractedBiometric.Add(K_BiometricMeasure, this.convertToBiometricMeasure biometric.BiometricMeasure)
                extractedBiometric.Add(K_BiometricType, biometric.BiometricType.ToString())
                extractedBiometric.Add(K_LastMod, this.convertToTimestamp biometric.LastMod)
                
                extractedBiometric
                
            biometrics |> List.map convertToBiometric
            
    type BaseFromConverter() =
        
        let logger = Logger.Logger("BaseFromConverter()")
        member this.convertFromNumber (rawValue:Object) =
            logger.debug("convertFromNumber()")
            try
                match rawValue with
                | :? Double ->
                    Decimal (rawValue :?> double)
                | :? Int64 ->
                    Decimal (rawValue :?> int64)
                | _ ->
                    Decimal.MaxValue
            with
            | :? InvalidCastException as ex ->
                logger.error("convertFromNumber", [rawValue, ex], "rawValue, exception")
                failwith("Error in convertFromNumber in BaseFromConverter")
                
        member  this.convertFromBiometricMeasure (dict: Dictionary<string,Object>) =
            logger.debug("convertFromBiometricMeasure()")
            let value = this.convertFromNumber dict.[K_Value] 
            let uoM = 
                match dict.[K_UoM] with
                | null -> None
                | _ -> Some (dict.[K_UoM] :?> string)
                
            {Value = value; UoM = uoM}
            
        member  this.convertFromTimestamp (rawDate:Object) =
            logger.debug("convertFromTimestamp()")
            try   
                match rawDate with
                    | :? Int64 ->
                        rawDate :?> int64
                    | :? Google.Cloud.Firestore.Timestamp ->
                        (rawDate :?> Google.Cloud.Firestore.Timestamp).ToDateTimeOffset().ToUnixTimeSeconds()
                    | :? Google.Protobuf.WellKnownTypes.Timestamp ->
                        (rawDate :?> Google.Protobuf.WellKnownTypes.Timestamp).ToDateTimeOffset().ToUnixTimeSeconds()
                    | :? String  ->
                        (DateTimeOffset (DateTime.Parse(rawDate :?> string, System.Globalization.CultureInfo.InvariantCulture))).ToUnixTimeSeconds()
                    | _ ->
                        logger.error("convertFromTimestamp", [rawDate], "rawDate")
                        failwith("Error in convertFromTimestamp in BaseFromConverter")
             with 
             | :? FormatException as ex ->
                logger.error("convertFromTimestamp", [ex], "exception")
                failwith("Error in convertFromTimestamp in BaseFromConverter")
            
        member  this.convertFromBiometrics (biometrics: Object list) =
            logger.debug("convertFromBiometrics()")
            let extractBiometric (biometricObject : Object) =
                
                let biometricDict = biometricObject :?> Dictionary<string, Object>
                
                let biometricMeasure = this.convertFromBiometricMeasure (biometricDict.[K_BiometricMeasure] :?> Dictionary<string, Object>) 
                let biometricType = biometricDict.[K_BiometricType] :?> string
                let biometricLastMod = this.convertFromTimestamp biometricDict.[K_LastMod]
                
                let extractedBiometric =
                    {
                       BiometricType = BiometricType.FromString biometricType
                       BiometricMeasure = biometricMeasure
                       LastMod = biometricLastMod
                    }
  
                extractedBiometric
            
            biometrics |> List.map extractBiometric