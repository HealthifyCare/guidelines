namespace Guidelines
[<AutoOpen>]
module Utils =
    open System

    let splitListAtElement splitElement xs =
        let rec hfun xs acc =
            match xs with
            | [] -> acc |> List.rev
            | xs' ->
                match xs |> List.tryFindIndex (fun x -> x = splitElement) with
                | None -> (xs::acc) |> List.rev
                | Some i -> 
                    let before = xs.[0..i-1]
                    let rest = xs.[i+1..]
                    hfun rest (before::acc)
        hfun xs []

    type MaybeBuilder() =

        member this.Bind(x, f) = 
            match x with
            | None -> None
            | Some a -> f a

        member this.Return(x) = 
            Some x
       
    let maybe = MaybeBuilder()

    let trimlow (s: string) = s.Trim().ToLower()

    let trim (s: string) = s.Trim()

    type System.String with
        member this.WithDroppedExtremes = this.[1..this.Length-2]
        member this.WithoutSquareBrackets = 
            match this.Trim() with
            | x when x.StartsWith("[") && x.EndsWith("]") -> x.WithDroppedExtremes
            | x -> x

    

