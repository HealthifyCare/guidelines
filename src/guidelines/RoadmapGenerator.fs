namespace Guidelines
module RoadmapGenerator =
    open Types
    open Questions
    open RoadmapGeneratorUtils

    type RoadmapGeneratorMessages =
        | UpdateSeed of UserSeed
        | RetrieveUserState
        | RetrieveRoadmap
        | RetrieveAllQuestions
        | PostAnsweredQuestion of Question
        | PostAnsweredSimpleQuestion of SimpleQuestion
        | PostAnsweredComplexQuestion of ComplexQuestion

    type RoadmapGenerator() =
        let x = 0