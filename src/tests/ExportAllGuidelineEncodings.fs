module Tests.ExportAllGuidelineEncodings

open System.IO
open Xunit
open Xunit.Abstractions
open Guidelines
open GuidelinesGlobal

// TODO: Why is this here, and why do we need it?

[<Trait("Category", "UnitTest")>]
type NewGuidelinesTests(output: ITestOutputHelper) =
    
    let makeOutputPath fileName =
        match getOS with
        | Windows -> __SOURCE_DIRECTORY__ + sprintf @"\..\guidelines\data\test\%s" fileName 
        | OSX | Linux-> __SOURCE_DIRECTORY__ + sprintf @"/../guidelines/data/test/%s" fileName    
        
    [<Fact>]
    let ``Testing - Save Encodings to One File`` () =
        let fileName = "GUIDELINE_DATA.txt"
        //for gl in GUIDELINES_DATA do
        File.WriteAllText(makeOutputPath fileName, sprintf "%A" GUIDELINES_DATA)