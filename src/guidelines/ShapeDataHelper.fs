namespace Guidelines
module ShapeDataHelper =

    exception ICD10ParsingError of string
    
    let NODE_NAMES = ["Terminator"; "Decision"; "Process"; "Delay" ]
    let LINE = "Line"
    let TABLE = "Table"
    let ICD_DELIMITER = ":"
    let RECOMMENDATION_DELIMITER = ":"
    let LEFT_BRACKET = "["
    let RIGHT_BRACKET = "]"
    let EQUAL_SIGN = "="
    
    let ICD10_CM_PATTERN = @"^[A-Za-z]\d[A-Za-z0-9](\.[A-Za-z0-9]{1,4}){0,1}$"
    let ICD10_PCS_PATTERN = @"^[0-9A-Ha-hJ-Nj-nP-Zp-z]{1,7}$"
    
    type NodeType =
        | Decision
        | Process
        | Terminator
        | Delay
    with
        static member FromString (s: string) =
            match s.Trim() with
            | "Decision" -> Decision
            | "Process" -> Process
            | "Terminator" -> Terminator
            | "Delay" -> Delay
            | x -> failwith ("Node not supported -- " + x)
        
    type NodeIndex = NodeIndex of int

    type ShapeData =
        | Terminator of NodeIndex    
        | Decision of NodeIndex * ShapeData * ShapeData
        | Process of NodeIndex * ShapeData
        | Delay of NodeIndex
        | Multiple of ShapeData list