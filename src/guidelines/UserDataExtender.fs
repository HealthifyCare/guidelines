namespace Guidelines

open System
open System.Collections.Generic
open Guidelines.BasicTypes
open Logger
open Types
open GuidelineUtils

module UserDataExtender =
    
    let logger = Logger.Logger("UserDataExtender")
    
    // TODO: Move to file and spreadsheet?
    let ETHNIC_BACKGROUNDS = set ["Black"; "American Indian"; "Alaskan Native"; "Asian American";
                             "Hispanic"; "Native Hawaiian or Pacific Islander"; "South Asian";
                             "East Asian"; "Central Asian"; "West Asian"; "White" ]
        
    let EthnicBackgroundDictionary = Dictionary<string, Set<string>>()
        
    do
        for ethnicity in ETHNIC_BACKGROUNDS do
            EthnicBackgroundDictionary.Add(ethnicity, Set.remove ethnicity ETHNIC_BACKGROUNDS)
    
    let deriveUserBMI (weight: BiometricMeasure) (height: BiometricMeasure) =
        logger.debug("deriveUserBMI()")
        let bmi = calculateBMI weight height
        {ScoreType = BMI; ScoreMeasure = bmi; LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()}
        
    let deriveUserOST (age: AgeMeasure) (weight: BiometricMeasure) =
        logger.debug("deriveUserOST()")
        let ost = osteoporosisSelfAssessmentTool age weight
        {ScoreType = OST; ScoreMeasure = ost; LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()}
        
    let deriveUserScores (userState: User) =
        logger.debug("deriveUserScores()")
        let userBmiScore = deriveUserBMI userState.Weight userState.Height
        let userOstScore = deriveUserOST userState.Age userState.Weight

        [userBmiScore; userOstScore]
        
    let addRejectedWeightStatusOption (rejectedWeightStatusOption: WeightStatus) =
        RejectedMedicalConditionStore.FromString (rejectedWeightStatusOption.ToString())
        
    let addSelectedWeightStatusOption (selectedWeightStatusOption: WeightStatus) =
        MedicalConditionStore.FromString (selectedWeightStatusOption.ToString())        
        
    let deriveWeightStatus (bmi: decimal) (age: AgeMeasure) (sexAtBirth: SexMeasure): MedicalConditionStore list * RejectedMedicalConditionStore list =
        logger.debug("deriveWeightStatus()")
        let selectedWeightStatusOption = Set.ofList [assessWeightStatus bmi age sexAtBirth]
        let allWeightStatusOptions = Set.ofList [UnderWeight; NormalWeight; OverWeight; Obese]
        
        let rejectedWeightStatusOptions = Set.difference allWeightStatusOptions selectedWeightStatusOption
        
        let medicalConditionStore = selectedWeightStatusOption |> Set.map addSelectedWeightStatusOption |> Set.toList
        let rejectedMedicalConditionStore = rejectedWeightStatusOptions |> Set.map addRejectedWeightStatusOption |> Set.toList
        
        medicalConditionStore, rejectedMedicalConditionStore
            
    let deriveHaveKids (children: int) =
        logger.debug("deriveHaveKids()")
        let medicalConditionString = "Other Have kids";
        match children with
        | numberOfChildren when numberOfChildren > 0 ->
            AsMedicalConditionStore (MedicalConditionStore.FromString medicalConditionString;)    
        | numberOfChildren when numberOfChildren = 0 ->
            AsRejectedMedicalConditionStore (RejectedMedicalConditionStore.FromString medicalConditionString) 
        | numberOfChildren ->
            logger.error("UserDataExtender.deriveHaveKids()", [numberOfChildren], "Invalid Children Value:")
            failwith (sprintf "Invalid Children Value: %d" numberOfChildren)
            
    let deriveManWhoHasSexWithMen (sexAtBirth: SexMeasure) (sexualOrientation: string) =
        logger.debug("deriveManWhoHasSexWithMen()")
        // TODO: Maybe take from spreadsheet?
        let medicalConditionString = "Other Man who has sex with men";
        match sexAtBirth with
        | Male ->
            match sexualOrientation with
            | "Homosexual" -> // TODO: Change as Type in the future
                AsMedicalConditionStore (MedicalConditionStore.FromString medicalConditionString;) 
            | _ ->
                AsNoMedicalCondition
        | Female ->
            AsNoMedicalCondition
        | _ ->
            logger.error("UserDataExtender.deriveManWhoHasSexWithMen()", [sexAtBirth, sexualOrientation], "Invalid deriveManWhoHasSexWithMen Values:")
            failwith (sprintf "Invalid Values in deriveManWhoHasSexWithMen: %s, %s" (sexAtBirth.ToString()) sexualOrientation)            
        
    let ethnicBackgroundToRejectedMedicalCondition (ethnicBackground: string) =
        {RejectedMedicalCondition = MedicalCondition.Other ethnicBackground
         LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()}
        
    let deriveEthnicBackgrounds (ethnicBackground: string) =
        logger.debug("deriveEthnicBackgrounds()")
        
        // Add error if key does not exist?
        let rejectedEthnicBackgrounds = EthnicBackgroundDictionary.[ethnicBackground] // TODO: Change as Type in the future
        
        let rejectedEthnicBackgroundsMedicalConditions = rejectedEthnicBackgrounds |> Set.map ethnicBackgroundToRejectedMedicalCondition |> List.ofSeq
        
        let ethnicBackgroundsMedicalCondition =
         {MedicalCondition = MedicalCondition.Other (ethnicBackground)
          LastMod = DateTimeOffset.Now.ToUnixTimeSeconds()}
         
        [ethnicBackgroundsMedicalCondition], rejectedEthnicBackgroundsMedicalConditions
         
    let wrapMedicalCondition result =
        // Comment
        logger.debug("wrapMedicalCondition()")
        match result with
        | AsMedicalConditionStore medicalConditionStore ->
            [medicalConditionStore], []
        | AsRejectedMedicalConditionStore rejectedMedicalConditionStore ->
            [], [rejectedMedicalConditionStore]
        | AsNoMedicalCondition ->
            [], []
    
    let deriveMedicalConditions (bmi: decimal) (userState: User) =        
        let weightStatus, rejectedWeightStatus = deriveWeightStatus bmi userState.Age userState.SexAtBirth
        let haveKids, rejectedHaveKids = wrapMedicalCondition (deriveHaveKids userState.Children)
        let manWhoHasSexWithMen, rejectedManWhoHasSexWithMen = wrapMedicalCondition (deriveManWhoHasSexWithMen userState.SexAtBirth userState.SexualOrientation)
        let ethnicBackground, rejectedEthnicBackgrounds = deriveEthnicBackgrounds userState.EthnicBackground
        
        (weightStatus @ haveKids @ manWhoHasSexWithMen @ ethnicBackground),
        (rejectedWeightStatus @ rejectedHaveKids @ rejectedManWhoHasSexWithMen @ rejectedEthnicBackgrounds)
        
    let deriveDataFromRegistration (userState: User) =
        logger.debug("deriveDataFromRegistration()")
        
        let scoresToAdd = deriveUserScores userState     
        let medicalConditionsToAdd, rejectedMedicalConditionsToAdd = deriveMedicalConditions scoresToAdd.[0].ScoreMeasure userState
        
        {userState with
            Scores = scoresToAdd @  userState.Scores
            MedicalConditions = medicalConditionsToAdd @ userState.MedicalConditions
            RejectedMedicalConditions = rejectedMedicalConditionsToAdd @ userState.RejectedMedicalConditions }  
       
    let mutable PROCESSED_MEDICAL_CONDITIONS: MedicalConditionStore list = []
    let mutable PROCESSED_REJECTED_CONDITIONS: RejectedMedicalConditionStore list = []
    let mutable ACCUMULATED_MEDICAL_CONDITIONS: MedicalConditionStore list = []
    let mutable ACCUMULATED_REJECTED_CONDITIONS: RejectedMedicalConditionStore list = []
    
    let resetConditionsBetweenTests() =
        PROCESSED_MEDICAL_CONDITIONS <- []
        PROCESSED_REJECTED_CONDITIONS <- []
        ACCUMULATED_MEDICAL_CONDITIONS <- []
        ACCUMULATED_REJECTED_CONDITIONS <- []
        
    let removeElements list1 list2 = 
        List.filter (fun x -> not (List.contains x list2)) list1
    
    let deriveAndAccumulateConditions derivedConditionsStore (biometricsOntologyMap : Map<MedicalCondition,(MedicalConditionStore list * RejectedMedicalConditionStore list * MedicalConditionStore list * RejectedMedicalConditionStore list)>) currentMedicalCondition answer =
        logger.debug("deriveAndAccumulateConditions()")
        // 1. Derive all possible next depth conditions for currentMedicalCondition
        let correspondingMedicalConditions, correspondingRejectedConditions = 
            match biometricsOntologyMap.ContainsKey currentMedicalCondition with
            | false ->
                [], []
            | true ->
                let medicalConditionsForYesAnswer, rejectedConditionsForYesAnswer, medicalConditionsForNoAnswer, rejectedConditionsForNoAnswer = biometricsOntologyMap.[currentMedicalCondition];           
                // 2. Filter them based on answer's value
                match answer with
                | true ->
                    // If already processed, then do not do it again
                    let medicalConditionToCheck = { MedicalCondition = currentMedicalCondition; LastMod = DateTimeOffset.Now.ToUnixTimeSeconds(); }
                    match PROCESSED_MEDICAL_CONDITIONS |> List.contains medicalConditionToCheck  with
                    | true ->
                        [], []
                    | false ->
                        medicalConditionsForYesAnswer, rejectedConditionsForYesAnswer
                | false ->
                    // If already processed, then do not do it again
                    let medicalConditionToCheck = { RejectedMedicalCondition = currentMedicalCondition; LastMod = DateTimeOffset.Now.ToUnixTimeSeconds(); }
                    match PROCESSED_REJECTED_CONDITIONS |> List.contains medicalConditionToCheck  with
                    | true ->
                        [], []
                    | false ->
                        medicalConditionsForNoAnswer, rejectedConditionsForNoAnswer
        
        // Remove the values from correspondingMedicalConditions if they were 'seen' before
        let correspondingMedicalConditions = removeElements correspondingMedicalConditions ACCUMULATED_MEDICAL_CONDITIONS
        let correspondingRejectedConditions = removeElements correspondingRejectedConditions ACCUMULATED_REJECTED_CONDITIONS
        
        // Add the corresponding values to the ACCUMULATOR
        ACCUMULATED_MEDICAL_CONDITIONS <- correspondingMedicalConditions @ ACCUMULATED_MEDICAL_CONDITIONS
        ACCUMULATED_REJECTED_CONDITIONS <- correspondingRejectedConditions @ ACCUMULATED_REJECTED_CONDITIONS
        
        // 3. Store derived conditions in the derived conditions store
        let accumulatedMedicalConditions = fst(derivedConditionsStore) @ correspondingMedicalConditions
        let accumulatedRejectedConditions = snd(derivedConditionsStore) @ correspondingRejectedConditions
            
            // 4. Return updated derived conditions store
        accumulatedMedicalConditions, accumulatedRejectedConditions
    
    let accumulateConditions (medicalConditionStoreListChoice: Choice<MedicalConditionStore list, RejectedMedicalConditionStore list>) biometricsOntologyMap questionAnswer =
        logger.debug("accumulateConditions()")
        match medicalConditionStoreListChoice with
        | Choice1Of2 mc ->
            mc |> List.fold (fun acc medicalConditionStore -> (deriveAndAccumulateConditions acc biometricsOntologyMap medicalConditionStore.MedicalCondition questionAnswer)) ([], [])
        | Choice2Of2 rmc ->
            rmc |> List.fold (fun acc medicalConditionStore -> (deriveAndAccumulateConditions acc biometricsOntologyMap medicalConditionStore.RejectedMedicalCondition questionAnswer)) ([], [])

    let rec deriveRecursivelyMedicalConditions biometricsOntologyMap (conditionsStoreListChoice:Choice<MedicalConditionStore list, RejectedMedicalConditionStore list>) questionAnswer = 
        logger.debug("deriveRecursivelyMedicalConditions()")
        let firstToMC, firstToRMC = accumulateConditions conditionsStoreListChoice biometricsOntologyMap questionAnswer
    
        match conditionsStoreListChoice with
        | Choice1Of2 medicalConditionStoreList ->
            PROCESSED_MEDICAL_CONDITIONS <- medicalConditionStoreList @ PROCESSED_MEDICAL_CONDITIONS
        | Choice2Of2 rejectedMedicalConditionStoreList ->
            PROCESSED_REJECTED_CONDITIONS <- rejectedMedicalConditionStoreList @ PROCESSED_REJECTED_CONDITIONS
        
        let secondYesToMC, secondYesToRMC =
            match firstToMC.Length with
            | length when length > 0 ->
                // 3. Get second level valid conditions for first level Yes answers. For these conditions answer is Yes, so rejected conditions is empty
                let inferredYesAnswer = true;
                deriveRecursivelyMedicalConditions biometricsOntologyMap (Choice1Of2 firstToMC) inferredYesAnswer
            | _ -> ([], [])
        
        let secondNoToMC, secondNoToRMC =
            match firstToRMC.Length with
            | length when length > 0 ->
                // 4. Get second level valid conditions for first level No answers. For these conditions answer is No, so medical conditions is empty
                let inferredNoAnswer = false 
                deriveRecursivelyMedicalConditions biometricsOntologyMap (Choice2Of2 firstToRMC) inferredNoAnswer
            | _ -> ([], [])
            
        // 5. Concatenate the two levels of conditions and return the store
        firstToMC @ secondYesToMC @ secondNoToMC, firstToRMC @ secondYesToRMC @ secondNoToRMC
        
    let deriveMedicalConditionsFromAnswer biometricsOntologyMap (conditionsStoreListChoice:Choice<MedicalConditionStore list, RejectedMedicalConditionStore list>) questionAnswer = 
        logger.debug("deriveMedicalConditionsFromAnswer()")
        
        match conditionsStoreListChoice with
        | Choice1Of2 medicalConditionStoreList ->
            ACCUMULATED_MEDICAL_CONDITIONS <- medicalConditionStoreList
        | Choice2Of2 rejectedMedicalConditionStoreList ->
            ACCUMULATED_REJECTED_CONDITIONS <- rejectedMedicalConditionStoreList
            
        let derivedConditions, derivedRejectedConditions = deriveRecursivelyMedicalConditions biometricsOntologyMap conditionsStoreListChoice questionAnswer
            
        match conditionsStoreListChoice with
        | Choice1Of2 medicalConditionStoreList ->
            medicalConditionStoreList @ derivedConditions, derivedRejectedConditions
        | Choice2Of2 rejectedMedicalConditionStoreList ->
            derivedConditions, rejectedMedicalConditionStoreList @ derivedRejectedConditions  
        
        
// TODO: Write some read and write tests to Firestore for Registration
// TODO: Check API file
// TODO: Fix Tests
// TODO: Decide what you do with the custom comparison that you wrote and verify them        