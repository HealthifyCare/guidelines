module Tests.QuestionsContentGeneration

open System
open Guidelines.Questions
open Guidelines.Types
open Xunit
open Xunit.Abstractions
open Guidelines
open MultipleQuestionContent
open SingleQuestionContent
open GuidelinesGlobal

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
                                       MedicalCondition(ICD { Code = "I10"; Description = "Essential (primary) hypertension" })]
                                      [MedicalCondition(MedicalCondition.Other "Lynch Syndrome")
                                       MedicalCondition(ICD { Code = "D12"; Description = "Benign neoplasm of colon, rectum, anus and anal canal" })
                                       MedicalCondition(ICD { Code = "Z85.03"; Description = "Personal history of malignant neoplasm of large intestine" })
                                       MedicalCondition(ICD { Code = "Z85.04"; Description = "Personal history of malignant neoplasm of rectum, rectosigmoid junction, and anus" })
                                       MedicalCondition(ICD { Code = "C18"; Description = "Malignant neoplasm of colon" })
                                       MedicalCondition(ICD { Code = "C19"; Description = "Malignant neoplasm of rectosigmoid junction" })
                                       MedicalCondition(ICD { Code = "C20"; Description = "Malignant neoplasm of rectum" })
                                       MedicalCondition(ICD { Code = "C21"; Description = "Malignant neoplasm of anus and anal canal" })]]
        
        
        
        let inputIDs = ["q1"; "q2"; "q3"; "q4"; "q5"]
                                             
        let output = List.map2 biometricRuleToMultipleQuestion inputIDs inputMedicalConditions
        
        writeActual (output)

        Assert.True((output.[0].SelectOptions = ["Crohn's disease"; "ulcerative colitis"]))
        Assert.True((output.[1].SelectOptions = ["Lynch syndrome or familial adenomatous polyposis"; "colorectal cancer"]))
        Assert.True((output.[2].SelectOptions = ["gestational diabetes"; "polycystic ovarian syndrome"]))
        Assert.True((output.[3].SelectOptions = ["vascular aneurysms"; "coronary atherosclerosis";
                                                 "any disease involving your brain vessels"; "atherosclerosis";
                                                 "high levels of cholesterol in your blood";
                                                 "high blood pressure"]))
        Assert.True((output.[4].SelectOptions = ["Lynch Syndrome";
                                                 "benign neoplasm of colon, rectum, anus and anal canal";
                                                 "malignant neoplasm of large intestine";
                                                 "malignant neoplasm of rectum, rectosigmoid junction, and anus";
                                                 "malignant neoplasm of colon";
                                                 "malignant neoplasm of rectosigmoid junction";
                                                 "malignant neoplasm of rectum";
                                                 "malignant neoplasm of anus and anal canal"]))
        
//        let idx = array.FindIndex(MSQ_BACK, fun row -> (row.``Option 1`` = inputMedicalConditions.[4].[0].ToString()) &&
//                                                       (row.``Option 2`` = inputMedicalConditions.[4].[1].ToString()) &&
//                                                       (row.``Option 3`` = inputMedicalConditions.[4].[2].ToString()) &&
//                                                       (row.``Option 4`` = inputMedicalConditions.[4].[3].ToString()) &&
//                                                       (row.``Option 5`` = inputMedicalConditions.[4].[4].ToString()) &&
//                                                       (row.``Option 6`` = inputMedicalConditions.[4].[5].ToString()) &&
//                                                       (row.``Option 7`` = inputMedicalConditions.[4].[6].ToString()) &&
//                                                       (row.``Option 8`` = inputMedicalConditions.[4].[7].ToString()))
//        writeActual idx
        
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