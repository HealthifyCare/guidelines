module Tests.QuestionsContentGeneration

open System
open Guidelines.Questions
open Guidelines.Types
open Xunit
open Xunit.Abstractions
open Guidelines
open MultipleQuestionContent
open SingleQuestionContent

[<Trait("Category", "UnitTest")>]
type MSQContentGeneratorTests(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    [<Fact>]
    let ``Testing - biometricRuleToMultipleQuestion`` () =
        let inputMedicalConditions = [[MedicalCondition(ICD { Code = "K50"; Description = "Crohn's disease" });
                                       MedicalCondition(ICD { Code = "K51"; Description = "Ulcerative colitis" })]
                                      [MedicalCondition(MedicalCondition.Other "Family history of Lynch Syndrome or Familial adenomatous polyposis");
                                       MedicalCondition(MedicalCondition.Other "Family history of colorectal cancer")]
                                      [MedicalCondition(ICD { Code = "Z86.32"; Description = "Personal history of gestational diabetes" });
                                       MedicalCondition(ICD { Code = "E28.2"; Description = "Polycystic ovarian syndrome" })]
                                      [MedicalCondition(MedicalCondition.Other "History of vascular aneurysms")
                                       MedicalCondition(ICD { Code = "I25.10"; Description = "Atherosclerotic heart disease of native coronary artery without angina pectoris" })
                                       MedicalCondition(ICD { Code = "I67.9"; Description = "Cerebrovascular disease, unspecified" })
                                       MedicalCondition(ICD { Code = "I70"; Description = "Atherosclerosis" })
                                       MedicalCondition(ICD { Code = "E78.00"; Description = "Pure hypercholesterolemia, unspecified" })
                                       MedicalCondition(ICD { Code = "I10"; Description = "Essential (primary) hypertension" })]]
        
        let inputIDs = ["q1"; "q2"; "q3"; "q4"]
                                             
        let output = List.map2 biometricRuleToMultipleQuestion inputIDs inputMedicalConditions
        
        writeActual (output)

        Assert.True((output.[0].SelectOptions = ["Crohn's disease"; "Ulcerative colitis"]))
        Assert.True((output.[1].SelectOptions = ["Lynch Syndrome or Familial adenomatous polyposis"; "colorectal cancer"]))
        Assert.True((output.[2].SelectOptions = ["Gestational diabetes"; "Polycystic ovarian syndrome"]))
        Assert.True((output.[3].SelectOptions = ["vascular aneurysms"
                                                 "Atherosclerotic heart disease of native coronary artery without angina pectoris";
                                                 "Cerebrovascular disease, unspecified"; "Atherosclerosis";
                                                 "Pure hypercholesterolemia, unspecified"; "Essential (primary) hypertension"]))

[<Trait("Category", "UnitTest")>]
type SimpleQuestionContentGeneratorTests(output: ITestOutputHelper) =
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