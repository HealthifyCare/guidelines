module Tests

open System
open System.Collections.Generic
open Xunit
open Xunit.Abstractions

open Guidelines
open Types
open Parser
open Xunit.Sdk

type ParserTests(output: ITestOutputHelper) =
    let write result = output.WriteLine (sprintf "Result was %A" result)
    
    [<Fact>]
    let ``Testing parseGrade`` () =
                
        let inputGrades = ["Grade A Recommendation";
        "Grade B recommendation";
        "Grade c Recommendation";
        "grade I Recommendation";
        "grade d recommendation";
        "grade f recommendation";
        "Grade L Recommendation"]
        
        let expectedGrades = [Some (GradeA);
        Some (GradeB);
        Some (GradeC);
        Some (GradeI);
        Some (GradeD);
        None;
        None]
        
        let actualGrades = inputGrades |> List.map(fun g -> parseGrade g)
        
        write actualGrades
        
        Assert.True((expectedGrades = actualGrades));

    [<Fact>]
    let ``Testing parseSex`` () =
       
        let inputGenders = ["Sex = M";
        "Sex=M";
        "sex = m";
        "Sex = F";
        "sex = f";
        "sex=f";
        "Sex = C";
        "Sex = ";
        "= M";
        "x= M";]
        
        let expectedGenders = [Some (Sex Male);
        Some (Sex Male);
        Some (Sex Male);
        Some (Sex Female);
        Some (Sex Female);
        Some (Sex Female);
        Some (Sex (Other("c")));
        Some (Sex (Other("")));
        None;
        None;]
        
        let actualGenders = inputGenders |> List.map(fun g -> parseSex g)
        
        write actualGenders
        
        Assert.True((expectedGenders = actualGenders))
        
    [<Fact>]
    let ``Testing isICD10_CM`` () =
        let inputCodes = [
            "Z17";
            "C19.2";
            "S20.34";
            "F49.341"
            "R16.AD12";
            "FC9.3412";
            "GZ58ZZZ";
            "A32."; "AA2."; "AAA."
            "G43.F"; "G83.F2"; "L14.2F"; "999"; "D333"; "11"; "D"; "3"; "23A.2F";  
        ]
        
        let expectedValidCodes = [
            true; true; true; true; true; false; false; false; false; false
            true; true; true; false; false; false; false; false; false;
        ]
        
        let actualValidCodes = inputCodes |> List.map(fun code -> isICD10_CM code)
        
        write actualValidCodes
        
        Assert.True((expectedValidCodes = actualValidCodes))
        
    [<Fact>]
    let ``Testing isICD10_PCS`` () =
        let inputCodes = [
            "A23FK89";
            "Z19";
            "Z2034";
            "F49341";
            "GZ58ZZZ";
            "G43"; "G4"; "G"; "9"; "333"; "11"; "A23FI89"; "A23FKO";  
        ]
        
        let expectedValidCodes = [
            true; true; true; true; true; true; true;
            true; true; true; true; false; false;
        ]
        
        let actualValidCodes = inputCodes |> List.map(fun code -> isICD10_PCS code)
        
        write actualValidCodes
        
        Assert.True((expectedValidCodes = actualValidCodes))
        
    [<Fact>]
    let ``Testing parseICD`` () =
        
        (* This was Marius' implementation - for now we maintain it here *)
        
        let parseICD_old (s: string) =
            match s with
            | x when x.Contains("[") && x.Contains("]") && x.Contains(":") ->
                let [|code; description|] = x.Replace("[", "").Replace("]", "").Split(":")
                {Code = code.ToUpper() |> trim; Description = description |> trim} |> Some
            | _ -> None
       
        let inputICD = [
        "[Z17: Description Text Here]";
        "[D04.5: Description Text Here]";
        "[G42:Description Text Here]";
        "[  C17.2   :   Description Text Here    ]";
        "[ F99 :Description Text Here ]";
        "[Z17.21: Description Text Here]";
        "[Z17.21 Description Text Here]";
        "[Z7: Description Text Here]";
        "[Z: Description Text Here]";
        "[777: Description Text Here]";
        "[zZz: Description Text Here]";
        "[z89: Description Text Here]";
        "[z89..234 Description Text Here]";
        "[Z17.6.2.34 Description Text Here]";
        "[Z178 Test Description Here]";
        "[Z178.98 Description Text Here]";
        ]
        
        let expectedICD = [{Code = "Z17"; Description = "Description Text Here"} |> Some;
        {Code = "D04.5"; Description = "Description Text Here"} |> Some;
        {Code = "G42"; Description = "Description Text Here"} |> Some;
        {Code = "C17.2"; Description = "Description Text Here"} |> Some;
        {Code = "F99"; Description = "Description Text Here"} |> Some;
        {Code = "Z17.21"; Description = "Description Text Here"} |> Some;
        None;
        {Code = "Z7"; Description = "Description Text Here"} |> Some;
        {Code = "Z"; Description = "Description Text Here"} |> Some;
        {Code = "777"; Description = "Description Text Here"} |> Some;
        {Code = "ZZZ"; Description = "Description Text Here"} |> Some;
        {Code = "Z89"; Description = "Description Text Here"} |> Some;
        None; None; None; None;]
        
        let beforeICD = inputICD |> List.map(fun codeToken -> parseICD_old codeToken)
        let actualICD = inputICD |> List.map(fun codeToken -> parseICD codeToken)
        
        write actualICD
        write beforeICD
        
        Assert.True((expectedICD = actualICD))
        Assert.True((beforeICD = actualICD))
        
        