module Tests.UserConverters

open System
open System.Collections.Generic
open Microsoft.FSharp.Collections
open FSharpPlus
open FSharpPlus.Data
open Guidelines.Types
open Xunit
open Xunit.Abstractions

open Guidelines
open UserConverters
open TypesUtils

[<Trait("Category", "UnitTest")>]
type UserToConverterTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let userToConverter = UserToConverter()
    
    let dictToMap dict =
        dict |> Seq.map (|KeyValue|) |> Map.ofSeq
        
    [<Fact>]
    let ``Testing - UserToConverter.convertToMedicalConditions`` () =
        
        let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        
        let medicalConditionsInput = [{ MedicalCondition = ICD({Code = "Z83.3";
                                                               Description = "Family history of diabetes mellitus"});
                                        LastMod = lastSeedMod};
                                    { MedicalCondition = ICD({Code = "Z12.2";
                                                               Description = "Existing Medical Condition 2"});
                                        LastMod = lastSeedMod};
                                    { MedicalCondition = MedicalCondition.Other "African Americans";
                                        LastMod = lastSeedMod};]
               
        let firstExpected = Dictionary<string, Object>( )
        firstExpected.Add("LastMod", medicalConditionsInput.[0].LastMod)
        firstExpected.Add("MedicalCondition", medicalConditionsInput.[0].MedicalCondition.ToString())
        
        let secondExpected = Dictionary<string, Object>( )
        secondExpected.Add("LastMod", medicalConditionsInput.[1].LastMod)
        secondExpected.Add("MedicalCondition", medicalConditionsInput.[1].MedicalCondition.ToString())
        
        let thirdExpected = Dictionary<string, Object>( )
        thirdExpected.Add("LastMod", medicalConditionsInput.[2].LastMod)
        thirdExpected.Add("MedicalCondition", medicalConditionsInput.[2].MedicalCondition.ToString())
        
        let firstExpectedMap = firstExpected |> dictToMap
        let secondExpectedMap= secondExpected |> dictToMap
        let thirdExpectedMap= thirdExpected |> dictToMap
        
        let actualOutput = userToConverter.convertToMedicalConditions medicalConditionsInput
        let firstActualMap = actualOutput.[0] |> dictToMap
        let secondActualMap= actualOutput.[1] |> dictToMap
        let thirdActualMap= actualOutput.[2] |> dictToMap
        
        writeExpected firstExpectedMap
        writeActual firstActualMap
        
        writeExpected secondExpectedMap
        writeActual secondActualMap
        
        writeExpected thirdExpectedMap
        writeActual thirdActualMap
        
        Assert.Equal(actualOutput.Length, 3)
        Assert.Equal(firstExpectedMap, firstActualMap, MapComparator())
        Assert.Equal(secondExpectedMap, secondActualMap, MapComparator())
        Assert.Equal(thirdExpectedMap, thirdActualMap, MapComparator())
        
    [<Fact>]
    let ``Testing - UserToConverter.convertToRejectedMedicalConditions`` () =
        
        let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        
        let rejectedMedicalConditionsInput = [{ RejectedMedicalCondition = ICD({Code = "Z13.1";
                                                               Description = "Rejected Medical Condition 1"});
                                                LastMod = lastSeedMod};
                                             { RejectedMedicalCondition = MedicalCondition.Other "Non-African Americans";
                                                LastMod = lastSeedMod};
                                            { RejectedMedicalCondition = ICD ({ Code = "B20";
                                                                         Description = "Human immunodeficiency virus HIV disease"});
                                                LastMod = lastSeedMod};]
               
        let firstExpected = Dictionary<string, Object>( )
        firstExpected.Add("LastMod", rejectedMedicalConditionsInput.[0].LastMod)
        firstExpected.Add("RejectedMedicalCondition", rejectedMedicalConditionsInput.[0].RejectedMedicalCondition.ToString())
        
        let secondExpected = Dictionary<string, Object>( )
        secondExpected.Add("LastMod", rejectedMedicalConditionsInput.[1].LastMod)
        secondExpected.Add("RejectedMedicalCondition", rejectedMedicalConditionsInput.[1].RejectedMedicalCondition.ToString())
        
        let thirdExpected = Dictionary<string, Object>( )
        thirdExpected.Add("LastMod", rejectedMedicalConditionsInput.[2].LastMod)
        thirdExpected.Add("RejectedMedicalCondition", rejectedMedicalConditionsInput.[2].RejectedMedicalCondition.ToString())
        
        let firstExpectedMap = firstExpected |> dictToMap
        let secondExpectedMap= secondExpected |> dictToMap
        let thirdExpectedMap= thirdExpected |> dictToMap
        
        let actualOutput = userToConverter.convertToRejectedMedicalConditions rejectedMedicalConditionsInput
        
        let firstActualMap = actualOutput.[0] |> dictToMap
        let secondActualMap= actualOutput.[1] |> dictToMap
        let thirdActualMap= actualOutput.[2] |> dictToMap
        
        writeExpected firstExpectedMap
        writeActual firstActualMap
        
        writeExpected secondExpectedMap
        writeActual secondActualMap
        
        writeExpected thirdExpectedMap
        writeActual thirdActualMap
        
        Assert.Equal(actualOutput.Length, 3)
        Assert.Equal(firstExpectedMap, firstActualMap, MapComparator())
        Assert.Equal(secondExpectedMap, secondActualMap, MapComparator())
        Assert.Equal(thirdExpectedMap, thirdActualMap, MapComparator())
        
    [<Fact>]
    let ``Testing - UserToConverter.convertToScores`` () =
        
        let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        
        let scoresInput = [{ScoreType = BMI; ScoreMeasure = Decimal 100; LastMod = lastSeedMod; };
                           {ScoreType = ScoreType.Other "Other"; ScoreMeasure = Decimal 120; LastMod = lastSeedMod; }]
               
        let firstExpected = Dictionary<string, Object>( )
        firstExpected.Add("LastMod", scoresInput.[0].LastMod)
        firstExpected.Add("ScoreMeasure", scoresInput.[0].ScoreMeasure |> float)
        firstExpected.Add("ScoreType", scoresInput.[0].ScoreType.ToString())
        
        let secondExpected = Dictionary<string, Object>( )
        secondExpected.Add("LastMod", scoresInput.[1].LastMod)
        secondExpected.Add("ScoreMeasure", scoresInput.[1].ScoreMeasure |> float)
        secondExpected.Add("ScoreType", scoresInput.[1].ScoreType.ToString())
        
        let firstExpectedMap = firstExpected |> dictToMap
        let secondExpectedMap= secondExpected |> dictToMap
        
        let actualOutput = userToConverter.convertToScores scoresInput
        let firstActualMap = actualOutput.[0] |> dictToMap
        let secondActualMap= actualOutput.[1] |> dictToMap
        
        writeExpected firstExpectedMap
        writeActual firstActualMap
        
        writeExpected secondExpectedMap
        writeActual secondActualMap
        
        Assert.Equal(actualOutput.Length, 2)
        Assert.Equal(firstExpectedMap, firstActualMap, MapComparator())
        Assert.Equal(secondExpectedMap, secondActualMap, MapComparator())

