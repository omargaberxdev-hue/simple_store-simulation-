// OWNER: M7. Runs the real app through stdin/stdout.
module Store.Tests.E2ETests

open Xunit
open Store.Tests.E2EHelper
open Store

[<Fact; Trait("Category", "E2E")>]
let ``app shows the menu and exits on option 6``() =
    let output = runApp "6\n"
    Assert.Contains("1. Browse products", output)
    Assert.Contains("Goodbye.", output)

[<Fact; Trait("Category", "E2E")>]
let ``browse option lists all catalog products``() =
    let output = runApp "1\n6\n"

    for product in Catalog.products do
        Assert.Contains(product.Name, output)

[<Fact; Trait("Category", "E2E")>]
let ``invalid menu input does not crash the app``() =
    let output = runApp "abc\n6\n"
    Assert.Contains("Invalid choice", output)
    Assert.Contains("Goodbye.", output)

[<Fact; Trait("Category", "E2E")>]
let ``app exits cleanly when input ends``() =
    Assert.Contains("=== Store Simulator ===", runApp "")
