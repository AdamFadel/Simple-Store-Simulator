#load "../SimpleStoreSimulator/Product.fs"
#load "../SimpleStoreSimulator/Catalog.fs"
#load "../SimpleStoreSimulator/Products/BrowseProducts.fs"
#load "../SimpleStoreSimulator/Checkout/Checkout.fs"

open SimpleStoreSimulator

printfn("Test 1: Checkout with valid products")
Checkout.checkout ["Laptop"; "Mouse"]

printfn("\n---------------------\n")

printfn("Test 2: Checkout with valid products")
Checkout.checkout ["Mouse"; "Keyboard"]

printfn("\n---------------------\n")

printfn("Test 3: Checkout with empty cart")
Checkout.checkout []

printfn("\n---------------------\n")

printfn("Test 4: Checkout with invalid product")
Checkout.checkout ["Invalid Product"]

