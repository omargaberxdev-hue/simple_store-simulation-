namespace Store

open System
open System.Globalization

module UI =
    let showProducts (products: Product list) : string =
        match products with
        | [] -> "No products available."
        | _ ->
            products
            |> List.map (fun product ->
                let price = product.Price.ToString("F2", CultureInfo.InvariantCulture)
                $"{product.Name} - {price}{Environment.NewLine}  {product.Description}")
            |> String.concat Environment.NewLine
