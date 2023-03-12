module Tests.UserDataExtender

open Guidelines
open System
open FSharpPlus
open FSharpPlus.Data
open Xunit
open Xunit.Abstractions
open UserDataExtender
open Types
open BasicTypes
open GuidelinesGlobal


[<Trait("Category", "UnitTest")>]
type UserDataExtenderTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let MOCKED_DATE = DateTimeOffset.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture).ToUnixTimeSeconds()
        
    let resetConditionsBetweenTests() =
      // First, reset conditions. At least between unit tests, they remain populated.
      PROCESSED_MEDICAL_CONDITIONS <-[]
      PROCESSED_REJECTED_CONDITIONS <-[]
      
    [<Fact>]
    let ``Testing - UserDataExtender.generateUserBMI`` () =
        // Testing only type once as the actual algorithms are tested separately
        
        let weightInput = {Value = Decimal (83.00); UoM = Some "kg"}
        let heightInput = {Value = Decimal (1.82); UoM = Some "m"}
        
        let firstActual = deriveUserBMI weightInput heightInput
        let firstActual = {firstActual with LastMod = MOCKED_DATE}
        
        let firstExpected = {ScoreType = BMI; ScoreMeasure = 25.1M; LastMod = MOCKED_DATE}
        
        writeExpected firstExpected
        writeActual firstActual        
        
        Assert.Equal(firstExpected, firstActual)
        
    [<Fact>]
    let ``Testing - UserDataExtender.generateUserOST`` () =        
        
        // Testing only type once as the actual algorithms are tested separately
        
        let weightInput = {Value = Decimal (83.00); UoM = Some "kg"}
        let ageInput = Years 55M 
        
        let firstActual = deriveUserOST ageInput weightInput
        let firstActual = {firstActual with LastMod = MOCKED_DATE}
        
        let firstExpected = {ScoreType = OST; ScoreMeasure = 5.6M; LastMod = MOCKED_DATE}
        
        writeExpected firstExpected
        writeActual firstActual        
        
        Assert.Equal(firstExpected, firstActual)
        
    let generalMedicalConditionDateModifier generalMedicalCondition =
        logger.debug("generalMedicalConditionDateModifier()")
        match generalMedicalCondition with
        | AsMedicalConditionStore medicalConditionStore ->
            AsMedicalConditionStore {medicalConditionStore with LastMod = MOCKED_DATE}
        | AsRejectedMedicalConditionStore rejectedMedicalConditionStore ->
            AsRejectedMedicalConditionStore {rejectedMedicalConditionStore with LastMod = MOCKED_DATE}
        | AsNoMedicalCondition ->
            AsNoMedicalCondition
            
    let specificMedicalConditionsDateModifier (medicalConditions:MedicalConditionStore list, rejectedMedicalConditions:RejectedMedicalConditionStore list) =
        logger.debug("specificMedicalConditionDateModifier()")
        
        let medicalConditionsDateModifier (medicalCondition: MedicalConditionStore) =
            {medicalCondition with LastMod = MOCKED_DATE}
            
        let rejectedMedicalConditionsDateModifier (medicalCondition: RejectedMedicalConditionStore) =
            {medicalCondition with LastMod = MOCKED_DATE}            
        
        let medicalConditions = medicalConditions |> List.map medicalConditionsDateModifier |> Set.ofList
        let rejectedMedicalConditions = rejectedMedicalConditions |> List.map rejectedMedicalConditionsDateModifier |> Set.ofList
        
        medicalConditions, rejectedMedicalConditions

    [<Fact>]
    let ``Testing - UserDataExtender.generateWeightStatus`` () =        
        
        // Testing only type once as the actual algorithms are tested separately
        let buildExpectedSelectedOption (weightStatus: WeightStatus) = 
          [{MedicalConditionStore.FromString (weightStatus.ToString()) with LastMod = MOCKED_DATE}]
          
        let buildExpectedRejectedOption (weightStatus: WeightStatus) = 
          {RejectedMedicalConditionStore.FromString (weightStatus.ToString()) with LastMod = MOCKED_DATE}
          
        let buildExpectedRejectedOptions (weightStatus: WeightStatus list) =
          weightStatus |> List.map buildExpectedRejectedOption
          
        let updatedActualSelectedOptionLastMod (medicalCondition: MedicalConditionStore) =
          {medicalCondition with LastMod = MOCKED_DATE}
          
        let updatedActualRejectedOptionsLastMod (rejectedMedicalCondition: RejectedMedicalConditionStore) =
          {rejectedMedicalCondition with LastMod = MOCKED_DATE}
          
        let mapOneActual (actual: MedicalConditionStore list * RejectedMedicalConditionStore list) =
          let actualSelectedOption, actualRejectedOptions = actual
          
          actualSelectedOption |> List.map updatedActualSelectedOptionLastMod,
          actualRejectedOptions |> List.map updatedActualRejectedOptionsLastMod
          
        let bmiInputs = [30M; 26M]
        let ageInputs = [Years 21M; Years 21M]
        let sexAtBirthInputs = [SexMeasure.Female; SexMeasure.Female]
        
        let actualList = (List.zip3 bmiInputs ageInputs sexAtBirthInputs) |>
                      List.map (fun (bmiInput, ageInput, sexAtBirthInput) ->
                        deriveWeightStatus bmiInput ageInput sexAtBirthInput)
                      
        let firstActual  = mapOneActual actualList.[0]
        let secondActual  = mapOneActual actualList.[1]
        
        let firstExpected = buildExpectedSelectedOption Obese, buildExpectedRejectedOptions [OverWeight; UnderWeight; NormalWeight]
        let secondExpected = buildExpectedSelectedOption OverWeight, buildExpectedRejectedOptions [UnderWeight; NormalWeight; Obese]

        writeExpected firstExpected
        writeActual firstActual

        writeExpected secondExpected
        writeActual secondActual            
        
        Assert.True((firstExpected = firstActual))
        Assert.True((secondExpected = secondActual))
        
    [<Fact>]
    let ``Testing - UserDataExtender.generateHaveKids`` () =        
        
        // Testing only type once as the actual algorithms are tested separately
            
        let childrenInputs = [0; 2]
        
        let actualList = childrenInputs |> List.map deriveHaveKids |> List.map generalMedicalConditionDateModifier
                      
        let firstActual, secondActual = actualList.[0], actualList.[1]
        
        let firstExpected = AsRejectedMedicalConditionStore {RejectedMedicalCondition = MedicalCondition.Other "Have kids";
                                                LastMod = MOCKED_DATE}        
        
        let secondExpected = AsMedicalConditionStore {MedicalCondition = MedicalCondition.Other "Have kids";
                                                        LastMod = MOCKED_DATE}
                   
        writeExpected firstExpected
        writeActual firstActual

        writeExpected secondExpected
        writeActual secondActual            
        
        Assert.True((firstExpected = firstActual))
        Assert.True((secondExpected = secondActual))
        
    [<Fact>]
    let ``Testing - UserDataExtender.generateManWhoHasSexWithMen`` () =        
        
        // Testing only type once as the actual algorithms are tested separately
            
        let sexInputs = [Male; Female; Male]
        let sexualOrientationInputs = ["Homosexual"; ""; ""]
        
        let actualList = (List.zip sexInputs sexualOrientationInputs) |>
                      List.map (fun (sexInput, sexualOrientationInput) -> generalMedicalConditionDateModifier (deriveManWhoHasSexWithMen sexInput sexualOrientationInput))
                      
        let firstActual, secondActual, thirdActual = actualList.[0], actualList.[1], actualList.[2]
        
        let firstExpected = AsMedicalConditionStore {MedicalCondition = MedicalCondition.Other "Man who has sex with men";
                                                        LastMod = MOCKED_DATE}
        
        let secondExpected = AsNoMedicalCondition
        
        let thirdExpected = AsNoMedicalCondition          
                   
        writeExpected firstExpected
        writeActual firstActual

        writeExpected secondExpected
        writeActual secondActual
        
        writeExpected thirdExpected
        writeActual thirdActual
        
        Assert.True((firstExpected = firstActual))
        Assert.True((secondExpected = secondActual))
        Assert.True((thirdExpected = thirdActual))
        
    [<Fact>]
    let ``Testing - UserDataExtender.generateEthnicBackgrounds`` () =        
        
        // Testing only type once as the actual algorithms are tested separately
        
        let createRMC s =
            {RejectedMedicalCondition = MedicalCondition.Other s
             LastMod = MOCKED_DATE}
            
        let ethnicInputs = ["Black"; "White"]
        let firstRejectedInput = ["American Indian"; "Alaskan Native"; "Asian American";
                             "Hispanic"; "Native Hawaiian or Pacific Islander"; "South Asian";
                             "East Asian"; "Central Asian"; "West Asian"; "White" ]
        let secondRejectedInput = ["Black"; "American Indian"; "Alaskan Native"; "Asian American";
                             "Hispanic"; "Native Hawaiian or Pacific Islander"; "South Asian";
                             "East Asian"; "Central Asian"; "West Asian" ]        
        
        let actualList = ethnicInputs |> List.map deriveEthnicBackgrounds |> List.map specificMedicalConditionsDateModifier
                      
        let firstActual, secondActual = actualList.[0], actualList.[1]
        
        let firstExpectedMC = [{MedicalCondition = MedicalCondition.Other "Black";
                                                        LastMod = MOCKED_DATE}] |> Set.ofList
        let firstExpectedRMC = firstRejectedInput |> List.map createRMC |> Set.ofList
        
        let firstExpected = (firstExpectedMC, firstExpectedRMC)
        
        
        let secondExpectedMC = [{MedicalCondition = MedicalCondition.Other "White";
                                                        LastMod = MOCKED_DATE}] |> Set.ofList
        let secondExpectedRMC = secondRejectedInput |> List.map createRMC |> Set.ofList
        
        let secondExpected = (secondExpectedMC, secondExpectedRMC)
                   
        writeExpected firstExpected
        writeActual firstActual

        writeExpected secondExpected
        writeActual secondActual            
        
        Assert.True((firstExpected = firstActual))
        Assert.True((secondExpected = secondActual))
              
              
    let compareUsers user1 user2 =
        user1.DateOfBirth = user2.DateOfBirth &&
        user1.Country = user2.Country &&
        user1.Age = user2.Age &&
        user1.SexAtBirth = user2.SexAtBirth &&
        user1.State = user2.State &&
        user1.EthnicBackground = user2.EthnicBackground &&
        user1.Education = user2.Education &&
        user1.Occupation = user2.Occupation &&
        user1.Nationality = user2.Nationality &&
        user1.SexualOrientation = user2.SexualOrientation &&
        user1.RelationshipStatus = user2.RelationshipStatus &&
        user1.Children = user2.Children &&
        user1.Phone = user2.Phone &&
        user1.Email = user2.Email &&
        user1.RegistrationCompleted = user2.RegistrationCompleted &&
        user1.Weight = user2.Weight &&
        user1.Height = user2.Height &&
        user1.LastMod = user2.LastMod &&
        user1.RoadmapStatus = user2.RoadmapStatus &&
        user1.LastProcessedGuidelineId = user2.LastProcessedGuidelineId &&
        
        (Set.ofList user1.QuestionsStore) = (Set.ofList user2.QuestionsStore) &&
        (Set.ofList user1.MedicalConditions) = (Set.ofList user2.MedicalConditions) &&
        (Set.ofList user1.RejectedMedicalConditions) = (Set.ofList user2.RejectedMedicalConditions) &&
        (Set.ofList user1.Scores) = (Set.ofList user2.Scores) &&
        (Set.ofList user1.Biometrics) = (Set.ofList user2.Biometrics)
        
    [<Fact>]
    let ``Testing - UserDataExtender.updateUserFromRegistrationData - Black, Male, Homosexual, Overweight, Have Kids`` () =        
        
        let biometrics = []
        let scores = [{ ScoreType = BMI;
                        ScoreMeasure = 24.8M;
                        LastMod = 1655679042L }; 
                      { ScoreType = OST;
                        ScoreMeasure = 12.2M;
                        LastMod = 1655679042L }]
        let rejectedMedicalConditions =
            [{ RejectedMedicalCondition = MedicalCondition.FromString (UnderWeight.ToString());
               LastMod = 1655679042L };
             { RejectedMedicalCondition = MedicalCondition.FromString (OverWeight.ToString());
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.FromString (Obese.ToString());
               LastMod = 1655679042L };
             { RejectedMedicalCondition = MedicalCondition.Other "American Indian"
               LastMod = 1655679042L }               
             { RejectedMedicalCondition = MedicalCondition.Other "Alaskan Native"
               LastMod = 1655679042L };                  
             { RejectedMedicalCondition = MedicalCondition.Other "Asian American"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "Hispanic"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "Native Hawaiian or Pacific Islander"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "South Asian"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "East Asian"
               LastMod = 1655679042L }             
             { RejectedMedicalCondition = MedicalCondition.Other "Central Asian"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "West Asian"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "White"
               LastMod = 1655679042L }];                                     
                           
        let medicalConditions = [{ MedicalCondition = MedicalCondition.FromString (NormalWeight.ToString());
                                   LastMod = 1655679042L };
                                  { MedicalCondition = MedicalCondition.Other "Have kids";
                                    LastMod = 1655679042L };
                                  { MedicalCondition = MedicalCondition.Other "Man who has sex with men"
                                    LastMod = 1655679042L };
                                  { MedicalCondition = MedicalCondition.Other "Black"
                                    LastMod = 1655679042L }]
        
        let userInput = { Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(2000, 04, 22);
              Country = "Country";
              Age = Years 21M;
              SexAtBirth = SexMeasure.Male;              
              State = "State";
              EthnicBackground = "Black";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "Homosexual";
              RelationshipStatus = "RelationshipStatus";
              Children = 3;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                  
              Weight = {Value = 82M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = [];
              MedicalConditions = [];
              RejectedMedicalConditions = [];
              Scores = [];
              Biometrics = []}
        
        let expectedUser = { Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(2000, 04, 22);
              Country = "Country";
              Age = Years 21M;
              SexAtBirth = SexMeasure.Male;              
              State = "State";
              EthnicBackground = "Black";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "Homosexual";
              RelationshipStatus = "RelationshipStatus";
              Children = 3;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                  
              Weight = {Value = 82M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = [];
              MedicalConditions = medicalConditions;
              RejectedMedicalConditions = rejectedMedicalConditions;
              Scores = scores;
              Biometrics = biometrics}        
        
        let actual = deriveDataFromRegistration userInput    

        writeExpected expectedUser
        writeActual actual            
        
        Assert.True((compareUsers expectedUser actual))
        
    [<Fact>]
    let ``Testing - UserDataExtender.updateUserFromRegistrationData - White, Male, Heterosexual, Obese, No Kids`` () =        
        
        let biometrics = []
        let scores = [{ ScoreType = BMI;
                        ScoreMeasure = 39.2M;
                        LastMod = 1655679042L }; 
                      { ScoreType = OST;
                        ScoreMeasure = 21.8M;
                        LastMod = 1655679042L }]
        let rejectedMedicalConditions =
            [{ RejectedMedicalCondition = MedicalCondition.FromString (UnderWeight.ToString());
               LastMod = 1655679042L };
             { RejectedMedicalCondition = MedicalCondition.FromString (NormalWeight.ToString());
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.FromString (OverWeight.ToString());
               LastMod = 1655679042L };
             { RejectedMedicalCondition = MedicalCondition.Other "Have kids";
               LastMod = 1655679042L }               
             { RejectedMedicalCondition = MedicalCondition.Other "American Indian"
               LastMod = 1655679042L }               
             { RejectedMedicalCondition = MedicalCondition.Other "Alaskan Native"
               LastMod = 1655679042L }                 
             { RejectedMedicalCondition = MedicalCondition.Other "Asian American"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "Hispanic"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "Native Hawaiian or Pacific Islander"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "South Asian"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "East Asian"
               LastMod = 1655679042L }             
             { RejectedMedicalCondition = MedicalCondition.Other "Central Asian"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "West Asian"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "Black"
               LastMod = 1655679042L }];                                     
                           
        let medicalConditions = [{ MedicalCondition = MedicalCondition.FromString (Obese.ToString());
                                   LastMod = 1655679042L };
                                 { MedicalCondition = MedicalCondition.ICD { Code = "E66.9";
                                   Description = "Obesity, unspecified" };
                                   LastMod = 1655679042L };
                                 { MedicalCondition = MedicalCondition.Other "White"
                                   LastMod = 1655679042L }]
        
        let userInput = { Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(2000, 04, 22);
              Country = "Country";
              Age = Years 21M;
              SexAtBirth = SexMeasure.Male;              
              State = "State";
              EthnicBackground = "White";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "Heterosexual";
              RelationshipStatus = "RelationshipStatus";
              Children = 0;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                  
              Weight = {Value = 130M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = [];
              MedicalConditions = [];
              RejectedMedicalConditions = [];
              Scores = [];
              Biometrics = []}
        
        let expectedUser = { Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(2000, 04, 22);
              Country = "Country";
              Age = Years 21M;
              SexAtBirth = SexMeasure.Male;              
              State = "State";
              EthnicBackground = "White";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "Heterosexual";
              RelationshipStatus = "RelationshipStatus";
              Children = 0;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                  
              Weight = {Value = 130M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = [];
              MedicalConditions = medicalConditions;
              RejectedMedicalConditions = rejectedMedicalConditions;
              Scores = scores;
              Biometrics = biometrics}        
        
        let actual = deriveDataFromRegistration userInput    

        writeExpected expectedUser
        writeActual actual            
        
        Assert.True((compareUsers expectedUser actual))
                
                
    [<Fact>]
    let ``Testing - UserDataExtender.updateUserFromRegistrationData - South Asian, Female, Heterosexual, Obese, Has Kids`` () =        
        
        let biometrics = []
        let scores = [{ ScoreType = BMI;
                        ScoreMeasure = 39.2M;
                        LastMod = 1655679042L }; 
                      { ScoreType = OST;
                        ScoreMeasure = 21.8M;
                        LastMod = 1655679042L }]
        let rejectedMedicalConditions =
            [{ RejectedMedicalCondition = MedicalCondition.FromString (UnderWeight.ToString());
               LastMod = 1655679042L };
             { RejectedMedicalCondition = MedicalCondition.FromString (NormalWeight.ToString());
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.FromString (OverWeight.ToString());
               LastMod = 1655679042L };
             { RejectedMedicalCondition = MedicalCondition.Other "American Indian"
               LastMod = 1655679042L }               
             { RejectedMedicalCondition = MedicalCondition.Other "Alaskan Native"
               LastMod = 1655679042L }                 
             { RejectedMedicalCondition = MedicalCondition.Other "Asian American"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "Hispanic"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "Native Hawaiian or Pacific Islander"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "White"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "East Asian"
               LastMod = 1655679042L }             
             { RejectedMedicalCondition = MedicalCondition.Other "Central Asian"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "West Asian"
               LastMod = 1655679042L }
             { RejectedMedicalCondition = MedicalCondition.Other "Black"
               LastMod = 1655679042L }];                                     
                           
        let medicalConditions = [{ MedicalCondition = MedicalCondition.FromString (Obese.ToString());
                                   LastMod = 1655679042L };
                                  { MedicalCondition = MedicalCondition.Other "Have kids";
                                    LastMod = 1655679042L };  
                                  { MedicalCondition = MedicalCondition.ICD { Code = "E66.9";
                                    Description = "Obesity, unspecified" };
                                    LastMod = 1655679042L };
                                  { MedicalCondition = MedicalCondition.Other "South Asian"
                                    LastMod = 1655679042L }]
        
        let userInput = { Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(2000, 04, 22);
              Country = "Country";
              Age = Years 21M;
              SexAtBirth = SexMeasure.Female;              
              State = "State";
              EthnicBackground = "South Asian";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "Heterosexual";
              RelationshipStatus = "RelationshipStatus";
              Children = 2;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                  
              Weight = {Value = 130M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = [];
              MedicalConditions = [];
              RejectedMedicalConditions = [];
              Scores = [];
              Biometrics = []}
        
        let expectedUser = { Id = "xOivH997vkM4IVVL3VML4aetvjE3";
              DateOfBirth = DateTime(2000, 04, 22);
              Country = "Country";
              Age = Years 21M;
              SexAtBirth = SexMeasure.Female;              
              State = "State";
              EthnicBackground = "South Asian";
              Education = "Education";
              Occupation = "Occupation";
              Nationality = "Nationality";
              SexualOrientation = "Heterosexual";
              RelationshipStatus = "RelationshipStatus";
              Children = 2;
              Phone = 123123123 |> int64;
              Email = "Email";
              RegistrationCompleted = false;                  
              Weight = {Value = 130M; UoM = Some "kg";};
              Height = {Value = 182M; UoM = Some "cm";};
              LastMod = 1619159481L;
              RoadmapStatus = Complete;
              LastProcessedGuidelineId = 1;
              QuestionsStore = [];
              MedicalConditions = medicalConditions;
              RejectedMedicalConditions = rejectedMedicalConditions;
              Scores = scores;
              Biometrics = biometrics}        
        
        let actual = deriveDataFromRegistration userInput    

        writeExpected expectedUser
        writeActual actual            
        
        Assert.True((compareUsers expectedUser actual))
        
    [<Fact>]
    let ``Testing - UserDataExtender.deriveAndAccumulateConditions - Empty Conditions Store`` () =
      
      resetConditionsBetweenTests()
      
      let inputEmptyConditionsStore: (MedicalConditionStore list * RejectedMedicalConditionStore list) = [], []

      let inputCurrentMedicalCondition = MedicalCondition.Other "G";

      let inputAnswer = true

      let expectedMedicalConditions = [ { MedicalCondition = MedicalCondition.Other "Q";
                                          LastMod = 1655679042L };
                                        { MedicalCondition = MedicalCondition.Other "AB";
                                          LastMod = 1655679042L }]
      let expectedRejectedConditions = [ { RejectedMedicalCondition = MedicalCondition.Other "R";
                                          LastMod = 1655679042L }]      
      let firstExpected = expectedMedicalConditions, expectedRejectedConditions
      
      let firstActual = deriveAndAccumulateConditions inputEmptyConditionsStore TEST_ONTOLOGY_MAP inputCurrentMedicalCondition inputAnswer
      
      writeActual firstActual
      writeExpected firstExpected      
      
      Assert.True ((firstActual = firstExpected))
      
    [<Fact>]
    let ``Testing - UserDataExtender.deriveAndAccumulateConditions - Filled Conditions Store`` () =
      
      resetConditionsBetweenTests()
  
      let existingMedicalConditions = [ { MedicalCondition = MedicalCondition.Other "Have kids";
                                          LastMod = 1655679042L }  
                                        { MedicalCondition = MedicalCondition.ICD { Code = "E66.9";
                                          Description = "Obesity, unspecified" };
                                          LastMod = 1655679042L };
                                        { MedicalCondition = MedicalCondition.Other "South Asian"
                                          LastMod = 1655679042L }]
      
      let rejectedMedicalConditions = [ { RejectedMedicalCondition = MedicalCondition.Other "American Indian"
                                          LastMod = 1655679042L }               
                                        { RejectedMedicalCondition = MedicalCondition.Other "Alaskan Native"
                                          LastMod = 1655679042L }];   
      
      let inputFilledConditionsStore = existingMedicalConditions, rejectedMedicalConditions

      let inputCurrentMedicalCondition = MedicalCondition.ICD { Code = "Z72.0"; Description = "Tobacco use" };
      
      // Answer False Case
      let inputAnswerFalse = false
      
      let expectedMedicalConditions = existingMedicalConditions @ [ { MedicalCondition = MedicalCondition.Other "B";
                                          LastMod = 1655679042L }]
      
      let expectedRejectedConditions = rejectedMedicalConditions @ [ { RejectedMedicalCondition = MedicalCondition.Other "C";
                                                                       LastMod = 1655679042L }]
         
      let firstExpected = expectedMedicalConditions, expectedRejectedConditions
      
      
      let firstActual = deriveAndAccumulateConditions inputFilledConditionsStore TEST_ONTOLOGY_MAP inputCurrentMedicalCondition inputAnswerFalse
      
            
      writeActual firstActual
      writeExpected firstExpected
      
      Assert.True ((firstActual = firstExpected))
      
      // Answer True Case
      let inputAnswerTrue = true
      let expectedMedicalConditions = existingMedicalConditions @ [ { MedicalCondition = MedicalCondition.Other "A";
                                          LastMod = 1655679042L }; ]
      
      let expectedRejectedConditions = rejectedMedicalConditions @ [ { RejectedMedicalCondition = MedicalCondition.ICD { Code = "F7.211"; Description = "Nicotine dependence, cigarettes, in remission" };
                                                                       LastMod = 1655679042L }]
         
      let secondExpected = expectedMedicalConditions, expectedRejectedConditions
      
      
      let secondActual = deriveAndAccumulateConditions inputFilledConditionsStore TEST_ONTOLOGY_MAP inputCurrentMedicalCondition inputAnswerTrue
      
      writeActual secondActual
      writeExpected secondExpected
      
      Assert.True ((secondActual = secondExpected))
      
    [<Fact>]
    let ``Testing - UserDataExtender.deriveAndAccumulateConditions - Multiple, Same Category Conditions `` () =
      
      resetConditionsBetweenTests()
  
      let existingMedicalConditions = [ { MedicalCondition = MedicalCondition.Other "Have kids";
                                          LastMod = 1655679042L }  
                                        { MedicalCondition = MedicalCondition.ICD { Code = "E66.9";
                                          Description = "Obesity, unspecified" };
                                          LastMod = 1655679042L };
                                        { MedicalCondition = MedicalCondition.Other "South Asian"
                                          LastMod = 1655679042L }]
      
      let rejectedMedicalConditions = [ { RejectedMedicalCondition = MedicalCondition.Other "American Indian"
                                          LastMod = 1655679042L }               
                                        { RejectedMedicalCondition = MedicalCondition.Other "Alaskan Native"
                                          LastMod = 1655679042L }];   
      
      let inputFilledConditionsStore = existingMedicalConditions, rejectedMedicalConditions

      let inputCurrentMedicalCondition = MedicalCondition.ICD { Code = "F7.211"; Description = "Nicotine dependence, cigarettes, in remission" }
      
      let inputAnswer = true
      
      let actual = deriveAndAccumulateConditions inputFilledConditionsStore TEST_ONTOLOGY_MAP inputCurrentMedicalCondition inputAnswer
      
      let derivedMedicalConditions = [{ MedicalCondition = MedicalCondition.ICD { Code = "F10.10";
                                                                                  Description = "Alcohol abuse, uncomplicated" };
                                         LastMod = 1655679042L };
                                       { MedicalCondition = MedicalCondition.Other "D";
                                         LastMod = 1655679042L };
                                       { MedicalCondition = MedicalCondition.Other "E";
                                         LastMod = 1655679042L };
                                       { MedicalCondition = MedicalCondition.ICD { Code = "Z72.0";
                                         Description = "Tobacco use" };
                                         LastMod = 1655679042L }]
      
      let derivedRejectedConditions = [ { RejectedMedicalCondition = MedicalCondition.Other "F";
                                          LastMod = 1655679042L }]
      
      let expectedMedicalConditions = existingMedicalConditions @ derivedMedicalConditions
      let expectedRejectedConditions = rejectedMedicalConditions @ derivedRejectedConditions
         
      let expected = expectedMedicalConditions, expectedRejectedConditions
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))

    [<Fact>]
    let ``Testing - UserDataExtender - Test MedicalConditionStore & RejectedMedicalConditionStore List Equalities`` () =
            
      let A1 = { RejectedMedicalCondition = MedicalCondition.Other "A";
                LastMod = 1235279042L }
      
      let A2 = { RejectedMedicalCondition = MedicalCondition.Other "A";
                LastMod = 1653479042L }            
      
      let B1 = { RejectedMedicalCondition = MedicalCondition.Other "B";
                LastMod = 1612349042L }      
      
      let B2 = { RejectedMedicalCondition = MedicalCondition.Other "B";
                LastMod = 1643345512L }       
      
      let firstList = [A1; B1]
      let secondList = [A2; B2]
      let thirdList = [B2; A1]
      
      Assert.True((firstList = firstList))
      Assert.True((thirdList = thirdList))
      Assert.True((secondList = secondList))      
      Assert.True((firstList = secondList))
      Assert.True((set firstList = set thirdList))
      Assert.True((set secondList = set thirdList))
      
            
      let A1 = { MedicalCondition = MedicalCondition.Other "A";
                LastMod = 1235279042L }
      
      let A2 = { MedicalCondition = MedicalCondition.Other "A";
                LastMod = 1653479042L }            
      
      let B1 = { MedicalCondition = MedicalCondition.Other "B";
                LastMod = 1612349042L }      
      
      let B2 = { MedicalCondition = MedicalCondition.Other "B";
                LastMod = 1643345512L }       
      
      let firstList = [A1; B1]
      let secondList = [A2; B2]
      let thirdList = [B2; A1]
      
      Assert.True((firstList = firstList))
      Assert.True((thirdList = thirdList))
      Assert.True((secondList = secondList))      
      Assert.True((firstList = secondList))
      Assert.True((set firstList = set thirdList))
      Assert.True((set secondList = set thirdList))      

    [<Fact>]
    let ``Testing - UserDataExtender - Test MedicalConditionStore & RejectedMedicalConditionStore Equalities`` () =
      
      let A = { RejectedMedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1655279042L }
      let B = { RejectedMedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1655279042L }  
      
      Assert.True ((A = B))
      
      let A = { RejectedMedicalCondition = MedicalCondition.Other "A";
                LastMod = 1655279042L }
      let B = { RejectedMedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1655279042L }  
      
      Assert.True ((A <> B))
      
      let A = { RejectedMedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1352376042L }
      let B = { RejectedMedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1655279042L }  
      
      Assert.True ((A = B))
      
      let A = { RejectedMedicalCondition = MedicalCondition.Other "A";
                LastMod = 1352376042L }
      let B = { RejectedMedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1655279042L }  
      
      Assert.True ((A <> B))
      
      
      let A = { MedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1655279042L }
      let B = { MedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1655279042L }  
      
      Assert.True ((A = B))
      
      let A = { MedicalCondition = MedicalCondition.Other "A";
                LastMod = 1655279042L }
      let B = { MedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1655279042L }  
      
      Assert.True ((A <> B))
      
      let A = { MedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1352376042L }
      let B = { MedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1655279042L }  
      
      Assert.True ((A = B))
      
      let A = { MedicalCondition = MedicalCondition.Other "A";
                LastMod = 1352376042L }
      let B = { MedicalCondition = MedicalCondition.Other "Q";
                LastMod = 1655279042L }  
      
      Assert.True ((A <> B))          
      
      
    [<Fact>]
    let ``Testing - UserDataExtender.accumulateConditions`` () =
      
      resetConditionsBetweenTests()
      
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "Z72.0";
                                                                                 Description = "Tobacco use" };
                                             LastMod = 1655679042L };
                                           { MedicalCondition = MedicalCondition.ICD { Code = "F10.10";
                                                                                       Description = "Alcohol abuse, uncomplicated" };
                                             LastMod = 1655679042L };
                                          ]      
      
      let inputAnswer = true
      
      let actual = accumulateConditions (Choice1Of2 inputCurrentMedicalCondition) TEST_ONTOLOGY_MAP inputAnswer 

      let expected =  ([{ MedicalCondition = MedicalCondition.Other "A";
                          LastMod = 1656898210L }; 
                        { MedicalCondition = MedicalCondition.Other "I";
                           LastMod = 1656898210L };
                        { MedicalCondition = MedicalCondition.Other "J Test MC"
                          LastMod = 1656898210L }
                        { MedicalCondition = MedicalCondition.Other "K"
                          LastMod = 1656898210L }],
                          
                       [{ RejectedMedicalCondition = ICD { Code = "F7.211"
                                                           Description = "Nicotine dependence, cigarettes, in remission" };
                          LastMod = 1656898210L }; 
                        { RejectedMedicalCondition = MedicalCondition.Other "L"
                          LastMod = 1656898210L }])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtender.deriveRecursivelyMedicalConditions`` () =
      
      resetConditionsBetweenTests()
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "Z72.0";
                                                                                 Description = "Tobacco use" };
                                             LastMod = 1655679042L };
                                           { MedicalCondition = MedicalCondition.Other "AB";
                                             LastMod = 1656898210L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveRecursivelyMedicalConditions TEST_ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  ([{ MedicalCondition = MedicalCondition.Other "A";
                          LastMod = 1656984045L }; 
                        { MedicalCondition = MedicalCondition.Other "AC";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "AD Test AD";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "AE";
                          LastMod = 1656984045L };
                        { MedicalCondition = ICD { Code = "Z73.6"; Description = "Limitation of activities due to disability" }
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "G";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "H";
                          LastMod = 1656984045L }
                        { MedicalCondition = MedicalCondition.Other "L";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "M Test MC";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "N";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "Q";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "AB";
                          LastMod = 1657040361L }],
                       [{ RejectedMedicalCondition = ICD { Code = "F7.211"; Description = "Nicotine dependence, cigarettes, in remission" };
                          LastMod = 1656984045L }; 
                        { RejectedMedicalCondition = MedicalCondition.Other "BC";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "BD Test BD";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "BE";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "X";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "Y Test MC";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "Z";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "I";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "J Test MC";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "K";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "R";
                          LastMod = 1656984045L }])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtender.deriveMedicalConditionsFromAnswer`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "Z72.0";
                                                                                 Description = "Tobacco use" };
                                             LastMod = 1655679042L };
                                           { MedicalCondition = MedicalCondition.Other "AB";
                                             LastMod = 1656898210L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer TEST_ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "A";
                          LastMod = 1656984045L }; 
                        { MedicalCondition = MedicalCondition.Other "AC";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "AD Test AD";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "AE";
                          LastMod = 1656984045L };
                        { MedicalCondition = ICD { Code = "Z73.6"; Description = "Limitation of activities due to disability" }
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "G";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "H";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "L";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "M Test MC";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "N";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "Q";
                          LastMod = 1656984045L };
                        { MedicalCondition = MedicalCondition.Other "AB";
                          LastMod = 1657040361L }],
                       [{ RejectedMedicalCondition = ICD { Code = "F7.211"; Description = "Nicotine dependence, cigarettes, in remission" };
                          LastMod = 1656984045L }; 
                        { RejectedMedicalCondition = MedicalCondition.Other "BC";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "BD Test BD";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "BE";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "X";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "Y Test MC";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "Z";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "I";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "J Test MC";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "K";
                          LastMod = 1656984045L };
                        { RejectedMedicalCondition = MedicalCondition.Other "R";
                          LastMod = 1656984045L }])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))                   