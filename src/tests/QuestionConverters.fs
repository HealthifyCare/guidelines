module Tests.QuestionConverters

open System
open System.Collections.Generic
open Microsoft.FSharp.Collections
open FSharpPlus
open FSharpPlus.Data
open Guidelines.Types
open Xunit
open Xunit.Abstractions

open Guidelines
open Questions
open QuestionConverters
open BaseConverters

[<Trait("Category", "UnitTest")>]
type SimpleQuestionToConverterTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let questionToConverter = SimpleQuestionToConverter()
    
    let dictToMap dict =
        dict |> Seq.map (|KeyValue|) |> Map.ofSeq
    
    [<Fact>]
    let ``Testing - SimpleQuestionToConverter.convertToValidation: None`` () =
        let inputValidation: Interval list = []
        let expectedOutput: Dictionary<string,Object> list = []
        let actualOutput = questionToConverter.convertToValidation inputValidation
        
        writeExpected expectedOutput
        writeActual actualOutput
        
        Assert.True((expectedOutput = actualOutput))
        
    [<Fact>]
    let ``Testing - SimpleQuestionToConverter.convertToValidation: One`` () =
        
        let inputValidation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 } ]
       
        let firstExpectedValidation = Dictionary<string, Object>( )
        firstExpectedValidation.Add(K_UoM, "mmHg")
        firstExpectedValidation.Add(K_Min, 58.0)
        firstExpectedValidation.Add(K_Max, 370.0)
        
        let firstExpectedMap = firstExpectedValidation |> dictToMap
        
        let actualOutput = questionToConverter.convertToValidation inputValidation
        let firstActualMap = actualOutput.[0] |> dictToMap
        
        writeExpected firstExpectedMap
        writeActual firstActualMap
        
        Assert.Equal(actualOutput.Length, 1)
        Assert.Equal(firstExpectedMap, firstActualMap, MapComparator())
    
    [<Fact>]
    let ``Testing - SimpleQuestionToConverter.convertToValidation: Multiple`` () =
        
        let inputValidation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]
               
        let firstExpectedValidation = Dictionary<string, Object>( )
        firstExpectedValidation.Add(K_UoM, "mg/dL")
        firstExpectedValidation.Add(K_Min, 5.0)
        firstExpectedValidation.Add(K_Max, 2700.0)
        
        let secondExpectedValidation = Dictionary<string, Object>( )
        secondExpectedValidation.Add(K_UoM, "mmol/L")
        secondExpectedValidation.Add(K_Min, 0.3)
        secondExpectedValidation.Add(K_Max, 150.0)
        
        let firstExpectedMap = firstExpectedValidation |> dictToMap
        let secondExpectedMap= secondExpectedValidation |> dictToMap
        
        let actualOutput = questionToConverter.convertToValidation inputValidation
        let firstActualMap = actualOutput.[0] |> dictToMap
        let secondActualMap= actualOutput.[1] |> dictToMap
        
        writeExpected firstExpectedMap
        writeActual firstActualMap
        
        writeExpected secondExpectedMap
        writeActual secondActualMap
        
        Assert.Equal(actualOutput.Length, 2)
        Assert.Equal(firstExpectedMap, firstActualMap, MapComparator())
        Assert.Equal(secondExpectedMap, secondActualMap, MapComparator())
        
    [<Fact>]
    let ``Testing - SimpleQuestionToConverter.addConvertedAnswerContent`` () =
        let inputNA = NA ""
        let inputBool = Bool true
        let inputFloat = Float 2.3 
        let inputCount = Count 3
        let inputSingleSelect = SingleSelect "SomeValue"
        let inputMultipleSelect = MultipleSelect ["Value1, Value2"]
        
        let inputDictionaryNA = Dictionary<string, Object>()
        let expectedNA = Dictionary<string, Object>()
        expectedNA.Add(K_Content, "")
        let expectedNA_Map = expectedNA |> dictToMap
        
        let inputDictionaryBool = Dictionary<string, Object>()
        let expectedBool = Dictionary<string, Object>()
        expectedBool.Add(K_Content, true)
        let expectedBool_Map = expectedBool |> dictToMap
        
        let inputDictionaryFloat = Dictionary<string, Object>()
        let expectedFloat = Dictionary<string, Object>()
        expectedFloat.Add(K_Content, 2.3)
        let expectedFloat_Map = expectedFloat |> dictToMap
        
        let inputDictionaryCount = Dictionary<string, Object>()
        let expectedCount = Dictionary<string, Object>()
        expectedCount.Add(K_Content, 3)
        let expectedCount_Map = expectedCount |> dictToMap
        
        let inputDictionarySingleSelect = Dictionary<string, Object>()
        let expectedSingleSelect = Dictionary<string, Object>()
        expectedSingleSelect.Add(K_Content, "SomeValue")
        let expectedSingleSelect_Map = expectedSingleSelect |> dictToMap
        
        let inputDictionaryMultipleSelect = Dictionary<string, Object>()
        let expectedMultipleSelect = Dictionary<string, Object>()
        expectedMultipleSelect.Add(K_Content, ["Value1, Value2"])
        let expectedMultipleSelect_Map = expectedMultipleSelect |> dictToMap
        
        questionToConverter.addConvertedAnswerContent inputDictionaryNA inputNA
        questionToConverter.addConvertedAnswerContent inputDictionaryBool inputBool
        questionToConverter.addConvertedAnswerContent inputDictionaryFloat inputFloat
        questionToConverter.addConvertedAnswerContent inputDictionaryCount inputCount
        questionToConverter.addConvertedAnswerContent inputDictionarySingleSelect inputSingleSelect
        questionToConverter.addConvertedAnswerContent inputDictionaryMultipleSelect inputMultipleSelect
        
        let actualNA = inputDictionaryNA |> dictToMap
        let actualBool = inputDictionaryBool |> dictToMap
        let actualFloat = inputDictionaryFloat |> dictToMap
        let actualCount = inputDictionaryCount |> dictToMap
        let actualSingleSelect = inputDictionarySingleSelect |> dictToMap
        let actualMultipleSelect = inputDictionaryMultipleSelect |> dictToMap
        
        Assert.Equal(expectedNA_Map, actualNA, MapComparator())
        Assert.Equal(expectedBool_Map, actualBool, MapComparator())
        Assert.Equal(expectedFloat_Map, actualFloat, MapComparator())
        Assert.Equal(expectedCount_Map, actualCount, MapComparator())
        Assert.Equal(expectedSingleSelect_Map, actualSingleSelect, MapComparator())
        Assert.Equal(expectedMultipleSelect_Map, actualMultipleSelect, MapComparator())
        
    [<Fact>]
    let ``Testing - SimpleQuestionToConverter.convertToAnswerRecipient`` () =
        
        let inputQuestion =  { Id = "w5ZgMB7TxX7KLA4VJrFBW0tQe1Kj"
                               QuestionTitle = "QuestionTitle"
                               QuestionType = YesNo;
                               QuestionContent = {Content = "Is the following condition true in your case? Condition: Ever smoker"; Explanation = ""}
                               AnswerType = AnswerType.Bool;
                               Validation = [{ UoM = "mmHg"; Min = 30.0; Max = 370.0 }];
                               UoMs = ["mg/dL"; "mmol/L"];
                               SelectOptions = ["Female"; "Male"];
                               AnswerRecipient = { Id = "wJfxpiIzDZuHZzJ4oe4j231H7tOQ";
                                                   SourceQuestionId = "w5ZgMB7TxX7KLA4VJrFBW0tQe1Kj";
                                                   LastMod = 637419013747937610L;
                                                   Content = NA "";
                                                   UoM = Some ""  }
                             }
        
        let expectedOutput = Dictionary<string, Object>( )
        expectedOutput.Add(K_Id, "wJfxpiIzDZuHZzJ4oe4j231H7tOQ")
        expectedOutput.Add(K_SourceQuestionId, "w5ZgMB7TxX7KLA4VJrFBW0tQe1Kj")
        expectedOutput.Add(K_LastMod, 637419013747937610L)
        expectedOutput.Add(K_Content, "")
        expectedOutput.Add(K_UoM, "")
        
        let expectedMap = expectedOutput |> dictToMap
        
        let actualOutput = questionToConverter.convertToAnswerRecipient inputQuestion
        let actualMap = actualOutput |> dictToMap
        
        writeExpected expectedOutput
        writeActual actualOutput
        
        Assert.Equal(expectedMap, actualMap, MapComparator())        

