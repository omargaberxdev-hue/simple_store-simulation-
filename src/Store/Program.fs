// OWNER: M7. The menu loop. It is the ONLY place that reads/prints to the console (NFR-2).
// It does not know how products, carts or totals work: it calls the `Actions` it is given.
module Store.Program

open System
open System.IO

type MenuChoice =
    | Browse
    | AddItem
    | ViewItems
    | RemoveItem
    | Total
    | Quit
    | Invalid

/// Pure: turns what the user typed into a menu choice. Never throws (NFR-4).
let parseChoice (input: string) : MenuChoice =
    match (if isNull input then "" else input).Trim() with
    | "1" -> Browse
    | "2" -> AddItem
    | "3" -> ViewItems
    | "4" -> RemoveItem
    | "5" -> Total
    | "6" -> Quit
    | _ -> Invalid

/// What the menu needs from the other modules. The cart is a list of product names (FR-7).
/// Functions that return a string give the text the loop should print.
type Actions =
    { ListProducts: unit -> string
      AddToCart: string -> string list -> Result<string list, string>
      RemoveFromCart: string -> string list -> Result<string list, string>
      CartText: string list -> string
      TotalText: string list -> string }

/// The menu loop. Input and output are passed in so it can be tested without a real console.
let run (actions: Actions) (input: TextReader) (output: TextWriter) : unit =
    let readLine () =
        match input.ReadLine() with
        | null -> None // input ended
        | line -> Some(line.Trim())

    let showMenu () =
        output.WriteLine()
        output.WriteLine "=== Store Simulator ==="
        output.WriteLine "1. Browse products"
        output.WriteLine "2. Add product to cart"
        output.WriteLine "3. View cart"
        output.WriteLine "4. Remove product from cart"
        output.WriteLine "5. Checkout (show total)"
        output.WriteLine "6. Exit"
        output.Write "Choose an option: "

    /// Asks for a product name, applies `op`, prints the outcome, returns the (new) cart.
    let askNameAndApply (op: string -> string list -> Result<string list, string>) (okText: string) (cart: string list) =
        output.Write "Product name: "
        match readLine () with
        | None -> None
        | Some name ->
            match op name cart with
            | Ok newCart ->
                output.WriteLine okText
                Some newCart
            | Error msg ->
                output.WriteLine msg
                Some cart

    let rec loop (cart: string list) : unit =
        showMenu ()
        match readLine () with
        | None -> ()
        | Some text ->
            match parseChoice text with
            | Browse ->
                output.WriteLine(actions.ListProducts())
                loop cart
            | AddItem -> askNameAndApply actions.AddToCart "Added to cart." cart |> Option.iter loop
            | ViewItems ->
                output.WriteLine(actions.CartText cart)
                loop cart
            | RemoveItem -> askNameAndApply actions.RemoveFromCart "Removed from cart." cart |> Option.iter loop
            | Total ->
                output.WriteLine(actions.TotalText cart)
                loop cart
            | Quit -> output.WriteLine "Goodbye."
            | Invalid ->
                output.WriteLine "Invalid choice. Enter a number from 1 to 6."
                loop cart

    loop []

/// Placeholders so the app runs before the other modules exist.
/// M7 replaces these with the real functions as each member's PR merges.
let defaultActions : Actions =
    { ListProducts = fun () -> "Browse is not implemented yet."
      AddToCart = fun _ _ -> Error "Add is not implemented yet."
      RemoveFromCart = fun _ _ -> Error "Remove is not implemented yet."
      CartText = fun _ -> "View cart is not implemented yet."
      TotalText = fun _ -> "Checkout is not implemented yet." }

[<EntryPoint>]
let main _ =
    run defaultActions Console.In Console.Out
    0
