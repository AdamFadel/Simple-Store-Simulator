
namespace SimpleStoreSimulator

module Checkout =

    let handleEmptyCart () =
        "Your cart is empty.\nTotal: 0.00"


    let calculateTotal (cart: string list) : Result<decimal, string> =

        let rec calculate items total =
            match items with

            | [] ->
                Ok total

            | name :: remaining ->
                match BrowseProducts.findProductByName name with

                | Some product ->
                    calculate remaining (total + product.Price)

                | None ->
                    Error ("Product not found: " + name)

        calculate cart 0M


    let getCheckoutSummary (cart: string list) : Result<string, string> =

        if List.isEmpty cart then
            Ok (handleEmptyCart ())

        else
            match calculateTotal cart with

            | Error message ->
                Error message

            | Ok total ->

                let productLines =
                    cart
                    |> List.map (fun name ->
                        match BrowseProducts.findProductByName name with
                        | Some product ->
                            sprintf "%s - %.2f"
                                product.Name
                                (float product.Price)
                        | None -> ""
                    )

                let products = String.concat "\n" productLines

                Ok (
                    sprintf "%s\n----------------\nTotal: %.2f"
                        products
                        (float total)
                )


    let checkout (cart: string list) =

        match getCheckoutSummary cart with

        | Ok summary ->
            printfn "%s" summary

        | Error message ->
            printfn "Checkout Error: %s" message
