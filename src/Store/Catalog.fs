namespace Store

open System

module Catalog =
    let products: Product list =
        [ { Name = "Pen"
            Price = 1.50M
            Description = "A reliable ballpoint pen for everyday writing." }
          { Name = "Notebook"
            Price = 3.25M
            Description = "A ruled notebook for notes and lists." }
          { Name = "Pencil"
            Price = 0.75M
            Description = "A graphite pencil for writing and sketching." }
          { Name = "Eraser"
            Price = 0.50M
            Description = "A soft eraser for cleanly removing pencil marks." }
          { Name = "Ruler"
            Price = 1.25M
            Description = "A straight ruler for measuring and drawing." } ]

    let tryFind (name: string) : Product option =
        if String.IsNullOrWhiteSpace name then
            None
        else
            let normalizedName = name.Trim()

            products
            |> List.tryFind (fun product ->
                String.Equals(product.Name, normalizedName, StringComparison.OrdinalIgnoreCase))
