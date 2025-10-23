// For more information see https://aka.ms/fsharp-console-apps
open System

type PersonModel = {
    Name: string List 
}

type Msg = 
    | Add of string
    | Remove of string
    | Clear
    | Quit

let update (msg: Msg) (model: PersonModel) = 
    match msg with
    | Add str when str.Trim() <> "" -> { model with Name = model.Name @ [str]}
    | Remove str -> { model with Name = model.Name |> List.filter ((<>) str) }
    | Clear -> { model with Name = [] }
    | Quit -> model

let view (model: PersonModel) =
    printfn "Current list %s" 
    match model.Name with
    | [] -> printfn "empty"
    | xs -> xs |> List.iteri (fun i x -> printfn $"  {i+1}. {x}")
    printfn "\nCommands:"
    printfn "  [a]dd <text>"
    printfn "  [r]emove <text>"
    printfn "  [c]lear"
    printfn "  [q]uit"

let rec loop model =
    view model
    printf "\n> "
    let input = Console.ReadLine()

    let msg =
        match input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries) with
        | [| "a"; text: string |] -> Add text
        | [| "r"; text: string |] -> Remove text
        | [| "c" |]       -> Clear
        | [| "q" |]       -> Quit
        | _ ->
            printfn "Unknown command. Try 'a something', 'r something', 'c', or 'q'."
            loop model
            |> ignore
            Quit

    if msg <> Quit then
        let newModel = update msg model
        loop newModel


[<EntryPoint>]
let main args =
    let initialModel = { Name = [] }
    loop initialModel
    0
