namespace Logger

open System
open System.Collections
open FSharpPlus

module Logger =
    
    type LogLevel =
    | Error
    | Debug
    
    type Logger(loggerContext) =
        
        // member val private logLevel: LogLevel = LogLevel.Debug
        member val private logLevel: LogLevel = LogLevel.Error
        
        member val private loggerContext = loggerContext with get, set
        
        member val private consoleColor = ConsoleColor.Magenta with get, set
       
        member private this.lockObj = obj()
        
        member private this.printContext =
                Console.ForegroundColor <- ConsoleColor.Magenta
                printf "\n\n %s." this.loggerContext
                Console.ResetColor()
                
        member private this.printMethod message =
                Console.ForegroundColor <- ConsoleColor.Yellow
                printf "%s: " message
                Console.ResetColor()
                
        member private this.printMessage message =
                Console.ForegroundColor <- ConsoleColor.Green
                printf "%s " message
                Console.ResetColor()                
                
        member private this.printParam (param:Object) =
                Console.ForegroundColor <- this.consoleColor
                
                match param with
                | :? string -> printfn "%A" param
                | :? IEnumerable as seq ->
                        for sequenceElement in seq do
                                this.printParam sequenceElement
                                
                | _ -> printfn "%A" param
                Console.ResetColor()
            
        member private this.writeContent method parameters message = 
                lock this.lockObj (fun _ ->
                    this.printContext
                    this.printMethod  method
                    match message with
                    | Some m ->
                            this.printMessage m
                            match parameters with
                            | Some parameterList -> 
                                parameterList |> List.iter this.printParam
                            | None -> ()
                    | None ->
                            match parameters with
                            | Some parameterList -> 
                                parameterList |> List.iter this.printParam
                            | None -> ()
                )
                
        member this.debug(method, ?parameters, ?message) =
                this.consoleColor <- ConsoleColor.Blue
                match this.logLevel with
                | Debug -> this.writeContent method parameters message
                | _ -> ()
                
        member this.error(method, ?parameters, ?message) = 
                this.consoleColor <- ConsoleColor.Red;
                match this.logLevel with
                | Error | Debug -> this.writeContent method parameters message
                | _ -> ()
                
        member this.info(method, ?parameters, ?message) = 
                this.consoleColor <- ConsoleColor.Green;
                match this.logLevel with
                | Debug -> this.writeContent method parameters message
                | _ -> ()