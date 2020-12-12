module RoadmapGeneratorUtilTests

open System
open FSharpPlus
open FSharpPlus.Data
open Xunit
open Xunit.Abstractions

open Guidelines
open RoadmapGeneratorUtils
open Types

type RoadmapGeneratorUtilsTests(output: ITestOutputHelper) =
        
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    [<Fact>]
    let ``Testing - getAge'`` () =
        
        //TODO - clarify how datetime will come from front-end
        //http://www.fssnip.net/1G/title/Calculating-Age - source of Marius' function
        
        let referenceDateString : string = "11/27/2020"            
        let birthDatesString : string list = ["4/26/1987"; "5/5/1993"; "5/10/2020"; "12/26/1987"; "12/26/2025"]
        
        let inputReferenceDate = DateTime.Parse(referenceDateString, System.Globalization.CultureInfo.InvariantCulture)
        let inputBirthDates = [for date in birthDatesString do yield DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture)]
                
        let expectedAge = [Years 33.586073059360730593607305936M;
                           Years 27.560273972602739726027397260M;
                           Years 0.5465753424657534246575342466M;
                           Years 32.919406392694063926940639270M;
                           Years 0M]
        
        let actualAge = inputBirthDates |> List.map(fun inputDate -> getAge' inputReferenceDate inputDate)
        
        writeExpected expectedAge
        writeActual actualAge
        
        Assert.True((expectedAge = actualAge))
        
//    [<Fact>]
//    let ``Testing - getAge - impure function`` () =
//        let InputBirthDatesString : string list = ["4/26/1987"; "5/5/1993"; "5/10/2020"; "4/2/1987"; "12/2/1987"]
//        let InputBirthDates = [for date in InputBirthDatesString do yield DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture)]
//        
//        let calculateExpected (inputDates: DateTime list) =
//            let dateNow = DateTime.Now
//            [for date in inputDates -> Years (decimal dateNow.Year - decimal date.Year)]
//        
//        let expectedAge = [33, 27, 0, 33, 32]
//        let expected = calculateExpected InputBirthDates
//      
//        let actualAge = InputBirthDates |> List.map(fun g -> getAge g)
//        
//        write_obj expected
//        write_obj actualAge
//        
//        Assert.True(5 = 5)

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

        let actual = List.map3 comparatorCheck inputComparators inputX inputY
        
        writeExpected expected
        writeActual actual
        
        Assert.True((expected = actual))
        
    [<Fact>]
    let ``Testing - checkBiometricRule`` () =
        
        let user1 = {
            Id = "ageRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user2 = {
            Id = "ageRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user3 = {
            Id = "glyRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = [{| BiometricType = BiometricType.FromString "Glycemia";
                             BiometricMeasure = { Value = Decimal 100; UoM = Some "mg/dl" };
                             LastMod = 637424640000000000L |}]
        }
        
        let user4 = {
            Id = "glyRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = [{| BiometricType = BiometricType.FromString "Glycemia";
                             BiometricMeasure = { Value = Decimal 100; UoM = Some "mg/dl" };
                             LastMod = 637424640000000000L |}]
        }
        
        let user5 = {
            Id = "glyRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user6 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user7 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        
        let user8 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = [{|MedicalCondition = ICD({Code = "Z12.4"; Description = "Encounter for screening for malignant neoplasm of cervix"})
                                   LastMod = 637424640000000000L|}]
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user9 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = [{|RejectedMedicalCondition = ICD({Code = "Z12.4";
                                                       Description = "Encounter for screening for malignant neoplasm of cervix"});
                                   LastMod = 637424640000000000L|}]
            Scores = []
            Biometrics = []
        }
        
        let user10 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user11 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user12 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = [{|BiometricType = DBP; BiometricMeasure = {Value = Decimal 100; UoM = Some "Hg"}; LastMod = 600851475143L|}]
        }
        
        let user13 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = [{|ScoreType = BMI; ScoreMeasure = Decimal 26.8; LastMod = 600851475143L|}]
            Biometrics = []
        }
        
        let user14 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = [{|ScoreType = BMI; ScoreMeasure = Decimal 26.8; LastMod = 600851475143L|}]
            Biometrics = []
        }
        
        let user15 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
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
        
        let actual = List.map2 checkBiometricRule inputUsers inputRules
     
        writeExpected expected
        writeActual actual
        
        Assert.True((expected = actual))
        
    [<Fact>]
    let ``Testing - checkLogicalRule`` () =
        
        let user1 = {
            Id = "ageRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = []
            Biometrics = []
        }
        
        let user2 = {
            Id = "SexRuleUser"
            DateBirth = DateTime.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture)
            Country = "Romania"
            Sex = Male
            Weight = {
                Value = Decimal 100
                UoM = Some "kg"
            }
            Height = {
                Value = Decimal 1.93
                UoM = Some "m"
            }
            LastSeedMod = 600851475143L
            Age = Years 34M
            MedicalConditions = []
            RejectedMedicalConditions = []
            Scores = [{|ScoreType = BMI; ScoreMeasure = Decimal 26.8; LastMod = 600851475143L|}]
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
        
        let actual = List.map2 checkLogicalRule inputUsers inputRules
        
        writeExpected expected
        writeActual actual
        
        Assert.True((expected = actual))