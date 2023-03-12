module Tests.ExportAllGuidelineEncodings

open System.IO
open FSharpPlus.Control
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
        
        if File.Exists(makeOutputPath fileName) then
            File.Delete(makeOutputPath fileName)
        
        for gl in GUIDELINES_DATA do
            use writer = new StreamWriter(makeOutputPath fileName, append = true)
            writer.Write(gl)