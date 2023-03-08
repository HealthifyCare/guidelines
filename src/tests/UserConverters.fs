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
open BaseConverters
open BasicTypes
open DBKeys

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
        firstExpected.Add(K_LastMod, medicalConditionsInput.[0].LastMod)
        firstExpected.Add(K_MedicalCondition, medicalConditionsInput.[0].MedicalCondition.ToString())
        
        let secondExpected = Dictionary<string, Object>( )
        secondExpected.Add(K_LastMod, medicalConditionsInput.[1].LastMod)
        secondExpected.Add(K_MedicalCondition, medicalConditionsInput.[1].MedicalCondition.ToString())
        
        let thirdExpected = Dictionary<string, Object>( )
        thirdExpected.Add(K_LastMod, medicalConditionsInput.[2].LastMod)
        thirdExpected.Add(K_MedicalCondition, medicalConditionsInput.[2].MedicalCondition.ToString())
        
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
                                                                         Description = "Human immunodeficiency virus (HIV) disease"});
                                                LastMod = lastSeedMod};]
               
        let firstExpected = Dictionary<string, Object>( )
        firstExpected.Add(K_LastMod, rejectedMedicalConditionsInput.[0].LastMod)
        firstExpected.Add(K_RejectedMedicalCondition, rejectedMedicalConditionsInput.[0].RejectedMedicalCondition.ToString())
        
        let secondExpected = Dictionary<string, Object>( )
        secondExpected.Add(K_LastMod, rejectedMedicalConditionsInput.[1].LastMod)
        secondExpected.Add(K_RejectedMedicalCondition, rejectedMedicalConditionsInput.[1].RejectedMedicalCondition.ToString())
        
        let thirdExpected = Dictionary<string, Object>( )
        thirdExpected.Add(K_LastMod, rejectedMedicalConditionsInput.[2].LastMod)
        thirdExpected.Add(K_RejectedMedicalCondition, rejectedMedicalConditionsInput.[2].RejectedMedicalCondition.ToString())
        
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
        firstExpected.Add(K_LastMod, scoresInput.[0].LastMod)
        firstExpected.Add(K_ScoreMeasure, scoresInput.[0].ScoreMeasure |> float)
        firstExpected.Add(K_ScoreType, scoresInput.[0].ScoreType.ToString())
        
        let secondExpected = Dictionary<string, Object>( )
        secondExpected.Add(K_LastMod, scoresInput.[1].LastMod)
        secondExpected.Add(K_ScoreMeasure, scoresInput.[1].ScoreMeasure |> float)
        secondExpected.Add(K_ScoreType, scoresInput.[1].ScoreType.ToString())
        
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
        firstInput.Add(K_LastMod, expectedOutput.[0].LastMod)
        firstInput.Add(K_MedicalCondition, expectedOutput.[0].MedicalCondition.ToString())
        
        let secondInput = Dictionary<string, Object>( )
        secondInput.Add(K_LastMod, expectedOutput.[1].LastMod)
        secondInput.Add(K_MedicalCondition, expectedOutput.[1].MedicalCondition.ToString())
        
        let thirdInput = Dictionary<string, Object>( )
        thirdInput.Add(K_LastMod, expectedOutput.[2].LastMod)
        thirdInput.Add(K_MedicalCondition, expectedOutput.[2].MedicalCondition.ToString())
        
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
                                                                         Description = "Human immunodeficiency virus (HIV) disease"});
                                                LastMod = lastSeedMod};]
               
        let firstInput = Dictionary<string, Object>( )
        firstInput.Add(K_LastMod, expectedOutput.[0].LastMod)
        firstInput.Add(K_RejectedMedicalCondition, expectedOutput.[0].RejectedMedicalCondition.ToString())
        
        let secondInput = Dictionary<string, Object>( )
        secondInput.Add(K_LastMod, expectedOutput.[1].LastMod)
        secondInput.Add(K_RejectedMedicalCondition, expectedOutput.[1].RejectedMedicalCondition.ToString())
        
        let thirdInput = Dictionary<string, Object>( )
        thirdInput.Add(K_LastMod, expectedOutput.[2].LastMod)
        thirdInput.Add(K_RejectedMedicalCondition, expectedOutput.[2].RejectedMedicalCondition.ToString())
        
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
        firstInput.Add(K_LastMod, expectedOutput.[0].LastMod)
        firstInput.Add(K_ScoreMeasure, expectedOutput.[0].ScoreMeasure |> float)
        firstInput.Add(K_ScoreType, expectedOutput.[0].ScoreType.ToString())
        
        let secondInput = Dictionary<string, Object>( )
        secondInput.Add(K_LastMod, expectedOutput.[1].LastMod)
        secondInput.Add(K_ScoreMeasure, expectedOutput.[1].ScoreMeasure |> float)
        secondInput.Add(K_ScoreType, expectedOutput.[1].ScoreType.ToString())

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
        let dateOfBirth = DateTime.Parse("04/22/1990", System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime()
        let country = "Romania"
        let age = getAge dateOfBirth
        let state = "State"
        let ethnicBackground = "EthnicBackground"
        let education = "Education"
        let occupation = "Occupation"
        let nationality = "Nationality"
        let sexualOrientation = "SexualOrientation"
        let relationshipStatus = "RelationshipStatus"
        let children = 3
        let phone = 123123123
        let email = "Email"
        let registrationCompleted = false        
        let sex = Male
        let weight = { Value = Decimal 82; UoM = Some "kg"}
        let height = { Value = Decimal 182; UoM = Some "cm"}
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
                                                                     Description = "Human immunodeficiency virus (HIV) disease"});
                                                                     LastMod = lastSeedMod};]
        
        let scores = [{ScoreType = BMI; ScoreMeasure = Decimal 100; LastMod = lastSeedMod; };
                      {ScoreType = ScoreType.Other "Other"; ScoreMeasure = Decimal 120; LastMod = lastSeedMod; }]
        
        let biometrics = [{BiometricType = SBP; BiometricMeasure = {Value = Decimal 120; UoM = Some "mmHg"}; LastMod = lastSeedMod};
                          {BiometricType = DBP; BiometricMeasure = {Value = Decimal 70; UoM = Some "mmHg"}; LastMod = lastSeedMod}
                          {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = Decimal 5; UoM = Some "mmol/L"}; LastMod = lastSeedMod};
                          {BiometricType = Specified "SPECIFIED"; BiometricMeasure = {Value = Decimal 100; UoM = Some "SpecifiedUnit "}; LastMod = lastSeedMod}]
        
        {
            Id = id;
            DateOfBirth = dateOfBirth;
            Country = country;
            Age = age;
            SexAtBirth = sex     
            State = state
            EthnicBackground = ethnicBackground
            Education = education
            Occupation = occupation
            Nationality = nationality
            SexualOrientation = sexualOrientation
            RelationshipStatus = relationshipStatus
            Children = children
            Phone = phone |> int64
            Email = email
            RegistrationCompleted = registrationCompleted          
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
        userDict.Add(K_LastProcessedGuidelineId,  int64(testUser.LastProcessedGuidelineId))
        userDict.Add(K_LastMod, tc.convertToTimestamp testUser.LastMod)
        userDict.Add(K_RoadmapStatus, testUser.RoadmapStatus.ToString())
        userDict.Add(K_Biometrics, tc.convertToBiometrics testUser.Biometrics)
        userDict.Add(K_Height, tc.convertToBiometricMeasure testUser.Height)
        userDict.Add(K_MedicalConditions, tc.convertToMedicalConditions testUser.MedicalConditions)
        userDict.Add(K_RejectedMedicalConditions, tc.convertToRejectedMedicalConditions testUser.RejectedMedicalConditions)
        userDict.Add(K_Scores, tc.convertToScores testUser.Scores)
        userDict.Add(K_Weight, tc.convertToBiometricMeasure testUser.Weight)
        userDict.Add(K_DateOfBirth, tc.convertToTimestamp (DateTimeOffset(testUser.DateOfBirth).ToUnixTimeSeconds()))
        userDict.Add(K_SexAtBirth, testUser.SexAtBirth.ToString())
        userDict.Add(K_Country, testUser.Country)
        userDict.Add(K_State, testUser.State)
        userDict.Add(K_EthnicBackground, testUser.EthnicBackground)
        userDict.Add(K_Education, testUser.Education)
        userDict.Add(K_Occupation, testUser.Occupation)
        userDict.Add(K_Nationality, testUser.Nationality)
        userDict.Add(K_SexualOrientation, testUser.SexualOrientation)
        userDict.Add(K_RelationshipStatus, testUser.RelationshipStatus)
        userDict.Add(K_Children, int64(testUser.Children))
        userDict.Add(K_Phone, int64(testUser.Phone))
        userDict.Add(K_Email, testUser.Email)
        userDict.Add(K_RegistrationCompleted, testUser.RegistrationCompleted)        
        userDict.Add(K_Id, testUser.Id)
        
        userDict
    
    [<Fact>]
    let ``Testing - UserConverters.toFirestore`` () =
        
        // 0. HELPER FUNCTIONS
        let prepareUserForAssertion (userDict:Dictionary<string, Object>) =
            let weightMap = userDict.[K_Weight] :?> Dictionary<string, Object> |> dictToMap
            let heightMap = userDict.[K_Height] :?> Dictionary<string, Object> |> dictToMap
            let medicalConditions = userDict.[K_MedicalConditions] :?> Dictionary<string, Object> list |> Seq.toList |> List.map dictToMap
            let rejectedMedicalConditions = userDict.[K_RejectedMedicalConditions] :?> Dictionary<string, Object> list |> Seq.toList |> List.map dictToMap
            let scores = userDict.[K_Scores] :?> Dictionary<string, Object> list |> Seq.toList |> List.map dictToMap
            let biometrics = userDict.[K_Biometrics] :?> Dictionary<string, Object> list |> Seq.toList
            
            weightMap, heightMap, medicalConditions, rejectedMedicalConditions, scores, biometrics
            
        let prepareBiometricForAssertion (biometric:Dictionary<string, Object>) =
            let expectedBiometricMeasure = biometric.[K_BiometricMeasure] :?> Dictionary<string, Object> 
            biometric.[K_BiometricMeasure] <- "BiometricMeasureTestValue"
            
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
        Assert.Equal(actualUser.[K_LastProcessedGuidelineId], expectedUser.[K_LastProcessedGuidelineId])
        Assert.Equal(actualUser.[K_Id], expectedUser.[K_Id])
        Assert.Equal(actualUser.[K_Country], expectedUser.[K_Country])
        Assert.Equal(actualUser.[K_SexAtBirth], expectedUser.[K_SexAtBirth])
        Assert.Equal(actualUser.[K_RoadmapStatus], expectedUser.[K_RoadmapStatus])
        Assert.Equal(actualUser.[K_DateOfBirth], expectedUser.[K_DateOfBirth])
        Assert.Equal(actualUser.[K_LastMod], expectedUser.[K_LastMod])
        Assert.Equal(actualUser.[K_DateOfBirth], expectedUser.[K_DateOfBirth])
        
        Assert.Equal(actualUser.[K_State], expectedUser.[K_State])
        Assert.Equal(actualUser.[K_EthnicBackground], expectedUser.[K_EthnicBackground])
        Assert.Equal(actualUser.[K_Education], expectedUser.[K_Education])
        Assert.Equal(actualUser.[K_Occupation], expectedUser.[K_Occupation])
        Assert.Equal(actualUser.[K_Nationality], expectedUser.[K_Nationality])
        Assert.Equal(actualUser.[K_SexualOrientation], expectedUser.[K_SexualOrientation])
        Assert.Equal(actualUser.[K_RelationshipStatus], expectedUser.[K_RelationshipStatus])
        Assert.Equal(actualUser.[K_Children], expectedUser.[K_Children])
        Assert.Equal(actualUser.[K_Phone], expectedUser.[K_Phone])
        Assert.Equal(actualUser.[K_Email], expectedUser.[K_Email])
        Assert.Equal(actualUser.[K_RegistrationCompleted], expectedUser.[K_RegistrationCompleted])
        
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
        
        inputUser.[K_MedicalConditions] <-  List (inputUser.[K_MedicalConditions] :?> List<Dictionary<string, Object>>  |> List.map (fun d -> d :> Object)) 
        inputUser.[K_RejectedMedicalConditions] <- List (inputUser.[K_RejectedMedicalConditions] :?> List<Dictionary<string, Object>>   |> List.map (fun d -> d :> Object))
        inputUser.[K_Scores] <- List (inputUser.[K_Scores] :?> List<Dictionary<string, Object>>   |> List.map (fun d -> d :> Object))
        inputUser.[K_Biometrics] <- List (inputUser.[K_Biometrics] :?> List<Dictionary<string, Object>>   |> List.map (fun d -> d :> Object))
        
        let actualUser = userConverter.fromFirestore inputUser
            
        writeExpected testUser
        writeActual actualUser
        
        Assert.Equal(actualUser, testUser)
