namespace Guidelines
module Tokenizer =
    open System
    open Logger

    type Token =
        | SimpleToken of string
        | ComposedToken of Token list
        | Empty
        
    let logger = Logger.Logger("Tokenizer")

    let rec extractMatching (string: string) (left: char) (right: char) =
        logger.debug("extractMatching", [string, left, right], "string, left, right")
        let rec hfun cpos matches =
            if cpos = string.Length then
                logger.error("extractMatching", [string], "EOS - matching failed:")
                failwith ("EOS - matching failed: " + string)
            match string.[cpos] with
            | c when c = left -> hfun (cpos + 1) (matches + 1)
            | c when c = right && matches = 1 -> cpos
            | c when c = right -> hfun (cpos + 1) (matches - 1)
            | _ -> hfun (cpos + 1) matches
        let endIndex = hfun 0 0
        {|Token = string.[..endIndex] |> trim; Rest = string.[endIndex + 1..] |> trim|}

    let extract (string: string)(endStr: string) =
        logger.debug("extract", [string, endStr], "string, endStr")
        let endIndex = string.IndexOf(endStr)
        let token = string.[..endIndex]
        let rest = string.[endIndex + 1 ..]
        {|Token = token |> trim; Rest = rest |> trim|}
        
    let extractSegment (string: string) (startStr: string) (endStr: string) =
        logger.debug("extractSegment", [string, startStr, endStr], "string, startStr, endStr")
        let endIndex = string.IndexOf(endStr)
        let startIndex = string.IndexOf(startStr)
        string.[startIndex..endIndex].Trim()
        
    let extractToNextToken (string: String) =
        logger.debug("extractToNextToken", [string], "string")
        let validPredefined = ["NOT"; " AND "; " OR "; "~"]
        let nextTokensIndex = 
            validPredefined
            |> List.map string.IndexOf
            |> List.filter (fun i -> i > 0)        
        match nextTokensIndex with
        | [] -> {|Token = string; Rest = "" |}
        | xs ->
            let i = xs |> List.min
            {| Token = string.[..i-1] |> trim; Rest = string.[i..] |> trim |}

    let rec tokenize (string: string) =
        logger.debug("tokenize", [string], "string")
        match string |> trim with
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

