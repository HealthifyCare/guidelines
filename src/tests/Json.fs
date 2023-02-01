module Tests.Json

open System
open Fleece.Newtonsoft
open FSharpPlus
open Xunit
open Xunit.Abstractions
open Guidelines
open Types
open Questions
open BasicTypes
open TypesUtils

[<Trait("Category", "UnitTest")>]
type TypesJsonConversionTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
        
    [<Fact>]
    let ``Testing - ICD.ToJson`` () =
        
        let firstInput = {Code = "Z83.3"; Description = "Family history of diabetes mellitus"}
        let secondInput = {Code = "Z12.2"; Description = "Existing Medical Condition 2"}
        
        let firstExpected = cleanSpace """{"Code": "Z83.3","Description": "Family history of diabetes mellitus"}"""
        let secondExpected = cleanSpace """{"Code": "Z12.2", "Description": "Existing Medical Condition 2"}"""
        
        let firstActual = cleanSpace ((toJson firstInput).ToString())
        let secondActual = cleanSpace ((toJson secondInput).ToString())
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual) 
    
    [<Fact>]
    let ``Testing - ICD.FromJson`` () =
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let firstInput = cleanSpace """{"Code": "Z83.3","Description": "Family history of diabetes mellitus"}"""
        let secondInput = cleanSpace """{"Code": "Z12.2", "Description": "Existing Medical Condition 2"}"""
        
        let firstExpected = {Code = "Z83.3"; Description = "Family history of diabetes mellitus"}
        let secondExpected = {Code = "Z12.2"; Description = "Existing Medical Condition 2"}
        
        let firstActual = getType firstInput
        let secondActual = getType secondInput

        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
            
    [<Fact>]
    let ``Testing - Recommendation.ToJson`` () =
        
        let firstInput = {
            ID = ""
            Title = ""
            OneLiner = "";
            Category = Screening
            Importance = RecommendationImportance.LifeSaving
            Description = "";
            Why = "";
            What = "";
            ScreeningRisks = "";
            ScreeningBenefits = "";
            Grade = GradeA;
            Periodicity = OneTime;
            ICD = Some ({Code = "Z12.2"; Description = "Existing Medical Condition 2"});
        }
        
        let secondInput = {
            ID = ""
            Title = ""
            OneLiner = "";
            Category = Behavior;
            Importance = RecommendationImportance.LifeSaving
            Description = "";
            Why = "";
            What = "";
            ScreeningRisks = "";
            ScreeningBenefits = "";
            Grade = GradeC;
            Periodicity = EveryXYears 2;
            ICD = Some ({Code = "Z12.2"; Description = "Existing Medical Condition 2"});
        }
        
        let firstExpected = cleanSpace """{"Id":"","Title":"","OneLiner":"","Category":"Screening","Importance":"LifeSaving","Description":"","Why":"","What":"","ScreeningRisks":"","ScreeningBenefits":"","Grade":"Grade A","Periodicity":"OneTime","ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}"""
        let secondExpected = cleanSpace """{"Id":"","Title":"","OneLiner":"","Category":"Behavior","Importance":"LifeSaving","Description":"","Why":"","What":"","ScreeningRisks":"","ScreeningBenefits":"","Grade":"Grade C","Periodicity":"Every 2 Years","ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}"""
        
        let firstActual = cleanSpace ((toJson firstInput).ToString())
        let secondActual = cleanSpace ((toJson secondInput).ToString())
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        
    [<Fact>]
    let ``Testing - Recommendation.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let firstInput = cleanSpace """{"Id":"","Title":"","OneLiner":"","Category":"Screening","Importance":"LifeSaving","Description":"","Why":"","What":"","ScreeningRisks":"","ScreeningBenefits":"","Grade":"Grade A","Periodicity":"OneTime","ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}"""
        let secondInput = cleanSpace """{"Id":"","Title":"","OneLiner":"","Category":"Behavior","Importance":"LifeSaving","Description":"","Why":"","What":"","ScreeningRisks":"","ScreeningBenefits":"","Grade":"Grade C","Periodicity":"Every 2 Years","ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}"""
        
        let firstExpected = {
            ID = ""
            Title = ""
            OneLiner = "";
            Category = Screening
            Importance = RecommendationImportance.LifeSaving
            Description = "";
            Why = "";
            What = "";
            ScreeningRisks = "";
            ScreeningBenefits = "";
            Grade = GradeA;
            Periodicity = OneTime;
            ICD = Some ({Code = "Z12.2"; Description = "Existing Medical Condition 2"});
        }
        
        let secondExpected = {
            ID = ""
            Title = ""
            OneLiner = "";
            Category = Behavior;
            Importance = RecommendationImportance.LifeSaving
            Description = "";
            Why = "";
            What = "";
            ScreeningRisks = "";
            ScreeningBenefits = "";
            Grade = GradeC;
            Periodicity = EveryXYears 2;
            ICD = Some ({Code = "Z12.2"; Description = "Existing Medical Condition 2"});
        }
        
        let firstActual = getType firstInput
        let secondActual = getType secondInput
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
//        
//    [<Fact>]
//    let ``Testing - GuidelineRecommendation.ToJson`` () =
//        
//        let firstRecommendation = GuidelineRecommendation.SimpleRecommendation({
//            ID = ""
//            Title = ""
//            OneLiner = "";
//            Type = Screening;
//            Importance = RecommendationImportance.PersonalChoice;
//            Description = ""
//            Why = "";
//            What = ""
//            ScreeningRisks = "";
//            ScreeningBenefits = "";
//            Grade = GradeA;
//            Periodicity = OneTime;
//            ICD = Some ({Code = "Z12.2"; Description = "Existing Medical Condition 2"});
//        })
//        
//        let firstInput = firstRecommendation
//        
//        let secondInput = Raw "Some Text";
//        
//        let secondRecommendation = GuidelineRecommendation.SimpleRecommendation({
//            ID = "";
//            Title = ""
//            OneLiner = "";
//            Type = Behavior;
//            Importance = RecommendationImportance.PersonalChoice;
//            Description = "";
//            Why = "";
//            What = ""
//            ScreeningRisks = "";
//            ScreeningBenefits = "";            
//            Grade = GradeC;
//            Periodicity = EveryXYears 2;
//            ICD = Some ({Code = "Z12.2"; Description = "Existing Medical Condition 2"});
//        })
//        
//        let thirdInput = GuidelineRecommendation.Multiple [firstRecommendation; secondRecommendation]
//        
//        let fourthInput = GuidelineRecommendation.Single [firstRecommendation; secondRecommendation]
//        
//        let firstExpected = cleanSpace """{"Recommendation":
//                                                {"Id":"",
//                                                 "Title":"",
//                                                 "OneLiner":"",
//                                                 "Type":"Screening",
//                                                 "Importance":"PersonalChoice",
//                                                 "Description":"",
//                                                 "Why":"",
//                                                 "What":"",
//                                                 "ScreeningRisks":"",
//                                                 "ScreeningBenefits":"",
//                                                 "Grade":"GradeA",
//                                                 "Periodicity":"OneTime",
//                                                 "ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}}"""                                            
//                                            
//                                            
//        let secondExpected = cleanSpace """{"Raw":{"Grade":"NA","Text":"Some Text"}}"""
//                                              
//        let thirdExpected = cleanSpace """{"Multiple":
//                                                [{"Recommendation":
//                                                    {"Id":"",
//                                                     "Title":"",
//                                                     "OneLiner":"",
//                                                     "Type":"Screening",
//                                                     "Importance":"PersonalChoice",
//                                                     "Description":"",
//                                                     "Why":"",
//                                                     "What":"",
//                                                     "ScreeningRisks":"",
//                                                     "ScreeningBenefits":"",
//                                                     "Grade":"GradeA",
//                                                     "Periodicity":"OneTime",
//                                                     "ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
//                                                 {"Recommendation":
//                                                    {"Id":"",
//                                                     "Title":"",
//                                                     "OneLiner":"",
//                                                     "Type":"Behavior",
//                                                     "Importance":"PersonalChoice",
//                                                     "Description":"",
//                                                     "Why":"",
//                                                     "What":"",
//                                                     "ScreeningRisks":"",
//                                                     "ScreeningBenefits":"",
//                                                     "Grade":"GradeC",
//                                                     "Periodicity":"Every 2 Years",
//                                                     "ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}}]}"""                                              
//                                                  
//        let fourthExpected = cleanSpace """{"Single":
//                                                [{"Recommendation":
//                                                    {"Id":"",
//                                                     "Title":"",
//                                                     "OneLiner":"",
//                                                     "Type":"Screening",
//                                                     "Importance":"PersonalChoice",
//                                                     "Description":"",
//                                                     "Why":"",
//                                                     "What":"",
//                                                     "ScreeningRisks":"",
//                                                     "ScreeningBenefits":"",
//                                                     "Grade":"GradeA",
//                                                     "Periodicity":"OneTime",
//                                                     "ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
//                                                  {"Recommendation":
//                                                     {"Id":"",
//                                                      "Title":"",
//                                                      "OneLiner":"",
//                                                      "Type":"Behavior",
//                                                      "Importance":"PersonalChoice",
//                                                      "Description":"",
//                                                      "Why":"",
//                                                      "What":"",
//                                                      "ScreeningRisks":"",
//                                                      "ScreeningBenefits":"",
//                                                      "Grade":"GradeC",
//                                                      "Periodicity":"Every 2 Years",
//                                                      "ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}}]}"""                                                  
//        
//        let firstActual = cleanSpace ((toJson firstInput).ToString())
//        let secondActual = cleanSpace ((toJson secondInput).ToString())
//        let thirdActual = cleanSpace ((toJson thirdInput).ToString())
//        let fourthActual = cleanSpace ((toJson fourthInput).ToString())
//        
//        writeExpected firstExpected
//        writeActual firstActual
//        
//        writeExpected secondExpected
//        writeActual secondActual
//        
//        writeExpected thirdExpected
//        writeActual thirdActual
//        
//        writeExpected fourthExpected
//        writeActual fourthActual
//        
//        Assert.Equal(firstExpected, firstActual)
//        Assert.Equal(secondExpected, secondActual)
//        Assert.Equal(thirdExpected, thirdActual)
//        Assert.Equal(fourthExpected, fourthActual)
//        
//    [<Fact>]
//    let ``Testing - GuidelineRecommendation.FromJson`` () =
//        
//        let getType json = 
//            match parseJson json with
//            | Ok result -> result
//            | Error e -> failwith (e.ToString())
//        
//        let firstRecommendation = GuidelineRecommendation.SimpleRecommendation({
//            ID = ""
//            Title = ""
//            OneLiner = "";
//            Type = Screening;
//            Importance = RecommendationImportance.PersonalChoice;
//            Description = ""
//            Why = "";
//            What = ""
//            ScreeningRisks = "";
//            ScreeningBenefits = "";
//            Grade = GradeA;
//            Periodicity = OneTime;
//            ICD = Some ({Code = "Z12.2"; Description = "Existing Medical Condition 2"});
//        })
//        
//        let secondRecommendation = GuidelineRecommendation.SimpleRecommendation({
//            ID = "";
//            Title = ""
//            OneLiner = "";
//            Type = Behavior;
//            Importance = RecommendationImportance.PersonalChoice;
//            Description = "";
//            Why = "";
//            What = ""
//            ScreeningRisks = "";
//            ScreeningBenefits = "";            
//            Grade = GradeC;
//            Periodicity = EveryXYears 2;
//            ICD = Some ({Code = "Z12.2"; Description = "Existing Medical Condition 2"});
//        })
//        
//        let firstExpected = firstRecommendation
//        
//        let secondExpected = Raw "Some Text";
//        
//        let thirdExpected = GuidelineRecommendation.Multiple [firstRecommendation; secondRecommendation]
//        
//        let fourthExpected = GuidelineRecommendation.Single [firstRecommendation; secondRecommendation]
//        
//        let firstInput = cleanSpace """{"Recommendation":
//                                                {"Id":"",
//                                                 "Title":"",
//                                                 "OneLiner":"",
//                                                 "Type":"Screening",
//                                                 "Importance":"PersonalChoice",
//                                                 "Description":"",
//                                                 "Why":"",
//                                                 "What":"",
//                                                 "ScreeningRisks":"",
//                                                 "ScreeningBenefits":"",
//                                                 "Grade":"GradeA",
//                                                 "Periodicity":"OneTime",
//                                                 "ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}}""" 
//        let secondInput = cleanSpace """{"Raw":{"Grade":"NA","Text":"Some Text"}}"""
//        let thirdInput = cleanSpace """{"Multiple":
//                                                [{"Recommendation":
//                                                    {"Id":"",
//                                                     "Title":"",
//                                                     "OneLiner":"",
//                                                     "Type":"Screening",
//                                                     "Importance":"PersonalChoice",
//                                                     "Description":"",
//                                                     "Why":"",
//                                                     "What":"",
//                                                     "ScreeningRisks":"",
//                                                     "ScreeningBenefits":"",
//                                                     "Grade":"GradeA",
//                                                     "Periodicity":"OneTime",
//                                                     "ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
//                                                 {"Recommendation":
//                                                    {"Id":"",
//                                                     "Title":"",
//                                                     "OneLiner":"",
//                                                     "Type":"Behavior",
//                                                     "Importance":"PersonalChoice",
//                                                     "Description":"",
//                                                     "Why":"",
//                                                     "What":"",
//                                                     "ScreeningRisks":"",
//                                                     "ScreeningBenefits":"",
//                                                     "Grade":"GradeC",
//                                                     "Periodicity":"Every 2 Years",
//                                                     "ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}}]}"""                                              
//                                                  
//        let fourthInput = cleanSpace """{"Single":
//                                                [{"Recommendation":
//                                                    {"Id":"",
//                                                     "Title":"",
//                                                     "OneLiner":"",
//                                                     "Type":"Screening",
//                                                     "Importance":"PersonalChoice",
//                                                     "Description":"",
//                                                     "Why":"",
//                                                     "What":"",
//                                                     "ScreeningRisks":"",
//                                                     "ScreeningBenefits":"",
//                                                     "Grade":"GradeA",
//                                                     "Periodicity":"OneTime",
//                                                     "ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
//                                                  {"Recommendation":
//                                                     {"Id":"",
//                                                      "Title":"",
//                                                      "OneLiner":"",
//                                                      "Type":"Behavior",
//                                                      "Importance":"PersonalChoice",
//                                                      "Description":"",
//                                                      "Why":"",
//                                                      "What":"",
//                                                      "ScreeningRisks":"",
//                                                      "ScreeningBenefits":"",
//                                                      "Grade":"GradeC",
//                                                      "Periodicity":"Every 2 Years",
//                                                      "ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}}]}"""
//        
//        let firstActual = getType firstInput
//        let secondActual = getType secondInput
//        let thirdActual = getType thirdInput
//        let fourthActual = getType fourthInput
//        
//        writeExpected firstExpected
//        writeActual firstActual
//        
//        writeExpected secondExpected
//        writeActual secondActual
//        
//        writeExpected firstExpected
//        writeActual thirdActual
//        
//        writeExpected secondExpected
//        writeActual fourthActual
//        
//        Assert.Equal(firstExpected, firstActual)
//        Assert.Equal(secondExpected, secondActual)
//        Assert.Equal(thirdExpected, thirdActual)
//        Assert.Equal(fourthExpected, fourthActual)
        
    [<Fact>]
    let ``Testing - Comparator.ToJson`` () =
        
        let inputs = [GreaterThan; LowerThan; LowerThanOrEqual; GreaterThanOrEqual; EqualTo]
        
        let expected = [">"; "<"; "<="; ">="; "="] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact(Skip = "Just JString Conversion")>]
    let ``Testing - Comparator.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let expected = [GreaterThan; LowerThan; LowerThanOrEqual; GreaterThanOrEqual; EqualTo]
        
        let inputs = [""">"""; """<"""; """<="""; """>="""; """="""] |> List.map cleanSpace
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))        
                                        
    [<Fact>]
    let ``Testing - MedicalCondition.ToJson`` () =
        
        let inputs = [ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); MedicalCondition.Other "Other"]
        
        let expected = ["""{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}"""; """{"Other":"Other"}"""] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - MedicalCondition.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let inputs = ["""{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}"""; """{"Other":"Other"}"""] |> List.map cleanSpace
        
        let expected = [ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); MedicalCondition.Other "Other"]
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        

    [<Fact>]
    let ``Testing - ScoreType.ToJson`` () =
        
        let inputs = [BMI; ScoreType.Other "OtherScoreType";]
        
        let expected = ["BMI"; "OtherScoreType";] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        

    [<Fact(Skip = "Just JString Conversion")>]
    let ``Testing - ScoreType.FromJson`` () =

        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let expected = [BMI; ScoreType.Other "OtherScoreType";]
        
        let inputs = ["BMI"; "OtherScoreType";] |> List.map cleanSpace
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - BiometricType.ToJson`` () =
        
        let inputs = [SBP; DBP; BiometricType.Glycemia; BiometricType.Specified "OTHERBIOMETRIC";]
        
        let expected = ["SBP"; "DBP"; "Glycemia"; "OTHERBIOMETRIC";] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    
    [<Fact(Skip = "Just JString Conversion")>]
    let ``Testing - BiometricType.FromJson`` () =

        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let expected = [SBP; DBP; BiometricType.Glycemia; BiometricType.Specified "OTHERBIOMETRIC";]
        
        let inputs = ["SBP"; "DBP"; "GLYCEMIA"; "OTHERBIOMETRIC";] |> List.map cleanSpace
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - BiometricMeasure.ToJson`` () =
        
        let inputs = [{Value = 30M; UoM = Some "kg"}; {Value = 30M; UoM = None};]
        
        let expected = ["""{"Value":30.0,"UoM":"kg"}"""; """{"Value":30.0,"UoM":"NA"}"""] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        

    [<Fact>]
    let ``Testing - BiometricMeasure.FromJson`` () =

        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let expected = [{Value = 30M; UoM = Some "kg"}; {Value = 30M; UoM = None};]
        
        let inputs = ["""{"Value":30.0,"UoM":"kg"}"""; """{"Value":30.0,"UoM":"NA"}"""] |> List.map cleanSpace
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
        
    [<Fact>]
    let ``Testing - AgeMeasure.ToJson`` () =
        
        let inputs = [Years 22M; Months 325M; Weeks 12324M]
        
        let expected = ["22 Years"; "325 Months"; "12324 Weeks"] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        

    [<Fact(Skip = "Just JString Conversion")>]
    let ``Testing - AgeMeasure.FromJson`` () =

        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let expected = [Years 22M; Months 325M; Weeks 12324M]
        
        let inputs = ["22 Years"; "325 Months"; "12324 Weeks"] |> List.map cleanSpace
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - SexMeasure.ToJson`` () =
        
        let inputs = [Female; Male; Other "Other"]
        
        let expected = ["Female"; "Male"; "Other"] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        

    [<Fact(Skip = "Just JString Conversion")>]
    let ``Testing - SexMeasure.FromJson`` () =

        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let expected = [Female; Male; Other "Other"]
        
        let inputs = ["Female"; "Male"; "Other"] |> List.map cleanSpace
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - BiometricRules.ToJson`` () =
        
        let inputs = [Age(GreaterThan, Years 33M);
                      Glycemia(EqualTo, {Value = 33M; UoM = None});
                      Glycemia(EqualTo, {Value = 33M; UoM = Some "mmol/L"});
                      Biometric(SBP, LowerThan, {Value = 120M; UoM = Some "mmHg"});
                      Sex(Female);
                      MedicalCondition(ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})));
                      MedicalCondition(MedicalCondition.Other "Other");
                      BiometricRules.Score(ScoreType.BMI, GreaterThanOrEqual, 26M);
                      BiometricRules.Score(ScoreType.Other "Score", LowerThanOrEqual, 100M)]
        
        let expected = ["""{"Age": [">", "33 Years"]}""";
                        """{"Glycemia":["=",{"Value": 33.0, "UoM":"NA"}]}""";
                        """{"Glycemia":["=",{"Value": 33.0, "UoM":"mmol/L"}]}""";
                        """{"Biometric":["SBP", "<", {"Value":120.0,"UoM":"mmHg"}]}""";
                        """{"Sex":"Female"}""";
                        """{"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}}""";
                        """{"MedicalCondition":{"Other":"Other"}}""";
                        """{"Score":["BMI", ">=", 26.0]}""";
                        """{"Score":["Score","<=", 100.0]}""";
                        ] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> cleanSpace ((toJson currentInput).ToString()))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        

    [<Fact>]
    let ``Testing - BiometricRules.FromJson`` () =

        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let expected = [Age(GreaterThan, Years 33M);
                        Glycemia(EqualTo, {Value = 33M; UoM = None});
                        Glycemia(EqualTo, {Value = 33M; UoM = Some "mmol/L"});
                        Biometric(SBP, LowerThan, {Value = 120M; UoM = Some "mmHg"});
                        Sex(Female);
                        MedicalCondition(ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})));
                        MedicalCondition(MedicalCondition.Other "Other");
                        BiometricRules.Score(ScoreType.BMI, GreaterThanOrEqual, 26M);
                        BiometricRules.Score(ScoreType.Other "Score", LowerThanOrEqual, 100M)]
        
        let inputs = ["""{"Age": [">", "33 Years"]}""";
                        """{"Glycemia":["=",{"Value": 33.0, "UoM":"NA"}]}""";
                        """{"Glycemia":["=",{"Value": 33.0, "UoM":"mmol/L"}]}""";
                        """{"Biometric":["SBP", "<", {"Value":120.0,"UoM":"mmHg"}]}""";
                        """{"Sex":"Female"}""";
                        """{"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}}""";
                        """{"MedicalCondition":{"Other":"Other"}}""";
                        """{"Score":["BMI", ">=", 26.0]}""";
                        """{"Score":["Score","<=", 100.0]}""";
                        ] |> List.map cleanSpace
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - RoadmapStatus.ToJson`` () =
        
        let inputs = [Complete; Incomplete]
        
        let expected = ["Complete"; "Incomplete"] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        

    [<Fact(Skip = "Just JString Conversion")>]
    let ``Testing - RoadmapStatus.FromJson`` () =

        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let expected = [Complete; Incomplete]
        
        let inputs = ["Complete"; "Incomplete"] |> List.map cleanSpace
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - Interval.ToJson`` () =
        
        let input = {UoM = "Unit"; Min = 35.0; Max = 60.0;}
        
        let expected = cleanSpace """{"UoM":"Unit","Min":35.0,"Max":60.0}"""
        
        let actual = cleanSpace ((toJson input).ToString())
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        

    [<Fact>]
    let ``Testing - Interval.FromJson`` () =

        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let expected = {UoM = "Unit"; Min = 35.0; Max = 60.0;}
        
        let input = cleanSpace """{"UoM":"Unit","Min":35.0,"Max":60.0}"""
        
        let actuals = getType input 
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
        
    [<Fact>]
    let ``Testing - AnswerContent.ToJson`` () =
        
        let inputs = [AnswerContent.NA "NA"; AnswerContent.Bool true; AnswerContent.Float 33.0; AnswerContent.Count 5; AnswerContent.SingleSelect "SingleSelect"; AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"]]
        
        let expected = ["""{"NA":"NA"}"""; """{"Bool":true}"""; """{"Float":33.0}"""; """{"Count":5}""";
                        """{"SingleSelect":"SingleSelect"}"""; """{"MultipleSelect": ["FirstOption","SecondOption"]}"""]|> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        

    [<Fact>]
    let ``Testing - AnswerContent.FromJson`` () =

        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
            
        let expected = [AnswerContent.NA "NA"; AnswerContent.Bool true; AnswerContent.Float 33.0; AnswerContent.Count 5; AnswerContent.SingleSelect "SingleSelect"; AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"]]
        
        let inputs = ["""{"NA":"NA"}"""; """{"Bool":true}"""; """{"Float":33.0}"""; """{"Count":5}""";
                        """{"SingleSelect":"SingleSelect"}"""; """{"MultipleSelect": ["FirstOption","SecondOption"]}"""]|> List.map cleanSpace
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - Answer.ToJson`` () =
        
        let inputs = [{Id= "Id1.1"; SourceQuestionId = "Id1.2"; LastMod = 123235345L; Content = AnswerContent.Bool true; UoM = Some "kg"};
                      {Id= "Id2.1"; SourceQuestionId = "Id2.2"; LastMod = 123235345L; Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"]; UoM = None}]
        
        let expected = ["""{"Id":"Id1.1","SourceQuestionId":"Id1.2","LastMod":123235345,"Content":{"Bool":true},"UoM":"kg"}""";
                        """{"Id":"Id2.1","SourceQuestionId":"Id2.2","LastMod":123235345,"Content":{"MultipleSelect":["FirstOption","SecondOption"]},"UoM":"NA"}"""] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - Answer.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let inputs = ["""{"Id":"Id1.1","SourceQuestionId":"Id1.2","LastMod":123235345,"Content":{"Bool":true},"UoM":"kg"}""";
                        """{"Id":"Id2.1","SourceQuestionId":"Id2.2","LastMod":123235345,"Content":{"MultipleSelect":["FirstOption","SecondOption"]},"UoM":"NA"}"""] |> List.map cleanSpace
        
        let expected = [{Id= "Id1.1"; SourceQuestionId = "Id1.2"; LastMod = 123235345L; Content = AnswerContent.Bool true; UoM = Some "kg"};
                      {Id= "Id2.1"; SourceQuestionId = "Id2.2"; LastMod = 123235345L; Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"]; UoM = None}]
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - SimpleQuestion.ToJson`` () =
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM"
          QuestionTitle = "QuestionTitle"
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition: Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let secondQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle"
          QuestionType = QuestionType.MultipleSelect;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.MultipleSelect;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"];
            UoM = None
          }
        }        
        
        let inputs = [firstQuestion; secondQuestion]
        let expected = ["""{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                            "QuestionTitle":"QuestionTitle",
                            "QuestionType":"YesNo",
                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                            "AnswerType":"Bool",
                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                            "UoMs":["kg","lbs"],
                            "SelectOptions":["FirstOption","SecondOption"],
                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                               "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                               "LastMod":1619109051,
                                               "Content":{"NA":""},
                                               "UoM":"kg"}}""";
                        """{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                            "QuestionTitle":"QuestionTitle",
                            "QuestionType":"MultipleSelect",
                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                            "AnswerType":"MultipleSelect",
                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                            "UoMs":["kg","lbs"],
                            "SelectOptions":["FirstOption","SecondOption"],
                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                               "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                               "LastMod":1619109051,
                                               "Content":{"MultipleSelect":["FirstOption","SecondOption"]},
                                               "UoM":"NA"}}"""] |> List.map cleanSpace
        
        let actuals = inputs |> List.map (fun currentInput -> (cleanSpace ((toJson currentInput).ToString())))
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))
        
    [<Fact>]
    let ``Testing - SimpleQuestion.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let inputs = ["""{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                            "QuestionTitle":"QuestionTitle",
                            "QuestionType":"YesNo",
                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                            "AnswerType":"Bool",
                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                            "UoMs":["kg","lbs"],
                            "SelectOptions":["FirstOption","SecondOption"],
                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                               "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                               "LastMod":1619109051,
                                               "Content":{"NA":""},
                                               "UoM":"kg"}}""";
                        """{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                            "QuestionTitle":"QuestionTitle",
                            "QuestionType":"MultipleSelect",
                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                            "AnswerType":"MultipleSelect",
                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                            "UoMs":["kg","lbs"],
                            "SelectOptions":["FirstOption","SecondOption"],
                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                               "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                               "LastMod":1619109051,
                                               "Content":{"MultipleSelect":["FirstOption","SecondOption"]},
                                               "UoM":"NA"}}"""] |> List.map cleanSpace
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle"
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let secondQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle"
          QuestionType = QuestionType.MultipleSelect;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.MultipleSelect;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"];
            UoM = None
          }
        }        
        
        let expected = [firstQuestion; secondQuestion]
        
        let actuals = inputs |> List.map getType
        
        writeExpected expected
        writeActual actuals
        
        Assert.True((actuals = expected))                


    [<Fact>]
    let ``Testing - ComplexQuestion.ToJson`` () =
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM"
          QuestionTitle = "QuestionTitle"
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition: Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let secondQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM"
          QuestionTitle = "QuestionTitle"
          QuestionType = QuestionType.MultipleSelect;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.MultipleSelect;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"];
            UoM = None
          }
        }
        
        let input = { Id = "ComplexId";
                      QuestionTitle = "QuestionTitle";
                       DecisionId = "DecisionId";
                       QuestionType = QuestionType.Count;
                       Content = "Content";
                       SubQuestions = [firstQuestion; secondQuestion]
                     }
        
        let expected = cleanSpace """{"Id":"ComplexId",
                                       "QuestionTitle":"QuestionTitle",
                                       "DecisionId":"DecisionId",
                                       "QuestionType":"Count",
                                       "Content":"Content",
                                       "SubQuestions":[
                                           {"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                           "QuestionTitle":"QuestionTitle",
                                            "QuestionType":"YesNo",
                                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                            "AnswerType":"Bool",
                                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                            "UoMs":["kg","lbs"],"SelectOptions":["FirstOption","SecondOption"],
                                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                "LastMod":1619109051,
                                                                "Content":{"NA":""},
                                                                "UoM":"kg"}},
                                            {"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                            "QuestionTitle":"QuestionTitle",
                                            "QuestionType":"MultipleSelect",
                                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                            "AnswerType":"MultipleSelect",
                                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                            "UoMs":["kg","lbs"],
                                            "SelectOptions":["FirstOption","SecondOption"],
                                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                               "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                               "LastMod":1619109051,
                                                               "Content":{"MultipleSelect":["FirstOption","SecondOption"]},
                                                               "UoM":"NA"}}]}"""
        
        let actual = cleanSpace ((toJson input).ToString())
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - ComplexQuestion.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let input = cleanSpace """{"Id":"ComplexId",
                                       "QuestionTitle":"QuestionTitle",
                                       "DecisionId":"DecisionId",
                                       "QuestionType":"Count",
                                       "Content":"Content",
                                       "SubQuestions":[
                                           {"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                           "QuestionTitle":"QuestionTitle",
                                            "QuestionType":"YesNo",
                                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                            "AnswerType":"Bool",
                                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                            "UoMs":["kg","lbs"],"SelectOptions":["FirstOption","SecondOption"],
                                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                "LastMod":1619109051,
                                                                "Content":{"NA":""},
                                                                "UoM":"kg"}},
                                            {"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                            "QuestionTitle":"QuestionTitle",
                                            "QuestionType":"MultipleSelect",
                                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                            "AnswerType":"MultipleSelect",
                                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                            "UoMs":["kg","lbs"],
                                            "SelectOptions":["FirstOption","SecondOption"],
                                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                               "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                               "LastMod":1619109051,
                                                               "Content":{"MultipleSelect":["FirstOption","SecondOption"]},
                                                               "UoM":"NA"}}]}"""
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle"
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let secondQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle"
          QuestionType = QuestionType.MultipleSelect;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.MultipleSelect;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"];
            UoM = None
          }
        }        
        
        let expected = { Id = "ComplexId";
                         QuestionTitle = "QuestionTitle"
                         DecisionId = "DecisionId";
                         QuestionType = QuestionType.Count;
                         Content = "Content";
                         SubQuestions = [firstQuestion; secondQuestion]
                       }
        
        let actual = getType input
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))     
                  
    [<Fact>]
    let ``Testing - Question.ToJson`` () =
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle"
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition: Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let secondQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.MultipleSelect;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.MultipleSelect;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"];
            UoM = None
          }
        }
        
        let complexQuestion = { Id = "ComplexId";
                       QuestionTitle = "QuestionTitle";
                       DecisionId = "DecisionId";
                       QuestionType = QuestionType.Count;
                       Content = "Content";
                       SubQuestions = [firstQuestion; secondQuestion]
                     }
        
        let inputs = [Simple firstQuestion; Simple secondQuestion; Complex complexQuestion]
        
        
        let expected = ["""{"SimpleQuestion":
                               {"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                               "QuestionTitle":"QuestionTitle",
                                "QuestionType":"YesNo",
                                "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                "AnswerType":"Bool",
                                "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                "UoMs":["kg","lbs"],
                                "SelectOptions":["FirstOption","SecondOption"],
                                "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                    "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                    "LastMod":1619109051,
                                                    "Content":{"NA":""},
                                                    "UoM":"kg"}}
                                                    }""";
                        """{"SimpleQuestion":
                                {"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                "QuestionTitle":"QuestionTitle",
                                "QuestionType":"MultipleSelect",
                                "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                "AnswerType":"MultipleSelect",
                                "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                "UoMs":["kg","lbs"],
                                "SelectOptions":["FirstOption","SecondOption"],
                                "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                    "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                    "LastMod":1619109051,
                                                    "Content":{"MultipleSelect":["FirstOption","SecondOption"]},
                                                    "UoM":"NA"}}}""";
                        """{"ComplexQuestion":
                                {"Id":"ComplexId",
                                "QuestionTitle":"QuestionTitle",
                                "DecisionId":"DecisionId",
                                "QuestionType":"Count",
                                "Content":"Content",
                                "SubQuestions":[{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                "QuestionTitle":"QuestionTitle",
                                                 "QuestionType":"YesNo",
                                                 "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                 "AnswerType":"Bool",
                                                 "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                 "UoMs":["kg","lbs"],
                                                 "SelectOptions":["FirstOption","SecondOption"],
                                                 "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                    "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                    "LastMod":1619109051,
                                                                    "Content":{"NA":""},
                                                                    "UoM":"kg"}},
                                                {"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                "QuestionTitle":"QuestionTitle",
                                                "QuestionType":"MultipleSelect",
                                                "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                "AnswerType":"MultipleSelect",
                                                "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                "UoMs":["kg","lbs"],"SelectOptions":["FirstOption","SecondOption"],
                                                "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                   "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                   "LastMod":1619109051,
                                                                   "Content":{"MultipleSelect":["FirstOption","SecondOption"]},
                                                                   "UoM":"NA"}}]}}"""] |> List.map cleanSpace
        
        let actual = inputs |> List.map (fun currentInput -> cleanSpace ((toJson currentInput).ToString()))
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - Question.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let inputs = ["""{"SimpleQuestion":
                               {"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                "QuestionTitle":"QuestionTitle",
                                "QuestionType":"YesNo",
                                "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                "AnswerType":"Bool",
                                "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                "UoMs":["kg","lbs"],
                                "SelectOptions":["FirstOption","SecondOption"],
                                "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                    "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                    "LastMod":1619109051,
                                                    "Content":{"NA":""},
                                                    "UoM":"kg"}}
                                                    }""";
                        """{"SimpleQuestion":
                                {"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                "QuestionTitle":"QuestionTitle",
                                "QuestionType":"MultipleSelect",
                                "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                "AnswerType":"MultipleSelect",
                                "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                "UoMs":["kg","lbs"],
                                "SelectOptions":["FirstOption","SecondOption"],
                                "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                    "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                    "LastMod":1619109051,
                                                    "Content":{"MultipleSelect":["FirstOption","SecondOption"]},
                                                    "UoM":"NA"}}}""";
                        """{"ComplexQuestion":
                                {"Id":"ComplexId",
                                "QuestionTitle":"QuestionTitle",
                                "DecisionId":"DecisionId",
                                "QuestionType":"Count",
                                "Content":"Content",
                                "SubQuestions":[{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                 "QuestionTitle":"QuestionTitle",
                                                 "QuestionType":"YesNo",
                                                 "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                 "AnswerType":"Bool",
                                                 "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                 "UoMs":["kg","lbs"],
                                                 "SelectOptions":["FirstOption","SecondOption"],
                                                 "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                    "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                    "LastMod":1619109051,
                                                                    "Content":{"NA":""},
                                                                    "UoM":"kg"}},
                                                {"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                "QuestionTitle":"QuestionTitle",
                                                "QuestionType":"MultipleSelect",
                                                "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                "AnswerType":"MultipleSelect",
                                                "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                "UoMs":["kg","lbs"],"SelectOptions":["FirstOption","SecondOption"],
                                                "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                   "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                   "LastMod":1619109051,
                                                                   "Content":{"MultipleSelect":["FirstOption","SecondOption"]},
                                                                   "UoM":"NA"}}]}}"""] |> List.map cleanSpace
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let secondQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.MultipleSelect;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.MultipleSelect;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"];
            UoM = None
          }
        }
        
        let complexQuestion = { Id = "ComplexId";
               DecisionId = "DecisionId";
               QuestionTitle = "QuestionTitle";
               QuestionType = QuestionType.Count;
               Content = "Content";
               SubQuestions = [firstQuestion; secondQuestion]
             }
        
        let expected = [Simple firstQuestion; Simple secondQuestion; Complex complexQuestion]
        
        let actual = inputs |> List.map getType
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - QuestionStore.ToJson`` () =
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition: Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let secondQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.MultipleSelect;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.MultipleSelect;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"];
            UoM = None
          }
        }
        
        let biometrics = [Age(GreaterThan, Years 33M);
                      Glycemia(EqualTo, {Value = 33M; UoM = None});
                      Glycemia(EqualTo, {Value = 33M; UoM = Some "mmol/L"});
                      Biometric(SBP, LowerThan, {Value = 120M; UoM = Some "mmHg"});
                      Sex(Female);
                      MedicalCondition(ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})));
                      MedicalCondition(MedicalCondition.Other "Other");
                      BiometricRules.Score(ScoreType.BMI, GreaterThanOrEqual, 26M);
                      BiometricRules.Score(ScoreType.Other "Score", LowerThanOrEqual, 100M)]
        
        let input = {  QuestionId = "ComplexId";
                               SourceGuidelineId = 0;
                               Question = firstQuestion;
                               BiometricRules = biometrics;
                               LastMod = 1619109051L
                             }
        
        
        let expected = cleanSpace """{"QuestionId":"ComplexId",
                           "SourceGuidelineId":0,
                           "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                       "QuestionTitle":"QuestionTitle",
                                       "QuestionType":"YesNo",
                                       "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                       "AnswerType":"Bool",
                                       "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                       "UoMs":["kg","lbs"],
                                       "SelectOptions":["FirstOption","SecondOption"],
                                       "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                          "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                          "LastMod":1619109051,
                                                          "Content":{"NA":""},
                                                          "UoM":"kg"}},
                            "BiometricRules":[{"Age":[">","33 Years"]},
                                              {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                              {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                              {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                              {"Sex":"Female"},
                                              {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                              {"MedicalCondition":{"Other":"Other"}},
                                              {"Score":["BMI",">=",26.0]},
                                              {"Score":["Score","<=",100.0]}],
                            "LastMod":1619109051}"""
        
        let actual = cleanSpace ((toJson input).ToString())
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - QuestionStore.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let input = cleanSpace """{"QuestionId":"ComplexId",
                           "SourceGuidelineId":0,
                           "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                       "QuestionTitle":"QuestionTitle",
                                       "QuestionType":"YesNo",
                                       "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                       "AnswerType":"Bool",
                                       "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                       "UoMs":["kg","lbs"],
                                       "SelectOptions":["FirstOption","SecondOption"],
                                       "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                          "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                          "LastMod":1619109051,
                                                          "Content":{"NA":""},
                                                          "UoM":"kg"}},
                            "BiometricRules":[{"Age":[">","33 Years"]},
                                              {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                              {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                              {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                              {"Sex":"Female"},
                                              {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                              {"MedicalCondition":{"Other":"Other"}},
                                              {"Score":["BMI",">=",26.0]},
                                              {"Score":["Score","<=",100.0]}],
                            "LastMod":1619109051}"""
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let secondQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.MultipleSelect;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.MultipleSelect;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"];
            UoM = None
          }
        }
        
        let biometrics = [Age(GreaterThan, Years 33M);
                      Glycemia(EqualTo, {Value = 33M; UoM = None});
                      Glycemia(EqualTo, {Value = 33M; UoM = Some "mmol/L"});
                      Biometric(SBP, LowerThan, {Value = 120M; UoM = Some "mmHg"});
                      Sex(Female);
                      MedicalCondition(ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})));
                      MedicalCondition(MedicalCondition.Other "Other");
                      BiometricRules.Score(ScoreType.BMI, GreaterThanOrEqual, 26M);
                      BiometricRules.Score(ScoreType.Other "Score", LowerThanOrEqual, 100M)]
        
        let expected = {   QuestionId = "ComplexId";
                           SourceGuidelineId = 0;
                           Question = firstQuestion;
                           BiometricRules = biometrics;
                           LastMod = 1619109051L}
        
        let actual = getType input
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - MedicalConditionStore.ToJson`` () =

        
        let inputs = [{MedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                      {MedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        
        
        let expected = ["""{"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051}""";
                        """{"MedicalCondition":{"Other":"Other"},"LastMod":1619109051}"""] |> List.map cleanSpace
        
        let actual = inputs |> List.map (fun currentInput -> cleanSpace ((toJson currentInput).ToString()))
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - MedicalConditionStore.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let inputs = ["""{"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051}""";
                        """{"MedicalCondition":{"Other":"Other"},"LastMod":1619109051}"""] |> List.map cleanSpace
        
        let expected = [{MedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                      {MedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        
        let actual = inputs |> List.map getType
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - RejectedMedicalConditionStore.ToJson`` () =

        
        let inputs = [{RejectedMedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                      {RejectedMedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        
        
        let expected = ["""{"RejectedMedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051}""";
                        """{"RejectedMedicalCondition":{"Other":"Other"},"LastMod":1619109051}"""] |> List.map cleanSpace
        
        let actual = inputs |> List.map (fun currentInput -> cleanSpace ((toJson currentInput).ToString()))
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - RejectedMedicalConditionStore.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let inputs = ["""{"RejectedMedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051}""";
                        """{"RejectedMedicalCondition":{"Other":"Other"},"LastMod":1619109051}"""] |> List.map cleanSpace
        
        let expected = [{RejectedMedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                      {RejectedMedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        
        let actual = inputs |> List.map getType
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - ScoreStore.ToJson`` () =
        
        let inputs = [{ScoreType = ScoreType.BMI; ScoreMeasure = 32M; LastMod = 1619109051L};
                      {ScoreType = ScoreType.Other "OtherScoreType"; ScoreMeasure = 32M; LastMod = 1619109051L}]
        
        
        let expected = ["""{"ScoreType":"BMI","ScoreMeasure":32.0,"LastMod":1619109051}""";
                        """{"ScoreType":"OtherScoreType","ScoreMeasure":32.0,"LastMod":1619109051}"""] |> List.map cleanSpace
        
        let actual = inputs |> List.map (fun currentInput -> cleanSpace ((toJson currentInput).ToString()))
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - ScoreStore.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let inputs = ["""{"ScoreType":"BMI","ScoreMeasure":32.0,"LastMod":1619109051}""";
                      """{"ScoreType":"OtherScoreType","ScoreMeasure":32.0,"LastMod":1619109051}"""] |> List.map cleanSpace
        
        let expected = [{ScoreType = ScoreType.BMI; ScoreMeasure = 32M; LastMod = 1619109051L};
                        {ScoreType = ScoreType.Other "OtherScoreType"; ScoreMeasure = 32M; LastMod = 1619109051L}]
        
        let actual = inputs |> List.map getType
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        

    [<Fact>]
    let ``Testing - BiometricStore.ToJson`` () =
        
        let inputs = [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = 33M; UoM = Some "unitOne"}; LastMod = 1619109051L};
                      {BiometricType = BiometricType.DBP; BiometricMeasure = {Value = 33M; UoM = Some "unitTwo"}; LastMod = 1619109051L};
                      {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};
                      {BiometricType = BiometricType.Specified "OTHERBIOMETRIC"; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};]
        
        let expected = ["""{"BiometricType":"SBP","BiometricMeasure":{"Value":33.0,"UoM":"unitOne"},"LastMod":1619109051}""";
                        """{"BiometricType":"DBP","BiometricMeasure":{"Value":33.0,"UoM":"unitTwo"},"LastMod":1619109051}""";
                        """{"BiometricType":"Glycemia","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051}""";
                        """{"BiometricType":"OTHERBIOMETRIC","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051}"""] |> List.map cleanSpace
        
        let actual = inputs |> List.map (fun currentInput -> cleanSpace ((toJson currentInput).ToString()))
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - BiometricStore.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let inputs = ["""{"BiometricType":"SBP","BiometricMeasure":{"Value":33.0,"UoM":"unitOne"},"LastMod":1619109051}""";
                        """{"BiometricType":"DBP","BiometricMeasure":{"Value":33.0,"UoM":"unitTwo"},"LastMod":1619109051}""";
                        """{"BiometricType":"GLYCEMIA","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051}""";
                        """{"BiometricType":"OTHERBIOMETRIC","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051}"""] |> List.map cleanSpace
        
        let expected = [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = 33M; UoM = Some "unitOne"}; LastMod = 1619109051L};
                      {BiometricType = BiometricType.DBP; BiometricMeasure = {Value = 33M; UoM = Some "unitTwo"}; LastMod = 1619109051L};
                      {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};
                      {BiometricType = BiometricType.Specified "OTHERBIOMETRIC"; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};]
        
        let actual = inputs |> List.map getType
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
        
    [<Fact>]
    let ``Testing - User.ToJson`` () =
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let secondQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.MultipleSelect;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.MultipleSelect;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = AnswerContent.MultipleSelect ["FirstOption"; "SecondOption"];
            UoM = None
          }
        }
        
        let biometrics = [Age(GreaterThan, Years 33M);
                          Glycemia(EqualTo, {Value = 33M; UoM = None});
                          Glycemia(EqualTo, {Value = 33M; UoM = Some "mmol/L"});
                          Biometric(SBP, LowerThan, {Value = 120M; UoM = Some "mmHg"});
                          Sex(Female);
                          MedicalCondition(ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})));
                          MedicalCondition(MedicalCondition.Other "Other");
                          BiometricRules.Score(ScoreType.BMI, GreaterThanOrEqual, 26M);
                          BiometricRules.Score(ScoreType.Other "Score", LowerThanOrEqual, 100M)]
        
        let questionStore = {  QuestionId = "ComplexId";
                           SourceGuidelineId = 0;
                           Question = firstQuestion;
                           BiometricRules = biometrics;
                           LastMod = 1619109051L}
        
        let biometrics = [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = 33M; UoM = Some "unitOne"}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.DBP; BiometricMeasure = {Value = 33M; UoM = Some "unitTwo"}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.Specified "OTHERBIOMETRIC"; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};]
       
        let scores = [{ScoreType = ScoreType.BMI; ScoreMeasure = 32M; LastMod = 1619109051L};
                        {ScoreType = ScoreType.Other "OtherScoreType"; ScoreMeasure = 32M; LastMod = 1619109051L}]
        
        let rejectedMedicalConditions = [{RejectedMedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                                         {RejectedMedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        let medicalConditions = [{MedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                                 {MedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        let questionsStore = [questionStore; questionStore]
        
        let inputs = 
            [{ Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(1990, 04, 22);
              Country = "Country";
              Age = getAge(DateTime(1990, 04, 22));
              SexAtBirth = SexMeasure.Female;
              State = "State";
              EthnicBackground = "EthnicBackground";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "SexualOrientation";
              RelationshipStatus = "RelationshipStatus";
              Children = 3;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                       
              Weight = {Value = 82M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = questionsStore;
              MedicalConditions = medicalConditions;
              RejectedMedicalConditions = rejectedMedicalConditions;
              Scores = scores;
              Biometrics = biometrics}]       
        
        let expected = ["""{"Id":"xOivH997vkM4IVVL3VML4aetvjE3",
                            "DateOfBirth":"1990-04-22T00:00:00.000Z",
                            "Country":"Country",
                            "State":"State",
                            "SexAtBirth":"Female",
                            "EthnicBackground":"EthnicBackground",
                            "Education":"Education",
                            "Occupation":"Occupation",
                            "Nationality":"Nationality",
                            "SexualOrientation":"SexualOrientation",
                            "RelationshipStatus":"RelationshipStatus",
                            "Children":3,
                            "Phone":123123123,
                            "Email":"Email",
                            "RegistrationCompleted":false,                            
                            "Age":"32.16 Years",
                            "Weight":{"Value":82.0,"UoM":"kg"},
                            "Height":{"Value":182.0,"UoM":"cm"},
                            "LastMod":1619159481,
                            "RoadmapStatus":"Complete",
                            "LastProcessedGuidelineId":1,
                            "QuestionsStore":[{"QuestionId":"ComplexId",
                                               "SourceGuidelineId":0,
                                               "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                            "QuestionTitle":"QuestionTitle",
                                                            "QuestionType":"YesNo",
                                                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                            "AnswerType":"Bool",
                                                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                            "UoMs":["kg","lbs"],
                                                            "SelectOptions":["FirstOption","SecondOption"],
                                                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                                "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                "LastMod":1619109051,
                                                                                "Content":{"NA":""},"UoM":"kg"}},
                                                "BiometricRules":[{"Age":[">","33 Years"]},
                                                                  {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                  {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                  {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                  {"Sex":"Female"},
                                                                  {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                  {"MedicalCondition":{"Other":"Other"}},
                                                                  {"Score":["BMI",">=",26.0]},
                                                                  {"Score":["Score","<=",100.0]}],
                                                "LastMod":1619109051},
                                                {"QuestionId":"ComplexId",
                                                 "SourceGuidelineId":0,
                                                 "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                             "QuestionTitle":"QuestionTitle",
                                                             "QuestionType":"YesNo",
                                                             "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                             "AnswerType":"Bool",
                                                             "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                             "UoMs":["kg","lbs"],"SelectOptions":["FirstOption","SecondOption"],
                                                             "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                             "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                             "LastMod":1619109051,
                                                             "Content":{"NA":""},"UoM":"kg"}},
                                                 "BiometricRules":[{"Age":[">","33 Years"]},
                                                                   {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                   {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                   {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                   {"Sex":"Female"},
                                                                   {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                   {"MedicalCondition":{"Other":"Other"}},
                                                                   {"Score":["BMI",">=",26.0]},
                                                                   {"Score":["Score","<=",100.0]}],
                                                                   "LastMod":1619109051}],
                            "MedicalConditions":[{"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051},
                                                 {"MedicalCondition":{"Other":"Other"},"LastMod":1619109051}],
                            "RejectedMedicalConditions":[{"RejectedMedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051},
                                                         {"RejectedMedicalCondition":{"Other":"Other"},"LastMod":1619109051}],
                            "Scores":[{"ScoreType":"BMI","ScoreMeasure":32.0,"LastMod":1619109051},
                                      {"ScoreType":"OtherScoreType","ScoreMeasure":32.0,"LastMod":1619109051}],
                            "Biometrics":[{"BiometricType":"SBP","BiometricMeasure":{"Value":33.0,"UoM":"unitOne"},"LastMod":1619109051},
                                          {"BiometricType":"DBP","BiometricMeasure":{"Value":33.0,"UoM":"unitTwo"},"LastMod":1619109051},
                                          {"BiometricType":"Glycemia","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051},
                                          {"BiometricType":"OTHERBIOMETRIC","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051}]}"""] |> List.map cleanSpace
        
        let actual = inputs |> List.map (fun currentInput -> cleanSpace ((toJson currentInput).ToString()))
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - UserTesting.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let inputs = """{"Id":"xOivH997vkM4IVVL3VML4aetvjE3",
                            "DateOfBirth":"1990-04-22T00:00:00.000Z",
                            "Country":"Country",
                            "State":"State",
                            "SexAtBirth":"Female",
                            "EthnicBackground":"EthnicBackground",
                            "Education":"Education",
                            "Occupation":"Occupation",
                            "Nationality":"Nationality",
                            "SexualOrientation":"SexualOrientation",
                            "RelationshipStatus":"RelationshipStatus",
                            "Children":3,
                            "Phone":123123123,
                            "Email":"Email",
                            "RegistrationCompleted":false,   
                            "Age":"44 Years",
                            "Weight":{"Value":82.0,"UoM":"kg"},
                            "Height":{"Value":182.0,"UoM":"cm"},
                            "LastMod":1619159481,
                            "RoadmapStatus":"Complete",
                            "LastProcessedGuidelineId":1,
                            "QuestionsStore":[],
                            "MedicalConditions":[],
                            "RejectedMedicalConditions":[],
                            "Scores":[],
                            "Biometrics":[]}""" |> cleanSpace
 
        
        let expected = { Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(1990, 04, 22);
              Country = "Country";
              Age = getAge(DateTime(1990, 04, 22));
              SexAtBirth = SexMeasure.Female;
              State = "State";
              EthnicBackground = "EthnicBackground";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "SexualOrientation";
              RelationshipStatus = "RelationshipStatus";
              Children = 3;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                  
              Weight = {Value = 82M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = [];
              MedicalConditions = [];
              RejectedMedicalConditions = [];
              Scores = [];
              Biometrics = []}
        
        let actual = inputs |> getType
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))                      
        
    [<Fact>]
    let ``Testing - User.FromJson - userSeed`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
                        
        let userSeed2 = cleanSpace
                            """{"State":"Alabama",
                                "DateOfBirth":"2002-06-04T04:00:00.000Z",
                                "Country":"United States",
                                "SexAtBirth":"Female",
                                "EthnicBackground":"Black",
                                "Education":"No formal education",
                                "Occupation":"Student",
                                "Nationality":"Afghan",
                                "SexualOrientation":"Heterosexual",
                                "RelationshipStatus":"Single",
                                "Children":"0",
                                "Phone":"",
                                "Weight":{"Value":90,"UoM":"kg"},
                                "Height":{"Value":1.79,"UoM":"m"},
                                "MedicalConditions":[],
                                "RejectedMedicalConditions":[],
                                "Scores":[],
                                "Biometrics":[],
                                "QuestionsStore":[],
                                "LastMod":1658334813355,
                                "LastProcessedGuidelineId":0,
                                "Id":"tvEDZFndpRMvVrJ67pFFo68t7G92",
                                "Email":"o.a.ntawilliam@gmail.com",
                                "RoadmapStatus":"Incomplete",
                                "Age":"55 Years",
                                "RegistrationCompleted":true}
"""
        let userSeed = 
           cleanSpace """ {"Id":"tvEDZFndpRMvVrJ67pFFo68t7G92",
             "DateOfBirth":"2002-06-04T04:00:00.000Z",
             "Country":"United States",
             "State":"Alabama",
             "SexAtBirth":"Female",
             "EthnicBackground":"Black",
             "Education":"No formal education",
             "Occupation":"Student",
             "Nationality":"Afghan",
             "SexualOrientation":"Heterosexual",
             "RelationshipStatus":"Single",
             "Children":"3",
             "Phone":"123123123",
             "Email":"o.a.ntawilliam@gmail.com",
             "RegistrationCompleted":true,
             "Age":"55 Years",
             "Weight":{"Value":90,"UoM":"kg"},
             "Height":{"Value":1.79,"UoM":"m"},
             "LastMod":1658333548069,
             "RoadmapStatus":"Incomplete",
             "LastProcessedGuidelineId":0,
             "QuestionsStore":[],
             "MedicalConditions":[],
             "RejectedMedicalConditions":[],
             "Scores":[],
             "Biometrics":[]
             }"""
        
        let expected = { Id = "tvEDZFndpRMvVrJ67pFFo68t7G92";
              DateOfBirth = DateTime(2002, 06, 04);
              Country = "United States";
              Age = getAge(DateTime(2002, 06, 04));
              SexAtBirth = SexMeasure.Female;
              State = "Alabama";
              EthnicBackground = "Black";
              Education = "No formal education";
              Occupation = "Student";
              Nationality = "Afghan";
              SexualOrientation = "Heterosexual";
              RelationshipStatus = "Single";
              Children = 3;
              Phone = 123123123 |> int64;
              Email = "o.a.ntawilliam@gmail.com";
              RegistrationCompleted = true;                  
              Weight = {Value = 90M; UoM = Some "kg";};
              Height = {Value = 1.79M; UoM = Some "m";};
              LastMod = 165833354806L;
              RoadmapStatus = Incomplete;
              LastProcessedGuidelineId = 0;
              QuestionsStore = [];
              MedicalConditions = [];
              RejectedMedicalConditions = [];
              Scores = [];
              Biometrics = []}
        
        let actual = getType userSeed2
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
        
    [<Fact>]
    let ``Testing - User.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let inputs = ["""{"Id":"xOivH997vkM4IVVL3VML4aetvjE3",
                            "DateOfBirth":"1990-04-22T00:00:00.000Z",
                            "Country":"Country",
                            "State":"State",
                            "SexAtBirth":"Female",
                            "EthnicBackground":"EthnicBackground",
                            "Education":"Education",
                            "Occupation":"Occupation",
                            "Nationality":"Nationality",
                            "SexualOrientation":"SexualOrientation",
                            "RelationshipStatus":"RelationshipStatus",
                            "Children":3,
                            "Phone":123123123,
                            "Email":"Email",
                            "RegistrationCompleted":false,   
                            "Age":"44 Years",
                            "Weight":{"Value":82.0,"UoM":"kg"},
                            "Height":{"Value":182.0,"UoM":"cm"},
                            "LastMod":1619159481,
                            "RoadmapStatus":"Complete",
                            "LastProcessedGuidelineId":1,
                            "QuestionsStore":[{"QuestionId":"ComplexId",
                                               "SourceGuidelineId":0,
                                               "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                            "QuestionTitle":"QuestionTitle",
                                                            "QuestionType":"YesNo",
                                                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                            "AnswerType":"Bool",
                                                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                            "UoMs":["kg","lbs"],
                                                            "SelectOptions":["FirstOption","SecondOption"],
                                                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                                "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                "LastMod":1619109051,
                                                                                "Content":{"NA":""},"UoM":"kg"}},
                                                "BiometricRules":[{"Age":[">","33 Years"]},
                                                                  {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                  {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                  {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                  {"Sex":"Female"},
                                                                  {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                  {"MedicalCondition":{"Other":"Other"}},
                                                                  {"Score":["BMI",">=",26.0]},
                                                                  {"Score":["Score","<=",100.0]}],
                                                "LastMod":1619109051},
                                                {"QuestionId":"ComplexId",
                                                 "SourceGuidelineId":0,
                                                 "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                             "QuestionTitle":"QuestionTitle",
                                                             "QuestionType":"YesNo",
                                                             "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                             "AnswerType":"Bool",
                                                             "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                             "UoMs":["kg","lbs"],"SelectOptions":["FirstOption","SecondOption"],
                                                             "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                             "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                             "LastMod":1619109051,
                                                             "Content":{"NA":""},"UoM":"kg"}},
                                                 "BiometricRules":[{"Age":[">","33 Years"]},
                                                                   {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                   {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                   {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                   {"Sex":"Female"},
                                                                   {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                   {"MedicalCondition":{"Other":"Other"}},
                                                                   {"Score":["BMI",">=",26.0]},
                                                                   {"Score":["Score","<=",100.0]}],
                                                                   "LastMod":1619109051}],
                            "MedicalConditions":[{"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051},
                                                 {"MedicalCondition":{"Other":"Other"},"LastMod":1619109051}],
                            "RejectedMedicalConditions":[{"RejectedMedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051},
                                                         {"RejectedMedicalCondition":{"Other":"Other"},"LastMod":1619109051}],
                            "Scores":[{"ScoreType":"BMI","ScoreMeasure":32.0,"LastMod":1619109051},
                                      {"ScoreType":"OtherScoreType","ScoreMeasure":32.0,"LastMod":1619109051}],
                            "Biometrics":[{"BiometricType":"SBP","BiometricMeasure":{"Value":33.0,"UoM":"unitOne"},"LastMod":1619109051},
                                          {"BiometricType":"DBP","BiometricMeasure":{"Value":33.0,"UoM":"unitTwo"},"LastMod":1619109051},
                                          {"BiometricType":"Glycemia","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051},
                                          {"BiometricType":"OTHERBIOMETRIC","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051}]}"""] |> List.map cleanSpace
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let biometrics = [Age(GreaterThan, Years 33M);
                          Glycemia(EqualTo, {Value = 33M; UoM = None});
                          Glycemia(EqualTo, {Value = 33M; UoM = Some "mmol/L"});
                          Biometric(SBP, LowerThan, {Value = 120M; UoM = Some "mmHg"});
                          Sex(Female);
                          MedicalCondition(ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})));
                          MedicalCondition(MedicalCondition.Other "Other");
                          BiometricRules.Score(ScoreType.BMI, GreaterThanOrEqual, 26M);
                          BiometricRules.Score(ScoreType.Other "Score", LowerThanOrEqual, 100M)]
        
        let questionStore = {  QuestionId = "ComplexId";
                           SourceGuidelineId = 0;
                           Question = firstQuestion;
                           BiometricRules = biometrics;
                           LastMod = 1619109051L}
        
        let biometrics = [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = 33M; UoM = Some "unitOne"}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.DBP; BiometricMeasure = {Value = 33M; UoM = Some "unitTwo"}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.Specified "OTHERBIOMETRIC"; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};]
       
        let scores = [{ScoreType = ScoreType.BMI; ScoreMeasure = 32M; LastMod = 1619109051L};
                        {ScoreType = ScoreType.Other "OtherScoreType"; ScoreMeasure = 32M; LastMod = 1619109051L}]
        
        let rejectedMedicalConditions = [{RejectedMedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                                         {RejectedMedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        let medicalConditions = [{MedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                                 {MedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        let questionsStore = [questionStore; questionStore]
        
        let expected = 
            [{ Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(1990, 04, 22);
              Country = "Country";
              Age = getAge(DateTime(1990, 04, 22));
              SexAtBirth = SexMeasure.Female;
              State = "State";
              EthnicBackground = "EthnicBackground";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "SexualOrientation";
              RelationshipStatus = "RelationshipStatus";
              Children = 3;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                  
              Weight = {Value = 82M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = questionsStore;
              MedicalConditions = medicalConditions;
              RejectedMedicalConditions = rejectedMedicalConditions;
              Scores = scores;
              Biometrics = biometrics}]  
        
        let actual = inputs |> List.map getType
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - Coordinates.ToJson`` () =

        
        let input = {Longitude = 322342.0; Latitude = 123123.0;}
        let expected = cleanSpace"""{"Longitude": 322342.0,"Latitude": 123123.0}"""
        
        let actual = cleanSpace ((toJson input).ToString())
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - Coordinates.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let input = cleanSpace """{"Longitude": 322342.0,"Latitude": 123123.0}"""
        
        let expected = {Longitude = 322342.0; Latitude = 123123.0;}
        
        let actual = getType input
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - UserRecommendation.ToJson`` () =
        
        let input = {
            ScreeningId = "ScreeningId"
            RecommendationId = "RecommendationId"
            Type = RecommendationType.Simple
            Title = "ReccName"
            OneLiner = "One Liner"
            Category = RecommendationCategory.Screening
            Importance = RecommendationImportance.LifeSaving
            Description = "Long Description - the text user will see" 
            Why = "Why"
            What = "What"
            When = DateTime(2010, 07, 24)
            Where = { Longitude = -74.006058; Latitude = 40.712772 }
            ScreeningRisks = "firstRisk"
            ScreeningBenefits = "firstBenefit"
            Grade = NoGrade
            Periodicity = EveryXYears 1
        }
      
        
        let expected = cleanSpace """{"ScreeningId":"ScreeningId",
                                      "RecommendationId":"RecommendationId",
                                      "Type":"Simple",
                                      "Title":"ReccName",
                                      "OneLiner":"One Liner",
                                      "Category":"Screening",
                                      "Importance":"LifeSaving",
                                      "Description":"Long Description - the text user will see",
                                      "Why":"Why",
                                      "What":"What",
                                      "When":"2010-07-24T00:00:00.000Z",
                                      "Where":{"Longitude":-74.006058,"Latitude":40.712772},
                                      "ScreeningRisks":"firstRisk",
                                      "ScreeningBenefits":"firstBenefit",
                                      "Grade":"No Grade",
                                      "Periodicity":"Every 1 Years"}"""
        
        let actual = cleanSpace ((toJson input).ToString())
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - UserRecommendation.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let input = cleanSpace """{"ScreeningId":"ScreeningId",
                                   "RecommendationId":"RecommendationId",
                                   "Type":"Simple",
                                   "Title":"ReccName",
                                   "OneLiner":"One Liner",
                                   "Category":"Screening",
                                   "Importance":"LifeSaving",
                                   "Description":"Long Description - the text user will see",
                                   "Why":"Why",
                                   "What":"What",
                                   "When":"2010-07-24T00:00:00.000Z",
                                   "Where":{"Longitude":-74.006058,"Latitude":40.712772},
                                   "ScreeningRisks":"firstRisk",
                                   "ScreeningBenefits":"firstBenefit",
                                   "Grade":"No Grade",
                                   "Periodicity":"Every 1 Years"}"""

        let expected = {
            ScreeningId = "ScreeningId"
            RecommendationId = "RecommendationId"
            Type = RecommendationType.Simple
            Title = "ReccName"
            OneLiner = "One Liner"
            Category = RecommendationCategory.Screening
            Importance = RecommendationImportance.LifeSaving
            Why = "Why"
            What = "What"
            When = DateTime(2010, 07, 24)
            Where = { Longitude = -74.006058; Latitude = 40.712772 }
            Description = "Long Description - the text user will see" 
            ScreeningRisks = "firstRisk"
            ScreeningBenefits = "firstBenefit"
            Grade = NoGrade
            Periodicity = EveryXYears 1
        }
        
        let actual = getType input
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - GuidelineInfo.ToJson`` () =
        
        let input = {
            ID = "id"
            Name = "Name"
            Link = "https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening"
            Description = "Description"
            Multistage = true
            Stages = ["firstStage"; "secondStage"]
        }
      
        let expected = cleanSpace """{"ID":"id",
                                      "Name":"Name",
                                      "Link":"https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening",
                                      "Description":"Description",
                                      "Multistage":true,
                                      "Stages":["firstStage","secondStage"]}"""
        
        let actual = cleanSpace ((toJson input).ToString())
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - GuidelineInfo.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let input = cleanSpace """{"ID":"id",
                                   "Name":"Name",
                                   "Link":"https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening",
                                   "Description":"Description",
                                   "Multistage":true,
                                   "Stages":["firstStage","secondStage"]}"""
        let expected = {
            ID = "id"
            Name = "Name"
            Link = "https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening"
            Description = "Description"
            Multistage = true
            Stages = ["firstStage"; "secondStage"]
        }
        
        let actual = getType input
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))            
        

    [<Fact>]
    let ``Testing - GuidelineLevelRecommendation.ToJson`` () =
        
        let userRecommendation = {
            ScreeningId = "ScreeningId"
            RecommendationId = "RecommendationId"
            Type = RecommendationType.Simple            
            Title = "ReccName"
            OneLiner = "One Liner"
            Category = RecommendationCategory.Genetic
            Importance = RecommendationImportance.LifeSaving
            Why = "Why"
            What = "What"
            When = DateTime(2010, 07, 24)
            Where = { Longitude = -74.006058; Latitude = 40.712772 }
            Description = "Long Description - the text user will see" 
            ScreeningRisks = "firstRisk"
            ScreeningBenefits = "firstBenefit"
            Grade = NoGrade
            Periodicity = EveryXYears 1
        }
        
        let guidelineInfo = {
            ID = "id"
            Name = "Name"
            Link = "https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening"
            Description = "Description"
            Multistage = true
            Stages = ["firstStage"; "secondStage"]
        }
        
        let input = {GuidelineInfo = guidelineInfo; UserRecommendations = [SimpleUserRecommendation userRecommendation; SimpleUserRecommendation userRecommendation]}
        
        let expected = cleanSpace """{"GuidelineInfo":
                                            {"ID":"id",
                                             "Name":"Name",
                                             "Link":"https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening",
                                             "Description":"Description",
                                             "Multistage":true,
                                             "Stages":["firstStage","secondStage"]
                                             },
                                      "UserRecommendations":[
                                                {"SimpleUserRecommendation": {"ScreeningId":"ScreeningId",
                                                                         "RecommendationId":"RecommendationId",
                                                                         "Type":"Simple",
                                                                         "Title":"ReccName",
                                                                         "OneLiner":"One Liner",
                                                                         "Category":"Genetic",
                                                                         "Importance":"LifeSaving",
                                                                         "Description":"Long Description - the text user will see",
                                                                         "Why":"Why",
                                                                         "What":"What",
                                                                         "When":"2010-07-24T00:00:00.000Z",
                                                                         "Where":{"Longitude":-74.006058,"Latitude":40.712772},
                                                                         "ScreeningRisks":"firstRisk",
                                                                         "ScreeningBenefits":"firstBenefit",
                                                                         "Grade":"No Grade",
                                                                         "Periodicity":"Every 1 Years"}
                                                                         },
                                                {"SimpleUserRecommendation":{"ScreeningId":
                                                                "ScreeningId","RecommendationId":
                                                                "RecommendationId",
                                                                "Type":"Simple",
                                                                "Title":"ReccName",
                                                                "OneLiner":"One Liner",
                                                                "Category":"Genetic",
                                                                "Importance":"LifeSaving",
                                                                "Description":"Long Description - the text user will see",
                                                                "Why":"Why",
                                                                "What":"What",
                                                                "When":"2010-07-24T00:00:00.000Z",
                                                                "Where":{"Longitude":-74.006058,"Latitude":40.712772},
                                                                "ScreeningRisks":"firstRisk",
                                                                "ScreeningBenefits":"firstBenefit",
                                                                "Grade":"No Grade",
                                                                "Periodicity":"Every 1 Years"}}]}"""
       
        let actual = cleanSpace ((toJson input).ToString())
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - GuidelineLevelRecommendation.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let input = cleanSpace """{"GuidelineInfo":
                                            {"ID":"id",
                                             "Name":"Name",
                                             "Link":"https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening",
                                             "Description":"Description",
                                             "Multistage":true,
                                             "Stages":["firstStage","secondStage"]
                                             },
                                      "UserRecommendations":[
                                                {"SimpleUserRecommendation": {"ScreeningId":"ScreeningId",
                                                                         "RecommendationId":"RecommendationId",
                                                                         "Type":"Simple",
                                                                         "Title":"ReccName",
                                                                         "OneLiner":"One Liner",
                                                                         "Category":"Genetic",
                                                                         "Importance":"LifeSaving",
                                                                         "Description":"Long Description - the text user will see",
                                                                         "Why":"Why",
                                                                         "What":"What",
                                                                         "When":"2010-07-24T00:00:00.000Z",
                                                                         "Where":{"Longitude":-74.006058,"Latitude":40.712772},
                                                                         "ScreeningRisks":"firstRisk",
                                                                         "ScreeningBenefits":"firstBenefit",
                                                                         "Grade":"No Grade",
                                                                         "Periodicity":"Every 1 Years"}
                                                                         },
                                                {"SimpleUserRecommendation":{"ScreeningId":
                                                                "ScreeningId","RecommendationId":
                                                                "RecommendationId",
                                                                "Type":"Simple",
                                                                "Title":"ReccName",
                                                                "OneLiner":"One Liner",
                                                                "Category":"Genetic",
                                                                "Importance":"LifeSaving",
                                                                "Description":"Long Description - the text user will see",
                                                                "Why":"Why",
                                                                "What":"What",
                                                                "When":"2010-07-24T00:00:00.000Z",
                                                                "Where":{"Longitude":-74.006058,"Latitude":40.712772},
                                                                "ScreeningRisks":"firstRisk",
                                                                "ScreeningBenefits":"firstBenefit",
                                                                "Grade":"No Grade",
                                                                "Periodicity":"Every 1 Years"}}]}"""
        
        let userRecommendation = {
            ScreeningId = "ScreeningId"
            RecommendationId = "RecommendationId"
            Type = RecommendationType.Simple            
            Title = "ReccName"
            OneLiner = "One Liner"
            Category = RecommendationCategory.Genetic
            Importance = RecommendationImportance.LifeSaving
            Why = "Why"
            What = "What"
            When = DateTime(2010, 07, 24)
            Where = { Longitude = -74.006058; Latitude = 40.712772 }
            Description = "Long Description - the text user will see" 
            ScreeningRisks = "firstRisk"
            ScreeningBenefits = "firstBenefit"
            Grade = NoGrade
            Periodicity = EveryXYears 1
        }
        
        let guidelineInfo = {
            ID = "id"
            Name = "Name"
            Link = "https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening"
            Description = "Description"
            Multistage = true
            Stages = ["firstStage"; "secondStage"]
        }
        
        let expected = {GuidelineInfo = guidelineInfo; UserRecommendations = [SimpleUserRecommendation userRecommendation; SimpleUserRecommendation userRecommendation]}
        
        let actual = getType input
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        

    [<Fact>]
    let ``Testing - Roadmap.ToJson`` () =
        
        let userRecommendation = {
            ScreeningId = "ScreeningId"
            RecommendationId = "RecommendationId"
            Type = RecommendationType.Simple            
            Title = "ReccName"
            OneLiner = "One Liner"
            Category = RecommendationCategory.Genetic
            Importance = RecommendationImportance.LifeSaving
            Description = "Long Description - the text user will see" 
            Why = "Why"
            What = "What"
            When = DateTime(2010, 07, 24)
            Where = { Longitude = -74.006058; Latitude = 40.712772 }
            ScreeningRisks = "firstRisk"
            ScreeningBenefits = "firstBenefit"
            Grade = NoGrade
            Periodicity = EveryXYears 1
        }
        
        
        
        let guidelineInfo = {
            ID = "id"
            Name = "Name"
            Link = "https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening"
            Description = "Description"
            Multistage = true
            Stages = ["firstStage"; "secondStage"]
        }
        
        let guidelineLevelRecommendation = {GuidelineInfo = guidelineInfo; UserRecommendations = [SimpleUserRecommendation userRecommendation; SimpleUserRecommendation userRecommendation]}
        
        let input = {UserId = "userId"; Status = Complete; Recommendations = [guidelineLevelRecommendation; guidelineLevelRecommendation]}
        
        let expected = cleanSpace """{"UserId":"userId",
                                   "Status":"Complete",
                                   "Recommendations":[{"GuidelineInfo":{"ID":"id",
                                                       "Name":"Name",
                                                       "Link":"https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening",
                                                       "Description":"Description",
                                                       "Multistage":true,
                                                       "Stages":["firstStage","secondStage"]},
                                                       "UserRecommendations":[{"SimpleUserRecommendation":
                                                                              {"ScreeningId":"ScreeningId",
                                                                               "RecommendationId":"RecommendationId",
                                                                               "Type":"Simple",
                                                                               "Title": "ReccName",
                                                                               "OneLiner": "One Liner",
                                                                               "Category":"Genetic",
                                                                               "Importance":"LifeSaving",
                                                                               "Description":"Long Description - the text user will see",
                                                                               "Why":"Why",
                                                                               "What":"What",
                                                                               "When":"2010-07-24T00:00:00.000Z",
                                                                               "Where":{"Longitude":-74.006058,"Latitude":40.712772},
                                                                               "ScreeningRisks": "firstRisk",
                                                                               "ScreeningBenefits":"firstBenefit",
                                                                               "Grade":"No Grade",
                                                                               "Periodicity":"Every 1 Years"}},
                                                                               
                                                                               {"SimpleUserRecommendation":
                                                                               {"ScreeningId":"ScreeningId",
                                                                               "RecommendationId":"RecommendationId",
                                                                               "Type":"Simple",
                                                                               "Title": "ReccName",
                                                                               "OneLiner": "One Liner",
                                                                               "Category":"Genetic",
                                                                               "Importance":"LifeSaving",
                                                                               "Description":"Long Description - the text user will see",
                                                                               "Why":"Why",
                                                                               "What":"What",
                                                                               "When":"2010-07-24T00:00:00.000Z",
                                                                               "Where":{"Longitude":-74.006058,"Latitude":40.712772},
                                                                               "ScreeningRisks": "firstRisk",
                                                                               "ScreeningBenefits":"firstBenefit",
                                                                               "Grade":"No Grade",
                                                                               "Periodicity":"Every 1 Years"}}]},
                                                    {"GuidelineInfo":{"ID":"id",
                                                    "Name":"Name",
                                                    "Link":"https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening",
                                                    "Description":"Description",
                                                    "Multistage":true,
                                                    "Stages":["firstStage","secondStage"]},
                                                    "UserRecommendations":[{"SimpleUserRecommendation":
                                                                              {"ScreeningId":"ScreeningId",
                                                                               "RecommendationId":"RecommendationId",
                                                                               "Type":"Simple",
                                                                               "Title": "ReccName",
                                                                               "OneLiner": "One Liner",
                                                                               "Category":"Genetic",
                                                                               "Importance":"LifeSaving",
                                                                               "Description":"Long Description - the text user will see",
                                                                               "Why":"Why",
                                                                               "What":"What",
                                                                               "When":"2010-07-24T00:00:00.000Z",
                                                                               "Where":{"Longitude":-74.006058,"Latitude":40.712772},
                                                                               "ScreeningRisks": "firstRisk",
                                                                               "ScreeningBenefits":"firstBenefit",
                                                                               "Grade":"No Grade",
                                                                               "Periodicity":"Every 1 Years"}},
                                                                              {"SimpleUserRecommendation":
                                                                               {"ScreeningId":"ScreeningId",
                                                                               "RecommendationId":"RecommendationId",
                                                                               "Type":"Simple",
                                                                               "Title": "ReccName",
                                                                               "OneLiner": "One Liner",
                                                                               "Category":"Genetic",
                                                                               "Importance":"LifeSaving",
                                                                               "Description":"Long Description - the text user will see",
                                                                               "Why":"Why",
                                                                               "What":"What",
                                                                               "When":"2010-07-24T00:00:00.000Z",
                                                                               "Where":{"Longitude":-74.006058,"Latitude":40.712772},
                                                                               "ScreeningRisks": "firstRisk",
                                                                               "ScreeningBenefits":"firstBenefit",
                                                                               "Grade":"No Grade",
                                                                               "Periodicity":"Every 1 Years"}}]}]}"""
                                                                    
        let actual = cleanSpace ((toJson input).ToString())
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - Roadmap.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let input = cleanSpace """{"NextQuestionStore":
                                            {"QuestionId":"ComplexId",
                                             "SourceGuidelineId":0,
                                             "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                         "QuestionTitle":"QuestionTitle",
                                                         "QuestionType":"YesNo",
                                                         "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker",
                                                                            "Explanation":""},
                                                                            "AnswerType":"Bool",
                                                                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                                            "UoMs":["kg","lbs"],
                                                                            "SelectOptions":["FirstOption","SecondOption"],
                                                                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                                               "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                               "LastMod":1619109051,
                                                                                               "Content":{"NA":""},
                                                                                               "UoM":"kg"}},
                                                        "BiometricRules":[{"Age":[">","33 Years"]},
                                                                          {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                          {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                          {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                          {"Sex":"Female"},
                                                                          {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                          {"MedicalCondition":{"Other":"Other"}},{"Score":["BMI",">=",26.0]},
                                                                          {"Score":["Score","<=",100.0]}],"LastMod":1619109051},
                                                        "UserState":{"Id":"xOivH997vkM4IVVL3VML4aetvjE3",
                                                                     "DateOfBirth":"1990-04-22T00:00:00.000Z",
                                                                     "Country":"Country",
                                                                     "Age":"44 Years",
                                                                     "SexAtBirth":"Female",
                                                                     "Weight":{"Value":82.0,"UoM":"kg"},
                                                                     "Height":{"Value":182.0,"UoM":"cm"},
                                                                     "LastMod":1619159481,
                                                                     "RoadmapStatus":"Complete",
                                                                     "LastProcessedGuidelineId":1,
                                                                     "QuestionsStore":[{"QuestionId":"ComplexId",
                                                                                        "SourceGuidelineId":0,
                                                                                        "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                                    "QuestionTitle":"QuestionTitle",
                                                                                                    "QuestionType":"YesNo",
                                                                                                    "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                                                                    "AnswerType":"Bool",
                                                                                                    "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                                                                    "UoMs":["kg","lbs"],
                                                                                                    "SelectOptions":["FirstOption","SecondOption"],
                                                                                                    "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                                                    "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                                    "LastMod":1619109051,"Content":{"NA":""},"UoM":"kg"}},
                                                                                                    "BiometricRules":[{"Age":[">","33 Years"]},
                                                                                                                      {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                                                                      {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                                                                      {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                                                                      {"Sex":"Female"},
                                                                                                                      {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                                                                      {"MedicalCondition":{"Other":"Other"}},
                                                                                                                      {"Score":["BMI",">=",26.0]},{"Score":["Score","<=",100.0]}],
                                                                                                    "LastMod":1619109051},
                                                                                        {"QuestionId":"ComplexId",
                                                                                         "SourceGuidelineId":0,
                                                                                         "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                                     "QuestionTitle":"QuestionTitle",
                                                                                                     "QuestionType":"YesNo",
                                                                                                     "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                                                                     "AnswerType":"Bool",
                                                                                                     "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                                                                     "UoMs":["kg","lbs"],
                                                                                                     "SelectOptions":["FirstOption","SecondOption"],
                                                                                                     "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                                                                        "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                                                        "LastMod":1619109051,"Content":{"NA":""},"UoM":"kg"}},
                                                                                                                        "BiometricRules":[{"Age":[">","33 Years"]},
                                                                                                                                          {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                                                                                          {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                                                                                          {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                                                                                          {"Sex":"Female"},
                                                                                                                                          {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                                                                                          {"MedicalCondition":{"Other":"Other"}},{"Score":["BMI",">=",26.0]},
                                                                                                                                          {"Score":["Score","<=",100.0]}],"LastMod":1619109051}],
                                                                                                                        "MedicalConditions":[{"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051},
                                                                                                                                             {"MedicalCondition":{"Other":"Other"},"LastMod":1619109051}],
                                                                                                                        "RejectedMedicalConditions":[{"RejectedMedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051},
                                                                                                                                                     {"RejectedMedicalCondition":{"Other":"Other"},"LastMod":1619109051}],
                                                                                                                        "Scores":[{"ScoreType":"BMI","ScoreMeasure":32.0,"LastMod":1619109051},
                                                                                                                                  {"ScoreType":"OtherScoreType","ScoreMeasure":32.0,"LastMod":1619109051}],
                                                                                                                        "Biometrics":[{"BiometricType":"SBP","BiometricMeasure":{"Value":33.0,"UoM":"unitOne"},"LastMod":1619109051},
                                                                                                                                      {"BiometricType":"DBP","BiometricMeasure":{"Value":33.0,"UoM":"unitTwo"},"LastMod":1619109051},
                                                                                                                                      {"BiometricType":"Glycemia","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051},
                                                                                                                                      {"BiometricType":"OTHERBIOMETRIC","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051}]}}"""
        let userRecommendation = {
            ScreeningId = "ScreeningId"
            RecommendationId = "RecommendationId"
            Type = RecommendationType.Simple            
            Title = "ReccName"
            OneLiner = "One Liner"
            Category = RecommendationCategory.Genetic
            Importance = RecommendationImportance.LifeSaving
            Why = "Why"
            What = "What"
            When = DateTime(2010, 07, 24)
            Where = { Longitude = -74.006058; Latitude = 40.712772 }
            Description = "Long Description - the text user will see" 
            ScreeningRisks = "firstRisk"
            ScreeningBenefits = "firstBenefit"
            Grade = NoGrade
            Periodicity = EveryXYears 1
        }
        
        let guidelineInfo = {
            ID = "id"
            Name = "Name"
            Link = "https://www.uspreventiveservicestaskforce.org/uspstf/recommendation/abdominal-aortic-aneurysm-screening"
            Description = "Description"
            Multistage = true
            Stages = ["firstStage"; "secondStage"]
        }
        
        let guidelineLevelRecommendation = {GuidelineInfo = guidelineInfo; UserRecommendations = [SimpleUserRecommendation userRecommendation; SimpleUserRecommendation userRecommendation]}
        
        let expected = {UserId = "userId"; Status = Complete; Recommendations = [guidelineLevelRecommendation; guidelineLevelRecommendation]}
        
        let actual = getType input
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - NextQuestionPayload.ToJson`` () =
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM"
          QuestionTitle = "QuestionTitle"
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition: Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let biometrics = [Age(GreaterThan, Years 33M);
                      Glycemia(EqualTo, {Value = 33M; UoM = None});
                      Glycemia(EqualTo, {Value = 33M; UoM = Some "mmol/L"});
                      Biometric(SBP, LowerThan, {Value = 120M; UoM = Some "mmHg"});
                      Sex(Female);
                      MedicalCondition(ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})));
                      MedicalCondition(MedicalCondition.Other "Other");
                      BiometricRules.Score(ScoreType.BMI, GreaterThanOrEqual, 26M);
                      BiometricRules.Score(ScoreType.Other "Score", LowerThanOrEqual, 100M)]
        
        let newQuestionStore = {  QuestionId = "ComplexId";
                               SourceGuidelineId = 0;
                               Question = firstQuestion;
                               BiometricRules = biometrics;
                               LastMod = 1619109051L
                             }
        
        let biometrics = [Age(GreaterThan, Years 33M);
                          Glycemia(EqualTo, {Value = 33M; UoM = None});
                          Glycemia(EqualTo, {Value = 33M; UoM = Some "mmol/L"});
                          Biometric(SBP, LowerThan, {Value = 120M; UoM = Some "mmHg"});
                          Sex(Female);
                          MedicalCondition(ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})));
                          MedicalCondition(MedicalCondition.Other "Other");
                          BiometricRules.Score(ScoreType.BMI, GreaterThanOrEqual, 26M);
                          BiometricRules.Score(ScoreType.Other "Score", LowerThanOrEqual, 100M)]
        
        let questionStore = {  QuestionId = "ComplexId";
                           SourceGuidelineId = 0;
                           Question = firstQuestion;
                           BiometricRules = biometrics;
                           LastMod = 1619109051L}
        
        let biometrics = [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = 33M; UoM = Some "unitOne"}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.DBP; BiometricMeasure = {Value = 33M; UoM = Some "unitTwo"}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.Specified "OTHERBIOMETRIC"; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};]
       
        let scores = [{ScoreType = ScoreType.BMI; ScoreMeasure = 32M; LastMod = 1619109051L};
                        {ScoreType = ScoreType.Other "OtherScoreType"; ScoreMeasure = 32M; LastMod = 1619109051L}]
        
        let rejectedMedicalConditions = [{RejectedMedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                                         {RejectedMedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        let medicalConditions = [{MedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                                 {MedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        let questionsStore = [questionStore; questionStore]
        
        let userState = { Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(1990, 04, 22);
              Country = "Country";
              Age = Years 32.16M;
              SexAtBirth = SexMeasure.Female;              
              State = "State";
              EthnicBackground = "EthnicBackground";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "SexualOrientation";
              RelationshipStatus = "RelationshipStatus";
              Children = 3;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                  
              Weight = {Value = 82M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = questionsStore;
              MedicalConditions = medicalConditions;
              RejectedMedicalConditions = rejectedMedicalConditions;
              Scores = scores;
              Biometrics = biometrics}
        
        let input = {
          NextQuestionStore = Some newQuestionStore;
          UserState = Some userState;
        }
        
        
        let expected = cleanSpace """{"NextQuestionStore":
                                            {"QuestionId":"ComplexId",
                                             "SourceGuidelineId":0,
                                             "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                         "QuestionTitle":"QuestionTitle",
                                                         "QuestionType":"YesNo",
                                                         "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker",
                                                                            "Explanation":""},
                                                                            "AnswerType":"Bool",
                                                                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                                            "UoMs":["kg","lbs"],
                                                                            "SelectOptions":["FirstOption","SecondOption"],
                                                                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                                               "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                               "LastMod":1619109051,
                                                                                               "Content":{"NA":""},
                                                                                               "UoM":"kg"}},
                                                        "BiometricRules":[{"Age":[">","33 Years"]},
                                                                          {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                          {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                          {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                          {"Sex":"Female"},
                                                                          {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                          {"MedicalCondition":{"Other":"Other"}},{"Score":["BMI",">=",26.0]},
                                                                          {"Score":["Score","<=",100.0]}],"LastMod":1619109051},
                                                        "UserState":{"Id":"xOivH997vkM4IVVL3VML4aetvjE3",
                                                                     "DateOfBirth":"1990-04-22T00:00:00.000Z",
                                                                     "Country":"Country",
                                                                     "State":"State",
                                                                     "SexAtBirth":"Female",
                                                                     "EthnicBackground":"EthnicBackground",
                                                                     "Education":"Education",
                                                                     "Occupation":"Occupation",
                                                                     "Nationality":"Nationality",
                                                                     "SexualOrientation":"SexualOrientation",
                                                                     "RelationshipStatus":"RelationshipStatus",
                                                                     "Children":3,
                                                                     "Phone":123123123,
                                                                     "Email":"Email",
                                                                     "RegistrationCompleted":false,                                                                       
                                                                     "Age":"32.16 Years",
                                                                     "Weight":{"Value":82.0,"UoM":"kg"},
                                                                     "Height":{"Value":182.0,"UoM":"cm"},
                                                                     "LastMod":1619159481,
                                                                     "RoadmapStatus":"Complete",
                                                                     "LastProcessedGuidelineId":1,
                                                                     "QuestionsStore":[{"QuestionId":"ComplexId",
                                                                                        "SourceGuidelineId":0,
                                                                                        "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                                    "QuestionTitle":"QuestionTitle",
                                                                                                    "QuestionType":"YesNo",
                                                                                                    "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                                                                    "AnswerType":"Bool",
                                                                                                    "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                                                                    "UoMs":["kg","lbs"],
                                                                                                    "SelectOptions":["FirstOption","SecondOption"],
                                                                                                    "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                                                    "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                                    "LastMod":1619109051,"Content":{"NA":""},"UoM":"kg"}},
                                                                                                    "BiometricRules":[{"Age":[">","33 Years"]},
                                                                                                                      {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                                                                      {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                                                                      {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                                                                      {"Sex":"Female"},
                                                                                                                      {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                                                                      {"MedicalCondition":{"Other":"Other"}},
                                                                                                                      {"Score":["BMI",">=",26.0]},{"Score":["Score","<=",100.0]}],
                                                                                                    "LastMod":1619109051},
                                                                                        {"QuestionId":"ComplexId",
                                                                                         "SourceGuidelineId":0,
                                                                                         "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                                     "QuestionTitle":"QuestionTitle",
                                                                                                     "QuestionType":"YesNo",
                                                                                                     "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                                                                     "AnswerType":"Bool",
                                                                                                     "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                                                                     "UoMs":["kg","lbs"],
                                                                                                     "SelectOptions":["FirstOption","SecondOption"],
                                                                                                     "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                                                                        "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                                                        "LastMod":1619109051,"Content":{"NA":""},"UoM":"kg"}},
                                                                                                                        "BiometricRules":[{"Age":[">","33 Years"]},
                                                                                                                                          {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                                                                                          {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                                                                                          {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                                                                                          {"Sex":"Female"},
                                                                                                                                          {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                                                                                          {"MedicalCondition":{"Other":"Other"}},{"Score":["BMI",">=",26.0]},
                                                                                                                                          {"Score":["Score","<=",100.0]}],"LastMod":1619109051}],
                                                                                                                        "MedicalConditions":[{"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051},
                                                                                                                                             {"MedicalCondition":{"Other":"Other"},"LastMod":1619109051}],
                                                                                                                        "RejectedMedicalConditions":[{"RejectedMedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051},
                                                                                                                                                     {"RejectedMedicalCondition":{"Other":"Other"},"LastMod":1619109051}],
                                                                                                                        "Scores":[{"ScoreType":"BMI","ScoreMeasure":32.0,"LastMod":1619109051},
                                                                                                                                  {"ScoreType":"OtherScoreType","ScoreMeasure":32.0,"LastMod":1619109051}],
                                                                                                                        "Biometrics":[{"BiometricType":"SBP","BiometricMeasure":{"Value":33.0,"UoM":"unitOne"},"LastMod":1619109051},
                                                                                                                                      {"BiometricType":"DBP","BiometricMeasure":{"Value":33.0,"UoM":"unitTwo"},"LastMod":1619109051},
                                                                                                                                      {"BiometricType":"Glycemia","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051},
                                                                                                                                      {"BiometricType":"OTHERBIOMETRIC","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051}]}}"""

        let actual = cleanSpace ((toJson input).ToString())
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))
        
    [<Fact>]
    let ``Testing - NextQuestionPayload.FromJson`` () =
        
        let getType json = 
            match parseJson json with
            | Ok result -> result
            | Error e -> failwith (e.ToString())
        
        let input = cleanSpace """{"NextQuestionStore":{"QuestionId":"ComplexId",
                           "SourceGuidelineId":0,
                           "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                       "QuestionTitle":"QuestionTitle",
                                       "QuestionType":"YesNo",
                                       "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                       "AnswerType":"Bool",
                                       "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                       "UoMs":["kg","lbs"],
                                       "SelectOptions":["FirstOption","SecondOption"],
                                       "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                          "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                          "LastMod":1619109051,
                                                          "Content":{"NA":""},
                                                          "UoM":"kg"}},
                            "BiometricRules":[{"Age":[">","33 Years"]},
                                              {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                              {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                              {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                              {"Sex":"Female"},
                                              {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                              {"MedicalCondition":{"Other":"Other"}},
                                              {"Score":["BMI",">=",26.0]},
                                              {"Score":["Score","<=",100.0]}],
                            "LastMod":1619109051},
                                       "UserState": {"Id":"xOivH997vkM4IVVL3VML4aetvjE3",
                            "DateOfBirth":"1990-04-22T00:00:00.000Z",
                            "Country":"Country",
                            "State":"State",
                            "SexAtBirth":"Female",
                            "EthnicBackground":"EthnicBackground",
                            "Education":"Education",
                            "Occupation":"Occupation",
                            "Nationality":"Nationality",
                            "SexualOrientation":"SexualOrientation",
                            "RelationshipStatus":"RelationshipStatus",
                            "Children":3,
                            "Phone":123123123,
                            "Email":"Email",
                            "RegistrationCompleted":false,                              
                            "Age":"32.16 Years",
                            "SexAtBirth":"Female",
                            "Weight":{"Value":82.0,"UoM":"kg"},
                            "Height":{"Value":182.0,"UoM":"cm"},
                            "LastMod":1619159481,
                            "RoadmapStatus":"Complete",
                            "LastProcessedGuidelineId":1,
                            "QuestionsStore":[{"QuestionId":"ComplexId",
                                               "SourceGuidelineId":0,
                                               "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                            "QuestionTitle":"QuestionTitle",
                                                            "QuestionType":"YesNo",
                                                            "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                            "AnswerType":"Bool",
                                                            "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                            "UoMs":["kg","lbs"],
                                                            "SelectOptions":["FirstOption","SecondOption"],
                                                            "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                                                "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                                                "LastMod":1619109051,
                                                                                "Content":{"NA":""},"UoM":"kg"}},
                                                "BiometricRules":[{"Age":[">","33 Years"]},
                                                                  {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                  {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                  {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                  {"Sex":"Female"},
                                                                  {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                  {"MedicalCondition":{"Other":"Other"}},
                                                                  {"Score":["BMI",">=",26.0]},
                                                                  {"Score":["Score","<=",100.0]}],
                                                "LastMod":1619109051},
                                                {"QuestionId":"ComplexId",
                                                 "SourceGuidelineId":0,
                                                 "Question":{"Id":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                             "QuestionTitle":"QuestionTitle",
                                                             "QuestionType":"YesNo",
                                                             "QuestionContent":{"Content":"Is the following condition true in your case? Condition:Ever smoker","Explanation":""},
                                                             "AnswerType":"Bool",
                                                             "Validation":[{"UoM":"Unit","Min":35.0,"Max":60.0}],
                                                             "UoMs":["kg","lbs"],"SelectOptions":["FirstOption","SecondOption"],
                                                             "AnswerRecipient":{"Id":"DJJWGPFjAwcZvk4RvIe2OLfQovJW",
                                                             "SourceQuestionId":"jQuSJiZHOCLvXM55nCMmdQ5jXSOM",
                                                             "LastMod":1619109051,
                                                             "Content":{"NA":""},"UoM":"kg"}},
                                                 "BiometricRules":[{"Age":[">","33 Years"]},
                                                                   {"Glycemia":["=",{"Value":33.0,"UoM":"NA"}]},
                                                                   {"Glycemia":["=",{"Value":33.0,"UoM":"mmol/L"}]},
                                                                   {"Biometric":["SBP","<",{"Value":120.0,"UoM":"mmHg"}]},
                                                                   {"Sex":"Female"},
                                                                   {"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}}},
                                                                   {"MedicalCondition":{"Other":"Other"}},
                                                                   {"Score":["BMI",">=",26.0]},
                                                                   {"Score":["Score","<=",100.0]}],
                                                                   "LastMod":1619109051}],
                            "MedicalConditions":[{"MedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051},
                                                 {"MedicalCondition":{"Other":"Other"},"LastMod":1619109051}],
                            "RejectedMedicalConditions":[{"RejectedMedicalCondition":{"ICD":{"Code":"Z12.2","Description":"Existing Medical Condition 2"}},"LastMod":1619109051},
                                                         {"RejectedMedicalCondition":{"Other":"Other"},"LastMod":1619109051}],
                            "Scores":[{"ScoreType":"BMI","ScoreMeasure":32.0,"LastMod":1619109051},
                                      {"ScoreType":"OtherScoreType","ScoreMeasure":32.0,"LastMod":1619109051}],
                            "Biometrics":[{"BiometricType":"SBP","BiometricMeasure":{"Value":33.0,"UoM":"unitOne"},"LastMod":1619109051},
                                          {"BiometricType":"DBP","BiometricMeasure":{"Value":33.0,"UoM":"unitTwo"},"LastMod":1619109051},
                                          {"BiometricType":"GLYCEMIA","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051},
                                          {"BiometricType":"OTHERBIOMETRIC","BiometricMeasure":{"Value":33.0,"UoM":"NA"},"LastMod":1619109051}]}}"""
        
        let firstQuestion = {
          Id = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
          QuestionTitle = "QuestionTitle";
          QuestionType = QuestionType.YesNo;
          QuestionContent = {Content = "Is the following condition true in your case? Condition:Ever smoker"; Explanation = ""};
          AnswerType = AnswerType.Bool;
          Validation = [{UoM = "Unit"; Min = 35.0; Max = 60.0;}];
          UoMs = ["kg"; "lbs"];
          SelectOptions = ["FirstOption"; "SecondOption"];
          AnswerRecipient = {
            Id = "DJJWGPFjAwcZvk4RvIe2OLfQovJW";
            SourceQuestionId = "jQuSJiZHOCLvXM55nCMmdQ5jXSOM";
            LastMod = 1619109051L;
            Content = NA "";
            UoM = Some "kg"
          }
        }
        
        let biometrics = [Age(GreaterThan, Years 33M);
                      Glycemia(EqualTo, {Value = 33M; UoM = None});
                      Glycemia(EqualTo, {Value = 33M; UoM = Some "mmol/L"});
                      Biometric(SBP, LowerThan, {Value = 120M; UoM = Some "mmHg"});
                      Sex(Female);
                      MedicalCondition(ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})));
                      MedicalCondition(MedicalCondition.Other "Other");
                      BiometricRules.Score(ScoreType.BMI, GreaterThanOrEqual, 26M);
                      BiometricRules.Score(ScoreType.Other "Score", LowerThanOrEqual, 100M)]
        
        let questionStore = {  QuestionId = "ComplexId";
                               SourceGuidelineId = 0;
                               Question = firstQuestion;
                               BiometricRules = biometrics;
                               LastMod = 1619109051L
                             }
        
        let biometrics = [Age(GreaterThan, Years 33M);
                          Glycemia(EqualTo, {Value = 33M; UoM = None});
                          Glycemia(EqualTo, {Value = 33M; UoM = Some "mmol/L"});
                          Biometric(SBP, LowerThan, {Value = 120M; UoM = Some "mmHg"});
                          Sex(Female);
                          MedicalCondition(ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})));
                          MedicalCondition(MedicalCondition.Other "Other");
                          BiometricRules.Score(ScoreType.BMI, GreaterThanOrEqual, 26M);
                          BiometricRules.Score(ScoreType.Other "Score", LowerThanOrEqual, 100M)]
        
        let newQuestionStore = {  QuestionId = "ComplexId";
                           SourceGuidelineId = 0;
                           Question = firstQuestion;
                           BiometricRules = biometrics;
                           LastMod = 1619109051L}
        
        let biometrics = [{BiometricType = BiometricType.SBP; BiometricMeasure = {Value = 33M; UoM = Some "unitOne"}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.DBP; BiometricMeasure = {Value = 33M; UoM = Some "unitTwo"}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};
                          {BiometricType = BiometricType.Specified "OTHERBIOMETRIC"; BiometricMeasure = {Value = 33M; UoM = None}; LastMod = 1619109051L};]
       
        let scores = [{ScoreType = ScoreType.BMI; ScoreMeasure = 32M; LastMod = 1619109051L};
                        {ScoreType = ScoreType.Other "OtherScoreType"; ScoreMeasure = 32M; LastMod = 1619109051L}]
        
        let rejectedMedicalConditions = [{RejectedMedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                                         {RejectedMedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        let medicalConditions = [{MedicalCondition = ICD (({Code = "Z12.2"; Description = "Existing Medical Condition 2"})); LastMod = 1619109051L;};
                                 {MedicalCondition = MedicalCondition.Other "Other"; LastMod = 1619109051L;}]
        let questionsStore = [questionStore; questionStore]
        
        let userState = { Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(1990, 04, 22);
              Country = "Country";
              Age = Years 32.16M;
              SexAtBirth = SexMeasure.Female;
              State = "State";
              EthnicBackground = "EthnicBackground";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "SexualOrientation";
              RelationshipStatus = "RelationshipStatus";
              Children = 3;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                  
              Weight = {Value = 82M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = questionsStore;
              MedicalConditions = medicalConditions;
              RejectedMedicalConditions = rejectedMedicalConditions;
              Scores = scores;
              Biometrics = biometrics}
        
        let expected = {
          NextQuestionStore = Some newQuestionStore;
          UserState = Some userState;
        }
        
        let actual = getType input
        
        writeExpected expected
        writeActual actual
        
        Assert.True((actual = expected))                             