module Tests

// =====================================================================
//  Simple Store Simulator - Unit & Integration Tests
//  Member 7: Testing and Integration
//
//  Run from the repository root with:
//      dotnet test Tests
// =====================================================================

open System
open Xunit
open SimpleStoreSimulator

// ---------------------------------------------------------------------
// Helpers
// ---------------------------------------------------------------------

/// Fails with a readable message when the two values differ.
let assertEqual expected actual =
    Assert.True((expected = actual), sprintf "Expected %A but got %A" expected actual)

/// Returns the value inside Ok, or fails the test on Error.
let okValue (result: Result<'T, string>) : 'T =
    match result with
    | Ok value -> value
    | Error message -> failwithf "Expected Ok but got Error: %s" message

/// True when the result is an Error.
let isError (result: Result<'T, string>) =
    match result with
    | Error _ -> true
    | Ok _ -> false

/// Price of a product, read from the catalog.
let priceOf (name: string) =
    (Catalog.products |> List.find (fun p -> p.Name = name)).Price

// =====================================================================
// MEMBER 1 - Product & Catalog
// =====================================================================

[<Fact>]
let ``Catalog contains 6 products`` () =
    assertEqual 6 (List.length Catalog.products)

[<Fact>]
let ``Every product has a name, positive price and description`` () =
    for p in Catalog.products do
        Assert.False(String.IsNullOrWhiteSpace p.Name, "Product with empty name")
        Assert.True(p.Price > 0M, sprintf "%s has price %M" p.Name p.Price)
        Assert.False(String.IsNullOrWhiteSpace p.Description, sprintf "%s has no description" p.Name)

[<Fact>]
let ``Product names are unique`` () =
    let names = Catalog.products |> List.map (fun p -> p.Name.ToLower())
    assertEqual (List.length names) (names |> List.distinct |> List.length)

// =====================================================================
// MEMBER 2 - Browse Products
// =====================================================================

[<Fact>]
let ``getAllProducts returns the whole catalog`` () =
    assertEqual Catalog.products (BrowseProducts.getAllProducts ())

[<Fact>]
let ``getProductNames returns every product name`` () =
    assertEqual
        (Catalog.products |> List.map (fun p -> p.Name))
        (BrowseProducts.getProductNames ())

[<Fact>]
let ``findProductByName finds an existing product`` () =
    match BrowseProducts.findProductByName "Mouse" with
    | Some p -> assertEqual "Mouse" p.Name
    | None -> failwith "Mouse should be found"

[<Fact>]
let ``findProductByName ignores case and extra spaces`` () =
    match BrowseProducts.findProductByName "  mOuSe  " with
    | Some p -> assertEqual "Mouse" p.Name
    | None -> failwith "'  mOuSe  ' should find Mouse"

[<Fact>]
let ``findProductByName returns None for unknown, empty or blank names`` () =
    Assert.True((BrowseProducts.findProductByName "Toaster").IsNone)
    Assert.True((BrowseProducts.findProductByName "").IsNone)
    Assert.True((BrowseProducts.findProductByName "   ").IsNone)

[<Fact>]
let ``selectProduct works for valid and invalid positions`` () =
    assertEqual (Some (List.head Catalog.products)) (BrowseProducts.selectProduct 0)
    assertEqual None (BrowseProducts.selectProduct 99)
    assertEqual None (BrowseProducts.selectProduct (-1))

[<Fact>]
let ``formatPrice shows two decimals with thousands separator`` () =
    assertEqual "25,000.00" (BrowseProducts.formatPrice 25000M)
    assertEqual "350.00" (BrowseProducts.formatPrice 350M)

// =====================================================================
// MEMBER 3 - Add to Cart
// =====================================================================

[<Fact>]
let ``emptyCart starts empty`` () =
    Assert.True(List.isEmpty AddToCart.emptyCart)

[<Fact>]
let ``Adding a valid product to an empty cart`` () =
    assertEqual (Ok [ "Mouse" ]) (AddToCart.addToCart "Mouse" [])

[<Fact>]
let ``Adding stores the catalog spelling of the name`` () =
    assertEqual (Ok [ "Mouse" ]) (AddToCart.addToCart "  mouse " [])

[<Fact>]
let ``Adding keeps existing items and their order`` () =
    assertEqual (Ok [ "Laptop"; "Mouse" ]) (AddToCart.addToCart "Mouse" [ "Laptop" ])

[<Fact>]
let ``Adding the same product twice keeps two copies`` () =
    let cart =
        AddToCart.emptyCart
        |> AddToCart.addToCart "Mouse" |> okValue
        |> AddToCart.addToCart "Mouse" |> okValue
    assertEqual [ "Mouse"; "Mouse" ] cart

[<Fact>]
let ``Adding an unknown product is rejected`` () =
    Assert.True(isError (AddToCart.addToCart "Toaster" []))

[<Fact>]
let ``Adding an empty or blank name is rejected`` () =
    Assert.True(isError (AddToCart.addToCart "" []))
    Assert.True(isError (AddToCart.addToCart "   " []))

// =====================================================================
// MEMBER 4 - View and Remove from Cart
// =====================================================================

[<Fact>]
let ``Viewing an empty cart gives no items`` () =
    assertEqual [] (okValue (CartManagement.getCartItems []))

[<Fact>]
let ``Viewing the cart groups items with quantity and line total`` () =
    let items = okValue (CartManagement.getCartItems [ "Mouse"; "Laptop"; "Mouse" ])
    assertEqual 2 (List.length items)

    let mouse = items |> List.find (fun i -> i.Product.Name = "Mouse")
    assertEqual 2 mouse.Quantity
    assertEqual (priceOf "Mouse" * 2M) mouse.LineTotal

    let laptop = items |> List.find (fun i -> i.Product.Name = "Laptop")
    assertEqual 1 laptop.Quantity
    assertEqual (priceOf "Laptop") laptop.LineTotal

[<Fact>]
let ``Viewing a cart with an invalid product gives an error`` () =
    Assert.True(isError (CartManagement.getCartItems [ "Mouse"; "Toaster" ]))

[<Fact>]
let ``removeOne removes only the first matching copy`` () =
    assertEqual
        (Ok [ "Laptop"; "Mouse" ])
        (CartManagement.removeOne "Mouse" [ "Mouse"; "Laptop"; "Mouse" ])

[<Fact>]
let ``removeOne ignores case`` () =
    assertEqual (Ok [ "Laptop" ]) (CartManagement.removeOne "mouse" [ "Mouse"; "Laptop" ])

[<Fact>]
let ``removeOne fails when the product is not in the cart`` () =
    Assert.True(isError (CartManagement.removeOne "Keyboard" [ "Mouse" ]))

[<Fact>]
let ``removeOne fails on an empty cart`` () =
    Assert.True(isError (CartManagement.removeOne "Mouse" []))

[<Fact>]
let ``removeOne fails for an unknown product name`` () =
    Assert.True(isError (CartManagement.removeOne "Toaster" [ "Mouse" ]))

[<Fact>]
let ``removeAll removes every copy of a product`` () =
    assertEqual
        (Ok [ "Laptop" ])
        (CartManagement.removeAll "Mouse" [ "Mouse"; "Laptop"; "Mouse" ])

[<Fact>]
let ``removeAll fails when the product is not in the cart`` () =
    Assert.True(isError (CartManagement.removeAll "Keyboard" [ "Mouse" ]))

[<Fact>]
let ``Item counts are correct`` () =
    let cart = [ "Mouse"; "Laptop"; "Mouse" ]
    assertEqual 3 (CartManagement.getItemCount cart)
    assertEqual (Ok 2) (CartManagement.getUniqueItemCount cart)
    assertEqual (Ok 2) (CartManagement.getProductQuantity "Mouse" cart)
    assertEqual (Ok 0) (CartManagement.getProductQuantity "Keyboard" cart)

[<Fact>]
let ``Subtotal adds up all items`` () =
    assertEqual
        (Ok (priceOf "Mouse" * 2M + priceOf "Laptop"))
        (CartManagement.getSubtotal [ "Mouse"; "Laptop"; "Mouse" ])

[<Fact>]
let ``isCartEmpty and clearCart work`` () =
    Assert.True(CartManagement.isCartEmpty [])
    Assert.False(CartManagement.isCartEmpty [ "Mouse" ])
    assertEqual [] (CartManagement.clearCart [ "Mouse"; "Laptop" ])

// =====================================================================
// MEMBER 5 - Checkout and Total
// =====================================================================

[<Fact>]
let ``Total of an empty cart is 0`` () =
    assertEqual (Ok 0M) (Checkout.calculateTotal [])

[<Fact>]
let ``Total of one item is its price`` () =
    assertEqual (Ok (priceOf "Laptop")) (Checkout.calculateTotal [ "Laptop" ])

[<Fact>]
let ``Total of several items is the sum of their prices`` () =
    assertEqual
        (Ok (priceOf "Laptop" + priceOf "Mouse" + priceOf "Keyboard"))
        (Checkout.calculateTotal [ "Laptop"; "Mouse"; "Keyboard" ])

[<Fact>]
let ``Duplicate items are counted every time`` () =
    assertEqual (Ok (priceOf "Mouse" * 3M)) (Checkout.calculateTotal [ "Mouse"; "Mouse"; "Mouse" ])

[<Fact>]
let ``Total of the whole catalog is correct`` () =
    let all = Catalog.products
    assertEqual
        (Ok (all |> List.sumBy (fun p -> p.Price)))
        (Checkout.calculateTotal (all |> List.map (fun p -> p.Name)))

[<Fact>]
let ``Total with an invalid product gives an error`` () =
    Assert.True(isError (Checkout.calculateTotal [ "Mouse"; "Toaster" ]))

[<Fact>]
let ``Empty cart message mentions the cart is empty`` () =
    Assert.Contains("empty", (Checkout.handleEmptyCart ()).ToLower())

[<Fact>]
let ``Checkout summary of an empty cart shows the empty message`` () =
    assertEqual (Ok (Checkout.handleEmptyCart ())) (Checkout.getCheckoutSummary [])

[<Fact>]
let ``Checkout summary lists products and the total`` () =
    let summary = okValue (Checkout.getCheckoutSummary [ "Laptop"; "Mouse"; "Keyboard" ])
    Assert.Contains("Laptop", summary)
    Assert.Contains("Mouse", summary)
    Assert.Contains("Keyboard", summary)
    Assert.Contains("Total: 26100.00", summary)

[<Fact>]
let ``Checkout summary with an invalid product gives an error`` () =
    Assert.True(isError (Checkout.getCheckoutSummary [ "Toaster" ]))

[<Fact>]
let ``Cart subtotal and checkout total agree`` () =
    let cart = [ "Laptop"; "Mouse"; "Mouse"; "Headphones" ]
    assertEqual (CartManagement.getSubtotal cart) (Checkout.calculateTotal cart)

// =====================================================================
// INTEGRATION - full shopping flows
// =====================================================================

[<Fact>]
let ``Add, remove, then checkout charges the right amount`` () =
    let cart =
        AddToCart.emptyCart
        |> AddToCart.addToCart "Laptop" |> okValue
        |> AddToCart.addToCart "Mouse" |> okValue
        |> AddToCart.addToCart "Mouse" |> okValue
        |> CartManagement.removeOne "Mouse" |> okValue
    assertEqual [ "Laptop"; "Mouse" ] cart
    assertEqual (Ok (priceOf "Laptop" + priceOf "Mouse")) (Checkout.calculateTotal cart)

[<Fact>]
let ``A failed add does not change the cart`` () =
    let cart = okValue (AddToCart.addToCart "Mouse" [])
    let afterBadAdd =
        match AddToCart.addToCart "Toaster" cart with
        | Ok updated -> updated
        | Error _ -> cart        // the GUI keeps the old cart on error
    assertEqual [ "Mouse" ] afterBadAdd
    assertEqual (Ok (priceOf "Mouse")) (Checkout.calculateTotal afterBadAdd)

[<Fact>]
let ``Removing everything leads to an empty checkout`` () =
    let cart =
        [ "Keyboard"; "Keyboard" ]
        |> CartManagement.removeAll "Keyboard" |> okValue
    Assert.True(CartManagement.isCartEmpty cart)
    assertEqual (Ok 0M) (Checkout.calculateTotal cart)
    assertEqual (Ok (Checkout.handleEmptyCart ())) (Checkout.getCheckoutSummary cart)

[<Fact>]
let ``Confirming a purchase clears the cart`` () =
    let cart = [ "Laptop"; "Monitor" ]
    Assert.False(isError (Checkout.getCheckoutSummary cart))
    assertEqual [] (CartManagement.clearCart cart)
