module Units
open System

[<Measure>] type day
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
[<Measure>] type l
[<Measure>] type dl
[<Measure>] type mmol

type Duration =
    | Years of (float<year>)
    | Months of float<month>
    | Weeks of float<week>   
    | Days of float<day>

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