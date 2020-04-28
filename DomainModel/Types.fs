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

type Age =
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
    
type Height =
    | Cm of float<cm>
    | Meters of float<m>
    | Feet of float<ft>
    | Inch of float<inch>
    
type WaistCircumference =
    WaistCircumference of float<cm>
    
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

type Biometrics =
    | Age of Age
    | Sex of Sex
    | Weight of Weight
    | Height of Height
    | WaistCircumference of WaistCircumference
    | Score of Score
    | Other of string * float
    | BiometricType of string
    | BiometricValue of string
    
type Patient = {
    Biometrics: Biometrics list
    MedicalCondition: MedicalCondition list
}




