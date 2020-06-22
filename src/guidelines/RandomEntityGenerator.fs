namespace Guidelines
[<AutoOpen>]
module RandomEntityGenerator =

    open System

    let generateRandomValidDate () =
        let iniTick = DateTime(1940, 1, 1).Ticks |> float
        let nowTick = DateTime.Now.Ticks |> float
        let rnd = Random()
        (rnd.NextDouble() * (nowTick - iniTick)) + iniTick |> int64 |> DateTime