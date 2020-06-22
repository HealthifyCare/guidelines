module Model
open System

open Guidelines
//open Guidelines
open RandomEntityGenerator

[<CLIMutable>]
type User = {
    Id: string
    DateBirth: DateTime
    Sex: string
    Weight: {| Value: float; UoM: string |}
    Height: {| Value: float; UoM: string |}
} with
    static member RandomUser() = 
        let rnd = Random()
        let iniTick = DateTime(1940, 1, 1).Ticks      
        let rndDate = generateRandomValidDate()
        let rndSex = if rnd.NextDouble() > 0.5 then "F" else "M"
        let rndWeight = rnd.Next(45, 120) |> float
        let rndHeight = rnd.Next(130, 210) |> float
        {
            Id = Guid.NewGuid() |> string
            DateBirth = rndDate
            Sex = rndSex
            Weight = {| Value = rndWeight; UoM = "kg"|}
            Height = {| Value = rndHeight; UoM = "cm" |}
        }