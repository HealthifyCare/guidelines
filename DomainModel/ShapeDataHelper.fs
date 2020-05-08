module ShapeDataHelper

type NodeType =
    | Decision
    | Process
    | Terminal
    
type NodeIndex = NodeIndex of int

type ShapeData =
    | Terminal of NodeIndex    
    | Decision of NodeIndex * ShapeData * ShapeData
    | Process of NodeIndex * ShapeData

