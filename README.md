# Simple Store Simulator (F#)

Console app: browse products, manage a cart, view the total.

```
dotnet run --project src/Store
dotnet test                                   # everything
dotnet test --filter "Category=Unit"          # or Integration / E2E
```

## What is already here (M7)

- `src/Store/Program.fs`: menu loop (`run`), menu parsing, and `Actions`, the functions the
  menu calls. Browsing is connected; cart and checkout actions are still placeholders.
- `src/Store/Product.fs`: the immutable `Product` record.
- `src/Store/Catalog.fs`: a hardcoded, read-only catalog. `Catalog.tryFind` matches names
  without regard to case or surrounding spaces.
- `src/Store/UI.fs`: formats the catalog for the browse menu.
- `tests/Store.Tests`: tests of the menu loop and the E2E helper `runApp`.
- CI: `.github/workflows/ci.yml` runs Unit, Integration and E2E tests on every pull request.

## Adding your feature

1. Create your module file in `src/Store/` and add ONE line for it in `Store.fsproj`, above `Program.fs`.
2. Create your test file in `tests/Store.Tests/` and add ONE line in `Store.Tests.fsproj`.
3. Tag every test: `[<Fact; Trait("Category", "Unit")>]` (or `"Integration"`, `"E2E"`).
4. Ask M7 to connect your function to the matching entry of `Actions` in `Program.fs`
   (or do it yourself in a tiny PR, since it is one line).

## TDD workflow

1. `git checkout main && git pull`, then `git checkout -b feature/<name>`
2. Write your tests first and commit them ("test: ..."). They fail (red).
3. Write the code until they pass (green) and commit ("feat: ...").
4. Run `dotnet test` (everything), push, and open a draft PR early so CI runs on every push.
5. When green, mark ready, get 1 review, merge, delete the branch.

## When do tests run?

| Moment                    | What runs                                  |
| ------------------------- | ------------------------------------------ |
| Locally while coding      | your tests, then everything before pushing |
| Every push to a PR branch | CI: all Unit, then Integration, then E2E   |
| After merge into `main` | CI again                                   |
