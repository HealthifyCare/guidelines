module FirestoreTests

open System
open Xunit
open Xunit.Abstractions

open Guidelines
open Questions
open QuestionGenerator
open TypesUtils
open Firestore
open Types
open FlowTypes

type FirestoreTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let userConnector = UserConnector()

    let createTestUser() =
        let id = "rVYmRLJKWCo1wFYUc6oHL4L9gghz"
        let dateOfBirth = DateTime.Parse("04/22/1990")
        let country = "Romania"
        let age = getAge dateOfBirth
        let sex = Male
        let weight = {Value = Decimal 82; UoM = Some "kg"}
        let height = {Value = Decimal 182; UoM = Some "cm"}
        let lastSeedMod = DateTimeOffset.Now.ToUnixTimeSeconds()
        let roadmapStatus = Incomplete
        let lastProcessedGuidelineId = 0
        
        let medicalConditions = [{ MedicalCondition = ICD({Code = "Z83.3";
                                                           Description = "Family history of diabetes mellitus"});
                                                           LastMod = lastSeedMod};
                                { MedicalCondition = ICD({Code = "Z12.2";
                                                           Description = "Existing Medical Condition 2"});
                                                           LastMod = lastSeedMod};
                                { MedicalCondition = MedicalCondition.Other "African Americans";
                                                           LastMod = lastSeedMod};]
        let rejectedMedicalConditions = [{ RejectedMedicalCondition = ICD({Code = "Z13.1";
                                                           Description = "Rejected Medical Condition 1"});
                                                           LastMod = lastSeedMod};
                                         { RejectedMedicalCondition = MedicalCondition.Other "Non-African Americans";
                                                           LastMod = lastSeedMod};
                                        { RejectedMedicalCondition = ICD ({ Code = "B20";
                                                                     Description = "Human immunodeficiency virus HIV disease"});
                                                                     LastMod = lastSeedMod};]
        
        let scores = [{ScoreType = BMI; ScoreMeasure = Decimal 100; LastMod = lastSeedMod; };
                      {ScoreType = ScoreType.Other "Other"; ScoreMeasure = Decimal 120; LastMod = lastSeedMod; }]
        
        let biometrics = [{BiometricType = SBP; BiometricMeasure = {Value = Decimal 120; UoM = Some "mmHg"}; LastMod = lastSeedMod};
                          {BiometricType = DBP; BiometricMeasure = {Value = Decimal 70; UoM = Some "mmHg"}; LastMod = lastSeedMod}
                          {BiometricType = BiometricType.Glycemia; BiometricMeasure = {Value = Decimal 5; UoM = Some "mmol/L"}; LastMod = lastSeedMod};
                          {BiometricType = Specified "Specified"; BiometricMeasure = {Value = Decimal 100; UoM = Some "SpecifiedUnit "}; LastMod = lastSeedMod}]
        
        let user = {
            Id = id;
            DateBirth = dateOfBirth;
            Country = country;
            Age = age;
            Sex = sex;
            Weight = weight;
            Height = height;
            LastSeedMod = lastSeedMod;
            RoadmapStatus = roadmapStatus;
            LastProcessedGuidelineId = lastProcessedGuidelineId;
            QuestionsStore = [];
            MedicalConditions = medicalConditions;
            RejectedMedicalConditions = rejectedMedicalConditions;
            Scores = scores;
            Biometrics = biometrics;
        }
        
        let nextQuestion = 
            match retrieveNextQuestion user 0 with
            | Some question -> question.QuestionContext
            | None -> failwith "No Question Retrieved!"

        let firstQuestion = {BiometricRules = nextQuestion.BiometricRules; Question = {nextQuestion.Question with Id = "Question 1"}; QuestionId = "Question 1" }
        let secondQuestion = {BiometricRules = nextQuestion.BiometricRules; Question = {nextQuestion.Question with Id = "Question 2"}; QuestionId = "Question 2" }
        let questionStore = [firstQuestion; secondQuestion]    
        
        {user with QuestionsStore = questionStore} 
        
//    [<Fact>]
//    let ``Testing - Firestore.UserConnector: saveUser & readUser `` () =
//        
//        let inputUser = createTestUser()
//        userConnector.saveUser inputUser |> ignore
//        let reading = userConnector.readUser inputUser.Id
//        
//        match reading with
//        | Success readUser ->
//            Assert.Equal(inputUser, readUser)
//        | Failure f ->
//            failwith (sprintf "Test Failed %A" f)

