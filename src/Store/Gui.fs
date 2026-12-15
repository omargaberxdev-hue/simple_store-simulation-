namespace Store

open System.Globalization
open Avalonia
open Avalonia.Controls
open Avalonia.Controls.ApplicationLifetimes
open Avalonia.Media
open Avalonia.Themes.Fluent

/// Simple cross-platform (Avalonia) window on top of Catalog + CartOps.
/// No store logic lives here: every cart change goes through CartOps.add / CartOps.remove.
module Gui =

    let private money (amount: decimal) =
        "$" + amount.ToString("F2", CultureInfo.InvariantCulture)

    /// One row of the cart list ("Pen x2 - $3.00"). ListBox shows ToString().
    type private CartLine =
        { Name: string
          Qty: int
          Price: decimal }
        override this.ToString() =
            $"{this.Name} x{this.Qty} - {money (decimal this.Qty * this.Price)}"

    let private buildWindow () : Window =
        let cart = ref ([]: string list) // same representation as the console version

        // ---- controls ----
        let productList = ListBox()
        let description = TextBlock(Text = "Select a product to see its description.", TextWrapping = TextWrapping.Wrap)
        let addBtn = Button(Content = "Add to cart")
        let cartList = ListBox()
        let totalLabel = TextBlock(Text = "Total: $0.00", FontWeight = FontWeight.Bold)
        let removeBtn = Button(Content = "Remove selected")
        let checkoutBtn = Button(Content = "Checkout")
        let status = TextBlock(Text = "", TextWrapping = TextWrapping.Wrap)

        productList.ItemsSource <-
            Catalog.products |> List.map (fun p -> $"{p.Name} - {money p.Price}")

        // ---- layout: 2 columns x 5 rows ----
        let grid =
            Grid(
                ColumnDefinitions = ColumnDefinitions("*,*"),
                RowDefinitions = RowDefinitions("Auto,*,Auto,Auto,Auto"),
                Margin = Thickness(10.0)
            )

        let place (c: Control) col row =
            c.Margin <- Thickness(4.0)
            Grid.SetColumn(c, col)
            Grid.SetRow(c, row)
            grid.Children.Add c

        let buttons = StackPanel(Orientation = Layout.Orientation.Horizontal, Spacing = 8.0)
        buttons.Children.Add removeBtn
        buttons.Children.Add checkoutBtn

        place (TextBlock(Text = "Products", FontWeight = FontWeight.Bold)) 0 0
        place (TextBlock(Text = "Your cart", FontWeight = FontWeight.Bold)) 1 0
        place productList 0 1
        place cartList 1 1
        place description 0 2
        place totalLabel 1 2
        place addBtn 0 3
        place buttons 1 3
        place status 0 4
        Grid.SetColumnSpan(status, 2)

        // ---- behaviour ----
        let refresh () =
            cartList.ItemsSource <-
                cart.Value
                |> List.countBy id
                |> List.map (fun (name, qty) ->
                    let price =
                        match Catalog.tryFind name with
                        | Some p -> p.Price
                        | None -> 0M

                    { Name = name; Qty = qty; Price = price })

            totalLabel.Text <- "Total: " + money (CartOps.total cart.Value)

        let apply (result: Result<string list, string>) (okText: string) =
            match result with
            | Ok newCart ->
                cart.Value <- newCart
                status.Text <- okText
                refresh ()
            | Error msg -> status.Text <- msg

        productList.SelectionChanged.Add(fun _ ->
            if productList.SelectedIndex >= 0 then
                description.Text <- Catalog.products.[productList.SelectedIndex].Description)

        addBtn.Click.Add(fun _ ->
            if productList.SelectedIndex < 0 then
                status.Text <- "Select a product first."
            else
                let p = Catalog.products.[productList.SelectedIndex]
                apply (CartOps.add p.Name cart.Value) $"Added {p.Name}.")

        removeBtn.Click.Add(fun _ ->
            match cartList.SelectedItem with
            | :? CartLine as line -> apply (CartOps.remove line.Name cart.Value) $"Removed one {line.Name}."
            | _ -> status.Text <- "Select a cart item first.")

        // Checkout: show the receipt in the status area, then empty the cart.
        checkoutBtn.Click.Add(fun _ ->
            status.Text <- CartOps.checkoutText cart.Value

            if not (List.isEmpty cart.Value) then
                cart.Value <- []
                refresh ())

        Window(Title = "Store Simulator", Width = 720.0, Height = 460.0, Content = grid)

    type private App() =
        inherit Application()

        override this.Initialize() = this.Styles.Add(FluentTheme())

        override this.OnFrameworkInitializationCompleted() =
            match this.ApplicationLifetime with
            | :? IClassicDesktopStyleApplicationLifetime as desktop -> desktop.MainWindow <- buildWindow ()
            | _ -> ()

            base.OnFrameworkInitializationCompleted()

    let run (args: string[]) : unit =
        AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args)
        |> ignore