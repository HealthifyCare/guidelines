namespace Guidelines

module Program =
    open FileUtils
    open Types
    open Utils
    open Tokenizer
    open ShapeDataHelper
    open Parser
    open GuidelinesGlobal
    open RandomEntityGenerator
    open Questions
    open RoadmapGeneratorUtils
    open RoadmapGenerator
    
    let test =
        printfn "Test Runs Here!"

    [<EntryPoint>]
    let main argv =
        test
            
        0
    

