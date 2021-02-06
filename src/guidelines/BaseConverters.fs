namespace Guidelines

open System
open System.Collections.Generic
open FSharpPlus
open FSharpPlus.Data
open Guidelines.Types

(* TO Converters: Convert from Types TO Firestore
FROM Converters: Convert FROM Firestore to Types *)

module BaseConverters =    

    [<Interface>]
    type IFirestoreConverter<'T> =
        abstract member ToFirestore: 'T -> Dictionary<string, Object>
        abstract member FromFirestore: Dictionary<string, Object> -> 'T
        
    type BaseToConverter() =
        member this.convertToBiometricMeasure (biometricMeasure:BiometricMeasure) =
            let extractedBiometric = Dictionary<string, Object>()
            
            match biometricMeasure.UoM with
            | Some value -> extractedBiometric.Add("UoM", value)
            | None -> extractedBiometric.Add("UoM", None)
            
            extractedBiometric.Add("Value", biometricMeasure.Value |> float)
            
            extractedBiometric
            
         member this.convertToTimestamp lastSeedMod =
            let timestamp = Google.Cloud.Firestore.Timestamp.FromDateTimeOffset (DateTimeOffset.FromUnixTimeSeconds lastSeedMod)
            timestamp.ToProto()
            
        member this.convertToBiometrics (biometrics: BiometricStore list) =
            let convertToBiometric (biometric: BiometricStore) =
                let extractedBiometric = Dictionary<string, Object>( )
                extractedBiometric.Add("BiometricMeasure", this.convertToBiometricMeasure biometric.BiometricMeasure)
                extractedBiometric.Add("BiometricType", biometric.BiometricType.ToString())
                extractedBiometric.Add("LastMod", this.convertToTimestamp biometric.LastMod)
                
                extractedBiometric
                
            biometrics |> List.map convertToBiometric
            
    type BaseFromConverter() =
        member this.convertFromNumber (rawValue:Object) =
            try
                match rawValue with
                | :? System.Double ->
                    Decimal (rawValue :?> double)
                | :? System.Int64 ->
                    Decimal (rawValue :?> int64)
                | _ ->
                    Decimal.MaxValue
            with
            | :? System.InvalidCastException as ex ->
                printfn "Exception! %s " (ex.Message);
                Decimal (-infinity)
                
        member  this.convertFromBiometricMeasure (dict: Dictionary<string,Object>) =
            let value = this.convertFromNumber dict.["Value"] 
            let pual = 
                match dict.["UoM"] with
                | null -> None
                | _ -> Some (dict.["UoM"] :?> string)

                
            {Value = value; UoM = pual}
            
        member  this.convertFromTimestamp (rawDate:Object) =
            try   
                match rawDate with
                    | :? System.Int64 ->
                        rawDate :?> int64
                    | :? Google.Cloud.Firestore.Timestamp ->
                        (rawDate :?> Google.Cloud.Firestore.Timestamp).ToDateTimeOffset().ToUnixTimeSeconds()
                    | :? Google.Protobuf.WellKnownTypes.Timestamp ->
                        (rawDate :?> Google.Protobuf.WellKnownTypes.Timestamp).ToDateTimeOffset().ToUnixTimeSeconds()
                    | :? System.String  ->
                        (DateTimeOffset (DateTime.Parse(rawDate :?> string, System.Globalization.CultureInfo.InvariantCulture))).ToUnixTimeSeconds()
                    | _ ->
                        printf "convertFromTimestamp() - Error converting %A to timestamp." rawDate
                        DateTimeOffset.MinValue.ToUnixTimeSeconds()
             with 
             | :? System.FormatException as ex ->
                printfn "Format Exception for convertFromTimestamp: %s " (ex.Message)
                DateTimeOffset.MinValue.ToUnixTimeSeconds()
            
        member  this.convertFromBiometrics (biometrics: Object list) =
            
            let extractBiometric (biometricObject : Object) =
                
                let biometricDict = biometricObject :?> Dictionary<string, Object>
                
                let biometricMeasure = this.convertFromBiometricMeasure (biometricDict.["BiometricMeasure"] :?> Dictionary<string, Object>) 
                let biometricType = biometricDict.["BiometricType"] :?> string
                let biometricLastMod = this.convertFromTimestamp biometricDict.["LastMod"]
                
                let extractedBiometric =
                    {
                       BiometricType = BiometricType.FromString biometricType
                       BiometricMeasure = biometricMeasure
                       LastMod = biometricLastMod
                    }
  
                extractedBiometric
            
            biometrics |> List.map extractBiometric