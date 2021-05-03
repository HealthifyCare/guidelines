namespace Guidelines
module Tokenizer =
    open System

    type Token =
        | SimpleToken of string
        | ComposedToken of Token list
        | Empty

    let rec extractMatching (x: string) (left: char) (right: char) =    
        let rec hfun cpos matches =
            if cpos = x.Length then failwith ("EOS - matching failed: " + x)
            match x.[cpos] with
            | c when c = left -> hfun (cpos + 1) (matches + 1)
            | c when c = right && matches = 1 -> cpos
            | c when c = right -> hfun (cpos + 1) (matches - 1)
            | _ -> hfun (cpos + 1) matches
        let endIndex = hfun 0 0
        {|Token = x.[..endIndex] |> trim; Rest = x.[endIndex + 1..] |> trim|}

    let extract (s: string)(endStr: string) =
        let endIndex = s.IndexOf(endStr)
        let token = s.[..endIndex]
        let rest = s.[endIndex + 1 ..]
        {|Token = token |> trim; Rest = rest |> trim|}
        
    let extractSegment (s: string) (startStr: string) (endStr: string) =
        let endIndex = s.IndexOf(endStr)
        let startIndex = s.IndexOf(startStr)
        s.[startIndex..endIndex].Trim()
        
    let extractToNextToken (s: String) =
        let validPredefined = ["NOT"; " AND "; " OR "; "~"]
        let nextTokensIndex = 
            validPredefined
            |> List.map s.IndexOf
            |> List.filter (fun i -> i > 0)        
        match nextTokensIndex with
        | [] -> {|Token = s; Rest = "" |}
        | xs ->
            let i = xs |> List.min
            {| Token = s.[..i-1] |> trim; Rest = s.[i..] |> trim |}

    let rec tokenize (s: string) =
        match s |> trim with
        | "" -> [Empty]
        | x when x.StartsWith("NOT") -> (SimpleToken "NOT")::(tokenize x.[3..])
        | x when x.StartsWith("[") ->
            let extracted = extractMatching x '[' ']'
            (SimpleToken extracted.Token)::(tokenize extracted.Rest)
        | x when x.StartsWith("{") ->
            let extracted = extractMatching x '{' '}'
            ComposedToken (tokenize extracted.Token.WithDroppedExtremes)::(tokenize extracted.Rest)
        | x when x.StartsWith("(") ->
            let extracted = extractMatching x '(' ')'
            ComposedToken (tokenize extracted.Token.WithDroppedExtremes)::(tokenize extracted.Rest)
        | x when x.StartsWith("AND ") -> (SimpleToken "AND")::(tokenize x.[3..])
        | x when x.StartsWith("|MS|") -> (SimpleToken "|MS|")::(tokenize x.[4..])
        | x when x.StartsWith("|SS|") -> (SimpleToken "|SS|")::(tokenize x.[4..])
        | x when x.StartsWith("~") -> (SimpleToken "~")::(tokenize x.[1..])
        | x when x.StartsWith("OR ") -> (SimpleToken "OR")::(tokenize x.[2..])
        | x when x.StartsWith("OR\n") -> (SimpleToken "OR")::(tokenize x.[2..])
        | x when x.StartsWith("OR \n") -> (SimpleToken "OR")::(tokenize x.[2..])
        | x ->
            let simpleTextNextToken = extractToNextToken x
            (SimpleToken simpleTextNextToken.Token)::(tokenize simpleTextNextToken.Rest)

