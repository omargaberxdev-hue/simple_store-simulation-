module Store.Tests.CartOpsTests

open Xunit
open Store

let private addOk name cart =
    match CartOps.add name cart with
    | Ok newCart -> newCart
    | Error msg -> failwith msg

let private removeOk name cart =
    match CartOps.remove name cart with
    | Ok newCart -> newCart
    | Error msg -> failwith msg

[<Fact; Trait("Category", "Unit")>]
let ``add appends the canonical product name`` () =
    let cart = addOk "  pEn  " []
    Assert.Equal<string list>([ "Pen" ], cart)

[<Fact; Trait("Category", "Unit")>]
let ``add preserves insertion order`` () =
    let cart =
        []
        |> addOk "Pen"
        |> addOk "Ruler"
        |> addOk "notebook"

    Assert.Equal<string list>([ "Pen"; "Ruler"; "Notebook" ], cart)

[<Fact; Trait("Category", "Unit")>]
let ``adding the same product twice stores two entries and doubles its cost`` () =
    let cart =
        []
        |> addOk "Pen"
        |> addOk "Pen"

    Assert.Equal<string list>([ "Pen"; "Pen" ], cart)
    Assert.Equal(3.00M, CartOps.total cart)

[<Theory; Trait("Category", "Unit")>]
[<InlineData("")>]
[<InlineData("   ")>]
[<InlineData("unknown product")>]
let ``add rejects blank or unknown names`` (name: string) =
    match CartOps.add name [ "Pen" ] with
    | Ok _ -> failwith "expected an error"
    | Error _ -> ()

[<Fact; Trait("Category", "Unit")>]
let ``add rejects a null name`` () =
    match CartOps.add null [] with
    | Ok _ -> failwith "expected an error"
    | Error _ -> ()

[<Fact; Trait("Category", "Unit")>]
let ``remove deletes one occurrence and keeps the rest`` () =
    let cart =
        [ "Pen"; "Pen"; "Ruler" ]
        |> removeOk "pen"

    Assert.Equal<string list>([ "Pen"; "Ruler" ], cart)

[<Fact; Trait("Category", "Unit")>]
let ``remove rejects a product that is not in the cart`` () =
    match CartOps.remove "Pen" [ "Ruler" ] with
    | Ok _ -> failwith "expected an error"
    | Error msg -> Assert.Contains("not in your cart", msg)

[<Fact; Trait("Category", "Unit")>]
let ``remove rejects an unknown product`` () =
    match CartOps.remove "unknown product" [] with
    | Ok _ -> failwith "expected an error"
    | Error msg -> Assert.Contains("Product not found", msg)

[<Fact; Trait("Category", "Unit")>]
let ``removeMany deletes every entry of the selected product types`` () =
    let cart = CartOps.removeMany [ "Pen"; "Ruler" ] [ "Pen"; "Notebook"; "Pen"; "Ruler"; "Eraser" ]
    Assert.Equal<string list>([ "Notebook"; "Eraser" ], cart)

[<Fact; Trait("Category", "Unit")>]
let ``removeMany with no names leaves the cart unchanged`` () =
    let cart = [ "Pen"; "Pen" ]
    Assert.Equal<string list>(cart, CartOps.removeMany [] cart)

[<Fact; Trait("Category", "Unit")>]
let ``removeMany ignores names that are not in the cart`` () =
    let cart = [ "Pen" ]
    Assert.Equal<string list>(cart, CartOps.removeMany [ "Pencil" ] cart)

[<Fact; Trait("Category", "Unit")>]
let ``removeQuantity removes only the requested number of units`` () =
    match CartOps.removeQuantity "Pen" 3 [ "Pen"; "Pen"; "Pen"; "Pen"; "Pen" ] with
    | Ok cart -> Assert.Equal<string list>([ "Pen"; "Pen" ], cart)
    | Error msg -> failwith msg

[<Fact; Trait("Category", "Unit")>]
let ``removeQuantity removes every unit when qty meets or exceeds the count`` () =
    match CartOps.removeQuantity "Pen" 10 [ "Pen"; "Ruler"; "Pen"; "Pen" ] with
    | Ok cart -> Assert.Equal<string list>([ "Ruler" ], cart)
    | Error msg -> failwith msg

[<Fact; Trait("Category", "Unit")>]
let ``removeQuantity keeps other products and their order`` () =
    match CartOps.removeQuantity "Pen" 1 [ "Ruler"; "Pen"; "Notebook"; "Pen" ] with
    | Ok cart -> Assert.Equal<string list>([ "Ruler"; "Pen"; "Notebook" ], cart)
    | Error msg -> failwith msg

[<Theory; Trait("Category", "Unit")>]
[<InlineData(0)>]
[<InlineData(-2)>]
let ``removeQuantity rejects a non-positive quantity`` (qty: int) =
    match CartOps.removeQuantity "Pen" qty [ "Pen" ] with
    | Ok _ -> failwith "expected an error"
    | Error _ -> ()

[<Fact; Trait("Category", "Unit")>]
let ``removeQuantity rejects a product that is not in the cart`` () =
    match CartOps.removeQuantity "Pen" 1 [ "Ruler" ] with
    | Ok _ -> failwith "expected an error"
    | Error msg -> Assert.Contains("not in your cart", msg)

[<Fact; Trait("Category", "Unit")>]
let ``removeQuantity rejects an unknown product`` () =
    match CartOps.removeQuantity "unknown product" 1 [] with
    | Ok _ -> failwith "expected an error"
    | Error msg -> Assert.Contains("Product not found", msg)

[<Fact; Trait("Category", "Unit")>]
let ``total is zero for an empty cart and sums every entry`` () =
    Assert.Equal(0M, CartOps.total [])
    Assert.Equal(7.50M, CartOps.total [ "Pen"; "Pen"; "Ruler"; "Notebook" ])

[<Fact; Trait("Category", "Unit")>]
let ``cartText explains an empty cart`` () =
    Assert.Equal("Your cart is empty.", CartOps.cartText [])

[<Fact; Trait("Category", "Unit")>]
let ``cartText shows every product and its quantity`` () =
    let text = CartOps.cartText [ "Pen"; "Pen"; "Ruler" ]
    Assert.Contains("Pen x2", text)
    Assert.Contains("Ruler x1", text)
    Assert.Contains("$3.00", text)
    Assert.Contains("$1.25", text)

[<Fact; Trait("Category", "Unit")>]
let ``checkoutText includes an itemized total`` () =
    let text = CartOps.checkoutText [ "Pen"; "Pen" ]
    Assert.Contains("Receipt:", text)
    Assert.Contains("Pen x2", text)
    Assert.Contains("Total: $3.00", text)
