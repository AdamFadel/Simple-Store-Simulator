namespace SimpleStoreSimulator

open System

module CartManagement =

    type CartItem = {
        Product: Product
        Quantity: int
        LineTotal: decimal
    }
    // Normalize product names
    let private normalizeName (name: string) =
        if String.IsNullOrWhiteSpace name then
            None
        else
            Some (name.Trim())

    // Find a product in the catalog
    let private findProduct (productName: string) =
        match normalizeName productName with
        | None -> None

        | Some name ->
            Catalog.products
            |> List.tryFind (fun product ->
                String.Equals(
                    product.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase
                )
            )

    // Validate and resolve every product in the cart
    let private resolveCart (cart: string list)
        : Result<Product list, string> =

        let rec loop names acc =
            match names with
            | [] ->
                Ok (List.rev acc)

            | name :: remaining ->
                match findProduct name with
                | Some product ->
                    loop remaining (product :: acc)

                | None ->
                    Error (
                        sprintf
                            "Invalid product found in cart: '%s'."
                            (if isNull name then "<null>" else name)
                    )

        if isNull (box cart) then
            Error "Cart cannot be null."
        else
            loop cart []

    let getCartItems (cart: string list)
        : Result<CartItem list, string> =

        match resolveCart cart with
        | Error message ->
            Error message

        | Ok products ->

            products
            |> List.groupBy (fun product -> product.Name)
            |> List.map (fun (_, groupedProducts) ->

                let product = List.head groupedProducts
                let quantity = List.length groupedProducts

                {
                    Product = product
                    Quantity = quantity
                    LineTotal = product.Price * decimal quantity
                }
            )
            |> Ok


    let removeOne (productName: string) (cart: string list)
        : Result<string list, string> =

        match findProduct productName with
        | None ->
            Error "Invalid product name. Please enter a valid product."

        | Some product ->

            match resolveCart cart with
            | Error message ->
                Error message

            | Ok _ ->

                let rec removeFirst items =
                    match items with
                    | [] ->
                        None

                    | current :: remaining ->

                        if String.Equals(
                            current,
                            product.Name,
                            StringComparison.OrdinalIgnoreCase
                        ) then
                            Some remaining

                        else
                            match removeFirst remaining with
                            | Some updatedCart ->
                                Some (current :: updatedCart)

                            | None ->
                                None

                match removeFirst cart with
                | Some updatedCart ->
                    Ok updatedCart

                | None ->
                    Error "This product is not in your cart."


    let removeAll (productName: string) (cart: string list)
        : Result<string list, string> =

        match findProduct productName with
        | None ->
            Error "Invalid product name. Please enter a valid product."

        | Some product ->

            match resolveCart cart with
            | Error message ->
                Error message

            | Ok _ ->

                let updatedCart =
                    cart
                    |> List.filter (fun name ->
                        not (
                            String.Equals(
                                name,
                                product.Name,
                                StringComparison.OrdinalIgnoreCase
                            )
                        )
                    )

                if updatedCart.Length = cart.Length then
                    Error "This product is not in your cart."
                else
                    Ok updatedCart

    let getItemCount (cart: string list) : int =
        if isNull (box cart) then
            0
        else
            List.length cart

    let getUniqueItemCount (cart: string list)
        : Result<int, string> =

        match getCartItems cart with
        | Error message ->
            Error message

        | Ok items ->
            Ok items.Length


    let getProductQuantity
        (productName: string)
        (cart: string list)
        : Result<int, string> =

        match findProduct productName with
        | None ->
            Error "Invalid product name."

        | Some product ->

            match getCartItems cart with
            | Error message ->
                Error message

            | Ok items ->

                match items
                      |> List.tryFind (fun item ->
                          item.Product.Name = product.Name) with

                | Some item ->
                    Ok item.Quantity

                | None ->
                    Ok 0


    let getSubtotal (cart: string list)
        : Result<decimal, string> =

        match getCartItems cart with
        | Error message ->
            Error message

        | Ok items ->
            items
            |> List.sumBy (fun item -> item.LineTotal)
            |> Ok

    let isCartEmpty (cart: string list) : bool =
        if isNull (box cart) then
            true
        else
            List.isEmpty cart

    let clearCart (_cart: string list) : string list =
        []