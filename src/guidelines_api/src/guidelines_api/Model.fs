module Model
open System

open Guidelines
//open Guidelines
//open RandomEntityGenerator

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
        //generateRandomValidDate() 
        //let rndDate = generateRandomValidDate()
        //let 

        0
        // {
        //     Id = Guid.NewGuid() |> string
        //     DateBirth: 
        // }