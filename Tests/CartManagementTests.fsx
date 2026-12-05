
// =============================================
// SIMPLE STORE SIMULATOR
// INTEGRATION TESTS: MEMBERS 1, 2, 3 AND 4
// =============================================

// Load files in F# dependency order
#load "../SimpleStoreSimulator/Product.fs"
#load "../SimpleStoreSimulator/Catalog.fs"
#load "../SimpleStoreSimulator/Products/BrowseProducts.fs"
#load "../SimpleStoreSimulator/Cart/AddToCart.fs"
#load "../SimpleStoreSimulator/Cart/CartManagement.fs"

open SimpleStoreSimulator

// Helper function to display test results
let testNumber = ref 0

let runTest testName testFunction =
    testNumber.Value <- testNumber.Value + 1

    printfn "\n===================================="
    printfn "TEST %d: %s" testNumber.Value testName
    printfn "===================================="

    try
        testFunction ()
        printfn "PASSED"
    with
    | ex ->
        printfn "FAILED: %s" ex.Message

let check condition message =
    if not condition then
        failwith message

// =============================================
// MEMBER 1: PRODUCT AND CATALOG TESTS
// =============================================

runTest "Product Catalog" (fun () ->
    let products = Catalog.products

    check (List.length products = 6)
        "Expected 6 products in catalog"

    printfn "Products available: %d" products.Length

    products
    |> List.iter (fun p ->
        printfn "%s - %.2f" p.Name p.Price
    )
)


// =============================================
// MEMBER 2: BROWSE PRODUCTS TESTS
// =============================================

runTest "Browse All Products" (fun () ->
    let products = BrowseProducts.getAllProducts ()

    check (products.Length = 6)
        "Product list should contain 6 products"

    printfn "%s" (BrowseProducts.displayAllProducts ())
)

runTest "Find Product By Name" (fun () ->
    let result = BrowseProducts.findProductByName "Laptop"

    check result.IsSome
        "Laptop should exist"

    printfn "Found: %A" result
)

runTest "Case Insensitive Product Search" (fun () ->
    let result = BrowseProducts.findProductByName "laptop"

    check result.IsSome
        "Search should ignore letter case"
)

runTest "Invalid Product Search" (fun () ->
    let result = BrowseProducts.findProductByName "Phone"

    check result.IsNone
        "Phone should not exist"
)


// =============================================
// MEMBER 3: ADD TO CART TESTS
// =============================================

runTest "Initialize Empty Cart" (fun () ->
    let cart = AddToCart.emptyCart

    check cart.IsEmpty
        "New cart should be empty"

    printfn "Cart: %A" cart
)

runTest "Add Valid Product" (fun () ->
    let result =
        AddToCart.addToCart "Laptop" AddToCart.emptyCart

    match result with
    | Ok cart ->
        check (cart = ["Laptop"])
            "Laptop was not added correctly"

        printfn "Cart: %A" cart

    | Error message ->
        failwith message
)

runTest "Add Multiple Products" (fun () ->
    let cart =
        ["Laptop"; "Mouse"]

    let result =
        AddToCart.addToCart "Keyboard" cart

    match result with
    | Ok updatedCart ->
        check (updatedCart = ["Laptop"; "Mouse"; "Keyboard"])
            "Products were not added correctly"

        printfn "Cart: %A" updatedCart

    | Error message ->
        failwith message
)

runTest "Add Duplicate Product" (fun () ->
    let cart = ["Laptop"]

    let result =
        AddToCart.addToCart "Laptop" cart

    match result with
    | Ok updatedCart ->
        check (updatedCart = ["Laptop"; "Laptop"])
            "Duplicate product was not added"

        printfn "Cart: %A" updatedCart

    | Error message ->
        failwith message
)

runTest "Add Invalid Product" (fun () ->
    let result =
        AddToCart.addToCart "Phone" AddToCart.emptyCart

    match result with
    | Error message ->
        printfn "Expected error: %s" message

    | Ok _ ->
        failwith "Invalid product should not be added"
)


// =============================================
// MEMBER 4: CART MANAGEMENT TESTS
// =============================================

// Shared test cart
let testCart = [
    "Laptop"
    "Mouse"
    "Laptop"
    "Keyboard"
]

runTest "View Cart With Quantities" (fun () ->
    match CartManagement.getCartItems testCart with
    | Ok items ->
        items
        |> List.iter (fun item ->
            printfn "Product: %s" item.Product.Name
            printfn "Quantity: %d" item.Quantity
            printfn "Unit Price: %.2f" item.Product.Price
            printfn "Line Total: %.2f" item.LineTotal
            printfn "----------------"
        )

        check (items.Length = 3)
            "Expected 3 unique products"

    | Error message ->
        failwith message
)

runTest "Remove One Product" (fun () ->
    match CartManagement.removeOne "Laptop" testCart with
    | Ok updatedCart ->
        check (
            updatedCart =
                ["Mouse"; "Laptop"; "Keyboard"]
        ) "Only the first Laptop should be removed"

        printfn "Updated cart: %A" updatedCart

    | Error message ->
        failwith message
)

runTest "Remove All Occurrences" (fun () ->
    match CartManagement.removeAll "Laptop" testCart with
    | Ok updatedCart ->
        check (
            updatedCart = ["Mouse"; "Keyboard"]
        ) "All Laptops should be removed"

        printfn "Updated cart: %A" updatedCart

    | Error message ->
        failwith message
)

