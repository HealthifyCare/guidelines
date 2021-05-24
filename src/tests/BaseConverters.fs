module Tests.BaseConverters

open System
open System.Collections.Generic
open Microsoft.FSharp.Collections
open FSharpPlus
open FSharpPlus.Data
open Guidelines.Types
open Xunit
open Xunit.Abstractions

open Guidelines
open BaseConverters

[<Trait("Category", "UnitTest")>]
type BaseToConverterTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let dictToMap dict =
        dict |> Seq.map (|KeyValue|) |> Map.ofSeq
    
    let baseToConverter = BaseToConverter()
    
    [<Fact>]
    let ``Testing - BaseToConverter.convertToBiometricMeasure`` () =
        
        let firstInputBiometricMeasure: BiometricMeasure = {Value = Decimal(5.0); UoM = Some "kg"}
        let secondInputBiometricMeasure: BiometricMeasure = {Value = Decimal(127); UoM = None}
        
        let firstExpectedOutput = Dictionary<string, Object>( )
        firstExpectedOutput.Add(K_UoM, "kg")
        firstExpectedOutput.Add(K_Value, 5.0)
        
        let firstExpectedMap = firstExpectedOutput |> dictToMap
        
        let secondExpectedOutput = Dictionary<string, Object>( )
        secondExpectedOutput.Add(K_UoM, None)
        secondExpectedOutput.Add(K_Value, 127.0)
        
        let secondExpectedMap = secondExpectedOutput |> dictToMap
        
        let firstActualOutput = baseToConverter.convertToBiometricMeasure firstInputBiometricMeasure
        let secondActualOutput = baseToConverter.convertToBiometricMeasure secondInputBiometricMeasure
        
        let firstActualMap = firstActualOutput |> dictToMap
        let secondActualMap = secondActualOutput |> dictToMap
        
        writeExpected firstExpectedOutput
        writeActual firstActualOutput
        
        writeExpected secondExpectedOutput
        writeActual secondActualOutput
        
        Assert.Equal(firstExpectedMap, firstActualMap, MapComparator())
        Assert.Equal(secondExpectedMap, secondActualMap, MapComparator())
        
    [<Fact>]
    let ``Testing - BaseToConverter.convertToTimestamp`` () =
        
        let dateTime = DateTime.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime()
        
        let inputTimestamp = DateTimeOffset(dateTime).ToUnixTimeSeconds()
        let expectedTimestamp = Google.Cloud.Firestore.Timestamp.FromDateTime(dateTime)
        
        let actualTimestamp = baseToConverter.convertToTimestamp inputTimestamp
        
        Assert.True((expectedTimestamp.ToProto() = actualTimestamp))
             
    [<Fact>]
    let ``Testing - BaseToConverter.convertToBiometrics`` () =
        
        let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        
        let inputBiometrics =
                  [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = Decimal 120; UoM = Some "mmHg"}; LastMod = lastSeedMod};
                  {BiometricType = BiometricType.DBP; BiometricMeasure = {Value = Decimal 70; UoM = Some "mmHg"}; LastMod = lastSeedMod};
                  {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = Decimal 5; UoM = Some "mmol/L"}; LastMod = lastSeedMod};
                  {BiometricType = BiometricType.Specified "SPECIFIED"; BiometricMeasure = {Value = Decimal 100; UoM = Some "SpecifiedUnit"}; LastMod = lastSeedMod}]
        
        let firstExpectedBiometric = Dictionary<string, Object>( )
        firstExpectedBiometric.Add(K_BiometricMeasure, baseToConverter.convertToBiometricMeasure inputBiometrics.[0].BiometricMeasure)
        firstExpectedBiometric.Add(K_BiometricType, "SBP")
        firstExpectedBiometric.Add(K_LastMod, baseToConverter.convertToTimestamp inputBiometrics.[0].LastMod)
        
        let secondExpectedBiometric = Dictionary<string, Object>( )
        secondExpectedBiometric.Add(K_BiometricMeasure, baseToConverter.convertToBiometricMeasure inputBiometrics.[1].BiometricMeasure)
        secondExpectedBiometric.Add(K_BiometricType, "DBP")
        secondExpectedBiometric.Add(K_LastMod, baseToConverter.convertToTimestamp inputBiometrics.[1].LastMod)
        
        let thirdExpectedBiometric = Dictionary<string, Object>( )
        thirdExpectedBiometric.Add(K_BiometricMeasure, baseToConverter.convertToBiometricMeasure inputBiometrics.[2].BiometricMeasure)
        thirdExpectedBiometric.Add(K_BiometricType, "GLYCEMIA")
        thirdExpectedBiometric.Add(K_LastMod, baseToConverter.convertToTimestamp inputBiometrics.[2].LastMod)
        
        let fourthExpectedBiometric = Dictionary<string, Object>( )
        fourthExpectedBiometric.Add(K_BiometricMeasure, baseToConverter.convertToBiometricMeasure inputBiometrics.[3].BiometricMeasure)
        fourthExpectedBiometric.Add(K_BiometricType, "SPECIFIED")
        fourthExpectedBiometric.Add(K_LastMod, baseToConverter.convertToTimestamp inputBiometrics.[3].LastMod)
        
        let convertToMap (biometricDict:Dictionary<string, Object>) =
            
            let newBiometricDict = Dictionary<string, Object>()
            newBiometricDict.Add(K_BiometricMeasure, (biometricDict.[K_BiometricMeasure] :?> Dictionary<string, Object>) |> dictToMap)
            newBiometricDict.Add(K_BiometricType, biometricDict.[K_BiometricType])
            newBiometricDict.Add(K_LastMod, biometricDict.[K_LastMod])
            
            dictToMap newBiometricDict
            
        let firstExpectedMap = firstExpectedBiometric |> convertToMap
        let secondExpectedMap = secondExpectedBiometric |> convertToMap
        let thirdExpectedMap = thirdExpectedBiometric |> convertToMap
        let fourthExpectedMap = fourthExpectedBiometric |> convertToMap
            
        let actualOutput = baseToConverter.convertToBiometrics inputBiometrics
        let actualOutputMaps = actualOutput |> List.map convertToMap 
        
        writeExpected firstExpectedMap
        writeActual actualOutputMaps.[0]
        
        writeExpected secondExpectedMap
        writeActual actualOutputMaps.[1]
        
        writeExpected thirdExpectedMap
        writeActual actualOutputMaps.[2]
        
        writeExpected fourthExpectedMap
        writeActual actualOutputMaps.[3]
        
        Assert.Equal(firstExpectedMap, actualOutputMaps.[0], MapComparator())
        Assert.Equal(secondExpectedMap, actualOutputMaps.[1], MapComparator())
        Assert.Equal(thirdExpectedMap, actualOutputMaps.[2], MapComparator())
        Assert.Equal(fourthExpectedMap, actualOutputMaps.[3], MapComparator())
        
