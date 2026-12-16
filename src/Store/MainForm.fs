module Store.MainForm

open System
open System.Drawing
open System.Globalization
open System.Windows.Forms
open Store

/// Item shown in the remove checklist: display text plus the cart product name.
type internal CartChoice(name: string, qty: int) =
    member _.Name = name
    override _.ToString() = $"{name} (x{qty})"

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

    let buyButton = new Button(Text = "Buy", Width = 90)

    let qtyBox =
        new NumericUpDown(
            Minimum = 1M,
            Maximum = 999M,
            Value = 1M,
            Width = 60)

    let removeQtyButton = new Button(Text = "Remove Qty", Width = 100)

    let totalLabel =
        new Label(
            Text = "Total: $0.00",
            Font = new Font("Segoe UI", 12.0F, FontStyle.Bold),
            AutoSize = true,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = Padding(8, 0, 0, 0))

    let statusLabel =
        new Label(
            Text = "",
            ForeColor = Color.DarkRed,
            Dock = DockStyle.Fill)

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
            |> List.map (fun (name, qty) -> CartChoice(name, qty))

        removeChoices.Items.Clear()
        counts
        |> List.iter (fun choice -> removeChoices.Items.Add(choice) |> ignore)

        totalLabel.Text <- $"Total: {money (CartOps.total cart)}"

    let applyAddResult result =
        match result with
        | Ok newCart ->
            cart <- newCart
            statusLabel.Text <- ""
            refreshCart ()
            true
        | Error msg ->
            statusLabel.Text <- msg
            false

    let onAddSelected () =
        if productList.SelectedItems.Count = 0 then
            statusLabel.Text <- "Select a product from the list first."
        else
            let names =
                [ for item in productList.SelectedItems -> item.Text ]

            let result =
                names
                |> List.fold
                    (fun acc name ->
                        match acc with
                        | Ok cartSoFar -> CartOps.add name cartSoFar
                        | Error err -> Error err)
                    (Ok cart)

            applyAddResult result |> ignore

    let onAddByName () =
        if CartOps.add nameBox.Text cart |> applyAddResult then
            nameBox.Clear()

    let checkedNames () =
        removeChoices.CheckedItems
        |> Seq.cast<CartChoice>
        |> Seq.map (fun choice -> choice.Name)
        |> List.ofSeq

    let onRemove () =
        let names = checkedNames ()

        if List.isEmpty names then
            statusLabel.Text <- "Check at least one product type to remove."
        else
            cart <- CartOps.removeMany names cart
            statusLabel.Text <- ""
            refreshCart ()

    let onRemoveQty () =
        let names = checkedNames ()

        if List.isEmpty names then
            statusLabel.Text <- "Check at least one product type to remove."
        else
            let qty = int qtyBox.Value

            cart <-
                names
                |> List.fold
                    (fun cartSoFar name ->
                        match CartOps.removeQuantity name qty cartSoFar with
                        | Ok newCart -> newCart
                        | Error _ -> cartSoFar)
                    cart

            statusLabel.Text <- ""
            refreshCart ()

    let onBuy () =
        let total = CartOps.total cart
        let items = List.length cart

        MessageBox.Show(
            $"Items: {items}\nTotal: {money total}",
            "Purchase",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information) |> ignore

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

        let totalBar =
            new Panel(
                Dock = DockStyle.Top,
                Height = 36,
                Padding = Padding(0, 4, 0, 4))

        let bottomPanel =
            new FlowLayoutPanel(
                AutoSize = true,
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = Padding(0, 8, 0, 8))
        bottomPanel.Controls.Add(removeButton) |> ignore
        bottomPanel.Controls.Add(new Label(Text = "Qty:")) |> ignore
        bottomPanel.Controls.Add(qtyBox) |> ignore
        bottomPanel.Controls.Add(removeQtyButton) |> ignore
        bottomPanel.Controls.Add(buyButton) |> ignore

        layout.Controls.Add(groupProducts) |> ignore
        layout.Controls.Add(addPanel) |> ignore
        layout.Controls.Add(groupCart) |> ignore
        totalBar.Controls.Add(statusLabel) |> ignore
        totalBar.Controls.Add(totalLabel) |> ignore
        layout.Controls.Add(totalBar) |> ignore
        layout.Controls.Add(bottomPanel) |> ignore

        container.Controls.Add(layout) |> ignore
        this.Controls.Add(container) |> ignore

        addButton.Click.Add(fun _ -> onAddSelected ())
        addByNameButton.Click.Add(fun _ -> onAddByName ())
        removeButton.Click.Add(fun _ -> onRemove ())
        removeQtyButton.Click.Add(fun _ -> onRemoveQty ())
        buyButton.Click.Add(fun _ -> onBuy ())
        nameBox.KeyDown.Add(fun args ->
            if args.KeyCode = Keys.Enter then
                onAddByName ()
                args.SuppressKeyPress <- true)

        refreshCart ()
