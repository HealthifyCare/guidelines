namespace Guidelines
module ShapeDataHelper =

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