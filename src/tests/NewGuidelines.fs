module Tests.NewGuidelines

open System.IO
open Guidelines.Parser
open Xunit
open Xunit.Abstractions
open Fleece.Newtonsoft
open Guidelines

[<Trait("Category", "UnitTest")>]
type NewGuidelinesTests(output: ITestOutputHelper) =
    
    let writeExpected result = output.WriteLine (sprintf "Expected was %A" result)
    let writeActual result = output.WriteLine (sprintf "Actual was %A \n" result)
    
    let makeGuidelinePath fileName =
        match getOS with
        | Windows -> __SOURCE_DIRECTORY__ + sprintf @"\..\guidelines\data\prod\%s\%s.csv" fileName fileName
        | OSX | Linux-> __SOURCE_DIRECTORY__ + sprintf @"/../guidelines/data/prod/%s/%s.csv" fileName fileName
    
    let makeOutputPath fileName dir =
        match getOS with
        | Windows -> __SOURCE_DIRECTORY__ + sprintf @"\..\guidelines\data\output\%s\%s" dir fileName 
        | OSX | Linux-> __SOURCE_DIRECTORY__ + sprintf @"/../guidelines/data/output/%s/%s" dir fileName    

    let writeEncodingToFile fileName dir encoding =
        File.WriteAllText(makeOutputPath fileName dir, sprintf "%A" encoding)
            
    let buildAndSaveGuideline fileName dir=
        let guidelinePath = makeGuidelinePath fileName
        
        let parsedGuidelineSkeleton = Parser(guidelinePath).parseGuidelineSkeleton()
        let parsedGuideline = Parser(guidelinePath).parseGuideline()
        let parsedGuidelineJson = ((toJson parsedGuideline).ToString())
        
        printf "parsedGuidelineSkeleton \n %A" parsedGuidelineSkeleton
        printf "parsedGuideline \n %A" parsedGuideline
        printf "parsedGuidelineJson \n %A" parsedGuidelineJson
        
        writeEncodingToFile (sprintf "%s - Encoding.fs" fileName) dir parsedGuideline
        writeEncodingToFile (sprintf "%s - Skeleton.fs" fileName) dir parsedGuidelineSkeleton
        writeEncodingToFile (sprintf "%s - Json.json" fileName) dir parsedGuidelineJson
        
//        testGuideline "Abdominal Aortic Aneurysm"
        
    let testNewGuideline fileName dir =
        buildAndSaveGuideline fileName dir
        
        let previousGuidelinePath = makeOutputPath (sprintf "%s - Encoding.fs" fileName) "previous"
        let currentGuidelinePath = makeOutputPath (sprintf "%s - Encoding.fs" fileName) dir
        let previousGuideline = (File.ReadAllText(previousGuidelinePath)).Replace("\n","").Replace("\r","").Replace(" ", "")
        let currentGuideline = (File.ReadAllText(currentGuidelinePath)).Replace("\n","").Replace("\r","").Replace(" ", "")
        
        previousGuideline, currentGuideline
        
    let currentDir = "current"
    
    [<Fact>]
    let ``Testing - AAAAAAA`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "AAAAAAA" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)    
        
    [<Fact>]
    let ``Testing - Abdominal Aortic Aneurysm`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Abdominal Aortic Aneurysm" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Adult Depression Screening`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Adult Depression Screening" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Asymptomatic Bacteriuria`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Asymptomatic Bacteriuria" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Behavioral Weight Loss Interventions to Prevent Obesity-Related Morbidity and Mortality in Adults`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Behavioral Weight Loss Interventions to Prevent Obesity-Related Morbidity and Mortality in Adults" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Breast Cancer`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Breast Cancer" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Breastfeeding Supporting Intervention`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Breastfeeding Supporting Intervention" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Cancer (Genetic testing)`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Cancer (Genetic testing)" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Cancer (Tobacco use prevention)`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Cancer (Tobacco use prevention)" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Cervical Cancer`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Cervical Cancer" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Chlamydia and Gonorheea Screening`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Chlamydia and Gonorheea Screening" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Colorectal Cancer Screening`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Colorectal Cancer Screening" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Diabetes`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Diabetes" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Diet and Physical Activity for Adults with Risk Factors`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Diet and Physical Activity for Adults with Risk Factors" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Diet and Physical Activity for Adults Without Known Risk Factors`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Diet and Physical Activity for Adults Without Known Risk Factors" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Gestational Diabetes Mellitus`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Gestational Diabetes Mellitus" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - HBP`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "HBP" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Hepatitis B Screening`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Hepatitis B Screening" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - HIV`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "HIV" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Intimate Partner Violence, Elder Abuse, and Abuse of Vulnerable Adults`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Intimate Partner Violence, Elder Abuse, and Abuse of Vulnerable Adults" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Lung Cancer Screening`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Lung Cancer Screening" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Obesity in Children and Adolescents`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Obesity in Children and Adolescents" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Osteoporosis Screening`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Osteoporosis Screening" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Perinatal Depression`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Perinatal Depression" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Preeclampsia`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Preeclampsia" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Prevention of Dental Caries`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Prevention of Dental Caries" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Prevention of Falls in Community-dwelling Older Adults`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Prevention of Falls in Community-dwelling Older Adults" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Prostate Cancer`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Prostate Cancer" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)        
        
    [<Fact>]
    let ``Testing - Rh(D) Incompatibility`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Rh(D) Incompatibility" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Screening for Depression in Children and Adolescents`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Screening for Depression in Children and Adolescents" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Screening for Hepatitis C Virus Infection in Adolescents and Adults`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Screening for Hepatitis C Virus Infection in Adolescents and Adults" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Sexually Transmited Disease`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Sexually Transmited Disease" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Skin Cancer`` () =
        
        
        let previousGuideline, currentGuideline = testNewGuideline "Skin Cancer" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Syphilis`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Syphilis" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Tobacco Smoking Cessation`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Tobacco Smoking Cessation" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Tuberculosis Screening`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Tuberculosis Screening" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Unhealthy Alcohol Use`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Unhealthy Alcohol Use" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)
        
    [<Fact>]
    let ``Testing - Vision in Children Ages 6 Months to 5 Years`` () =
        
        let previousGuideline, currentGuideline = testNewGuideline "Vision in Children Ages 6 Months to 5 Years" currentDir
        
        Assert.Equal(previousGuideline, currentGuideline)               
   