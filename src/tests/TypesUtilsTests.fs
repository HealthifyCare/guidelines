module TypesUtilsTests

open System
open FSharpPlus
open FSharpPlus.Data
open Xunit
open Xunit.Abstractions

open Guidelines
open TypesUtils
open Types

type TypesUtilsTests(output: ITestOutputHelper) =
        
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    [<Fact>]
    let ``Testing - getAge'`` () =
        
        //TODO - clarify how datetime will come from front-end
        //http://www.fssnip.net/1G/title/Calculating-Age - source of Marius' function
        
        let referenceDateString : string = "11/27/2020"            
        let birthDatesString : string list = ["4/26/1987"; "5/5/1993"; "5/10/2020"; "12/26/1987"; "12/26/2025"]
        
        let inputReferenceDate = DateTime.Parse(referenceDateString, System.Globalization.CultureInfo.InvariantCulture)
        let inputBirthDates = [for date in birthDatesString do yield DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture)]
                
        let expectedAge = [Years 33.59M;
                           Years 27.56M;
                           Years 0.55M;
                           Years 32.92M;
                           Years 0M]
        
        let actualAge = inputBirthDates |> List.map(fun inputDate -> getAge' inputReferenceDate inputDate)
        
        writeExpected expectedAge
        writeActual actualAge
        
        Assert.True((expectedAge = actualAge))
        
    [<Fact>]
    let ``Testing - parseICD`` () =
        
        (* This was Marius' implementation - for now we maintain it here *)
        
        let parseICD_old (s: string) =
            match s with
            | x when x.Contains("[") && x.Contains("]") && x.Contains(":") ->
                let [|code; description|] = x.Replace("[", "").Replace("]", "").Split(":")
                {Code = code.ToUpper() |> trim; Description = description |> trim} |> Some
            | _ -> None
       
        let inputICD = [
                        "[Z17: Description Text Here]";
                        "[D04.5: Description Text Here]";
                        "[G42:Description Text Here]";
                        "[  C17.2   :   Description Text Here    ]";
                        "[ F99 :Description Text Here ]";
                        "[Z17.21: Description Text Here]";
                        "[Z17.21 Description Text Here]";
                        "[Z7: Description Text Here]";
                        "[Z: Description Text Here]";
                        "[777: Description Text Here]";
                        "[zZz: Description Text Here]";
                        "[z89: Description Text Here]";
                        "[z89..234 Description Text Here]";
                        "[Z17.6.2.34 Description Text Here]";
                        "[Z178 Test Description Here]";
                        "[Z178.98 Description Text Here]";
                        ]
        
        let expectedICD = [{Code = "Z17"; Description = "Description Text Here"} |> Some;
                            {Code = "D04.5"; Description = "Description Text Here"} |> Some;
                            {Code = "G42"; Description = "Description Text Here"} |> Some;
                            {Code = "C17.2"; Description = "Description Text Here"} |> Some;
                            {Code = "F99"; Description = "Description Text Here"} |> Some;
                            {Code = "Z17.21"; Description = "Description Text Here"} |> Some;
                            None;
                            {Code = "Z7"; Description = "Description Text Here"} |> Some;
                            {Code = "Z"; Description = "Description Text Here"} |> Some;
                            {Code = "777"; Description = "Description Text Here"} |> Some;
                            {Code = "ZZZ"; Description = "Description Text Here"} |> Some;
                            {Code = "Z89"; Description = "Description Text Here"} |> Some;
                            None; None; None; None;]
        
        let beforeICD = inputICD |> List.map(fun codeToken -> parseICD_old codeToken)
        let actualICD = inputICD |> List.map(fun codeToken -> parseICD codeToken)
        
        writeActual actualICD
        writeActual beforeICD
        writeExpected expectedICD
        
        Assert.True((expectedICD = actualICD))
        Assert.True((beforeICD = actualICD))
        
//    [<Fact>]
//    let ``Testing - getAge - impure function`` () =
//        let InputBirthDatesString : string list = ["4/26/1987"; "5/5/1993"; "5/10/2020"; "4/2/1987"; "12/2/1987"]
//        let InputBirthDates = [for date in InputBirthDatesString do yield DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture)]
//        
//        let calculateExpected (inputDates: DateTime list) =
//            let dateNow = DateTime.Now
//            [for date in inputDates -> Years (decimal dateNow.Year - decimal date.Year)]
//        
//        let expectedAge = [33, 27, 0, 33, 32]
//        let expected = calculateExpected InputBirthDates
//      
//        let actualAge = InputBirthDates |> List.map(fun g -> getAge g)
//        
//        write_obj expected
//        write_obj actualAge
//        
//        Assert.True(5 = 5)