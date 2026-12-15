# Simple Store Simulator (F# Windows Forms)

A Windows Forms store simulator written in F#. Browse the product catalog, add
items to a cart by selection or by typing a name, remove product types, and see
the running total — all in a single scrolling window.

## Run

Requires Windows and the .NET 8 SDK.

```
dotnet run --project src/Store
```

## Test

```
dotnet test
```

## Project structure

- `src/Store/Product.fs` — immutable `Product` record (`Name`, `Price`, `Description`)
- `src/Store/Catalog.fs` — catalog stored as an F# `Product list`, with
  case-insensitive `tryFind`
- `src/Store/CartOps.fs` — pure cart operations; the cart is a `string list` of
  product names (duplicates represent quantity)
- `src/Store/MainForm.fs` — the Windows Forms UI
- `src/Store/Program.fs` — WinForms entry point
- `tests/Store.Tests/` — xUnit unit tests (`CatalogTests.fs`, `CartOpsTests.fs`)

## Features

- **Product list** — name, price, and description for every catalog product,
  stored in an F# collection (`Catalog.products`)
- **Browse products** — `ListView` with Name / Price / Description columns
- **Add to cart** — select a product and click **Add to Cart**, or type a name
  and click **Add by Name** (Enter also works); invalid names show a status
  message
- **View cart** — every addition is shown as its own line
- **Total cost** — updated after every change
- **Remove** — check one or more product types and click **Remove Selected** to
  delete all of their units at once; clicking with nothing checked shows a
  status message

## Cart semantics

- The cart is a `string list` of product names; repeated names mean quantity
- Adding an already-carted product adds another unit and increases the total
- `CartOps.removeMany` removes every entry of the selected product types
