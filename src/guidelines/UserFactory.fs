namespace Guidelines

module UserFactory =
    
    open System.Collections.Generic
    open Types
    open RoadmapGenerator

    type UserFactoryMessage = 
            | Die
            | NewUser of UserSeed
            | UpdateUser of UserSeed
            | DeleteUser of UserID
            | RetrieveRoadmapGenerator of string * (AsyncReplyChannel<RoadmapGenerator Option>)
        
    type UserFactory() =
        // to do - async stuff
        let userDict = Dictionary<string, RoadmapGenerator>()
        let factoryAgent = MailboxProcessor<UserFactoryMessage>.Start(fun inbox -> 
            let rec loop () = async {
                let! msg = inbox.Receive()
                match msg with
                | NewUser seed -> 
                    if userDict.ContainsKey seed.Id <> true
                    then
                        let rg = RoadmapGenerator(seed)
                        userDict.Add(seed.Id, rg)
                    return! loop ()
                | UpdateUser seed -> 
                    if userDict.ContainsKey seed.Id
                    then
                        let rg = RoadmapGenerator(seed)
                        userDict.[seed.Id] <- rg
                    return! loop ()
                | DeleteUser userId ->
                    let id = userId.Id
                    if userDict.ContainsKey id 
                    then userDict.Remove id |> ignore
                    return! loop ()
                |RetrieveRoadmapGenerator (id, channel) ->
                    if userDict.ContainsKey id
                    then channel.Reply(Some userDict.[id])
                    else channel.Reply(None)
                    return! loop ()
                | Die -> return ()
                return! loop ()
            }
            loop ()
        )
        
        member this.NewUser (seed: UserSeed) = factoryAgent.Post (NewUser seed)
        
        member this.UpdateUser (seed: UserSeed) = factoryAgent.Post (UpdateUser seed)
        // member this.UpdateSeed (seed: UserSeed) = agent.Post (UpdateSeed seed)
        
        member this.DeleteUser (id: UserID) = factoryAgent.Post (DeleteUser id)
        
        member this.RetrieveRoadmapGenerator id =
            factoryAgent.PostAndReply (fun channel -> RetrieveRoadmapGenerator(id, channel))
            
        member this.RetrieveUserState id = 
            let agent = this.RetrieveRoadmapGenerator id
            match agent with
            | Some agent -> agent.RetrieveUserState() |> Some
            | None -> None
            
        member this.Push id msg =
            let agent = this.RetrieveRoadmapGenerator id
            match agent with
            | None -> ()
            | Some agent -> agent.Push msg
            
        member this.NextSimpleQuestion id = 
            let agent = this.RetrieveRoadmapGenerator id
            match agent with
            | None -> None
            | Some agent -> agent.NextSimpleQuestion()
            
        member this.NextQuestion id = 
            let agent = this.RetrieveRoadmapGenerator id
            match agent with
            | None -> None
            | Some agent -> agent.NextQuestion()
            
        member this.RetrieveRoadmap id = 
            let agent = this.RetrieveRoadmapGenerator id
            match agent with
            | None -> None
            | Some agent -> Some (agent.RetrieveRoadmap())
            
        member this.Kill() = factoryAgent.Post Die
        
        member this.RetrieveAllUsers =
            // printfn "%A" (userDict |> Seq.map(fun (KeyValue(k, v)) -> v.RetrieveUserState()))
            userDict
