// OWNER: M7. Unit tests of the menu loop, using fake actions (no other module needed).
module Store.Tests.ProgramTests

open System.IO
open Xunit
open Store.Program

let private fake : Actions =
    { ListProducts = fun () -> "PRODUCT-LIST"
      AddToCart = fun name cart -> if name = "bad" then Error "no such product" else Ok(cart @ [ name ])
      RemoveFromCart =
        fun name cart ->
            match List.tryFindIndex ((=) name) cart with
            | Some i -> Ok(List.removeAt i cart)
            | None -> Error "not in cart"
      CartText = fun cart -> "CART:" + String.concat "," cart
      TotalText = fun cart -> $"ITEMS:{List.length cart}" }

let private runWith (input: string) : string =
    use writer = new StringWriter()
    run fake (new StringReader(input)) writer
    writer.ToString()

[<Fact; Trait("Category", "Unit")>]
let ``menu numbers map to choices``() =
    Assert.Equal(Browse, parseChoice "1")
    Assert.Equal(AddItem, parseChoice "2")
    Assert.Equal(ViewItems, parseChoice "3")
    Assert.Equal(RemoveItem, parseChoice "4")
    Assert.Equal(Total, parseChoice "5")
    Assert.Equal(Quit, parseChoice "6")

[<Fact; Trait("Category", "Unit")>]
let ``input is trimmed``() =
    Assert.Equal(Quit, parseChoice "  6 ")

[<Fact; Trait("Category", "Unit")>]
let ``invalid or null input is Invalid and never throws``() =
    Assert.Equal(Invalid, parseChoice "abc")
    Assert.Equal(Invalid, parseChoice "")
    Assert.Equal(Invalid, parseChoice "7")
    Assert.Equal(Invalid, parseChoice null)

[<Fact; Trait("Category", "Unit")>]
let ``exit option says goodbye``() =
    Assert.Contains("Goodbye.", runWith "6\n")

[<Fact; Trait("Category", "Unit")>]
let ``invalid choice shows an error and the loop continues``() =
    let output = runWith "abc\n6\n"
    Assert.Contains("Invalid choice", output)
    Assert.Contains("Goodbye.", output)

[<Fact; Trait("Category", "Unit")>]
let ``browse prints the product list``() =
    Assert.Contains("PRODUCT-LIST", runWith "1\n6\n")

[<Fact; Trait("Category", "Unit")>]
let ``the cart is carried between menu actions``() =
    let output = runWith "2\nPen\n2\nRuler\n3\n6\n"
    Assert.Contains("CART:Pen,Ruler", output)

[<Fact; Trait("Category", "Unit")>]
let ``a failed add shows the message and keeps the cart``() =
    let output = runWith "2\nPen\n2\nbad\n3\n6\n"
    Assert.Contains("no such product", output)
    Assert.Contains("CART:Pen", output)

[<Fact; Trait("Category", "Unit")>]
let ``remove updates the cart and a failed remove shows its message``() =
    let output = runWith "2\nPen\n4\nPen\n4\nPen\n3\n6\n"
    Assert.Contains("Removed from cart.", output)
    Assert.Contains("not in cart", output)
    Assert.Matches(@"CART:\r?\n", output)

[<Fact; Trait("Category", "Unit")>]
let ``checkout uses the current cart and returns to the menu``() =
    let output = runWith "2\nPen\n2\nPen\n5\n6\n"
    Assert.Contains("ITEMS:2", output)
    Assert.Contains("Goodbye.", output)

[<Fact; Trait("Category", "Unit")>]
let ``input ending without exit does not throw or hang``() =
    runWith "" |> ignore
    runWith "2\n" |> ignore
