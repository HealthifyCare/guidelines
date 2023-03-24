module Tests.UserDataExtenderRealOntology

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
open System.Collections.Generic
open System.IO


[<Trait("Category", "UnitTest")>]
type UserDataExtenderRealOntologyTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let MOCKED_DATE = DateTimeOffset.Parse("4/26/1987", System.Globalization.CultureInfo.InvariantCulture).ToUnixTimeSeconds()
        
    let resetConditionsBetweenTests() =
      // First, reset conditions. At least between unit tests, they remain populated.
      PROCESSED_MEDICAL_CONDITIONS <-[]
      PROCESSED_REJECTED_CONDITIONS <-[]
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology - Check all keys are distinct`` () =
        
        let columnIsDistinct filename columnIndex =
            let values = new HashSet<string>()
            let reader = new StreamReader(filename: string)
            let rec readLines () =
                match reader.ReadLine() with
                | null -> ()
                | line ->
                    let parts = line.Split('\t')
                    values.Add(parts.[columnIndex])
                    readLines()
            readLines()
            reader.Close()
            values.Count = (File.ReadLines(filename) |> Seq.length)
            
        let file = DATA_DIR + "Ontology.tsv"
        let columnIndex = 1
        
        Assert.True ((columnIsDistinct file columnIndex))            
        
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD Z72.0 Tobacco use`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "Z72.0";
                                                                                 Description = "Tobacco use" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition,
                       [{ RejectedMedicalCondition = ICD { Code = "F7.211"; Description = "Nicotine dependence, cigarettes, in remission" };
                          LastMod = 1656984045L }; 
                        ])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD F17.200 Nicotine dependence, unspecified, uncomplicated`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "F17.200";
                                                                                 Description = "Nicotine dependence, unspecified, uncomplicated" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Ever smoker";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD F7.211 Nicotine dependence, cigarettes, in remission`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "F7.211";
                                                                                 Description = "Nicotine dependence, cigarettes, in remission" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD F7.211 Nicotine dependence, cigarettes, in remission - No`` () =
        
      let inputCurrentMedicalCondition = [ { RejectedMedicalCondition = MedicalCondition.ICD { Code = "F7.211";
                                                                                 Description = "Nicotine dependence, cigarettes, in remission" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = false
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice2Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  ([{ MedicalCondition = MedicalCondition.ICD { Code = "Z72.0"; Description = "Tobacco use" }; LastMod = 1655679042L };], inputCurrentMedicalCondition @ [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - Other Have kids between 3 and 5`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.Other "Have kids between 3 and 5";
                                          LastMod = 1655679042L }]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Have kids between 0.5 and 5";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - Other Ever drink`` () =
        
      let inputCurrentMedicalCondition = [ { RejectedMedicalCondition = MedicalCondition.Other "Ever drink"; LastMod = 1656984045L } ]      
      
      let inputAnswer = false
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice2Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  ([], inputCurrentMedicalCondition @ [{ RejectedMedicalCondition = MedicalCondition.ICD { Code = "F10.10";
                                                                                 Description = "Alcohol abuse, diagnosis" };
                                             LastMod = 1655679042L }; 
                                                           { RejectedMedicalCondition = MedicalCondition.ICD { Code = "Z71.4";
                                                                                 Description = "Alcohol abuse counseling and surveillance" };
                                             LastMod = 1655679042L }])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD Z65.1 History of imprisonment and other incarceration`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "Z65.1";
                                                                                 Description = "History of imprisonment and other incarceration" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "has lived in high risk TB congregate settings";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD E08-E13 Diabetes mellitus`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "E08-E13";
                                                                                 Description = "Diabetes mellitus" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD I25.10 Atherosclerotic heart disease of native coronary artery without angina pectoris`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "I25.10";
                                                                                 Description = "Atherosclerotic heart disease of native coronary artery without angina pectoris" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD I70 Atherosclerosis`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "I70";
                                                                                 Description = "Atherosclerosis" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD I10 Essential (primary) hypertension`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "I10";
                                                                                 Description = "Essential (primary) hypertension" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD E88.81 Metabolic syndrome`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "E88.81";
                                                                                 Description = "Metabolic syndrome" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD Z85.43 Personal history of malignant neoplasm of ovary`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "Z85.43";
                                                                                 Description = "Personal history of malignant neoplasm of ovary" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD Z85.44 Personal history of malignant neoplasm of other female genital organs`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "Z85.44";
                                                                                 Description = "Personal history of malignant neoplasm of other female genital organs" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD B20 Human immunodeficiency virus (HIV) disease`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "B20";
                                                                                 Description = "Human immunodeficiency virus (HIV) disease" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L };
                                                       { MedicalCondition = MedicalCondition.ICD { Code = "D84.9";
                                                                                 Description = "Immunodeficiency, unspecified" };
                                             LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD Z85.03 Personal history of malignant neoplasm of large intestine`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "Z85.03";
                                                                                 Description = "Personal history of malignant neoplasm of large intestine" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD 85.04 Personal history of malignant neoplasm of rectum, rectosigmoid junction, and anus`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "85.04";
                                                                                 Description = "Personal history of malignant neoplasm of rectum, rectosigmoid junction, and anus" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - Other Lynch Syndrome`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.Other "Lynch Syndrome"; LastMod = 1656984045L } ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD C18 Malignant neoplasm of colon`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "C18";
                                                                                 Description = "Malignant neoplasm of colon" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD C19 Malignant neoplasm of rectosigmoid junction`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "C19";
                                                                                 Description = "Malignant neoplasm of rectosigmoid junction" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD C21 Malignant neoplasm of anus and anal canal`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "C21";
                                                                                 Description = "Malignant neoplasm of anus and anal canal" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD K50 Crohn's disease`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "K50";
                                                                                 Description = "Crohn's disease" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD K51 Ulcerative colitis`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "K51";
                                                                                 Description = "Ulcerative colitis" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD E28.2 Polycystic ovarian syndrome`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "E28.2";
                                                                                 Description = "Polycystic ovarian syndrome" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Chronic medical illness";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - Other postpartum less than 6 weeks`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.Other "postpartum less than 6 weeks"; LastMod = 1656984045L } ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Have kids";
                                          LastMod = 1655679042L };
                                                       { MedicalCondition = MedicalCondition.Other "postpartum less than 1 year";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - Other postpartum less than 1 year`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.Other "postpartum less than 1 year"; LastMod = 1656984045L } ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "Have kids";
                                          LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))

    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD N95.1 Menopausal and female climacteric states`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "N95.1";
                                                                                 Description = "Menopausal and female climacteric states" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [], [{ RejectedMedicalCondition = MedicalCondition.ICD { Code = "Z33.1";
                                                                                                  Description = "Pregnant state, incidental" };
                                                              LastMod = 1655679042L };
                                                           { RejectedMedicalCondition = MedicalCondition.Other "postpartum less than 6 weeks";
                                                                                                        LastMod = 1655679042L };])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD Z33.1 Pregnant state, incidental`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "Z33.1";
                                                                                 Description = "Pregnant state, incidental" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [], [{ RejectedMedicalCondition = MedicalCondition.ICD { Code = "N95.1";
                                                                                                  Description = "Menopausal and female climacteric states" };
                                                              LastMod = 1655679042L };
                                                           { RejectedMedicalCondition = MedicalCondition.ICD { Code = "Z90.710";
                                                                                                  Description = "Acquired absence of both cervix and uterus" };
                                                              LastMod = 1655679042L }])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD Z90.710 Acquired absence of both cervix and uterus`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "Z90.710";
                                                                                 Description = "Acquired absence of both cervix and uterus" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [], [{ RejectedMedicalCondition = MedicalCondition.ICD { Code = "Z33.1";
                                                                                 Description = "Pregnant state, incidental" };
                                             LastMod = 1655679042L }])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - Other in mutually monogamous relationship`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.Other "in mutually monogamous relationship"; LastMod = 1656984045L } ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [], [{ RejectedMedicalCondition = MedicalCondition.Other "partner with concurrent partners";
                                          LastMod = 1655679042L }])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - Other partner with concurrent partners`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.Other "partner with concurrent partners";
                                          LastMod = 1655679042L }]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [], [{ RejectedMedicalCondition = MedicalCondition.Other "in mutually monogamous relationship"; LastMod = 1656984045L } ])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - Other born in the USA`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.Other "born in the USA";
                                          LastMod = 1655679042L }]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [],
                       [{ RejectedMedicalCondition = MedicalCondition.Other "born in country with hepatitis B prevalence greater than or equal to 2%"; LastMod = 1656984045L } ])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - Other born in country with hepatitis B prevalence greater than or equal to 2%`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.Other "born in country with hepatitis B prevalence greater than or equal to 2%";
                                          LastMod = 1655679042L }]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [],
                       [{ RejectedMedicalCondition = MedicalCondition.Other "born in the USA"; LastMod = 1656984045L } ])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD I71.3 Abdominal aortic aneurysm, ruptured`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "I71.3";
                                                                                 Description = "Abdominal aortic aneurysm, ruptured" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "History of vascular aneurysms";
                                             LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD F33 Major depressive disorder, recurrent`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "F33";
                                                                                 Description = "Major depressive disorder, recurrent" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.ICD { Code = "Z86.59";
                                                                                 Description = "Personal history of other mental and behavioral disorders" };
                                             LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))
      
    [<Fact>]
    let ``Testing - UserDataExtenderRealOntology.deriveMedicalConditionsFromAnswer - ICD M81.0 Age-related osteoporosis without current pathological fracture`` () =
        
      let inputCurrentMedicalCondition = [ { MedicalCondition = MedicalCondition.ICD { Code = "M81.0";
                                                                                 Description = "Age-related osteoporosis without current pathological fracture" };
                                             LastMod = 1655679042L };
                                         ]      
      
      let inputAnswer = true
      
      let actual = deriveMedicalConditionsFromAnswer ONTOLOGY_MAP (Choice1Of2 inputCurrentMedicalCondition)  inputAnswer 

      let expected =  (inputCurrentMedicalCondition @ [{ MedicalCondition = MedicalCondition.Other "metabolic bone disease";
                                             LastMod = 1655679042L }], [])
      
      writeActual actual
      writeExpected expected
      
      Assert.True ((actual = expected))