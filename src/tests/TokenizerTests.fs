module TokenizerTests

open Xunit
open Xunit.Abstractions

open Guidelines
open Tokenizer

[<Trait("Category", "UnitTest")>]
type TokenizerTests(output: ITestOutputHelper) =
    let writeActual result = output.WriteLine (sprintf "Actual result was %A" result)
    let writeExpected result = output.WriteLine (sprintf "Expected result was %A" result)
    
    [<Fact>]
    let ``Testing - tokenize`` () =
        let inputText = ["OST score < 2 OR ORAI score >=9 OR OSIRIS score < 1 OR SCORE score >= 6 OR FRAX >= 9.3"]
        
        let actualTokens = inputText |> List.map(fun g -> tokenize g)
        let expectedTokens = [[SimpleToken "OST score < 2"; SimpleToken "OR"; SimpleToken "ORAI score >=9";
                               SimpleToken "OR"; SimpleToken "OSIRIS score < 1"; SimpleToken "OR";
                               SimpleToken "SCORE score >= 6"; SimpleToken "OR"; SimpleToken "FRAX >= 9.3";
                               Empty]]
        
        writeActual actualTokens
        writeExpected expectedTokens
        
        Assert.True((actualTokens = expectedTokens));

    