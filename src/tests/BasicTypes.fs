module Tests.BasicTypes

open Guidelines
open System
open FSharpPlus
open FSharpPlus.Data
open Xunit
open Xunit.Abstractions

open Questions
open Types
open BasicTypes

[<Trait("Category", "UnitTest")>]
type BasicTypesStringConversionTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)              
        
    [<Fact>]
    let ``Testing - BiometricMeasure.ToString`` () =
        
        let firstInput = {Value = 23M; UoM = Some "kg"}
        let secondInput = {Value = 22.4M; UoM = None}
        
        let firstExpected = "23 kg"
        let secondExpected = "22.4"
        
        let firstActual = firstInput.ToString()
        let secondActual = secondInput.ToString()
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual        
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        
    [<Fact>]
    let ``Testing - BiometricMeasure.FromString`` () =
        
        let firstExpected = {Value = 23M; UoM = Some "kg"}
        let secondExpected = {Value = 22.4M; UoM = None}
        
        let firstInput = "23 kg"
        let secondInput = "22.4"
        
        let firstActual = BiometricMeasure.FromString firstInput
        let secondActual = BiometricMeasure.FromString secondInput
        
        writeExpected firstExpected
        writeActual firstActual
        
        writeExpected secondExpected
        writeActual secondActual        
        
        Assert.Equal(firstExpected, firstActual)
        Assert.Equal(secondExpected, secondActual)
        
    [<Fact>]
    let ``Testing - AgeMeasure.ToString`` () =
        
        let inputs = [Years(Decimal(22.0)); Months(Decimal(240.0)); Weeks(Decimal(1000.0))]
        
        let expected = ["22 Years"; "240 Months"; "1000 Weeks";]
        
        let actuals = inputs |> List.map (fun r -> r.ToString())
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
        
    [<Fact>]
    let ``Testing - AgeMeasure.FromString`` () =
        
        let expected = [Years(Decimal(22.0)); Months(Decimal(240.0)); Weeks(Decimal(1000.0))]
        
        let inputs = ["22 Years"; "240 Months"; "1000 Weeks";]
        
        let actuals = inputs |> List.map (fun s -> AgeMeasure.FromString s)
        
        writeExpected expected
        writeActual actuals        

        Assert.True((expected = actuals))
