namespace Fixtures

open System
open Fli

(* 
TODO: This module is WIP. It was a try out to start and close emulators programatically, using Firestore CLI.
The emulator is required to run FirestoreIntegration tests.
*) 
module FirestoreSetup =
    let startEmulator() =
        cli {
            Shell BASH
            Command "firebase emulators:start"
        } |> Command.execute
        
    let stopEmulator() =
        cli {
            Shell BASH
            Command "npx kill-port 4000,8080,5001,9099"
        } |> Command.execute

    type FirestoreEmulatorFixture() =
        // Do the setup here
        do
            startEmulator() |> ignore
        interface IDisposable with
            member __.Dispose () =
                // Clean up resources here
                stopEmulator() |> ignore
                ()