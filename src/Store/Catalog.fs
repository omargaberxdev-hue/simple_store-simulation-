namespace Store

open System

module Catalog =
    let private prefixes =
        [| "Notebook"; "Pen"; "Pencil"; "Eraser"; "Ruler"; "Marker"; "Folder"; "Stapler" |]

    /// 95 generated entries plus the 5 hand-written products below = 100 total.
    let private extraProducts: Product list =
        [ for i in 1 .. 95 ->
            let prefix = prefixes[i % prefixes.Length]
            { Name = $"{prefix} {i}"
              Price = 0.50M + decimal (i % 40) * 0.25M
              Description = $"A {prefix.ToLowerInvariant()} product, catalog number {i}." } ]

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
        @ extraProducts

    let tryFind (name: string) : Product option =
        if String.IsNullOrWhiteSpace name then
            None
        else
            let normalizedName = name.Trim()

            products
            |> List.tryFind (fun product ->
                String.Equals(product.Name, normalizedName, StringComparison.OrdinalIgnoreCase))
