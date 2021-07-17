namespace Guidelines
open Logger

module ShapeDataHelper =

    exception ICD10ParsingError of string
    
    let logger = Logger.Logger("ShapeDataHelper")    
    let LINE = "Line"
    let TABLE = "Table"
    let ICD_DELIMITER = ":"
    let RECOMMENDATION_DELIMITER = ":"
    let LEFT_BRACKET = "["
    let RIGHT_BRACKET = "]"
    let EQUAL_SIGN = "="
    let REJECTION = "Rejection"
    
    let ICD10_CM_PATTERN = @"^[A-Za-z]\d[A-Za-z0-9](\.[A-Za-z0-9]{1,4}){0,1}$"
    let ICD10_PCS_PATTERN = @"^[0-9A-Ha-hJ-Nj-nP-Zp-z]{1,7}$"
    
    type NodeType =
        | DecisionNode
        | SequentialRecommendationNode
        | SingleRecommendationNode
        | NestedRecommendationNode
        | OrRecommendationNode
        | AndRecommendationNode
        | DelayNode
        | RejectionNode
        | InformationNode
        | GradeNode
    with
        static member FromString (s: string) =
            match s.Trim() with
            | "Decision" -> DecisionNode
            | "Document" -> SequentialRecommendationNode
            | "Terminator" -> SingleRecommendationNode
            | "Connector" -> NestedRecommendationNode
            | "Predefined Process" -> OrRecommendationNode
            | "Preparation" -> AndRecommendationNode
            | "Delay" -> DelayNode
            | "Merge" -> RejectionNode
            | "Process" -> InformationNode
            | "Paper Tape" -> GradeNode
            | x ->
                logger.error("NodeType.FromString", [x], "Invalid NodeType")
                failwith ("Invalid NodeType: " + x)
                        
    let NODE_NAMES = ["Terminator"; "Decision"; "Document"; "Paper Tape"; "Delay"; "Preparation"; "Predefined Process"; "Connector"; "Merge"; "Process"]            
        
    type NodeIndex = NodeIndex of int

    type ShapeData =
        | DecisionShape of NodeIndex * ShapeData * ShapeData
        | SimpleRecommendationShape of NodeIndex
        | NestedRecommendationShape of NodeIndex * ShapeData list
        | OrRecommendationShape of NodeIndex
        | AndRecommendationShape of NodeIndex
        | DelayShape of NodeIndex
        | RejectionShape of NodeIndex
        | SequentialRecommendationShape of NodeIndex * ShapeData list
        | GradeShape of NodeIndex * ShapeData