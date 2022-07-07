module Tests.TypesUtils

open System
open FSharpPlus
open FSharpPlus.Data
open Xunit
open Xunit.Abstractions

open Guidelines
open TypesUtils
open BasicTypes

[<Trait("Category", "UnitTest")>]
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
        
    [<Fact>]
    let ``Testing - toMeters`` () =
        
        let inputsInCentimeters = [{Value = Decimal (100); UoM = Some "cm"};
                          {Value = Decimal (10); UoM = Some "cm"};
                          {Value = Decimal (5050); UoM = Some "cm"};
                          {Value = Decimal (80800); UoM = Some "cm"};
                          {Value = Decimal (1324); UoM = Some "cm"}; 
                          ]
        
        let inputsInMeters = [{Value = Decimal (1); UoM = Some "m"};
                  {Value = Decimal (0.1); UoM = Some "m"};
                  {Value = Decimal (50.5); UoM = Some "m"};
                  {Value = Decimal (808); UoM = Some "m"};
                  {Value = Decimal (13.24); UoM = Some "m"}; 
                  ]
        
        let inputsInFeet = [{Value = Decimal (3.28084); UoM = Some "ft"};
                              {Value = Decimal (0.328084); UoM = Some "ft"};
                              {Value = Decimal (165.6824); UoM = Some "ft"};
                              {Value = Decimal (2650.92); UoM = Some "ft"};
                              {Value = Decimal (43.43832); UoM = Some "ft"}; 
                              ]
        
        let inputsInInches = [{Value = Decimal (39.3701); UoM = Some "in"};
                      {Value = Decimal (3.93701); UoM = Some "in"};
                      {Value = Decimal (1988.189); UoM = Some "in"};
                      {Value = Decimal (31811); UoM = Some "in"};
                      {Value = Decimal (521.25984); UoM = Some "in"}; 
                      ]
        
        let expectedInMeters = [{Value = Decimal (1); UoM = Some "m"};
                          {Value = Decimal (0.1); UoM = Some "m"};
                          {Value = Decimal (50.5); UoM = Some "m"};
                          {Value = Decimal (808); UoM = Some "m"};
                          {Value = Decimal (13.24); UoM = Some "m"}
                          ]
        
        let actualsFromCentimeters = inputsInCentimeters |> List.map toMeters
        let actualsFromMeters = inputsInMeters |> List.map toMeters
        let actualsFromFeet = inputsInFeet |> List.map toMeters
        let actualsFromInches = inputsInInches |> List.map toMeters
        
        writeActual actualsFromCentimeters
        writeActual actualsFromMeters
        writeActual actualsFromFeet
        writeActual actualsFromInches
        writeExpected expectedInMeters
        
        Assert.True((actualsFromCentimeters = expectedInMeters))
        Assert.True((actualsFromMeters = expectedInMeters))
        Assert.True((actualsFromFeet = expectedInMeters))
        Assert.True((actualsFromInches = expectedInMeters))

    [<Fact>]
    let ``Testing - toFeet`` () =
        
        let inputsInCentimeters = [{Value = Decimal (100); UoM = Some "cm"};
                                   {Value = Decimal (10); UoM = Some "cm"};
                                   {Value = Decimal (5050); UoM = Some "cm"};
                                   {Value = Decimal (80800); UoM = Some "cm"};
                                   {Value = Decimal (1324); UoM = Some "cm"}]
        
        let inputsInMeters = [{Value = Decimal (1); UoM = Some "m"};
                              {Value = Decimal (0.1); UoM = Some "m"};
                              {Value = Decimal (50.5); UoM = Some "m"};
                              {Value = Decimal (808); UoM = Some "m"};
                              {Value = Decimal (13.24); UoM = Some "m"}]
        
        let inputsInFeet = [{Value = Decimal (3.28084); UoM = Some "ft"};
                            {Value = Decimal (0.328084); UoM = Some "ft"};
                            {Value = Decimal (165.6824); UoM = Some "ft"};
                            {Value = Decimal (2650.92); UoM = Some "ft"};
                            {Value = Decimal (43.43832); UoM = Some "ft"}]
        
        let inputsInInches = [{Value = Decimal (39.3701); UoM = Some "in"};
                              {Value = Decimal (3.93701); UoM = Some "in"};
                              {Value = Decimal (1988.189); UoM = Some "in"};
                              {Value = Decimal (31811); UoM = Some "in"};
                              {Value = Decimal (521.25984); UoM = Some "in"}]
        
        let expectedInFeet = [{Value = Decimal (3.28); UoM = Some "ft"};
                                {Value = Decimal (0.33); UoM = Some "ft"};
                                {Value = Decimal (165.68); UoM = Some "ft"};
                                {Value = Decimal (2650.92); UoM = Some "ft"};
                                {Value = Decimal (43.44); UoM = Some "ft"}]
        
        let actualsFromCentimeters = inputsInCentimeters |> List.map toFeet
        let actualsFromMeters = inputsInMeters |> List.map toFeet
        let actualsFromFeet = inputsInFeet |> List.map toFeet
        let actualsFromInches = inputsInInches |> List.map toFeet
        
        writeActual actualsFromCentimeters
        writeActual actualsFromMeters
        writeActual actualsFromFeet
        writeActual actualsFromInches
        writeExpected expectedInFeet
        
        Assert.True((actualsFromCentimeters = expectedInFeet))
        Assert.True((actualsFromMeters = expectedInFeet))
        Assert.True((actualsFromFeet = expectedInFeet))
        Assert.True((actualsFromInches = expectedInFeet))
        
    [<Fact>]
    let ``Testing - toLbs`` () =
        
        let inputsInKg = [{Value = Decimal (83); UoM = Some "kg"};
                                   {Value = Decimal (10); UoM = Some "kg"};
                                   {Value = Decimal (100.3); UoM = Some "kg"};
                                   {Value = Decimal (0.5); UoM = Some "kg"};
                                   {Value = Decimal (75.3); UoM = Some "kg"}]
        
        let inputsInLbs = [{Value = Decimal (182.98); UoM = Some "lbs"};
                              {Value = Decimal (22.05); UoM = Some "lbs"};
                              {Value = Decimal (221.12); UoM = Some "lbs"};
                              {Value = Decimal (1.10); UoM = Some "lbs"};
                              {Value = Decimal (166.0081); UoM = Some "lbs"}]

        let expectedInLbs = [{Value = Decimal (182.98); UoM = Some "lbs"};
                              {Value = Decimal (22.05); UoM = Some "lbs"};
                              {Value = Decimal (221.12); UoM = Some "lbs"};
                              {Value = Decimal (1.10); UoM = Some "lbs"};
                              {Value = Decimal (166.01); UoM = Some "lbs"}]
        
        let actualsFromKg = inputsInKg |> List.map toLbs
        let actualsFromLbs = inputsInLbs |> List.map toLbs
        
        writeActual actualsFromKg
        writeActual actualsFromLbs
        writeExpected expectedInLbs
        
        Assert.True((actualsFromKg = expectedInLbs))
        Assert.True((actualsFromLbs = expectedInLbs))
        
    [<Fact>]
    let ``Testing - toKg`` () =
        
        let inputsInKg = [{Value = Decimal (83.00); UoM = Some "kg"};
                                   {Value = Decimal (10.00); UoM = Some "kg"};
                                   {Value = Decimal (100.30); UoM = Some "kg"};
                                   {Value = Decimal (0.50); UoM = Some "kg"};
                                   {Value = Decimal (75.30); UoM = Some "kg"}]
        
        let inputsInLbs = [{Value = Decimal (182.98); UoM = Some "lbs"};
                              {Value = Decimal (22.05); UoM = Some "lbs"};
                              {Value = Decimal (221.12); UoM = Some "lbs"};
                              {Value = Decimal (1.10); UoM = Some "lbs"};
                              {Value = Decimal (166.0081); UoM = Some "lbs"}]

        let expectedInKg = [{Value = Decimal (83.00); UoM = Some "kg"};
                                   {Value = Decimal (10.00); UoM = Some "kg"};
                                   {Value = Decimal (100.30); UoM = Some "kg"};
                                   {Value = Decimal (0.50); UoM = Some "kg"};
                                   {Value = Decimal (75.30); UoM = Some "kg"}]
        
        let actualsFromKg = inputsInKg |> List.map toKg
        let actualsFromLbs = inputsInLbs |> List.map toKg
        
        writeActual actualsFromKg
        writeActual actualsFromLbs
        writeExpected expectedInKg
        
        Assert.True((actualsFromKg = expectedInKg))
        Assert.True((actualsFromLbs = expectedInKg))
        
    [<Fact>]
    let ``Testing - ageToYears`` () =
        
        let inputsInMonths = [Months 20M; Months 63M; Months 44M; Months 145M]
        let inputsInWeeks = [Weeks 120M; Weeks 255M; Weeks 680M; Weeks 1692M]
        let inputsInYears = [Years 12M; Years 25M; Years 3M; Years 57M]
        
        let actualFromMonths = inputsInMonths |> List.map ageToYears
        let actualFromWeeks = inputsInWeeks |> List.map ageToYears
        let actualFromYears = inputsInYears |> List.map ageToYears
        
        let expectedFromMonths = [1.7M; 5.3M; 3.7M; 12.1M]
        let expectedFromWeeks = [2.5M; 5.3M; 14.2M; 35.3M]
        let expectedFromYears = [12M; 25M; 3M; 57M]
        
        writeActual actualFromMonths
        writeExpected expectedFromMonths
        writeActual actualFromWeeks
        writeExpected expectedFromWeeks
        writeActual actualFromYears
        writeExpected expectedFromYears
        
        Assert.True((actualFromMonths = expectedFromMonths))
        Assert.True((actualFromWeeks = expectedFromWeeks))
        Assert.True((actualFromYears = expectedFromYears))
        
    [<Fact>]
    let ``Testing - ageToMonths`` () =
        
        let inputsInMonths = [Months 20M; Months 63M; Months 44M; Months 145M]
        let inputsInWeeks = [Weeks 120M; Weeks 255M; Weeks 680M; Weeks 1692M]
        let inputsInYears = [Years 12M; Years 25M; Years 3M; Years 57M]
        
        let actualFromMonths = inputsInMonths |> List.map ageToMonths
        let actualFromWeeks = inputsInWeeks |> List.map ageToMonths
        let actualFromYears = inputsInYears |> List.map ageToMonths
        
        let expectedFromMonths = [20M; 63M; 44M; 145M]
        let expectedFromWeeks = [30M; 63.8M; 170M; 423M]
        let expectedFromYears = [144M; 300M; 36M; 684M]
        
        writeActual actualFromMonths
        writeExpected expectedFromMonths
        writeActual actualFromWeeks
        writeExpected expectedFromWeeks
        writeActual actualFromYears
        writeExpected expectedFromYears
        
        Assert.True((actualFromMonths = expectedFromMonths))
        Assert.True((actualFromWeeks = expectedFromWeeks))
        Assert.True((actualFromYears = expectedFromYears))
        
    [<Fact>]
    let ``Testing - getFirstDigit`` () =
        
        let inputs = [3M; 1M; 42M; 832M; 5048M; 7043.32M; 0.432M; 21.43M]
        
        let expected = [3M; 1M; 4M; 8M; 5M; 7M; 0M; 2M]
        
        let actual = inputs |> List.map getFirstDigit 
        writeActual actual
        writeExpected expected
        
        Assert.True((actual = expected))              