runTest "Count Cart Items" (fun () ->
    let count = CartManagement.getItemCount testCart

    check (count = 4)
        "Expected 4 total items"

    printfn "Total items: %d" count
)

runTest "Calculate Subtotal" (fun () ->
    match CartManagement.getSubtotal testCart with
    | Ok total ->
        check (total = 51100.00M)
            "Subtotal calculation is incorrect"

        printfn "Subtotal: %.2f" total

    | Error message ->
        failwith message
)

runTest "Remove Product Not In Cart" (fun () ->
    match CartManagement.removeOne "Monitor" testCart with
    | Error message ->
        printfn "Expected error: %s" message

    | Ok _ ->
        failwith "Monitor should not be removed because it is not in cart"
)

runTest "Remove Invalid Product" (fun () ->
    match CartManagement.removeOne "Phone" testCart with
    | Error message ->
        printfn "Expected error: %s" message

    | Ok _ ->
        failwith "Invalid product should return an error"
)

runTest "Clear Cart" (fun () ->
    let updatedCart = CartManagement.clearCart testCart

    check updatedCart.IsEmpty
        "Cart should be empty after clearing"

    printfn "Cart after clearing: %A" updatedCart
)

runTest "Empty Cart Handling" (fun () ->
    let cart: string list = []

    match CartManagement.getCartItems cart with
    | Ok items ->
        check items.IsEmpty
            "Empty cart should return empty items"

    | Error message ->
        failwith message

    match CartManagement.getSubtotal cart with
    | Ok total ->
        check (total = 0M)
            "Empty cart subtotal should be zero"

        printfn "Empty cart subtotal: %.2f" total

    | Error message ->
        failwith message
)

// =============================================
// ADVANCED MEMBER 4 TESTS
// =============================================

let advancedCart = [
    "Laptop"
    "Mouse"
    "Laptop"
    "Keyboard"
    "Laptop"
]

// Test 20: Remove using lowercase name
runTest "Case Insensitive Removal" (fun () ->
    match CartManagement.removeOne "laptop" advancedCart with
    | Ok updatedCart ->
        check (updatedCart.Length = 4)
            "Should remove one Laptop"

        printfn "Updated cart: %A" updatedCart

    | Error message ->
        failwith message
)

// Test 21: Remove using spaces
runTest "Whitespace Handling" (fun () ->
    match CartManagement.removeOne "  Laptop  " advancedCart with
    | Ok updatedCart ->
        check (updatedCart.Length = 4)
            "Whitespace should be ignored"

    | Error message ->
        failwith message
)

// Test 22: Empty product name
runTest "Empty Product Name" (fun () ->
    match CartManagement.removeOne "   " advancedCart with
    | Error message ->
        printfn "Expected error: %s" message

    | Ok _ ->
        failwith "Empty product name should be rejected"
)

// Test 23: Unique product count
runTest "Unique Product Count" (fun () ->
    match CartManagement.getUniqueItemCount advancedCart with
    | Ok count ->
        check (count = 3)
            "Expected 3 unique products"

        printfn "Unique products: %d" count

    | Error message ->
        failwith message
)

// Test 24: Get specific product quantity
runTest "Get Product Quantity" (fun () ->
    match CartManagement.getProductQuantity "Laptop" advancedCart with
    | Ok quantity ->
        check (quantity = 3)
            "Expected 3 Laptops"

        printfn "Laptop quantity: %d" quantity

    | Error message ->
        failwith message
)

// Test 25: Product not in cart quantity
runTest "Missing Product Quantity" (fun () ->
    match CartManagement.getProductQuantity "Monitor" advancedCart with
    | Ok quantity ->
        check (quantity = 0)
            "Missing product should have quantity zero"

    | Error message ->
        failwith message
)

// Test 26: Invalid item inside cart
runTest "Invalid Existing Cart Item" (fun () ->
    let invalidCart = ["Laptop"; "Unknown Product"]

    match CartManagement.getSubtotal invalidCart with
    | Error message ->
        printfn "Expected error: %s" message

    | Ok _ ->
        failwith "Invalid cart item should be detected"
)

// Test 27: Cart display ordering
runTest "Preserve First Appearance Order" (fun () ->
    match CartManagement.getCartItems advancedCart with
    | Ok items ->
        let names =
            items |> List.map (fun item -> item.Product.Name)

        check (
            names = ["Laptop"; "Mouse"; "Keyboard"]
        ) "Cart ordering is incorrect"

        printfn "Product order: %A" names

    | Error message ->
        failwith message
)

// Test 28: Cart empty check
runTest "Check Empty Cart" (fun () ->
    check (CartManagement.isCartEmpty [])
        "Empty cart should return true"

    check (not (CartManagement.isCartEmpty advancedCart))
        "Non-empty cart should return false"
)

// Test 29: Null cart validation
runTest "Null Cart Handling" (fun () ->
    let invalidCart = Unchecked.unbox<string list> null

    match CartManagement.getSubtotal invalidCart with
    | Error message ->
        printfn "Expected error: %s" message

    | Ok _ ->
        failwith "Null cart should be rejected"
)

printfn "\n===================================="
printfn "ALL INTEGRATION TESTS COMPLETED"
printfn "===================================="