[<Trait("Category", "UnitTest")>]        
type UserFromConverterTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let userFromConverter = UserFromConverter()
        
    [<Fact>]
    let ``Testing - UserFromConverter.convertFromMedicalConditions`` () =
        
        let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        
        let expectedOutput = [{ MedicalCondition = ICD({Code = "Z83.3";
                                                       Description = "Family history of diabetes mellitus"});
                                LastMod = lastSeedMod};
                            { MedicalCondition = ICD({Code = "Z12.2";
                                                       Description = "Existing Medical Condition 2"});
                                LastMod = lastSeedMod};
                            { MedicalCondition = MedicalCondition.Other "African Americans";
                                LastMod = lastSeedMod};]
        
        let firstInput = Dictionary<string, Object>( )
        firstInput.Add("LastMod", expectedOutput.[0].LastMod)
        firstInput.Add("MedicalCondition", expectedOutput.[0].MedicalCondition.ToString())
        
        let secondInput = Dictionary<string, Object>( )
        secondInput.Add("LastMod", expectedOutput.[1].LastMod)
        secondInput.Add("MedicalCondition", expectedOutput.[1].MedicalCondition.ToString())
        
        let thirdInput = Dictionary<string, Object>( )
        thirdInput.Add("LastMod", expectedOutput.[2].LastMod)
        thirdInput.Add("MedicalCondition", expectedOutput.[2].MedicalCondition.ToString())
        
        let actualOutput = userFromConverter.convertFromMedicalConditions [firstInput :> Object; secondInput :> Object; thirdInput :> Object;]
        
        writeExpected expectedOutput.[0]
        writeActual actualOutput.[0]
        
        writeExpected expectedOutput.[1]
        writeActual actualOutput.[1]
        
        writeExpected expectedOutput.[2]
        writeActual actualOutput.[2]
        
        Assert.Equal(actualOutput.Length, 3)
        Assert.Equal(expectedOutput.[0], actualOutput.[0])
        Assert.Equal(expectedOutput.[1], actualOutput.[1])
        Assert.Equal(expectedOutput.[2], actualOutput.[2])
        
    [<Fact>]
    let ``Testing - UserFromConverter.convertFromRejectedMedicalConditions`` () =
        
        let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        
        let expectedOutput = [{ RejectedMedicalCondition = ICD({Code = "Z13.1";
                                                               Description = "Rejected Medical Condition 1"});
                                                LastMod = lastSeedMod};
                                             { RejectedMedicalCondition = MedicalCondition.Other "Non-African Americans";
                                                LastMod = lastSeedMod};
                                            { RejectedMedicalCondition = ICD ({ Code = "B20";
                                                                         Description = "Human immunodeficiency virus HIV disease"});
                                                LastMod = lastSeedMod};]
               
        let firstInput = Dictionary<string, Object>( )
        firstInput.Add("LastMod", expectedOutput.[0].LastMod)
        firstInput.Add("RejectedMedicalCondition", expectedOutput.[0].RejectedMedicalCondition.ToString())
        
        let secondInput = Dictionary<string, Object>( )
        secondInput.Add("LastMod", expectedOutput.[1].LastMod)
        secondInput.Add("RejectedMedicalCondition", expectedOutput.[1].RejectedMedicalCondition.ToString())
        
        let thirdInput = Dictionary<string, Object>( )
        thirdInput.Add("LastMod", expectedOutput.[2].LastMod)
        thirdInput.Add("RejectedMedicalCondition", expectedOutput.[2].RejectedMedicalCondition.ToString())
        
        let actualOutput = userFromConverter.convertFromRejectedMedicalConditions [firstInput :> Object; secondInput :> Object; thirdInput :> Object;]
        
        writeExpected expectedOutput.[0]
        writeActual actualOutput.[0]
        
        writeExpected expectedOutput.[1]
        writeActual actualOutput.[1]
        
        writeExpected expectedOutput.[2]
        writeActual actualOutput.[2]        
        
        Assert.Equal(actualOutput.Length, 3)
        Assert.Equal(expectedOutput.[0], actualOutput.[0])
        Assert.Equal(expectedOutput.[1], actualOutput.[1])
        Assert.Equal(expectedOutput.[2], actualOutput.[2])
        
    [<Fact>]
    let ``Testing - UserFromConverter.convertFromScores`` () =
        
        let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        
        let expectedOutput = [{ScoreType = BMI; ScoreMeasure = Decimal 100; LastMod = lastSeedMod; };
                           {ScoreType = ScoreType.Other "Other"; ScoreMeasure = Decimal 120; LastMod = lastSeedMod; }]
               
        let firstInput = Dictionary<string, Object>( )
        firstInput.Add("LastMod", expectedOutput.[0].LastMod)
        firstInput.Add("ScoreMeasure", expectedOutput.[0].ScoreMeasure |> float)
        firstInput.Add("ScoreType", expectedOutput.[0].ScoreType.ToString())
        
        let secondInput = Dictionary<string, Object>( )
        secondInput.Add("LastMod", expectedOutput.[1].LastMod)
        secondInput.Add("ScoreMeasure", expectedOutput.[1].ScoreMeasure |> float)
        secondInput.Add("ScoreType", expectedOutput.[1].ScoreType.ToString())

        let actualOutput = userFromConverter.convertFromScores [firstInput :> Object; secondInput :> Object; ]

        writeExpected expectedOutput.[0]
        writeActual actualOutput.[0]
        
        writeExpected expectedOutput.[1]
        writeActual actualOutput.[1]

        Assert.Equal(actualOutput.Length, 2)
        Assert.Equal(expectedOutput.[0], actualOutput.[0])
        Assert.Equal(expectedOutput.[1], actualOutput.[1])

