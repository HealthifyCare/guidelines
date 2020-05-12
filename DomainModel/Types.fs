module Types
open System


[<Measure>] type week
[<Measure>] type month
[<Measure>] type year
[<Measure>] type kg
[<Measure>] type g
[<Measure>] type mg
[<Measure>] type lb
[<Measure>] type m
[<Measure>] type cm
[<Measure>] type inch
[<Measure>] type ft
[<Measure>] type L
[<Measure>] type dL

let monthsPerYear = 12.0<month/year>
let weeksPerMonth = 4.0<week/month>
let weeksPerYear = 52.0<week/year>

let convertWeeksToYears (weeks: float<week>) = weeks / weeksPerYear
let convertWeeksToMonths (weeks: float<week>) = weeks/ weeksPerMonth
let convertMonthsToYears (months: float<month>) = months / monthsPerYear

type Count = Count of int

type Duration =
    | Years of (float<year>)
    | Months of float<month>
    | Weeks of float<week>    
    
type Sex =
    | Male
    | Female
    | Other of string
    
type Weight =
    | Kg of float<kg>
    | Lb of float<lb>
    | G of float<g>
    | MG of float<mg>
    
type Length =
    | Cm of float<cm>
    | Meters of float<m>
    | Feet of float<ft>
    | Inch of float<inch>
    
type ICD =
    | Code of string
    | Description of string
    | CodeWithDescription of string * string
    
type MedicalCondition =
    | MedicalCondition of string
    | MedicalConditionICD of ICD

type Score =
    | BMI
    | Other of string

type BloodTest =
    | Glucose
    | LDLCholesterol
    | HDLCholesterol

type BiometricType =
    | Age
    | Sex
    | Weight
    | Height
    | WaistCircumference
    | BloodTest of BloodTest
    | Score of Score
    | Other of string
with
    static member AutoParse (bt: BiometricType) =
        match bt with
        | Other x when x.Trim().ToLower() = "age" -> Age
        | Other x when x.Trim().ToLower() = "sex" -> Sex
        | Other x when x.Trim().ToLower() = "weight" -> Weight
        | Other x when x.Trim().ToLower() = "height" -> Height
        | Other x when x.Trim().ToLower() = "waistcircumference" -> WaistCircumference
        | Other x when x.Trim().ToLower() = "bmi" -> Score(BMI)
        | Other x -> Score(Score.Other (x.Trim()))
        | _ -> bt
    
type BiometricMeasure =
    | Duration of Duration
    | Sex of Sex
    | Weight of Weight
    | Length of Length
    | Count of Count
    | Score of float
    | Other of string
with
    static member AutoParse (bt: BiometricType) (bm: BiometricMeasure) =
        match bt, bm with
        | Age, Other s ->
            let ageMeasure = s.Trim().ToLower()
            let withLetters = ageMeasure |> String.exists(fun c -> c |> Char.IsLetter)
            match withLetters, ageMeasure with
            | false, ageMeasure -> match Double.TryParse(ageMeasure) with | true, i -> Duration(Years(i * 1.0<year>)) | _, _ -> failwith ("Invalid age " + s)
            | true, ageMeasure when ageMeasure.Contains("month") -> 
                let ageValue = ageMeasure.Split(" ").[0] |> float
                Months(ageValue * 1.0<month>) |> Duration
            | true, ageMeasure when ageMeasure.Contains("week") ->
                let ageValue = ageMeasure.Split(" ").[0] |> float
                Weeks(ageValue * 1.0<week> ) |> Duration
            | _, _ -> failwith ("Invalid age value... " + s)
        | BiometricType.Sex, Other s when s.Trim().ToLower() = "m" -> Sex(Sex.Male) 
        | BiometricType.Sex, Other s when s.Trim().ToLower() = "f" -> Sex(Sex.Female) 
        | BiometricType.Weight, Other s ->
            let weightMeasure = s.Trim().ToLower()
            match weightMeasure with
            | wm when wm.Contains("kg") -> 
                let weightValue = wm.Split("kg").[0] |> float
                Weight(Weight.Kg(weightValue * 1.0<kg>))
            | wm when wm.Contains("lb") -> 
                let weightValue = wm.Split("lb").[0] |> float
                Weight(Weight.Lb(weightValue * 1.0<lb>))
            | wm when wm.Contains("mg") -> 
                let weightValue = wm.Split("mg").[0] |> float
                Weight(Weight.MG(weightValue * 1.0<mg>))
            | wm when wm.Contains("g") -> 
                let weightValue = wm.Split("g").[0] |> float
                Weight(Weight.G(weightValue * 1.0<g>))
            | _ -> failwith "Check your UOM for weight!"
        | BiometricType.Height, Other s ->
            let heightMeasure = s.Trim().ToLower()
            match heightMeasure with
            | hm when hm.Contains("cm") ->
                let heightValue = hm.Split("cm").[0] |> float
                Length(Length.Cm(heightValue * 1.0<cm>))
            | hm when hm.Contains("m") ->
                let heightValue = hm.Split("m").[0] |> float
                Length(Length.Meters(heightValue * 1.0<m>))
            | hm when hm.Contains("ft") ->
                let heightValue = hm.Split("ft").[0] |> float
                Length(Length.Feet(heightValue * 1.0<ft>))
            | hm when hm.Contains("inch") ->
                let heightValue = hm.Split("inch").[0] |> float
                Length(Length.Inch(heightValue * 1.0<inch>))
            | _ -> failwith "Check your UOM for length!"
        | BiometricType.WaistCircumference, Other s ->
            let heightMeasure = s.Trim().ToLower()
            match heightMeasure with
            | hm when hm.Contains("cm") ->
                let heightValue = hm.Split("cm").[0] |> float
                Length(Length.Cm(heightValue * 1.0<cm>))
            | hm when hm.Contains("m") ->
                let heightValue = hm.Split("m").[0] |> float
                Length(Length.Meters(heightValue * 1.0<m>))
            | hm when hm.Contains("ft") ->
                let heightValue = hm.Split("ft").[0] |> float
                Length(Length.Feet(heightValue * 1.0<ft>))
            | hm when hm.Contains("inch") ->
                let heightValue = hm.Split("inch").[0] |> float
                Length(Length.Inch(heightValue * 1.0<inch>))
            | _ -> failwith "Check your UOM for length!"
        | BiometricType.Score _, Other s ->
            match Double.TryParse(s) with
            | true, v -> Score(v)
            | false, _ -> failwith "Check the validity of the score value..."
        | BiometricType.Other _, Other _ -> bm

    


    





