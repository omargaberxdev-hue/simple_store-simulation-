module Store.MainForm

open System
open System.Drawing
open System.Globalization
open System.Windows.Forms
open Store

type MainForm() as this =
    inherit Form()

    let mutable cart = []

    let container =
        new Panel(
            AutoScroll = true,
            Dock = DockStyle.Fill,
            Padding = Padding(12))

    let layout =
        new TableLayoutPanel(
            AutoSize = true,
            ColumnCount = 1,
            Dock = DockStyle.Top)

    let productList =
        new ListView(
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            HideSelection = false,
            Height = 190,
            Dock = DockStyle.Fill)

    let addButton = new Button(Text = "Add to Cart", Width = 120)

    let nameBox = new TextBox(Width = 180)

    let addByNameButton = new Button(Text = "Add by Name", Width = 110)

    let cartList =
        new ListBox(
            Height = 140,
            Dock = DockStyle.Fill)

    let removeChoices =
        new CheckedListBox(
            Height = 90,
            CheckOnClick = true,
            Dock = DockStyle.Fill)

    let removeButton = new Button(Text = "Remove Selected", Width = 140)

    let totalLabel =
        new Label(
            Text = "Total: $0.00",
            Font = new Font("Segoe UI", 12.0F, FontStyle.Bold))

    let statusLabel = new Label(Text = "", ForeColor = Color.DarkRed)

    let money (amount: decimal) =
        "$" + amount.ToString("F2", CultureInfo.InvariantCulture)

    let cartLine (name: string) =
        match Catalog.tryFind name with
        | Some product -> $"{product.Name} — {money product.Price}"
        | None -> name

    let refreshCart () =
        cartList.Items.Clear()
        cart |> List.iter (fun name -> cartList.Items.Add(cartLine name) |> ignore)

        let counts =
            cart
            |> List.countBy id
            |> List.map (fun (name, qty) -> $"{name} (x{qty})", name)

        removeChoices.Items.Clear()
        counts
        |> List.iter (fun (text, _) -> removeChoices.Items.Add(text) |> ignore)
        counts
        |> List.iteri (fun i _ -> removeChoices.SetItemChecked(i, false))

        totalLabel.Text <- $"Total: {money (CartOps.total cart)}"

    do
        this.Text <- "Store Simulator"
        this.StartPosition <- FormStartPosition.CenterScreen
        this.ClientSize <- Size(720, 660)
        this.MinimumSize <- Size(560, 480)

        productList.Columns.Add("Name", 120) |> ignore
        productList.Columns.Add("Price", 80) |> ignore
        productList.Columns.Add("Description", 380) |> ignore

        Catalog.products
        |> List.iter (fun product ->
            let item = new ListViewItem(product.Name)
            item.SubItems.Add(money product.Price) |> ignore
            item.SubItems.Add(product.Description) |> ignore
            productList.Items.Add(item) |> ignore)

        let groupProducts =
            new GroupBox(
                Text = "Available Products",
                Dock = DockStyle.Top,
                Height = 220,
                Padding = Padding(8))
        groupProducts.Controls.Add(productList) |> ignore

        let addPanel =
            new FlowLayoutPanel(
                AutoSize = true,
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = Padding(0, 8, 0, 8))
        addPanel.Controls.Add(new Label(Text = "Selected product:")) |> ignore
        addPanel.Controls.Add(addButton) |> ignore
        addPanel.Controls.Add(new Label(Text = "   or add by name:")) |> ignore
        addPanel.Controls.Add(nameBox) |> ignore
        addPanel.Controls.Add(addByNameButton) |> ignore

        let groupCart =
            new GroupBox(
                Text = "Your Cart (every addition shown)",
                Dock = DockStyle.Top,
                Height = 270,
                Padding = Padding(8))
        let cartLayout =
            new TableLayoutPanel(ColumnCount = 1, RowCount = 2, Dock = DockStyle.Fill)
        cartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150.0F)) |> ignore
        cartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100.0F)) |> ignore
        cartLayout.Controls.Add(cartList, 0, 0) |> ignore
        cartLayout.Controls.Add(removeChoices, 0, 1) |> ignore
        groupCart.Controls.Add(cartLayout) |> ignore

        let bottomPanel =
            new FlowLayoutPanel(
                AutoSize = true,
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = Padding(0, 8, 0, 8))
        bottomPanel.Controls.Add(removeButton) |> ignore
        bottomPanel.Controls.Add(totalLabel) |> ignore
        bottomPanel.Controls.Add(statusLabel) |> ignore

        layout.Controls.Add(groupProducts) |> ignore
        layout.Controls.Add(addPanel) |> ignore
        layout.Controls.Add(groupCart) |> ignore
        layout.Controls.Add(bottomPanel) |> ignore

        container.Controls.Add(layout) |> ignore
        this.Controls.Add(container) |> ignore

        refreshCart ()
