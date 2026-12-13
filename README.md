# Simple Store Simulator

A simple store and shopping cart simulator built with **F#** and **Windows Forms**. Users browse products, add them to a cart, change quantities or remove items, and check out to see the total in EGP.

## Features

- **Browse products**: every product is shown with its name, price and description
- **Add to cart**: add products by name; unknown or blank names are rejected
- **Manage the cart**: see quantities and line totals, add or remove one item, or remove a product entirely
- **Checkout**: an order summary with the total price, and a clear message when the cart is empty

## Requirements

- Windows 10 or 11 (to run the app)
- [.NET SDK](https://dotnet.microsoft.com/download): .NET 8 for the app, .NET 10 for the tests

## Run the app

From the repository root:

```
dotnet run --project SimpleStoreSimulator
```

## Run the tests

```
dotnet test Tests
```

There are 45 xUnit tests covering every module plus full shopping flows. They also run automatically on GitHub after every push (see the **Actions** tab).

## Repository structure

```
Simple-Store-Simulator/
├── README.md
├── .gitignore
├── SimpleStoreSimulator/
│   ├── SimpleStoreSimulator.fsproj
│   ├── Program.fs                  App entry point
│   ├── Product.fs                  Product record
│   ├── Catalog.fs                  Product list
│   ├── Products/BrowseProducts.fs  Browse and find products
│   ├── Cart/AddToCart.fs           Add products to the cart
│   ├── Cart/CartManagement.fs      View, remove and count cart items
│   ├── Checkout/Checkout.fs        Total and checkout summary
│   └── GUI/MainForm.fs             Windows Forms interface
└── Tests/
    ├── simplestoretests.fsproj
    ├── Tests.fs                    xUnit tests
    ├── CartManagementTests.fsx     Script tests (dotnet fsi)
    └── CheckoutTests.fsx
```

## How the modules fit together

The cart is a `string list` of product names. Functions that can fail return `Result<_, string>`.

| Module | Main functions |
|---|---|
| `Catalog` | `products` |
| `BrowseProducts` | `getAllProducts`, `findProductByName`, `selectProduct`, `formatPrice` |
| `AddToCart` | `emptyCart`, `addToCart` |
| `CartManagement` | `getCartItems`, `removeOne`, `removeAll`, `getSubtotal`, `getProductQuantity`, `clearCart` |
| `Checkout` | `calculateTotal`, `getCheckoutSummary`, `handleEmptyCart` |
| `MainForm` | `createMainForm`, which connects the buttons to the functions above |

## Team

| Member | Role | Files |
|---|---|---|
| 1 | Product catalog | `Product.fs`, `Catalog.fs` |
| 2 | Browse products | `Products/BrowseProducts.fs` |
| 3 | Add to cart | `Cart/AddToCart.fs` |
| 4 | View and remove from cart | `Cart/CartManagement.fs` |
| 5 | Checkout and total | `Checkout/Checkout.fs` |
| 6 | Windows Forms GUI | `GUI/MainForm.fs`, `Program.fs` |
| 7 | Testing and integration | `Tests/`, `README.md` |

## Demo walkthrough

1. Run the app. The **Products** page shows all six products.
2. Click **Add to Cart** on the Laptop, then use **+** on the Mouse twice. The cart badge shows **Cart (3)**.
3. Open **Cart**: Mouse shows x2 with its line total, and the subtotal is correct.
4. Click **−** on the Mouse, then **Remove** on the Laptop. The cart updates right away.
5. Click **Proceed to Checkout** to see the order summary and total, then **Confirm Purchase**. The cart is cleared.
6. Open the empty cart and try to check out. An "empty cart" message appears.
7. Show the test results: run `dotnet test Tests`, or open the **Actions** tab on GitHub.