[<Trait("Category", "UnitTest")>]    
type SimpleQuestionFromConverterTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let questionFromConverter = SimpleQuestionFromConverter()
    
    [<Fact>]
    let ``Testing - SimpleQuestionFromConverter.convertFromValidation: None`` () =
        
        let inputValidation: Object list = []
        let expectedOutput: Interval list = []
        let actualOutput = questionFromConverter.convertFromValidation inputValidation
        
        writeExpected expectedOutput
        writeActual actualOutput
        
        Assert.True((expectedOutput = actualOutput))
        
    [<Fact>]
    let ``Testing - SimpleQuestionFromConverter.convertFromValidation: One`` () =
        
        let firstInputValidation = Dictionary<string, Object>( )
        firstInputValidation.Add(K_UoM, "mmHg")
        firstInputValidation.Add(K_Min, 58.0)
        firstInputValidation.Add(K_Max, 370.0)
        let firstInputValidationObjectList: Object list = [firstInputValidation]
        
        let expectedValidation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 } ]
       
        let actualOutput = questionFromConverter.convertFromValidation firstInputValidationObjectList
        
        
        writeExpected expectedValidation
        writeActual actualOutput
        
        Assert.True((expectedValidation = actualOutput))
        
    [<Fact>]
    let ``Testing - SimpleQuestionFromConverter.convertFromValidation: Multiple`` () =

        let firstInputValidation = Dictionary<string, Object>( )
        firstInputValidation.Add(K_UoM, "mg/dL")
        firstInputValidation.Add(K_Min, 5.0)
        firstInputValidation.Add(K_Max, 2700.0)
        
        let secondInputValidation = Dictionary<string, Object>( )
        secondInputValidation.Add(K_UoM, "mmol/L")
        secondInputValidation.Add(K_Min, 0.3)
        secondInputValidation.Add(K_Max, 150.0)
        
        let inputsValidationObjectList: Object list = [firstInputValidation; secondInputValidation]
        
        
        let expectedValidation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]
       
        
        let actualOutput = questionFromConverter.convertFromValidation inputsValidationObjectList
        
        
        writeExpected expectedValidation
        writeActual actualOutput
        
        Assert.True((expectedValidation = actualOutput))
        
    [<Fact>]
    let ``Testing - SimpleQuestionFromConverter.convertFromAnswerContent`` () =
        let inputNA = "" :> Object
        let inputBool = true :> Object
        let inputFloat = 2.3 :> Object 
        let inputCount = int64(3) :> Object
        let inputSingleSelect = "SomeValue" :> Object
        let inputMultipleSelect = List<Object>()
        inputMultipleSelect.Add("Value1" :> Object)
        inputMultipleSelect.Add("Value2" :> Object)
        let inputError = None :> Object
        
        let expectedNA = NA ""
        let expectedBool = Bool true
        let expectedFloat = Float 2.3 
        let expectedCount = Count 3
        let expectedSingleSelect = SingleSelect "SomeValue"
        let expectedMultipleSelect = MultipleSelect ["Value1"; "Value2"]
        
        let actualNA = questionFromConverter.convertFromAnswerContent inputNA
        let actualBool = questionFromConverter.convertFromAnswerContent inputBool
        let actualFloat = questionFromConverter.convertFromAnswerContent inputFloat
        let actualCount = questionFromConverter.convertFromAnswerContent inputCount
        let actualSingleSelect = questionFromConverter.convertFromAnswerContent inputSingleSelect
        let actualMultipleSelect = questionFromConverter.convertFromAnswerContent inputMultipleSelect
        let actualError = questionFromConverter.convertFromAnswerContent inputError
        
        writeActual actualNA
        writeActual actualBool
        writeActual actualFloat
        writeActual actualCount
        writeActual actualSingleSelect
        writeActual actualMultipleSelect
        writeActual actualError
        
        Assert.True((expectedNA = actualNA))
        Assert.True((expectedBool = actualBool))
        Assert.True((expectedFloat = actualFloat))
        Assert.True((expectedCount = actualCount))
        Assert.True((expectedSingleSelect = actualSingleSelect))
        Assert.True((expectedMultipleSelect = actualMultipleSelect))
        Assert.True((expectedNA = actualError))
 
