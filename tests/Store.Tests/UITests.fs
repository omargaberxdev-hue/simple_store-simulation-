module Store.Tests.UITests

open System.Globalization
open Xunit
open Store

[<Fact; Trait("Category", "Unit")>]
let ``showProducts includes every product name price and description`` () =
    let output = UI.showProducts Catalog.products

    Assert.All(
        Catalog.products,
        fun product ->
            Assert.Contains(product.Name, output)
            Assert.Contains(product.Price.ToString("F2", CultureInfo.InvariantCulture), output)
            Assert.Contains(product.Description, output)
    )

[<Fact; Trait("Category", "Unit")>]
let ``showProducts explains when the catalog is empty`` () =
    Assert.Equal("No products available.", UI.showProducts [])
