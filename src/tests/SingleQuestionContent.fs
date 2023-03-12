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
    let writeObject object = output.WriteLine (sprintf "%A" object)
    
    [<Fact>]
    let ``Testing - contentMedicalConditionICD`` () =
        let inputICD = ["E10"; "Z80.3"]
        let inputDecription = ["bambam"; "Family history of malignant neoplasm of breast"]
        
        let actualResult = List. map2 getContentMedicalConditionICD inputICD inputDecription

        let expectedResult = [{Content = "Does the following apply to you: bambam"; Explanation = ""};
                              {Content = "Has any of your first-degree relatives ever been diagnosed with breast cancer?"; Explanation = "First-degree relatives include parent, child, or sibling."}]
        
        writeActual actualResult
        
        Assert.True((actualResult = expectedResult))
        
    [<Fact>]
    let ``Testing - contentMedicalConditionOther`` () =
        
        let inputDecription = ["bambam"; "family history of peritoneal cancer"]
        
        let actualResult = List.map getContentMedicalConditionOther inputDecription

        let expectedResult = [{Content = "Does the following apply to you: bambam"; Explanation = ""};
                              {Content = "Has any of your first-degree relatives ever suffered from peritoneal cancer?"; Explanation = "First-degree relatives include parent, child, or sibling."}]
        
        writeActual actualResult
        
        Assert.True((actualResult = expectedResult))
        
    [<Fact>]
    let ``Testing - Check all simple questions`` () =
        //This test generates all Simple Questions for all the medical conditions in the GLs, then checks if there is any
        //medical condition it could not find a question formulation for in QuestionMap. If the string with the medical
        //conditions which represent a problem is empty, then the test is passed.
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
        
        let rec extractConditions (lr: LogicalRules) =
            let rec hfun lr =
                match lr with
                | AND (a, b) -> (hfun a) @ (hfun b) 
                | OR (a, b) -> (hfun a) @ (hfun b)
                | Any rules -> []
                | All rules -> []
                | Not rule -> hfun rule
                | Singlet rule ->
                    match rule with
                    | MedicalCondition mc -> [mc]
                    | Age (c, am) -> []
                    | Glycemia (c, bm) -> []
                    | Biometric (b, c, bm) -> []
                    | Sex s -> []
                    | Score (st, c, sm) -> []
            
            lr |> hfun
        
        let medConditionsSimpleQuestions = LOGICAL_RULES |> List.collect extractConditions
        let idList = [ for condition in medConditionsSimpleQuestions -> "someID" ]
        
        let biometricRules = List.map (fun condition -> BiometricRules.MedicalCondition(condition)) medConditionsSimpleQuestions
        
        let generatedQuestions = List.map2 biometricRuleToSingleQuestion idList biometricRules
        let generatedQuestionsContent = List.map (fun question -> question.QuestionContent.Content) generatedQuestions
        
        let problemIndices = getProblemIndices generatedQuestionsContent [] -1
        
        let questionProblems = [for idx in problemIndices -> generatedQuestionsContent.[idx]]
        
        let problemMedicalConditions = [for idx in problemIndices -> medConditionsSimpleQuestions.[idx]]
        let problemQuestions = [for idx in problemIndices -> generatedQuestionsContent.[idx]]
        
        //The exceptions are the conditions related to WeightStatus for which we do not need questions, as Obesity and
        //Overweight will be determined by the UserExtender from Registration Data. The other exception conditions
        //are used in the first Multi Select Question and will be determined from that answer and then stored, so a
        //question will not pop up later in the Questionnaire related to those conditions.
        let exceptions = [ICD { Code = "E66.9"; Description = "Obesity, unspecified" }
                          ICD { Code = "E66.3"; Description = "Overweight" }
                          ICD { Code = "A53.9"; Description = "Syphilis, unspecified" }
                          ICD { Code = "B18.2"; Description = "Chronic viral hepatitis C" }
                          ICD { Code = "C61"; Description = "Malignant neoplasm of prostate" }
                          ICD { Code = "B18.1"; Description = "Chronic viral hepatitis B without delta-agent" }
                          ICD { Code = "C53.9"; Description = "Malignant neoplasm of cervix uteri, unspecified" }
                          ICD { Code = "C50"; Description = "Malignant neoplasm of breast" }]
        
        let containsAll list1 list2 =
            List.forall (fun x -> List.contains x list2) list1
            
        let checkIfAllAreExceptions = containsAll problemMedicalConditions exceptions            
       
        writeActual problemMedicalConditions
        
        Assert.True((checkIfAllAreExceptions))
        
    [<Fact>]
    let ``Testing - Check all specified biometric questions`` () =
        
        let rec getProblemIndices strings acc lastIndex =
            match strings with
            | stringsList ->
                let idxProblem = stringsList
                                 |> List.tryFindIndex (fun (question: string) ->
                                     question.Contains("Please indicate your most recent value for")) 
                match idxProblem with
                | None -> acc
                | Some idx ->
                    let after = stringsList.[idx+1..]
                    getProblemIndices after ((idx+lastIndex+1)::acc) (idx+lastIndex+1)
            | [] -> failwith "Questions list is empty"
        
        let rec extractBiometrics (lr: LogicalRules) =
            let rec hfun lr =
                match lr with
                | AND (a, b) -> (hfun a) @ (hfun b) 
                | OR (a, b) -> (hfun a) @ (hfun b)
                | Any rules -> []
                | All rules -> []
                | Not rule -> hfun rule
                | Singlet rule ->
                    match rule with
                    | MedicalCondition mc -> []
                    | Age (c, am) -> []
                    | Glycemia (c, bm) -> []
                    | Biometric (BiometricType.Specified b, c, bm) -> [(BiometricType.Specified b, c, bm)]
                    | Biometric (b, c, bm) -> []
                    | Sex s -> []
                    | Score (st, c, sm) -> []
            
            lr |> hfun
        
        let allSpecifiedBiometrics = LOGICAL_RULES |> List.collect extractBiometrics
        let idList = [ for biometric in allSpecifiedBiometrics -> "someID" ]
        
        let biometricRules = List.map (fun (b, c, bm) -> BiometricRules.Biometric((b, c, bm))) allSpecifiedBiometrics
        
        let generatedQuestions = List.map2 biometricRuleToSingleQuestion idList biometricRules
        let generatedQuestionsContent = List.map (fun question -> question.QuestionContent.Content) generatedQuestions

        let problemIndices = getProblemIndices generatedQuestionsContent [] -1
        
        let questionProblems = [for idx in problemIndices -> generatedQuestionsContent.[idx]]
        
        let problemBiometrics = [for idx in problemIndices -> allSpecifiedBiometrics.[idx]]
        let problemQuestions = [for idx in problemIndices -> generatedQuestionsContent.[idx]]
               
        Assert.True((problemBiometrics.Length <= 1))
        
    [<Fact>]
    let ``Testing - getQuestionTitleOther`` () =
        
        let inputDecription = ["Man who has sex with men"]
        
        let actualResult = List.map getQuestionTitleOther inputDecription

        let expectedResult = ["Male Sexual Intercourse"]
        
        writeActual actualResult
        
        Assert.True((actualResult = expectedResult))
        