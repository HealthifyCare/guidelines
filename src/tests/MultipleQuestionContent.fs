module Tests.MultipleQuestionContent

open Guidelines.Questions
open Guidelines.Types
open Xunit
open Xunit.Abstractions
open Guidelines
open MultipleQuestionContent
open GuidelinesGlobal

[<Trait("Category", "UnitTest")>]
type MultipleQuestionContentTests(output: ITestOutputHelper) =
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
        
    [<Fact>]
    let ``Testing - Check all multiple select questions`` () =
        
        let rec extractMsqConditions (lr: LogicalRules) =
            let rec hfun lr =
                match lr with
                | AND (a, b) -> (hfun a) @ (hfun b) 
                | OR (a, b) -> (hfun a) @ (hfun b)
                | Any rules -> [rules]
                | All rules -> []
                | Not rule -> []
                | Singlet rule -> []
            
            lr |> hfun
            
        let msqLogicalRulesSets = LOGICAL_RULES |> List.collect extractMsqConditions
        
        let unLogilcalRule = fun (LogicalRules.Singlet(lr)) -> lr 
        let unLogicalRuleList logicalRulesList = List.map unLogilcalRule logicalRulesList
        let msqConditionSets = List.map unLogicalRuleList msqLogicalRulesSets
        
        let idList = [ for conditionSet in msqLogicalRulesSets -> "someID" ]
    
        let msqContentGenerated = List.map2 biometricRuleToMultipleQuestion idList msqConditionSets
        
        writeActual msqContentGenerated
        
        Assert.True((msqContentGenerated.Length > 1))