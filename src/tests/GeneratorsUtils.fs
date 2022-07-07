module Tests.GeneratorsUtils

open System
open FSharpPlus
open FSharpPlus.Data
open Xunit
open Xunit.Abstractions

open Guidelines
open GeneratorsUtils
open Types
open BasicTypes

[<Trait("Category", "UnitTest")>]
type GeneratorsUtilsTests(output: ITestOutputHelper) =
        
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    [<Fact>]
    let ``Testing - comparatorCheck`` () =
        let inputComparators: Comparator list = [GreaterThan; LowerThan; LowerThanOrEqual;
                                            LowerThanOrEqual; GreaterThanOrEqual;
                                            GreaterThanOrEqual; EqualTo; GreaterThan;
                                            LowerThan; LowerThanOrEqual; GreaterThanOrEqual;
                                            EqualTo]
        let inputX =  [5; 5; 5; 5; 5; 5; 5; 5; 5; 5; 5; 5]
        let inputY = [4; 6; 5; 6; 4; 5; 5; 7; 4; 4; 6; 8]
        
        let expected = [true; true; true; true; true; true; true
                        false; false; false; false; false]

        let actual = List.map3 compareValues inputComparators inputX inputY
        
        writeExpected expected
        writeActual actual
        
        Assert.True((expected = actual))
        
    [<Fact>]
    let ``Testing - checkBiometricRule`` () =
        
        let user1 = {
            Id = "ageRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false            
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user2 = {
            Id = "ageRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user3 = {
            Id = "glyRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = [{ BiometricType = BiometricType.FromString "Glycemia";
                             BiometricMeasure = { Value = Decimal 100; UoM = Some "mg/dl" };
                             LastMod = 637424640000000000L }]
        }
        
        let user4 = {
            Id = "glyRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = [{ BiometricType = BiometricType.FromString "Glycemia";
                             BiometricMeasure = { Value = Decimal 100; UoM = Some "mg/dl" };
                             LastMod = 637424640000000000L }]
        }
        
        let user5 = {
            Id = "glyRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user6 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user7 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        
        let user8 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = [{ MedicalCondition = ICD({Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"})
                                   LastMod = 637424640000000000L} ]
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user9 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = [{RejectedMedicalCondition = ICD({Code = "Z12.4";
                                                       Description = "Encounter for screening for malignant neoplasm of cervix"});
                                   LastMod = 637424640000000000L}]
            Scores = []
            Biometrics = []
        }
        
        let user10 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user11 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user12 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = [{BiometricType = DBP; BiometricMeasure = {Value = Decimal 100; UoM = Some "Hg"}; LastMod = 600851475143L}]
        }
        
        let user13 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 26.8; LastMod = 600851475143L}]
            Biometrics = []
        }
        
        let user14 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 26.8; LastMod = 600851475143L}]
            Biometrics = []
        }
        
        let user15 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        let inputUsers: User list = [user1; user2; user3; user4; user5; user6;
                                user7; user8; user9; user10; user11; user12; user13; user14; user15]
        
        let inputRules: BiometricRules list = [Age (LowerThan, Years 50M);
                                          Age (GreaterThan, Years 50M);
                                          Glycemia(GreaterThan, { Value = Decimal 50; UoM = Some "mg/dl" });
                                          Glycemia(LowerThanOrEqual, { Value = Decimal 90; UoM = Some "mg/dl" });
                                          Glycemia(LowerThanOrEqual, { Value = Decimal 90; UoM = Some "mg/dl" });
                                          Sex (Other("Intersex"));
                                          Sex (Male);
                                          MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}));
                                          MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}));
                                          MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}));
                                          Biometric(DBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"});
                                          Biometric(DBP, LowerThan, {Value = Decimal 120; UoM = Some "mmHg"});
                                          BiometricRules.Score(BMI, GreaterThanOrEqual, Decimal 18);
                                          BiometricRules.Score(BMI, LowerThan, Decimal 18);
                                          BiometricRules.Score(BMI, LowerThan, Decimal 18)]
        
        let expected = [Some true; Some false; Some true; Some false; None; Some false; Some true; Some true
                        Some false; None; None; Some true; Some true; Some false; None]
        
        let actual = List.map2 compareBiometricRule inputUsers inputRules
     
        writeExpected expected
        writeActual actual
        
        Assert.True((expected = actual))
        
    [<Fact>]
    let ``Testing - checkLogicalRule`` () =
        
        let user1 = {
            Id = "ageRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user2 = {
            Id = "SexRuleUser"
            DateOfBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            SexAtBirth = Male
            State = "State"
            EthnicBackground = "EthnicBackground"
            Education = "Education"
            Occupation = "Occupation"
            Nationality = "Nationality"
            SexualOrientation = "SexualOrientation"
            RelationshipStatus = "RelationshipStatus"
            Children = 3
            Phone = 123123123 |> int64
            Email = "Email"
            RegistrationCompleted = false                     
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastMod = 600851475143L
            Age = Years 34M
            RoadmapStatus = Complete
            LastProcessedGuidelineId = 0
            QuestionsStore = []
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = [{ScoreType = BMI; ScoreMeasure = Decimal 26.8; LastMod = 600851475143L}]
            Biometrics = []
        }
        
        let inputUsers: User list = [user1; user1; user1; user1; user1; user1; user1; user1; user1; user1; user1; user1; user2]
        
        let inputRules: LogicalRules list = [Singlet(Age (GreaterThanOrEqual, Years 50M));
                                        Not(Singlet(Age (GreaterThanOrEqual, Years 50M)));
                                        Not(Singlet(MedicalCondition (ICD({ Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"}))));
                                        AND(Singlet(Age (LowerThanOrEqual, Years 50M)), Singlet(Sex (Male)));
                                        AND(Singlet(Age (LowerThanOrEqual, Years 50M)), Singlet(Sex (Female)));
                                        OR(Singlet(Age (LowerThanOrEqual, Years 50M)), Singlet(Sex (Female)));
                                        OR(Singlet(Age (GreaterThanOrEqual, Years 50M)), Singlet(Sex (Female)));
                                        Any[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Female))];
                                        Any[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Female)); Singlet(BiometricRules.Score(BMI, LowerThan, Decimal 18))];
                                        Any[Singlet(Age (GreaterThanOrEqual, Years 50M)); Singlet(Sex (Female)); Singlet(BiometricRules.Score(BMI, LowerThan, Decimal 18))];
                                        Any[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Male)); Singlet(BiometricRules.Score(BMI, LowerThan, Decimal 18))];
                                        All[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Male)); Singlet(BiometricRules.Score(BMI, LowerThan, Decimal 18))];
                                        All[Singlet(Age (LowerThanOrEqual, Years 50M)); Singlet(Sex (Male)); Singlet(BiometricRules.Score(BMI, GreaterThan, Decimal 18))]]
        
        let expected = [false; true; true; true; false; true; false; true; true; false; true; false; true]
        
        let actual = List.map2 compareLogicalRule inputUsers inputRules
        
        writeExpected expected
        writeActual actual
        
        Assert.True((expected = actual))