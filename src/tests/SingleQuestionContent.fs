module Tests.SingleQuestionContent

open Guidelines.Questions
open Xunit
open Xunit.Abstractions
open Guidelines
open SingleQuestionContent
        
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