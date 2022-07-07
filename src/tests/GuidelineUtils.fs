module Tests.GuidelineUtils

open System
open FSharpPlus
open FSharpPlus.Data
open Xunit
open Xunit.Abstractions

open Guidelines
open GuidelineUtils
open Types
open BasicTypes

[<Trait("Category", "UnitTest")>]
type GuidelineUtilsTests(output: ITestOutputHelper) =
        
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)

        
    [<Fact>]
    let ``Testing - calculateBMI`` () =
        let inputWeights = [{Value = Decimal (83.00); UoM = Some "kg"};
                           {Value = Decimal (99.208); UoM = Some "lbs"};
                           {Value = Decimal (100.5); UoM = Some "kg"};
                           {Value = Decimal (78.9); UoM = Some "kg"};
                           {Value = Decimal (210.10); UoM = Some "lbs"}]
        
        let inputHeights = [{Value = Decimal (1.82); UoM = Some "m"};
                              {Value = Decimal (160); UoM = Some "cm"};
                              {Value = Decimal (6.135171); UoM = Some "ft"};
                              {Value = Decimal (1.53); UoM = Some "m"};
                              {Value = Decimal (6.2336); UoM = Some "ft"}]

        let expectedBMI = [25.1; 17.6; 28.7; 33.7; 26.4] |> List.map Decimal
        
        let actualsBMI = (List.zip inputWeights inputHeights) |> List.map (fun (weight, height) -> calculateBMI weight height) 
        
        writeActual actualsBMI
        writeExpected expectedBMI
        
        Assert.True((actualsBMI = expectedBMI))
        
    [<Fact>]
    let ``Testing - osteoporosisSelfAssessmentTool`` () =
        let inputWeights = [{Value = Decimal (83.00); UoM = Some "kg"};]                   
        let inputAges = [ Years 55M; ]

        let expectedOST = [5.6M;]
        
        let actualOST = (List.zip inputAges inputWeights) |> List.map (fun (age, weight) -> osteoporosisSelfAssessmentTool age weight) 
        
        writeActual actualOST
        writeExpected expectedOST
        
        Assert.True((actualOST = expectedOST))        
        
    [<Fact>]
    let ``Testing - assessWeightStatus - Adults`` () =
        
        let firstWeightStatus = assessWeightStatus 17M (Years(21M)) SexMeasure.Male
        let secondWeightStatus = assessWeightStatus 19M (Years(21M)) SexMeasure.Male
        let thirdWeightStatus = assessWeightStatus 26M (Years(21M)) SexMeasure.Female
        let fourthWeightStatus = assessWeightStatus 30M (Years(21M)) SexMeasure.Female
        
        Assert.Equal(firstWeightStatus, UnderWeight)
        Assert.Equal(secondWeightStatus, NormalWeight)
        Assert.Equal(thirdWeightStatus, OverWeight)
        Assert.Equal(fourthWeightStatus, Obese)
        
    [<Fact>]
    let ``Testing - assessWeightStatus - Female Children`` () =
        
        let firstWeightStatus = assessWeightStatus 19.5M (Months(24.5M)) SexMeasure.Female
        let secondWeightStatus = assessWeightStatus 16M (Months(35.5M)) SexMeasure.Female
        let thirdWeightStatus = assessWeightStatus 13.5M (Months(50.5M)) SexMeasure.Female
        let fourthWeightStatus = assessWeightStatus 18.4M (Months(73.5M)) SexMeasure.Female
        let fifthWeightStatus = assessWeightStatus 17.7M (Months(110.5M)) SexMeasure.Female
        let sixthWeightStatus = assessWeightStatus 14.3M (Months(133.5M)) SexMeasure.Female
        let seventhWeightStatus = assessWeightStatus 27.1M (Months(158.5M)) SexMeasure.Female
        let eightWeightStatus = assessWeightStatus 25.8M (Months(217.5M)) SexMeasure.Female
        
        Assert.Equal(Obese, firstWeightStatus)
        Assert.Equal(NormalWeight, secondWeightStatus)
        Assert.Equal(UnderWeight, thirdWeightStatus)
        Assert.Equal(OverWeight, fourthWeightStatus)
        Assert.Equal(NormalWeight, fifthWeightStatus)
        Assert.Equal(UnderWeight, sixthWeightStatus)
        Assert.Equal(Obese, seventhWeightStatus)
        Assert.Equal(OverWeight, eightWeightStatus)
        
    [<Fact>]
    let ``Testing - assessWeightStatus - Male Children`` () =
        
        let firstWeightStatus = assessWeightStatus 19.5M (Months(24.5M)) SexMeasure.Male
        let secondWeightStatus = assessWeightStatus 16M (Months(35.5M)) SexMeasure.Male
        let thirdWeightStatus = assessWeightStatus 13.5M (Months(50.5M)) SexMeasure.Male
        let fourthWeightStatus = assessWeightStatus 18.4M (Months(73.5M)) SexMeasure.Male
        let fifthWeightStatus = assessWeightStatus 17.7M (Months(110.5M)) SexMeasure.Male
        let sixthWeightStatus = assessWeightStatus 14.3M (Months(133.5M)) SexMeasure.Male
        let seventhWeightStatus = assessWeightStatus 27.1M (Months(158.5M)) SexMeasure.Male
        let eightWeightStatus = assessWeightStatus 25.8M (Months(217.5M)) SexMeasure.Male
        
        Assert.Equal(Obese, firstWeightStatus)
        Assert.Equal(NormalWeight, secondWeightStatus)
        Assert.Equal(UnderWeight, thirdWeightStatus)
        Assert.Equal(OverWeight, fourthWeightStatus)
        Assert.Equal(NormalWeight, fifthWeightStatus)
        Assert.Equal(UnderWeight, sixthWeightStatus)
        Assert.Equal(Obese, seventhWeightStatus)
        Assert.Equal(OverWeight, eightWeightStatus)
                
        
        

