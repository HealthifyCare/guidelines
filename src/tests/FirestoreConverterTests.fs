module FirestoreConverterTests

open System
open System.Collections.Generic
open FSharpPlus
open FSharpPlus.Data
open Xunit
open Xunit.Abstractions

open Guidelines
open Questions
open FirestoreConverters

type MapComparator() =
    interface IEqualityComparer<Map<string, Object>> with
        member this.Equals (x, y) =
            x = y
            
        member this.GetHashCode x =
            raise (NotImplementedException())

type FirestoreConvertersTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let dictToMap dict =
        dict |> Seq.map (|KeyValue|) |> Map.ofSeq
    
    let questionConverter = SimpleQuestionConverter()
    
    [<Fact>]
    let ``Testing - SimpleQuestionConverter.convertToValidation: None`` () =
        let inputValidation: Interval list = []
        let expectedOutput: Dictionary<string,Object> list = []
        let actualOutput = questionConverter.convertToValidation inputValidation
        
        writeExpected expectedOutput
        writeActual actualOutput
        
        Assert.True((expectedOutput = actualOutput))
        
    [<Fact>]
    let ``Testing - SimpleQuestionConverter.convertToValidation: One`` () =
        
        let inputValidation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 } ]
       
        let firstExpectedValidation = Dictionary<string, Object>( )
        firstExpectedValidation.Add("UoM", "mmHg")
        firstExpectedValidation.Add("Min", 58.0)
        firstExpectedValidation.Add("Max", 370.0)
        
        let firstExpectedMap = firstExpectedValidation |> dictToMap
        
        let actualOutput = questionConverter.convertToValidation inputValidation
        let firstActualMap = actualOutput.[0] |> dictToMap
        
        writeExpected firstExpectedMap
        writeActual firstActualMap
        
        Assert.Equal(actualOutput.Length, 1)
        Assert.Equal(firstExpectedMap, firstActualMap, MapComparator())
    
    [<Fact>]
    let ``Testing - SimpleQuestionConverter.convertToValidation: Multiple`` () =
        
        let inputValidation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]
               
        let firstExpectedValidation = Dictionary<string, Object>( )
        firstExpectedValidation.Add("UoM", "mg/dL")
        firstExpectedValidation.Add("Min", 5.0)
        firstExpectedValidation.Add("Max", 2700.0)
        
        let secondExpectedValidation = Dictionary<string, Object>( )
        secondExpectedValidation.Add("UoM", "mmol/L")
        secondExpectedValidation.Add("Min", 0.3)
        secondExpectedValidation.Add("Max", 150.0)
        
        let firstExpectedMap = firstExpectedValidation |> dictToMap
        let secondExpectedMap= secondExpectedValidation |> dictToMap
        
        let actualOutput = questionConverter.convertToValidation inputValidation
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
    let ``Testing - SimpleQuestionConverter.convertFromValidation: None`` () =
        
        let inputValidation: Object list = []
        let expectedOutput: Interval list = []
        let actualOutput = questionConverter.convertFromValidation inputValidation
        
        writeExpected expectedOutput
        writeActual actualOutput
        
        Assert.True((expectedOutput = actualOutput))
        
    [<Fact>]
    let ``Testing - SimpleQuestionConverter.convertFromValidation: One`` () =
        
        let firstInputValidation = Dictionary<string, Object>( )
        firstInputValidation.Add("UoM", "mmHg")
        firstInputValidation.Add("Min", 58.0)
        firstInputValidation.Add("Max", 370.0)
        let firstInputValidationObjectList: Object list = [firstInputValidation]
        
        let expectedValidation = [ { UoM = "mmHg"; Min = 58.0; Max = 370.0 } ]
       
        let actualOutput = questionConverter.convertFromValidation firstInputValidationObjectList
        
        
        writeExpected expectedValidation
        writeActual actualOutput
        
        Assert.True((expectedValidation = actualOutput))
        
    [<Fact>]
    let ``Testing - SimpleQuestionConverter.convertFromValidation: Multiple`` () =

        let firstInputValidation = Dictionary<string, Object>( )
        firstInputValidation.Add("UoM", "mg/dL")
        firstInputValidation.Add("Min", 5.0)
        firstInputValidation.Add("Max", 2700.0)
        
        let secondInputValidation = Dictionary<string, Object>( )
        secondInputValidation.Add("UoM", "mmol/L")
        secondInputValidation.Add("Min", 0.3)
        secondInputValidation.Add("Max", 150.0)
        
        let inputsValidationObjectList: Object list = [firstInputValidation; secondInputValidation]
        
        
        let expectedValidation = [ {UoM = "mg/dL"; Min = 5.0; Max = 2700.0}; {UoM = "mmol/L"; Min = 0.3; Max = 150.0} ]
       
        
        let actualOutput = questionConverter.convertFromValidation inputsValidationObjectList
        
        
        writeExpected expectedValidation
        writeActual actualOutput
        
        Assert.True((expectedValidation = actualOutput))
        
    [<Fact>]
    let ``Testing - SimpleQuestionConverter.addConvertedAnswerContent`` () =
        let inputNA = NA ""
        let inputBool = Bool true
        let inputFloat = Float 2.3 
        let inputCount = Count 3
        let inputSingleSelect = SingleSelect "SomeValue"
        let inputMultipleSelect = MultipleSelect ["Value1, Value2"]
        
        let contentKey = "Content"
        
        let inputDictionaryNA = Dictionary<string, Object>()
        let expectedNA = Dictionary<string, Object>()
        expectedNA.Add(contentKey, "")
        let expectedNA_Map = expectedNA |> dictToMap
        
        let inputDictionaryBool = Dictionary<string, Object>()
        let expectedBool = Dictionary<string, Object>()
        expectedBool.Add(contentKey, true)
        let expectedBool_Map = expectedBool |> dictToMap
        
        let inputDictionaryFloat = Dictionary<string, Object>()
        let expectedFloat = Dictionary<string, Object>()
        expectedFloat.Add(contentKey, 2.3)
        let expectedFloat_Map = expectedFloat |> dictToMap
        
        let inputDictionaryCount = Dictionary<string, Object>()
        let expectedCount = Dictionary<string, Object>()
        expectedCount.Add(contentKey, 3)
        let expectedCount_Map = expectedCount |> dictToMap
        
        let inputDictionarySingleSelect = Dictionary<string, Object>()
        let expectedSingleSelect = Dictionary<string, Object>()
        expectedSingleSelect.Add(contentKey, "SomeValue")
        let expectedSingleSelect_Map = expectedSingleSelect |> dictToMap
        
        let inputDictionaryMultipleSelect = Dictionary<string, Object>()
        let expectedMultipleSelect = Dictionary<string, Object>()
        expectedMultipleSelect.Add(contentKey, ["Value1, Value2"])
        let expectedMultipleSelect_Map = expectedMultipleSelect |> dictToMap
        
        questionConverter.addConvertedAnswerContent inputDictionaryNA inputNA
        questionConverter.addConvertedAnswerContent inputDictionaryBool inputBool
        questionConverter.addConvertedAnswerContent inputDictionaryFloat inputFloat
        questionConverter.addConvertedAnswerContent inputDictionaryCount inputCount
        questionConverter.addConvertedAnswerContent inputDictionarySingleSelect inputSingleSelect
        questionConverter.addConvertedAnswerContent inputDictionaryMultipleSelect inputMultipleSelect
        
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
    let ``Testing - SimpleQuestionConverter.convertFromAnswerContent`` () =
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
        
        let actualNA = questionConverter.convertFromAnswerContent inputNA
        let actualBool = questionConverter.convertFromAnswerContent inputBool
        let actualFloat = questionConverter.convertFromAnswerContent inputFloat
        let actualCount = questionConverter.convertFromAnswerContent inputCount
        let actualSingleSelect = questionConverter.convertFromAnswerContent inputSingleSelect
        let actualMultipleSelect = questionConverter.convertFromAnswerContent inputMultipleSelect
        let actualError = questionConverter.convertFromAnswerContent inputError
        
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

    [<Fact>]
    let ``Testing - SimpleQuestionConverter.convertAnswerRecipient`` () =
        
        let inputQuestion =  { Id = "w5ZgMB7TxX7KLA4VJrFBW0tQe1Kj";
                               QuestionType = YesNo;
                               Content = "Is the following condition true in your case? Condition: Ever smoker";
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
        expectedOutput.Add("Id", "wJfxpiIzDZuHZzJ4oe4j231H7tOQ")
        expectedOutput.Add("SourceQuestionId", "w5ZgMB7TxX7KLA4VJrFBW0tQe1Kj")
        expectedOutput.Add("LastMod", 637419013747937610L)
        expectedOutput.Add("Content", "")
        expectedOutput.Add("UoM", Some "")
        
        let expectedMap = expectedOutput |> dictToMap
        
        let actualOutput = questionConverter.convertToAnswerRecipient inputQuestion
        let actualMap = actualOutput |> dictToMap
        
        writeExpected expectedOutput
        writeActual actualOutput
        
        Assert.Equal(expectedMap, actualMap, MapComparator())        
            
    [<Fact>]
    let ``Testing - SimpleQuestionConverter.toFirestore`` () =
                
        // 1. BUILD INPUT QUESTION
        let inputQuestion =  { Id = "w5ZgMB7TxX7KLA4VJrFBW0tQe1Kj";
                       QuestionType = YesNo;
                       Content = "Is the following condition true in your case? Condition: Ever smoker";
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

        // 2. BUILD EXPECTED
        let expectedValidation = Dictionary<string, Object>( )
        expectedValidation.Add("UoM", "mmHg")
        expectedValidation.Add("Min", 30.0)
        expectedValidation.Add("Max", 370.0)
        
        let expectedAnswerRecipient = Dictionary<string, Object>( )
        expectedAnswerRecipient.Add("Id", inputQuestion.AnswerRecipient.Id)
        expectedAnswerRecipient.Add("SourceQuestionId", inputQuestion.Id)
        expectedAnswerRecipient.Add("LastMod", inputQuestion.AnswerRecipient.LastMod)
        expectedAnswerRecipient.Add("Content", "")
        expectedAnswerRecipient.Add("UoM", inputQuestion.AnswerRecipient.UoM)           
        
        let expectedQuestion = Dictionary<string, Object>( )
        expectedQuestion.Add("Id", inputQuestion.Id)
        expectedQuestion.Add("QuestionType", inputQuestion.QuestionType.ToString())
        expectedQuestion.Add("Content", inputQuestion.Content)
        expectedQuestion.Add("AnswerType", inputQuestion.AnswerType.ToString())
        expectedQuestion.Add("Validation", [expectedValidation])
        expectedQuestion.Add("UoMs", inputQuestion.UoMs)
        expectedQuestion.Add("SelectOptions", inputQuestion.SelectOptions)
        expectedQuestion.Add("AnswerRecipient", expectedAnswerRecipient)
        
        // 2.1 Build Expected: Convert to Map for comparison
        let expectedValidationMap = expectedValidation |> dictToMap
        let expectedAnsweredRecipientMap = expectedAnswerRecipient |> dictToMap
        
        // 2.1.1 Build Expected: Convert to Map for comparison: Replace Dictionaries with simple values
        expectedQuestion.["Validation"] <- "ValidationTestValue"
        expectedQuestion.["AnswerRecipient"] <- "AnswerRecipientTestValue"
        let expectedQuestionMap = expectedQuestion |> dictToMap

        
        // 3. BUILD ACTUAL
        let actualQuestion = questionConverter.toFirestore inputQuestion 
        let actualValidations = actualQuestion.["Validation"] :?> Dictionary<string, Object> list
        let actualFirstValidation = actualValidations.[0] :?> Dictionary<string, Object>
        let actualAnsweredRecipient = actualQuestion.["AnswerRecipient"] :?> Dictionary<string, Object>
        
        // 3.1 Build Actual: Convert to Map for comparison
        let actualFirstValidationMap = actualFirstValidation |> dictToMap
        let actualAnsweredRecipientMap = actualAnsweredRecipient |> dictToMap
        
        // 3.1.2 Build Actual: Convert to Map for comparison: Replace Dictionaries with simple values
        actualQuestion.["Validation"] <- "ValidationTestValue"
        actualQuestion.["AnswerRecipient"] <- "AnswerRecipientTestValue"
        let actualQuestionMap = actualQuestion |> dictToMap

        // 4. WRITE OUTPUTS
        writeExpected expectedQuestionMap
        writeActual actualQuestionMap
        
        // 5. ASSERTS: Question, Validations, and Answered Recipient
        Assert.Equal(expectedQuestionMap, actualQuestionMap, MapComparator())
        Assert.Equal(actualValidations.Length, 1)
        Assert.Equal(expectedValidationMap, actualFirstValidationMap, MapComparator())
        Assert.Equal(expectedAnsweredRecipientMap, actualAnsweredRecipientMap, MapComparator())
        
    [<Fact>]
    let ``Testing - SimpleQuestionConverter.fromFirestore`` () =
        
        let answerRecipientNA = ""
        let answerRecipientUoM = ""
        
        // 1. BUILD EXPECTED
        let expectedQuestion =  { Id = "w5ZgMB7TxX7KLA4VJrFBW0tQe1Kj";
                       QuestionType = YesNo;
                       Content = "Is the following condition true in your case? Condition: Ever smoker";
                       AnswerType = AnswerType.Bool;
                       Validation = [{ UoM = "mmHg"; Min = 30.0; Max = 370.0 }];
                       UoMs = ["mg/dL"; "mmol/L"];
                       SelectOptions = ["Female"; "Male"];
                       AnswerRecipient = { Id = "wJfxpiIzDZuHZzJ4oe4j231H7tOQ";
                                           SourceQuestionId = "w5ZgMB7TxX7KLA4VJrFBW0tQe1Kj";
                                           LastMod = 637419013747937610L;
                                           Content = NA answerRecipientNA;
                                           UoM = Some answerRecipientUoM  }
                     }

        // 2. BUILD INPUT
        let inputValidation = Dictionary<string, Object>( )
        inputValidation.Add("UoM", "mmHg")
        inputValidation.Add("Min", 30.0)
        inputValidation.Add("Max", 370.0)
        
        let inputValidationList = List<Object>()
        inputValidationList.Add(inputValidation)
        
        let inputUoMs = List<Object>()
        inputUoMs.Add("mg/dL")
        inputUoMs.Add("mmol/L")
        
        let inputSelectOptions = List<Object>()
        inputSelectOptions.Add("Female")
        inputSelectOptions.Add("Male")
        
        let inputAnswerRecipient = Dictionary<string, Object>( )
        inputAnswerRecipient.Add("Id", expectedQuestion.AnswerRecipient.Id)
        inputAnswerRecipient.Add("SourceQuestionId", expectedQuestion.Id)
        inputAnswerRecipient.Add("LastMod", expectedQuestion.AnswerRecipient.LastMod)
        inputAnswerRecipient.Add("Content", answerRecipientUoM)
        inputAnswerRecipient.Add("UoM", answerRecipientNA)           
        
        let inputQuestion = Dictionary<string, Object>( )
        inputQuestion.Add("Id", expectedQuestion.Id)
        inputQuestion.Add("QuestionType", expectedQuestion.QuestionType.ToString())
        inputQuestion.Add("Content", expectedQuestion.Content)
        inputQuestion.Add("AnswerType", expectedQuestion.AnswerType.ToString())
        inputQuestion.Add("Validation", inputValidationList)
        inputQuestion.Add("UoMs", inputUoMs)
        inputQuestion.Add("SelectOptions", inputSelectOptions)
        inputQuestion.Add("AnswerRecipient", inputAnswerRecipient)
        
        // 3. BUILD ACTUAL
        let actualQuestion = questionConverter.fromFirestore inputQuestion
        
        writeActual actualQuestion
        writeExpected expectedQuestion
        
        Assert.True((actualQuestion = expectedQuestion))