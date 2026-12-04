namespace SimpleStoreSimulator

module BrowseProducts =

    let getAllProducts () : Product list =
        Catalog.products

    let getProductNames () : string list =
        getAllProducts () |> List.map (fun p -> p.Name)

    let formatPrice (price: decimal) : string =
        price.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)

    let formatProduct (product: Product) : string =
        sprintf "%s - %s - %s" product.Name (formatPrice product.Price) product.Description

    let productDetails (product: Product) : string =
        sprintf "Name: %s\r\nPrice: %s\r\nDescription: %s"
            product.Name (formatPrice product.Price) product.Description

    let getProductDisplayList () : string list =
        getAllProducts () |> List.map formatProduct

    let displayAllProducts () : string =
        getAllProducts ()
        |> List.mapi (fun i p -> sprintf "%d. %s" (i + 1) (formatProduct p))
        |> String.concat "\r\n"

    let findProductByName (name: string) : Product option =
        if System.String.IsNullOrWhiteSpace name then
            None
        else
            let wanted = name.Trim()
            getAllProducts ()
            |> List.tryFind (fun p ->
                System.String.Equals(p.Name, wanted, System.StringComparison.OrdinalIgnoreCase))

    let selectProduct (index: int) : Product option =
        getAllProducts () |> List.tryItem index

    let productExists (name: string) : bool =
        (findProductByName name).IsSome
