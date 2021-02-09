namespace Guidelines

open System.Collections.Generic

[<AutoOpen>]
module Utils =
    
    open System
    open System.Text
    open ShapeDataHelper
    
    type OS =
        | OSX            
        | Windows
        | Linux
        
    let getOS = 
        match int Environment.OSVersion.Platform with
        | 4 | 128 -> Linux
        | 6       -> OSX
        | _       -> Windows
        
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

    let getDateTimeNow =
        DateTime.Now    

    let toTitleCase = Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase
    
    let isICD10_CM input =
        RegularExpressions.Regex.Match(trim input, ICD10_CM_PATTERN).Success
        
    let isICD10_PCS input =
        RegularExpressions.Regex.Match(trim input, ICD10_PCS_PATTERN).Success
        
    type MapComparator() =
        interface IEqualityComparer<Map<string, Object>> with
            member this.Equals (x, y) =
                x = y
                
            member this.GetHashCode x =
                raise (NotImplementedException())
