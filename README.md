# Headless_Test

This ASP.NET Core app demonstrates the core idea behind Dynamics 365 headless commerce.

In a headless setup, the storefront does not own commerce rules. It calls backend commerce APIs for catalog browsing, cart creation and updates, pricing, promotions, tax, shipping, and checkout.

## Diagram

```mermaid
flowchart LR
	UI[ASP.NET Core storefront]
	API[Commerce API adapter]
	CAT[(Catalog)]
	CART[(Cart)]
	PRC[(Pricing and promotions)]
	TAX[(Tax and shipping)]
	ORD[(Order confirmation)]

	UI -->|GET catalog| API
	UI -->|Create cart / add lines| API
	UI -->|Checkout request| API
	API --> CAT
	API --> CART
	API --> PRC
	API --> TAX
	API --> ORD
	ORD --> UI
```

## Step-by-step flow

1. The storefront asks the commerce backend for the catalog.
2. The storefront creates a cart and sends cart updates to the backend.
3. The backend calculates pricing, discounts, shipping, and tax.
4. The storefront submits checkout to the backend.
5. The backend returns order confirmation data to the storefront.

## Run it

From the `HeadlessSample` folder:

```bash
dotnet run
```

Open the home page in your browser. The page explains the architecture and links to sample JSON endpoints:

- `/` for the explanation page
- `/api/catalog` for the catalog JSON
- `/api/demo` for a complete demo flow

## How this maps to real Dynamics 365 Commerce

Replace `MockDynamicsCommerceApi` with an implementation that calls the real Commerce endpoints exposed by your Dynamics 365 Commerce environment. The storefront code should stay mostly the same; only the backend adapter changes.
