module Store.Tests.CatalogTests

open System
open System.Collections.Generic
open Xunit
open Store

[<Fact; Trait("Category", "Unit")>]
let ``catalog contains products with complete fields and unique names`` () =
    Assert.NotEmpty(Catalog.products)

    let uniqueNames = HashSet<string>(StringComparer.OrdinalIgnoreCase)

    Assert.All(
        Catalog.products,
        fun product ->
            Assert.False(String.IsNullOrWhiteSpace product.Name)
            Assert.True(product.Price >= 0M)
            Assert.False(String.IsNullOrWhiteSpace product.Description)
            Assert.True(uniqueNames.Add(product.Name.Trim()), $"Duplicate product name: {product.Name}")
    )

[<Fact; Trait("Category", "Unit")>]
let ``tryFind ignores surrounding spaces and letter case`` () =
    let expected = Catalog.tryFind "Pen"

    Assert.True(expected.IsSome)
    Assert.Equal(expected, Catalog.tryFind "  pEn  ")

[<Theory; Trait("Category", "Unit")>]
[<InlineData("unknown product")>]
[<InlineData("")>]
let ``tryFind returns none for unknown or blank names`` (name: string) =
    Assert.Equal(None, Catalog.tryFind name)

[<Fact; Trait("Category", "Unit")>]
let ``tryFind returns none for a null name`` () =
    Assert.Equal(None, Catalog.tryFind null)
