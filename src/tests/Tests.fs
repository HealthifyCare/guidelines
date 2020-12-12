module Tests

open Xunit.Abstractions
        
type Tests(output: ITestOutputHelper) =
    let write result = output.WriteLine (sprintf "Result was %A" result)