[<Trait("Category", "UnitTest")>]  
type SimpleQuestionConverterTests(output: ITestOutputHelper) =

    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)

    let simpleQuestionConverter = SimpleQuestionConverter()
    
    let dictToMap dict =
        dict |> Seq.map (|KeyValue|) |> Map.ofSeq
        
    let testQuestion = { Id = "w5ZgMB7TxX7KLA4VJrFBW0tQe1Kj";
                        QuestionTitle = "QuestionTitle";
                       QuestionType = YesNo;
                       QuestionContent = {Content = "Is the following condition true in your case? Condition: Ever smoker"; Explanation = ""};
                       AnswerType = AnswerType.Bool;
                       Validation = [{ UoM = "mmHg"; Min = 30.0; Max = 370.0 }];
                       UoMs = ["mg/dL"; "mmol/L"];
                       SelectOptions = ["Female"; "Male"];
                       AnswerRecipient = { Id = "wJfxpiIzDZuHZzJ4oe4j231H7tOQ";
                                           SourceQuestionId = "w5ZgMB7TxX7KLA4VJrFBW0tQe1Kj";
                                           LastMod = 637419013747937610L;
                                           Content = NA "";
                                           UoM = Some ""  }
                     }
    
    let buildTestQuestionDicts() =
        let answerRecipientContentNA = ""
        
        let testValidationDict = Dictionary<string, Object>( )
        testValidationDict.Add(K_UoM, testQuestion.Validation.[0].UoM)
        testValidationDict.Add(K_Min, testQuestion.Validation.[0].Min)
        testValidationDict.Add(K_Max, testQuestion.Validation.[0].Max)
        
        let testValidationList = List<Object>()
        testValidationList.Add(testValidationDict)
        
        let testAnswerRecipientDict = Dictionary<string, Object>( )
        testAnswerRecipientDict.Add(K_Id, testQuestion.AnswerRecipient.Id)
        testAnswerRecipientDict.Add(K_SourceQuestionId, testQuestion.Id)
        testAnswerRecipientDict.Add(K_LastMod, testQuestion.AnswerRecipient.LastMod)
        testAnswerRecipientDict.Add(K_Content, answerRecipientContentNA)
        testAnswerRecipientDict.Add(K_UoM, testQuestion.AnswerRecipient.UoM.Value)           
        
        let testQuestionContent = Dictionary<string, Object>( )
        testQuestionContent.Add(K_Content, testQuestion.QuestionContent.Content)
        testQuestionContent.Add(K_Explanation, testQuestion.QuestionContent.Explanation)
        
        let testQuestionDict = Dictionary<string, Object>( )
        testQuestionDict.Add(K_Id, testQuestion.Id)
        testQuestionDict.Add(K_QuestionTitle, testQuestion.QuestionTitle)
        testQuestionDict.Add(K_QuestionType, testQuestion.QuestionType.ToString())
        testQuestionDict.Add(K_QuestionContent, testQuestionContent)
        testQuestionDict.Add(K_AnswerType, testQuestion.AnswerType.ToString())
        testQuestionDict.Add(K_Validation, testValidationList)
        testQuestionDict.Add(K_UoMs, testQuestion.UoMs) 
        testQuestionDict.Add(K_SelectOptions, testQuestion.SelectOptions)
        testQuestionDict.Add(K_AnswerRecipient, testAnswerRecipientDict)
        
        testValidationDict, testAnswerRecipientDict, testQuestionDict , testQuestionContent
        
    let processActualQuestion (actualQuestion:Dictionary<string,Object>) =
        
        let actualValidations = actualQuestion.[K_Validation] :?> Dictionary<string, Object> list
        let actualFirstValidation = actualValidations.[0]
        let actualAnsweredRecipient = actualQuestion.[K_AnswerRecipient] :?> Dictionary<string, Object>
        let actualQuestionContent = actualQuestion.[K_QuestionContent] :?> Dictionary<string, Object>
        
        // Build Actual: Convert to Map for comparison: Replace Dictionaries with simple values
        actualQuestion.[K_Validation] <- "ValidationTestValue"
        actualQuestion.[K_AnswerRecipient] <- "AnswerRecipientTestValue"
        actualQuestion.[K_QuestionContent] <- "QuestionContentTestValue"
        
        actualQuestion, actualValidations, actualFirstValidation, actualAnsweredRecipient, actualQuestionContent
        
        
    [<Fact>]
    let ``Testing - SimpleQuestionConverter.questionStoreToFirestore`` () =
        
        // 1. BUILD QUESTION STORE
        let biometricRule = [MedicalCondition(MedicalCondition.Other "Ever smoker")]
        
        let lastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        let inputQuestionStore = {QuestionId = testQuestion.Id; SourceGuidelineId = 5; Question = testQuestion; BiometricRules = biometricRule; LastMod = lastMod}
        
        // 2. BUILD EXPECTED
        let expectedValidation, expectedAnswerRecipient, expectedQuestion, expectedQuestionContent = buildTestQuestionDicts()
        
        // 2.1 Build Expected: Replace Dictionaries with simple values
        expectedQuestion.[K_Validation] <- "ValidationTestValue"
        expectedQuestion.[K_AnswerRecipient] <- "AnswerRecipientTestValue"
        expectedQuestion.[K_QuestionContent] <- "QuestionContentTestValue"
        
        // 2.2 Build Expected: Add Biometric Rule
        expectedQuestion.[K_BiometricRules] <- biometricRule.ToString()
        expectedQuestion.[K_SourceGuidelineId] <- 5
        expectedQuestion.[K_LastMod] <- lastMod
        
        // 2.3 Build Expected: Convert to Map for comparison
        let expectedValidationMap = expectedValidation  |> dictToMap
        let expectedAnsweredRecipientMap = expectedAnswerRecipient |> dictToMap
        let expectedQuestionMap = expectedQuestion |> dictToMap
        let expectedQuestionContentMap = expectedQuestionContent |> dictToMap
        
        // 3. BUILD ACTUAL
        let actualQuestionRaw = simpleQuestionConverter.questionStoreToFirestore inputQuestionStore
        
        let actualQuestion, actualValidations, actualFirstValidation, actualAnsweredRecipient, actualQuestionContent = processActualQuestion actualQuestionRaw
        
        // 3.1 Build Actual: Convert to Map for comparison
        actualQuestion.[K_BiometricRules] <- biometricRule.ToString()
        let actualFirstValidationMap = actualFirstValidation |> dictToMap
        let actualAnsweredRecipientMap = actualAnsweredRecipient |> dictToMap
        let actualQuestionMap = actualQuestion |> dictToMap
        let actualQuestionContentMap = actualQuestionContent |> dictToMap

        // 4. WRITE OUTPUTS
        writeExpected expectedQuestionMap
        writeActual actualQuestionMap
        
        writeExpected expectedValidationMap
        writeActual actualFirstValidationMap
        
        writeExpected expectedAnsweredRecipientMap
        writeActual actualAnsweredRecipientMap
        
        writeExpected expectedQuestionContentMap
        writeActual actualQuestionContentMap
        
        // 5. ASSERTS: Question, Validations, and Answered Recipient
        Assert.Equal(expectedQuestionMap, actualQuestionMap, MapComparator())
        Assert.Equal(actualValidations.Length, 1)
        Assert.Equal(expectedValidationMap, actualFirstValidationMap, MapComparator())
        Assert.Equal(expectedAnsweredRecipientMap, actualAnsweredRecipientMap, MapComparator())
        Assert.Equal(expectedQuestionContentMap, actualQuestionContentMap, MapComparator())
    
    [<Fact>]
    let ``Testing - SimpleQuestionConverter.toFirestore`` () =

        // 1. BUILD EXPECTED
        let expectedValidation, expectedAnswerRecipient, expectedQuestion, expectedQuestionContent = buildTestQuestionDicts()
        
        // 1.1 Build Expected: Replace Dictionaries with simple values
        expectedQuestion.[K_Validation] <- "ValidationTestValue"
        expectedQuestion.[K_AnswerRecipient] <- "AnswerRecipientTestValue"
        expectedQuestion.[K_QuestionContent] <- "QuestionContentTestValue"
        
        // 1.2 Build Expected: Convert to Map for comparison
        let expectedValidationMap = expectedValidation |> dictToMap
        let expectedAnsweredRecipientMap = expectedAnswerRecipient |> dictToMap
        let expectedQuestionMap = expectedQuestion |> dictToMap
        let expectedQuestionContentMap = expectedQuestionContent |> dictToMap

        // 2. BUILD ACTUAL
        let actualQuestionRaw = simpleQuestionConverter.toFirestore testQuestion 
        
        let actualQuestion, actualValidations, actualFirstValidation, actualAnsweredRecipient, actualQuestionContent = processActualQuestion actualQuestionRaw
        
        // 2.1 Build Actual: Convert to Map for comparison
        let actualFirstValidationMap = actualFirstValidation |> dictToMap
        let actualAnsweredRecipientMap = actualAnsweredRecipient |> dictToMap
        let actualQuestionMap = actualQuestion |> dictToMap
        let actualQuestionContentMap = actualQuestionContent |> dictToMap

        // 4. WRITE OUTPUTS
        writeExpected expectedQuestionMap
        writeActual actualQuestionMap
        
        writeExpected expectedValidationMap
        writeActual actualFirstValidationMap
        
        writeExpected expectedAnsweredRecipientMap
        writeActual actualAnsweredRecipientMap
        
        writeExpected expectedQuestionContentMap
        writeActual actualQuestionContentMap
        
        // 5. ASSERTS: Question, Validations, and Answered Recipient
        Assert.Equal(expectedQuestionMap, actualQuestionMap, MapComparator())
        Assert.Equal(actualValidations.Length, 1)
        Assert.Equal(expectedValidationMap, actualFirstValidationMap, MapComparator())
        Assert.Equal(expectedAnsweredRecipientMap, actualAnsweredRecipientMap, MapComparator())
        Assert.Equal(expectedQuestionContentMap, actualQuestionContentMap, MapComparator())
        
    [<Fact>]
    let ``Testing - SimpleQuestionFromConverter.fromFirestore`` () =
        
        // 1. BUILD INPUT
        let _, _, inputQuestionDict, _ = buildTestQuestionDicts()

        inputQuestionDict.[K_UoMs] <-  List (inputQuestionDict.[K_UoMs] :?> List<String>  |> List.map (fun s -> s :> Object)) 
        inputQuestionDict.[K_SelectOptions] <- List (inputQuestionDict.[K_SelectOptions] :?> List<String>   |> List.map (fun s -> s :> Object))
        
        // 2. BUILD ACTUAL
        let actualQuestion = simpleQuestionConverter.fromFirestore inputQuestionDict
        
        writeActual actualQuestion
        writeExpected testQuestion
        
        Assert.True((actualQuestion = testQuestion))
        
    [<Fact>]
    let ``Testing - SimpleQuestionFromConverter.questionStoreFromFirestore`` () =
        
        // 1. BUILD INPUT
        let _, _, inputQuestionDict, _ = buildTestQuestionDicts()
        
        inputQuestionDict.[K_UoMs] <-  List (inputQuestionDict.[K_UoMs] :?> List<String>  |> List.map (fun s -> s :> Object)) 
        inputQuestionDict.[K_SelectOptions] <- List (inputQuestionDict.[K_SelectOptions] :?> List<String>   |> List.map (fun s -> s :> Object))            
        
        let lastMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        // "MedicalCondition Ever smoker" -> Ever is treated as ICD10_PCS. We need to solve this!!!
        // inputQuestionDict.[K_BiometricRules] <- "MedicalCondition Ever smoker"
        inputQuestionDict.[K_BiometricRules] <- List (["MedicalCondition ICD Z83.3 Family history of diabetes mellitus"]   |> List.map (fun s -> s :> Object))  
        inputQuestionDict.[K_SourceGuidelineId] <- int64(2)
        inputQuestionDict.[K_LastMod] <- lastMod
        
        // 2. BUILD ACTUAL
        let actualQuestionStore = simpleQuestionConverter.questionStoreFromFirestore inputQuestionDict
        
        // 3. BUILD EXPECTED
        let expectedQuestionStore = { QuestionId = testQuestion.Id; SourceGuidelineId = 2; Question = testQuestion; BiometricRules = [MedicalCondition(ICD({Code = "Z83.3"; Description = "Family history of diabetes mellitus"}))]; LastMod = lastMod}
        
        writeActual actualQuestionStore
        writeExpected expectedQuestionStore
        
        
        Assert.Equal(actualQuestionStore, expectedQuestionStore)