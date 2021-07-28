namespace Guidelines

module RandomEntityGenerator =
    open System
    open Types

    let generateRandomValidBirthDate () =
        let iniTick = DateTime(1940, 1, 1).Ticks |> float
        let nowTick = DateTime.Now.Ticks |> float
        let rnd = Random()
        (rnd.NextDouble() * (nowTick - iniTick)) + iniTick |> int64 |> DateTime
        
    let generateRandomID () =
        let size = 28
        let rnd = Random()
        let chars = Array.concat([[|'a' .. 'z'|];[|'A' .. 'Z'|];[|'0' .. '9'|]])
        let sz = Array.length chars in
        String(Array.init size (fun _ -> chars.[rnd.Next sz]))

    let generateFutureScreeningDate () =
        let iniTick = DateTime.Now.Ticks |> float
        let futureTick = DateTime.Now.Add(TimeSpan.FromDays(365.0)).Ticks |> float
        let rnd = Random()
        (rnd.NextDouble() * (futureTick - iniTick)) + iniTick |> int64 |> DateTime
