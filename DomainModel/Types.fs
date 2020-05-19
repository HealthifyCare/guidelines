module Types
open System

[<Measure>] type Day
[<Measure>] type Week
[<Measure>] type Month
[<Measure>] type Year
[<Measure>] type Kg
[<Measure>] type G
[<Measure>] type Mg
[<Measure>] type Lb
[<Measure>] type M
[<Measure>] type Cm
[<Measure>] type Inch
[<Measure>] type Ft
[<Measure>] type L
[<Measure>] type DL
[<Measure>] type MMOL

let monthsPerYear = 12.0<Month/Year>
let weeksPerMonth = 4.0<Week/Month>
let weeksPerYear = 52.0<Week/Year>

let convertWeeksToYears (weeks: float<Week>) = weeks / weeksPerYear
let convertWeeksToMonths (weeks: float<Week>) = weeks/ weeksPerMonth
let convertMonthsToYears (months: float<Month>) = months / monthsPerYear

type Count = Count of int

type Duration =
    | Years of (float<Year>)
    | Months of float<Month>
    | Weeks of float<Week>   
    | Days of float<Day> 
    
type Sex =
    | Male
    | Female
    | Other of string
    
type Weight =
    | Kg of float<Kg>
    | Lb of float<Lb>
    | G of float<G>
    | MG of float<Mg>
    
type Length =
    | Cm of float<Cm>
    | Meters of float<M>
    | Feet of float<Ft>
    | Inch of float<Inch>
    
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
            | false, ageMeasure -> match Double.TryParse(ageMeasure) with | true, i -> Duration(Years(i * 1.0<Year>)) | _, _ -> failwith ("Invalid age " + s)
            | true, ageMeasure when ageMeasure.Contains("month") -> 
                let ageValue = ageMeasure.Split(" ").[0] |> float
                Months(ageValue * 1.0<Month>) |> Duration
            | true, ageMeasure when ageMeasure.Contains("week") ->
                let ageValue = ageMeasure.Split(" ").[0] |> float
                Weeks(ageValue * 1.0<Week> ) |> Duration
            | _, _ -> failwith ("Invalid age value... " + s)
        | BiometricType.Sex, Other s when s.Trim().ToLower() = "m" -> Sex(Sex.Male) 
        | BiometricType.Sex, Other s when s.Trim().ToLower() = "f" -> Sex(Sex.Female) 
        | BiometricType.Weight, Other s ->
            let weightMeasure = s.Trim().ToLower()
            match weightMeasure with
            | wm when wm.Contains("kg") -> 
                let weightValue = wm.Split("kg").[0] |> float
                Weight(Weight.Kg(weightValue * 1.0<Kg>))
            | wm when wm.Contains("lb") -> 
                let weightValue = wm.Split("lb").[0] |> float
                Weight(Weight.Lb(weightValue * 1.0<Lb>))
            | wm when wm.Contains("mg") -> 
                let weightValue = wm.Split("mg").[0] |> float
                Weight(Weight.MG(weightValue * 1.0<Mg>))
            | wm when wm.Contains("g") -> 
                let weightValue = wm.Split("g").[0] |> float
                Weight(Weight.G(weightValue * 1.0<G>))
            | _ -> failwith "Check your UOM for weight!"
        | BiometricType.Height, Other s ->
            let heightMeasure = s.Trim().ToLower()
            match heightMeasure with
            | hm when hm.Contains("cm") ->
                let heightValue = hm.Split("cm").[0] |> float
                Length(Length.Cm(heightValue * 1.0<Cm>))
            | hm when hm.Contains("m") ->
                let heightValue = hm.Split("m").[0] |> float
                Length(Length.Meters(heightValue * 1.0<M>))
            | hm when hm.Contains("ft") ->
                let heightValue = hm.Split("ft").[0] |> float
                Length(Length.Feet(heightValue * 1.0<Ft>))
            | hm when hm.Contains("inch") ->
                let heightValue = hm.Split("inch").[0] |> float
                Length(Length.Inch(heightValue * 1.0<Inch>))
            | _ -> failwith "Check your UOM for length!"
        | BiometricType.WaistCircumference, Other s ->
            let heightMeasure = s.Trim().ToLower()
            match heightMeasure with
            | hm when hm.Contains("cm") ->
                let heightValue = hm.Split("cm").[0] |> float
                Length(Length.Cm(heightValue * 1.0<Cm>))
            | hm when hm.Contains("m") ->
                let heightValue = hm.Split("m").[0] |> float
                Length(Length.Meters(heightValue * 1.0<M>))
            | hm when hm.Contains("ft") ->
                let heightValue = hm.Split("ft").[0] |> float
                Length(Length.Feet(heightValue * 1.0<Ft>))
            | hm when hm.Contains("inch") ->
                let heightValue = hm.Split("inch").[0] |> float
                Length(Length.Inch(heightValue * 1.0<Inch>))
            | _ -> failwith "Check your UOM for length!"
        | BiometricType.Score _, Other s ->
            match Double.TryParse(s) with
            | true, v -> Score(v)
            | false, _ -> failwith "Check the validity of the score value..."
        | BiometricType.Other _, Other _ -> bm