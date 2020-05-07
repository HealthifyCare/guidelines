module Types

open Microsoft.VisualBasic.FileIO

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
    | Adult
    | Minor
    
type Sex =
    | Male
    | Female
    | Other of string
    
type Weight =
    | Kg of float<kg>
    | Lbs of float<lb>
    | G of float<g>
    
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
    | BMI of float
    | Other of string * float

type BiometricType =
    | Age
    | Sex
    | Weight
    | Height
    | WaistCircumference
    | Score
    | Other of string
    
type BiometricMeasure =
    | Duration of Duration
    | Sex of Sex
    | Weight of Weight
    | Length of Length
    | Count of Count
    | Other of string
    


    