[<Trait("Category", "UnitTest")>]         
type UserConverterTests(output: ITestOutputHelper) =

    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)

    let dictToMap dict =
        dict |> Seq.map (|KeyValue|) |> Map.ofSeq
        
    let userConverter = UserConverter()
    let tc = UserToConverter()
    
    let testUser =
        let id = "rVYmRLJKWCo1wFYUc6oHL4L9gghz"
        let dateOfBirth = DateTime.Parse("04/22/1990").ToUniversalTime()
        let country = "Romania"
        let age = getAge dateOfBirth
        let sex = Male
        let weight = {Value = Decimal 82; UoM = Some "kg"}
        let height = {Value = Decimal 182; UoM = Some "cm"}
        let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        let roadmapStatus = Incomplete
        let lastProcessedGuidelineId = 0
        
        let medicalConditions = [{ MedicalCondition = ICD({Code = "Z83.3";
                                                           Description = "Family history of diabetes mellitus"});
                                                           LastMod = lastSeedMod};
                                { MedicalCondition = ICD({Code = "Z12.2";
                                                           Description = "Existing Medical Condition 2"});
                                                           LastMod = lastSeedMod};
                                { MedicalCondition = MedicalCondition.Other "African Americans";
                                                           LastMod = lastSeedMod};]
        let rejectedMedicalConditions = [{ RejectedMedicalCondition = ICD({Code = "Z13.1";
                                                           Description = "Rejected Medical Condition 1"});
                                                           LastMod = lastSeedMod};
                                         { RejectedMedicalCondition = MedicalCondition.Other "Non-African Americans";
                                                           LastMod = lastSeedMod};
                                        { RejectedMedicalCondition = ICD ({ Code = "B20";
                                                                     Description = "Human immunodeficiency virus HIV disease"});
                                                                     LastMod = lastSeedMod};]
        
        let scores = [{ScoreType = BMI; ScoreMeasure = Decimal 100; LastMod = lastSeedMod; };
                      {ScoreType = ScoreType.Other "Other"; ScoreMeasure = Decimal 120; LastMod = lastSeedMod; }]
        
        let biometrics = [{BiometricType = SBP; BiometricMeasure = {Value = Decimal 120; UoM = Some "mmHg"}; LastMod = lastSeedMod};
                          {BiometricType = DBP; BiometricMeasure = {Value = Decimal 70; UoM = Some "mmHg"}; LastMod = lastSeedMod}
                          {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = Decimal 5; UoM = Some "mmol/L"}; LastMod = lastSeedMod};
                          {BiometricType = Specified "SPECIFIED"; BiometricMeasure = {Value = Decimal 100; UoM = Some "SpecifiedUnit "}; LastMod = lastSeedMod}]
        
        {
            Id = id;
            DateBirth = dateOfBirth;
            Country = country;
            Age = age;
            Sex = sex;
            Weight = weight;
            Height = height;
            LastMod = lastSeedMod;
            RoadmapStatus = roadmapStatus;
            LastProcessedGuidelineId = lastProcessedGuidelineId;
            QuestionsStore = [];
            MedicalConditions = medicalConditions;
            RejectedMedicalConditions = rejectedMedicalConditions;
            Scores = scores;
            Biometrics = biometrics;
        }
    
    let buildTestUserDict() =
        let userDict = Dictionary<string, Object>( )
        userDict.Add("diLastProcessedGuidelineId",  int64(testUser.LastProcessedGuidelineId))
        userDict.Add("diLastMod", tc.convertToTimestamp testUser.LastMod)
        userDict.Add("diRoadmapStatus", testUser.RoadmapStatus.ToString())
        userDict.Add("hiBiometrics", tc.convertToBiometrics testUser.Biometrics)
        userDict.Add("hiHeight", tc.convertToBiometricMeasure testUser.Height)
        userDict.Add("hiMedicalConditions", tc.convertToMedicalConditions testUser.MedicalConditions)
        userDict.Add("hiRejectedMedicalConditions", tc.convertToRejectedMedicalConditions testUser.RejectedMedicalConditions)
        userDict.Add("hiScores", tc.convertToScores testUser.Scores)
        userDict.Add("hiWeight", tc.convertToBiometricMeasure testUser.Weight)
        userDict.Add("piDateOfBirth", tc.convertToTimestamp (DateTimeOffset(testUser.DateBirth).ToUnixTimeSeconds()))
        userDict.Add("piSexAtBirth", testUser.Sex.ToString())
        userDict.Add("piCountry", testUser.Country)
        userDict.Add("uid", testUser.Id)
        
        userDict
    
    [<Fact>]
    let ``Testing - UserConverters.toFirestore`` () =
        
        // 0. HELPER FUNCTIONS
        let prepareUserForAssertion (userDict:Dictionary<string, Object>) =
            let weightMap = userDict.["hiWeight"] :?> Dictionary<string, Object> |> dictToMap
            let heightMap = userDict.["hiHeight"] :?> Dictionary<string, Object> |> dictToMap
            let medicalConditions = userDict.["hiMedicalConditions"] :?> Dictionary<string, Object> list |> Seq.toList |> List.map dictToMap
            let rejectedMedicalConditions = userDict.["hiRejectedMedicalConditions"] :?> Dictionary<string, Object> list |> Seq.toList |> List.map dictToMap
            let scores = userDict.["hiScores"] :?> Dictionary<string, Object> list |> Seq.toList |> List.map dictToMap
            let biometrics = userDict.["hiBiometrics"] :?> Dictionary<string, Object> list |> Seq.toList
            
            weightMap, heightMap, medicalConditions, rejectedMedicalConditions, scores, biometrics
            
        let prepareBiometricForAssertion (biometric:Dictionary<string, Object>) =
            let expectedBiometricMeasure = biometric.["BiometricMeasure"] :?> Dictionary<string, Object> 
            biometric.["BiometricMeasure"] <- "BiometricMeasureTestValue"
            
            biometric |> dictToMap, expectedBiometricMeasure |> dictToMap
            
        // 1. BUILD EXPECTED
        let expectedUser = buildTestUserDict()
        
        let expectedWeightMap, expectedHeightMap, expectedMedicalConditions, expectedRejectedMedicalConditions, expectedScores, expectedBiometrics = prepareUserForAssertion expectedUser
        let expectedBiometricsMap = expectedBiometrics |> List.map prepareBiometricForAssertion
        
        let expectedBiometrics1, expectedBiometricMeasure1 = expectedBiometricsMap.[0]
        let expectedBiometrics2, expectedBiometricMeasure2 = expectedBiometricsMap.[1]
        let expectedBiometrics3, expectedBiometricMeasure3 = expectedBiometricsMap.[2]
        let expectedBiometrics4, expectedBiometricMeasure4 = expectedBiometricsMap.[3]
        
        // 2. BUILD ACTUAL
        let actualUser = userConverter.toFirestore testUser
        let actualWeightMap, actualHeightMap, actualMedicalConditions, actualRejectedMedicalConditions, actualScores, actualBiometrics = prepareUserForAssertion actualUser
        let actualBiometricsMap = actualBiometrics |> List.map prepareBiometricForAssertion
        
        let actualBiometrics1, actualBiometricMeasure1 = actualBiometricsMap.[0]
        let actualBiometrics2, actualBiometricMeasure2 = actualBiometricsMap.[1]
        let actualBiometrics3, actualBiometricMeasure3 = actualBiometricsMap.[2]
        let actualBiometrics4, actualBiometricMeasure4 = actualBiometricsMap.[3]
        
        // 3. WRITE OUTPUTS
        writeExpected expectedUser
        writeActual actualUser

        writeExpected expectedWeightMap
        writeActual actualWeightMap
        
        writeExpected expectedHeightMap
        writeActual actualHeightMap                
        
        writeExpected expectedMedicalConditions
        writeActual actualMedicalConditions
        
        writeExpected expectedRejectedMedicalConditions
        writeActual actualRejectedMedicalConditions
        
        writeExpected expectedScores
        writeActual actualScores
        
        writeExpected expectedBiometrics
        writeActual actualBiometrics
        
        // 5. ASSERTS: Question, Validations, and Answered Recipient
        Assert.Equal(actualUser.["diLastProcessedGuidelineId"], expectedUser.["diLastProcessedGuidelineId"])
        Assert.Equal(actualUser.["uid"], expectedUser.["uid"])
        Assert.Equal(actualUser.["piCountry"], expectedUser.["piCountry"])
        Assert.Equal(actualUser.["piSexAtBirth"], expectedUser.["piSexAtBirth"])
        Assert.Equal(actualUser.["diRoadmapStatus"], expectedUser.["diRoadmapStatus"])
        Assert.Equal(actualUser.["piDateOfBirth"], expectedUser.["piDateOfBirth"])
        Assert.Equal(actualUser.["diLastMod"], expectedUser.["diLastMod"])
        Assert.Equal(actualUser.["piDateOfBirth"], expectedUser.["piDateOfBirth"])
        
        Assert.Equal(actualWeightMap, expectedWeightMap, MapComparator())
        Assert.Equal(actualHeightMap, expectedHeightMap, MapComparator())
        
        Assert.Equal(actualMedicalConditions.Length, expectedMedicalConditions.Length)
        Assert.Equal(actualMedicalConditions.[0], expectedMedicalConditions.[0], MapComparator())
        Assert.Equal(actualMedicalConditions.[1], expectedMedicalConditions.[1], MapComparator())
        Assert.Equal(actualMedicalConditions.[2], expectedMedicalConditions.[2], MapComparator())
        
        Assert.Equal(actualRejectedMedicalConditions.Length, expectedRejectedMedicalConditions.Length)
        Assert.Equal(actualRejectedMedicalConditions.[0], expectedRejectedMedicalConditions.[0], MapComparator())
        Assert.Equal(actualRejectedMedicalConditions.[1], expectedRejectedMedicalConditions.[1], MapComparator())
        Assert.Equal(actualRejectedMedicalConditions.[2], expectedRejectedMedicalConditions.[2], MapComparator())
        
        Assert.Equal(actualScores.Length, expectedScores.Length)
        Assert.Equal(actualScores.[0], expectedScores.[0], MapComparator())
        Assert.Equal(actualScores.[1], expectedScores.[1], MapComparator())
        
        Assert.Equal(actualBiometrics.Length, expectedBiometrics.Length)
        Assert.Equal(actualBiometrics1, expectedBiometrics1, MapComparator())
        Assert.Equal(actualBiometrics2, expectedBiometrics2, MapComparator())
        Assert.Equal(actualBiometrics3, expectedBiometrics3, MapComparator())
        Assert.Equal(actualBiometrics4, expectedBiometrics4, MapComparator())
        
        Assert.Equal(actualBiometricMeasure1, expectedBiometricMeasure1, MapComparator())
        Assert.Equal(actualBiometricMeasure2, expectedBiometricMeasure2, MapComparator())
        Assert.Equal(actualBiometricMeasure3, expectedBiometricMeasure3, MapComparator())
        Assert.Equal(actualBiometricMeasure4, expectedBiometricMeasure4, MapComparator())         
            
    [<Fact>]
    let ``Testing - UserConverters.fromFirestore`` () =

        let inputUser = buildTestUserDict()
        
        inputUser.["hiMedicalConditions"] <-  List (inputUser.["hiMedicalConditions"] :?> List<Dictionary<string, Object>>  |> List.map (fun d -> d :> Object)) 
        inputUser.["hiRejectedMedicalConditions"] <- List (inputUser.["hiRejectedMedicalConditions"] :?> List<Dictionary<string, Object>>   |> List.map (fun d -> d :> Object))
        inputUser.["hiScores"] <- List (inputUser.["hiScores"] :?> List<Dictionary<string, Object>>   |> List.map (fun d -> d :> Object))
        inputUser.["hiBiometrics"] <- List (inputUser.["hiBiometrics"] :?> List<Dictionary<string, Object>>   |> List.map (fun d -> d :> Object))
        
        let actualUser = userConverter.fromFirestore inputUser
            
        writeExpected testUser
        writeActual actualUser
        
        Assert.Equal(actualUser, testUser)
