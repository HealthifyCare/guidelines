

type MyInteger = int

let add x y = x + y

let useAdd x y = add x y

let result = useAdd 1.0 3.4

type SomeType = int option

let someType = Some 2
let noneType = None

let addOnSomeType a b =
    match a, b with
    | Some x, Some y -> x + y
    | Some x, None -> x
    | _, Some y -> y
    | _, _ -> 0
    
addOnSomeType (Some 10) None

addOnSomeType None None 
let r : MyInteger = 30