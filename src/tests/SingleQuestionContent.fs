module Tests.SingleQuestionContent

open System
open FSharpPlus.Control
open Guidelines.Questions
open Guidelines.Types
open Xunit
open Xunit.Abstractions
open Guidelines
open SingleQuestionContent
open GuidelinesGlobal


[<Trait("Category", "UnitTest")>]
type SingleQuestionContentTests(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    [<Fact>]
    let ``Testing - contentMedicalConditionICD`` () =
        let inputICD = ["E10"; "Z80.3"]
        let inputDecription = ["bambam"; "Family history of malignant neoplasm of breast"]
        
        let actualResult = List. map2 getContentMedicalConditionICD inputICD inputDecription

        let expectedResult = [{Content = "Does the following apply to you: bambam"; Explanation = ""};
                              {Content = "Has any of your first-degree relatives been diagnosed with breast cancer?"; Explanation = "First-degree relatives include parent, child, or sibling."}]
        
        writeActual actualResult
        
        Assert.True((actualResult = expectedResult))
        
    [<Fact>]
    let ``Testing - contentMedicalConditionOther`` () =
        
        let inputDecription = ["bambam"; "family history of peritoneal cancer"]
        
        let actualResult = List.map getContentMedicalConditionOther inputDecription

        let expectedResult = [{Content = "Does the following apply to you: bambam"; Explanation = ""};
                              {Content = "Has any of your first-degree relatives suffered from peritoneal cancer?"; Explanation = ""}]
        
        writeActual actualResult
        
        Assert.True((actualResult = expectedResult))
        
    [<Fact>]
    let ``Testing - Check all simple questions`` () =
        let rec getProblemIndices strings acc lastIndex =
            match strings with
            | stringsList ->
                let idxProblem = stringsList
                                 |> List.tryFindIndex (fun (question: string) ->
                                     question.Contains("Does the following apply to you:")) 
                match idxProblem with
                | None -> acc
                | Some idx ->
                    let after = stringsList.[idx+1..]
                    getProblemIndices after ((idx+lastIndex+1)::acc) (idx+lastIndex+1)
            | [] -> failwith "Questions list is empty"
        
        let idList = [ for condition in MEDICAL_CONDITIONS -> "someID" ]
        let biometricRules = List.map (fun condition -> BiometricRules.MedicalCondition(condition)) MEDICAL_CONDITIONS
        
        let generatedQuestions = List.map2 biometricRuleToSingleQuestion idList biometricRules
        let generatedQuestionsContent = List.map (fun question -> question.QuestionContent.Content) generatedQuestions
        
        let problemIndices = getProblemIndices generatedQuestionsContent [] -1
        
        let questionProblems = [for idx in problemIndices -> generatedQuestionsContent.[idx]]
        
        //Check which medical conditions pose a problem after excluding those from Multiple Select Questions
        let problemMedicalConditions = [for idx in problemIndices -> MEDICAL_CONDITIONS.[idx]]
            //get all entries in MSQ table into a list
        let acc = []
        let msqTable = [ for row in MultiSelectQuestions_Backend -> [row::acc]]
        let msqConditions = msqTable
                            |> List.concat |> List.concat
                            |> List.map (fun tuple ->
                                [(Microsoft.FSharp.Reflection.FSharpValue.GetTupleFields tuple |> Array.toList)::acc])
                            |> List.concat |> List.concat |> List.concat
                            |> List.map (fun item -> item.ToString())
            //Check if there are questions that were not generated properly for medical conditions other than the ones
            //involved in the Multiple Select Questions                    
        let f = fun (condition: MedicalCondition) -> List.contains (condition.ToString()) msqConditions
        let remainingConditions = problemMedicalConditions |> List.filter f
       
        writeActual problemMedicalConditions 
        
        Assert.True((remainingConditions.Length = 0))
        
        