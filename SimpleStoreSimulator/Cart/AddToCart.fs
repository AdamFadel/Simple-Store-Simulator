namespace SimpleStoreSimulator

module AddToCart =

    // Initialize an empty shopping cart
    let emptyCart: string list = []

    // Add a product to the cart by name
    let addToCart (productName: string) (cart: string list)
        : Result<string list, string> =

        match BrowseProducts.findProductByName productName with
        | Some product ->
            Ok (cart @ [product.Name])

        | None ->
            Error "Product not found. Please select a valid product."
