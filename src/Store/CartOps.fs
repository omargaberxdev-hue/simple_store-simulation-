namespace Store

open System.Globalization

module CartOps =

    let private money (amount: decimal) =
        "$" + amount.ToString("F2", CultureInfo.InvariantCulture)

    let private priceOf (name: string) : decimal =
        match Catalog.tryFind name with
        | Some product -> product.Price
        | None -> 0M

    /// Removes only the first occurrence, so "Pen x2" becomes "Pen x1".
    let private removeFirst (item: string) (items: string list) : string list =
        let rec go acc rest =
            match rest with
            | [] -> List.rev acc
            | h :: t when h = item -> List.rev acc @ t
            | h :: t -> go (h :: acc) t

        go [] items

    /// Adds a catalog product to the cart. Stores the catalog's exact name,
    /// so "pen" and " PEN " both become "Pen". Duplicates mean quantity.
    let add (name: string) (cart: string list) : Result<string list, string> =
        let name = if isNull name then "" else name.Trim()

        if name = "" then
            Error "Product name cannot be empty."
        else
            match Catalog.tryFind name with
            | Some product -> Ok(cart @ [ product.Name ])
            | None -> Error $"Product not found: {name}"

    /// Removes one unit of a product from the cart.
    let remove (name: string) (cart: string list) : Result<string list, string> =
        let name = if isNull name then "" else name.Trim()

        if name = "" then
            Error "Product name cannot be empty."
        else
            match Catalog.tryFind name with
            | None -> Error $"Product not found: {name}"
            | Some product ->
                if List.contains product.Name cart then
                    Ok(removeFirst product.Name cart)
                else
                    Error $"{product.Name} is not in your cart."

    /// Removes every entry whose product name is in `names`. Used by the GUI
    /// to delete several product types at once. Unknown names are ignored.
    let removeMany (names: string list) (cart: string list) : string list =
        cart |> List.filter (fun item -> not (List.contains item names))

    /// Removes up to `qty` units of one product, keeping cart order. If `qty`
    /// is greater than or equal to the number of units in the cart, every unit
    /// is removed. Returns an error for blank/unknown names, a product that is
    /// not in the cart, or a non-positive quantity.
    let removeQuantity (name: string) (qty: int) (cart: string list) : Result<string list, string> =
        let name = if isNull name then "" else name.Trim()

        if name = "" then
            Error "Product name cannot be empty."
        elif qty <= 0 then
            Error "Quantity must be at least 1."
        else
            match Catalog.tryFind name with
            | None -> Error $"Product not found: {name}"
            | Some product ->
                let occurrences =
                    cart |> List.filter ((=) product.Name) |> List.length

                if occurrences = 0 then
                    Error $"{product.Name} is not in your cart."
                else
                    let toKeep = max 0 (occurrences - qty)

                    let rec go kept acc rest =
                        match rest with
                        | [] -> List.rev acc
                        | h :: t when h = product.Name && kept < toKeep ->
                            go (kept + 1) (h :: acc) t
                        | h :: t when h = product.Name -> go kept acc t
                        | h :: t -> go kept (h :: acc) t

                    Ok(go 0 [] cart)

    let total (cart: string list) : decimal = cart |> List.sumBy priceOf

    let private lines (cart: string list) : string list =
        cart
        |> List.countBy id
        |> List.map (fun (name, qty) -> $"  {name} x{qty} - {money (decimal qty * priceOf name)}")

    let cartText (cart: string list) : string =
        if List.isEmpty cart then
            "Your cart is empty."
        else
            String.concat "\n" ("Your cart:" :: lines cart)

    /// Checkout: itemized receipt plus the total.
    let checkoutText (cart: string list) : string =
        if List.isEmpty cart then
            "Your cart is empty. Nothing to check out."
        else
            String.concat "\n" (("Receipt:" :: lines cart) @ [ $"Total: {money (total cart)}" ])