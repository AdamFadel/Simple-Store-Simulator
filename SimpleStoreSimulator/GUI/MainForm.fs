namespace SimpleStoreSimulator

open System
open System.Drawing
open System.Windows.Forms

module MainForm =

    // ---------- Style helpers ----------
    let private primary = Color.FromArgb(37, 99, 235)
    let private success = Color.FromArgb(22, 163, 74)
    let private danger  = Color.FromArgb(220, 38, 38)
    let private gray    = Color.FromArgb(107, 114, 128)
    let private dark    = Color.FromArgb(17, 24, 39)
    let private pageBg  = Color.FromArgb(243, 244, 246)

    let private font (size: float32) (style: FontStyle) =
        new Font("Segoe UI", size, style)

    let private money (value: decimal) =
        sprintf "%s EGP" (BrowseProducts.formatPrice value)

    let private makeButton (text: string) (back: Color) (width: int) =
        let b =
            new Button(
                Text = text,
                Width = width,
                Height = 38,
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = font 10.0f FontStyle.Bold
            )
        b.FlatAppearance.BorderSize <- 0
        b

    let private makeHeading (text: string) =
        new Label(
            Text = text,
            Dock = DockStyle.Top,
            Height = 60,
            Font = font 18.0f FontStyle.Bold,
            Padding = Padding(20, 12, 0, 0)
        )

    // Adds children in the given order (order matters for docking)
    let private addAll (parent: Control) (kids: Control list) =
        for k in kids do
            parent.Controls.Add(k)

    let createMainForm () : Form =

        let form =
            new Form(
                Text = "Simple Store Simulator",
                Width = 1000,
                Height = 680,
                MinimumSize = Size(900, 600),
                StartPosition = FormStartPosition.CenterScreen,
                BackColor = pageBg,
                Font = font 10.0f FontStyle.Regular
            )

        // The cart is a list of product names (project requirement)
        let cart = ref ([] : string list)

        // ---------- Header ----------
        let header = new Panel(Dock = DockStyle.Top, Height = 70, BackColor = dark)
        let title =
            new Label(
                Text = "TechHub",
                ForeColor = Color.White,
                Font = font 18.0f FontStyle.Bold,
                AutoSize = true,
                Left = 20,
                Top = 18
            )
        let nav =
            new FlowLayoutPanel(
                Dock = DockStyle.Right,
                Width = 330,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = Padding(0, 16, 15, 0)
            )
        let btnNavCart = makeButton "Cart (0)" primary 140
        let btnNavProducts = makeButton "Products" gray 120
        addAll nav [ btnNavCart; btnNavProducts ]
        addAll header [ nav; title ]

        // ---------- Page area ----------
        let content = new Panel(Dock = DockStyle.Fill, BackColor = pageBg)
        // Fill control first, then docked ones
        addAll form [ content; header ]

        // ---------- Helpers ----------
        let showError (message: string) =
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            |> ignore

        let showInfo (title: string) (message: string) =
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information)
            |> ignore

        // Run an action after the current click finishes (safe when pages are rebuilt)
        let defer (f: unit -> unit) =
            form.BeginInvoke(Action(f)) |> ignore

        let updateCartBadge () =
            btnNavCart.Text <- sprintf "Cart (%d)" (CartManagement.getItemCount cart.Value)

        let show (page: Control) =
            content.SuspendLayout()
            for c in Seq.toList (Seq.cast<Control> content.Controls) do
                c.Dispose()
            page.Dock <- DockStyle.Fill
            content.Controls.Add(page)
            content.ResumeLayout(true)

        let changeCart (updated: string list) (next: unit -> unit) =
            cart.Value <- updated
            updateCartBadge ()
            defer next

        // ---------- Pages ----------
        let rec goProducts () =
            let page = new Panel()
            let heading = makeHeading "Products"
            let grid =
                new FlowLayoutPanel(
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    Padding = Padding(15, 0, 15, 15)
                )

            for p in BrowseProducts.getAllProducts () do
                let card =
                    new Panel(Width = 280, Height = 175, BackColor = Color.White, Margin = Padding(10))
                let nameLbl =
                    new Label(
                        Text = p.Name,
                        Font = font 13.0f FontStyle.Bold,
                        Left = 15, Top = 12, AutoSize = true
                    )
                let descLbl =
                    new Label(
                        Text = p.Description,
                        ForeColor = gray,
                        Left = 15, Top = 45, Width = 250, Height = 50
                    )
                let priceLbl =
                    new Label(
                        Text = money p.Price,
                        ForeColor = primary,
                        Font = font 11.0f FontStyle.Bold,
                        Left = 15, Top = 133, AutoSize = true
                    )

                // "Add to Cart" button (shown when quantity is 0)
                let btnAdd = makeButton "Add to Cart" primary 120
                btnAdd.Left <- 145
                btnAdd.Top <- 125

                // Quantity stepper:  -  1  +  (shown when quantity > 0)
                let btnMinus = makeButton "−" gray 36
                let qtyLbl =
                    new Label(
                        Text = "0",
                        Width = 44,
                        Height = 38,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = font 12.0f FontStyle.Bold
                    )
                let btnPlus = makeButton "+" primary 36
                btnMinus.Left <- 145
                btnMinus.Top  <- 125
                qtyLbl.Left   <- 181
                qtyLbl.Top    <- 125
                btnPlus.Left  <- 225
                btnPlus.Top   <- 125

                // How many of this product are in the cart right now
                let quantityInCart () =
                    match CartManagement.getProductQuantity p.Name cart.Value with
                    | Ok q -> q
                    | Error _ -> 0

                // Show either the Add button or the stepper
                let refreshCard () =
                    let q = quantityInCart ()
                    qtyLbl.Text <- string q
                    btnAdd.Visible   <- (q = 0)
                    btnMinus.Visible <- (q > 0)
                    qtyLbl.Visible   <- (q > 0)
                    btnPlus.Visible  <- (q > 0)

                let addOne () =
                    match AddToCart.addToCart p.Name cart.Value with
                    | Ok updated ->
                        cart.Value <- updated
                        updateCartBadge ()
                        refreshCard ()
                    | Error message ->
                        showError message

                let removeOneItem () =
                    match CartManagement.removeOne p.Name cart.Value with
                    | Ok updated ->
                        cart.Value <- updated
                        updateCartBadge ()
                        refreshCard ()
                    | Error message ->
                        showError message

                btnAdd.Click.Add(fun _ -> addOne ())
                btnPlus.Click.Add(fun _ -> addOne ())
                btnMinus.Click.Add(fun _ -> removeOneItem ())

                refreshCard ()

                addAll card [ nameLbl; descLbl; priceLbl; btnAdd; btnMinus; qtyLbl; btnPlus ]
                grid.Controls.Add(card)

            addAll page [ grid; heading ]
            show page

        and goCart () =
            let page = new Panel()
            let heading = makeHeading "Your Cart"

            match CartManagement.getCartItems cart.Value with
            | Error message ->
                showError message

            | Ok [] ->
                let msg =
                    new Label(
                        Text = "Your cart is empty.",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = font 14.0f FontStyle.Regular,
                        ForeColor = gray
                    )
                let bottom =
                    new FlowLayoutPanel(
                        Dock = DockStyle.Bottom,
                        Height = 80,
                        Padding = Padding(20, 20, 0, 0)
                    )
                let btnBrowse = makeButton "Browse Products" primary 190
                btnBrowse.Click.Add(fun _ -> defer goProducts)
                bottom.Controls.Add(btnBrowse)
                addAll page [ msg; heading; bottom ]

            | Ok items ->
                let list =
                    new FlowLayoutPanel(
                        Dock = DockStyle.Fill,
                        FlowDirection = FlowDirection.TopDown,
                        WrapContents = false,
                        AutoScroll = true,
                        Padding = Padding(20, 0, 20, 0)
                    )
                let rowWidth = max 700 (content.Width - 80)

                for item in items do
                    let row =
                        new Panel(
                            Width = rowWidth,
                            Height = 60,
                            BackColor = Color.White,
                            Margin = Padding(0, 0, 0, 10)
                        )
                    let nameLbl =
                        new Label(
                            Text = item.Product.Name,
                            Font = font 12.0f FontStyle.Bold,
                            Left = 20, Top = 0,
                            Width = rowWidth - 460, Height = 60,
                            TextAlign = ContentAlignment.MiddleLeft
                        )
                    let qtyLbl =
                        new Label(
                            Text = sprintf "x%d" item.Quantity,
                            Left = rowWidth - 430, Top = 0,
                            Width = 60, Height = 60,
                            TextAlign = ContentAlignment.MiddleCenter
                        )
                    let totalLbl =
                        new Label(
                            Text = money item.LineTotal,
                            Font = font 11.0f FontStyle.Bold,
                            Left = rowWidth - 360, Top = 0,
                            Width = 150, Height = 60,
                            TextAlign = ContentAlignment.MiddleRight
                        )
                    let btnMinus  = makeButton "−" gray 40
                    let btnPlus   = makeButton "+" gray 40
                    let btnRemove = makeButton "Remove" danger 90
                    btnMinus.Left  <- rowWidth - 200
                    btnPlus.Left   <- rowWidth - 155
                    btnRemove.Left <- rowWidth - 110
                    btnMinus.Top  <- 11
                    btnPlus.Top   <- 11
                    btnRemove.Top <- 11

                    btnMinus.Click.Add(fun _ ->
                        match CartManagement.removeOne item.Product.Name cart.Value with
                        | Ok updated -> changeCart updated goCart
                        | Error message -> showError message)

                    btnPlus.Click.Add(fun _ ->
                        match AddToCart.addToCart item.Product.Name cart.Value with
                        | Ok updated -> changeCart updated goCart
                        | Error message -> showError message)

                    btnRemove.Click.Add(fun _ ->
                        match CartManagement.removeAll item.Product.Name cart.Value with
                        | Ok updated -> changeCart updated goCart
                        | Error message -> showError message)

                    addAll row [ nameLbl; qtyLbl; totalLbl; btnMinus; btnPlus; btnRemove ]
                    list.Controls.Add(row)

                let bottom =
                    new FlowLayoutPanel(
                        Dock = DockStyle.Bottom,
                        Height = 80,
                        FlowDirection = FlowDirection.RightToLeft,
                        BackColor = Color.White,
                        Padding = Padding(20, 20, 20, 0)
                    )
                let btnCheckout = makeButton "Proceed to Checkout" success 210
                let btnContinue = makeButton "Continue Shopping" gray 180
                let subtotalLbl =
                    new Label(
                        AutoSize = true,
                        Font = font 13.0f FontStyle.Bold,
                        Margin = Padding(0, 8, 30, 0)
                    )
                match CartManagement.getSubtotal cart.Value with
                | Ok subtotal -> subtotalLbl.Text <- "Subtotal: " + money subtotal
                | Error _ -> subtotalLbl.Text <- "Subtotal: --"

                btnCheckout.Click.Add(fun _ -> defer goCheckout)
                btnContinue.Click.Add(fun _ -> defer goProducts)

                // RightToLeft: first added = rightmost
                addAll bottom [ btnCheckout; btnContinue; subtotalLbl ]
                addAll page [ list; heading; bottom ]

            show page

        and goCheckout () =
            match CartManagement.getCartItems cart.Value, Checkout.calculateTotal cart.Value with
            | Ok [], _ ->
                showInfo "Checkout" (Checkout.handleEmptyCart ())
                goCart ()

            | Ok items, Ok total ->
                let page = new Panel()
                let heading = makeHeading "Checkout - Order Summary"

                let lv =
                    new ListView(
                        Dock = DockStyle.Fill,
                        View = View.Details,
                        FullRowSelect = true,
                        BorderStyle = BorderStyle.None,
                        Font = font 11.0f FontStyle.Regular
                    )
                lv.Columns.Add("Item", 400) |> ignore
                lv.Columns.Add("Qty", 80, HorizontalAlignment.Right) |> ignore
                lv.Columns.Add("Unit Price", 160, HorizontalAlignment.Right) |> ignore
                lv.Columns.Add("Total", 160, HorizontalAlignment.Right) |> ignore

                for item in items do
                    let row =
                        new ListViewItem(
                            [| item.Product.Name
                               string item.Quantity
                               money item.Product.Price
                               money item.LineTotal |]
                        )
                    lv.Items.Add(row) |> ignore

                let bottom =
                    new FlowLayoutPanel(
                        Dock = DockStyle.Bottom,
                        Height = 90,
                        FlowDirection = FlowDirection.RightToLeft,
                        BackColor = Color.White,
                        Padding = Padding(20, 20, 20, 0)
                    )
                let btnConfirm = makeButton "Confirm Purchase" success 190
                let btnBack = makeButton "Back to Cart" gray 150
                let totalLbl =
                    new Label(
                        Text = "Total: " + money total,
                        AutoSize = true,
                        Font = font 18.0f FontStyle.Bold,
                        Margin = Padding(0, 2, 30, 0)
                    )

                btnBack.Click.Add(fun _ -> defer goCart)
                btnConfirm.Click.Add(fun _ ->
                    showInfo
                        "Order Confirmed"
                        (sprintf "Thank you for your purchase!\nTotal paid: %s" (money total))
                    cart.Value <- CartManagement.clearCart cart.Value
                    updateCartBadge ()
                    defer goProducts)

                addAll bottom [ btnConfirm; btnBack; totalLbl ]
                addAll page [ lv; heading; bottom ]
                show page

            | Error message, _
            | _, Error message ->
                showError message

        // ---------- Navigation ----------
        btnNavProducts.Click.Add(fun _ -> goProducts ())
        btnNavCart.Click.Add(fun _ -> goCart ())

        form.Load.Add(fun _ -> goProducts ())

        form