[<Trait("Category", "UnitTest")>]
type BaseFromConverterTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let baseFromConverter = BaseFromConverter()
    
    [<Fact>]
    let ``Testing - BaseFromConverter.convertFromNumber`` () =
        
        let doubleInput = (37M |> double) :> Object
        let int64Input = (37L |> int64) :> Object
        let stringInput = "37" :> Object
       
        let doubleExpected = 37M
        let int64Expected = 37M
        let stringExpected = Decimal.MaxValue
        
        let doubleActual = baseFromConverter.convertFromNumber doubleInput
        let int64Actual = baseFromConverter.convertFromNumber int64Input
        let stringActual = baseFromConverter.convertFromNumber stringInput
        
        writeActual doubleActual
        writeExpected doubleExpected
        
        writeActual int64Actual
        writeExpected int64Expected
        
        writeActual stringActual
        writeExpected stringExpected
        
        Assert.Equal(doubleExpected, doubleActual)
        Assert.Equal(int64Expected, int64Actual)
        Assert.Equal(stringExpected, stringActual)
    
    [<Fact>]
    let ``Testing - BaseFromConverter.convertFromBiometricMeasure`` () =
        
        let firstInput = Dictionary<string, Object>( )
        firstInput.Add(K_UoM, "kg")
        firstInput.Add(K_Value, 5.0)
        
        let secondInput = Dictionary<string, Object>( )
        secondInput.Add(K_UoM, None)
        secondInput.Add(K_Value, 127.0)
        
        let firstExpected: BiometricMeasure = {Value = Decimal(5.0); UoM = Some "kg"}
        let secondExpected: BiometricMeasure = {Value = Decimal(127); UoM = None}
        
        let firstActual = baseFromConverter.convertFromBiometricMeasure firstInput
        let secondActual = baseFromConverter.convertFromBiometricMeasure secondInput
        
        writeActual firstActual
        writeExpected firstExpected
        
        writeActual secondActual
        writeExpected secondExpected
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        
    [<Fact>]
    let ``Testing - BaseFromConverter.convertFromTimestamp`` () =
        
        let timestamp = DateTimeOffset.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime()

        let timestampInput = timestamp.ToUnixTimeSeconds() :> Object
        let googleTimestampInput = (Google.Cloud.Firestore.Timestamp.FromDateTimeOffset timestamp) :> Object
        let googleProtobufTimestampInput = (Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset timestamp) :> Object
        let stringInput = "04/22/1990" :> Object
        let errorInput = None :> Object

        let expectedTimestamp = timestamp.ToUnixTimeSeconds()
        let expectedErrorTimestamp = DateTimeOffset.MinValue.ToUnixTimeSeconds()
        
        let actualTimestamp = baseFromConverter.convertFromTimestamp timestampInput
        let actualGoogleTimestamp = baseFromConverter.convertFromTimestamp googleTimestampInput
        let actualGoogleProtobufTimestamp = baseFromConverter.convertFromTimestamp googleProtobufTimestampInput
        let actualStringTimestamp = baseFromConverter.convertFromTimestamp stringInput
        let actualErrorTimestamp = baseFromConverter.convertFromTimestamp errorInput
        
        

        Assert.Equal(expectedTimestamp, actualTimestamp)
        Assert.Equal(expectedTimestamp, actualGoogleTimestamp)
        Assert.Equal(expectedTimestamp, actualGoogleProtobufTimestamp)
        Assert.Equal(expectedTimestamp, actualStringTimestamp)
        Assert.Equal(expectedErrorTimestamp, actualErrorTimestamp)
       
    [<Fact>]
    let ``Testing - BaseFromConverter.convertFromBiometrics`` () =
        
        let baseToConverter = BaseToConverter()
        
        let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        
        let expectedOutputBiometrics =
                  [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = Decimal 120; UoM = Some "mmHg"}; LastMod = lastSeedMod};
                  {BiometricType = BiometricType.DBP; BiometricMeasure = {Value = Decimal 70; UoM = Some "mmHg"}; LastMod = lastSeedMod};
                  {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = Decimal 5; UoM = Some "mmol/L"}; LastMod = lastSeedMod};
                  {BiometricType = BiometricType.Specified "Specified"; BiometricMeasure = {Value = Decimal 100; UoM = Some "SpecifiedUnit"}; LastMod = lastSeedMod}]
        
        let firstInput = Dictionary<string, Object>( )
        firstInput.Add(K_BiometricMeasure, baseToConverter.convertToBiometricMeasure expectedOutputBiometrics.[0].BiometricMeasure)
        firstInput.Add(K_BiometricType, "SBP")
        firstInput.Add(K_LastMod, baseToConverter.convertToTimestamp expectedOutputBiometrics.[0].LastMod)
        
        let secondInput = Dictionary<string, Object>( )
        secondInput.Add(K_BiometricMeasure, baseToConverter.convertToBiometricMeasure expectedOutputBiometrics.[1].BiometricMeasure)
        secondInput.Add(K_BiometricType, "DBP")
        secondInput.Add(K_LastMod, baseToConverter.convertToTimestamp expectedOutputBiometrics.[1].LastMod)
        
        let thirdInput = Dictionary<string, Object>( )
        thirdInput.Add(K_BiometricMeasure, baseToConverter.convertToBiometricMeasure expectedOutputBiometrics.[2].BiometricMeasure)
        thirdInput.Add(K_BiometricType, "Glycemia")
        thirdInput.Add(K_LastMod, baseToConverter.convertToTimestamp expectedOutputBiometrics.[2].LastMod)
        
        let fourthInput = Dictionary<string, Object>( )
        fourthInput.Add(K_BiometricMeasure, baseToConverter.convertToBiometricMeasure expectedOutputBiometrics.[3].BiometricMeasure)
        fourthInput.Add(K_BiometricType, "Specified")
        fourthInput.Add(K_LastMod, baseToConverter.convertToTimestamp expectedOutputBiometrics.[3].LastMod)
            
        let actualOutput = baseFromConverter.convertFromBiometrics [firstInput :> Object; secondInput :> Object; thirdInput :> Object; fourthInput :> Object]
        
        writeExpected expectedOutputBiometrics.[0]
        writeActual actualOutput.[0]
        
        writeExpected expectedOutputBiometrics.[1]
        writeActual actualOutput.[1]
        
        writeExpected expectedOutputBiometrics.[2]
        writeActual actualOutput.[2]
        
        writeExpected expectedOutputBiometrics.[3]
        writeActual actualOutput.[3]
        
        Assert.Equal(expectedOutputBiometrics.[0], actualOutput.[0])
        Assert.Equal(expectedOutputBiometrics.[1], actualOutput.[1])
        Assert.Equal(expectedOutputBiometrics.[2], actualOutput.[2])
        Assert.Equal(expectedOutputBiometrics.[3], actualOutput.[3])