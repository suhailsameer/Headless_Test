var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
{
	options.SerializerOptions.WriteIndented = true;
});

var app = builder.Build();
var commerceApi = new MockDynamicsCommerceApi();

app.MapGet("/", () => Results.Content(BuildHomePage(), "text/html"));
app.MapGet("/api/catalog", async () => Results.Ok(await commerceApi.GetCatalogAsync()));
app.MapGet("/api/demo", async () => Results.Ok(await RunDemoAsync(commerceApi)));

app.Run();

static async Task<DemoFlowResult> RunDemoAsync(ICommerceApi commerceApi)
{
	var catalog = await commerceApi.GetCatalogAsync();
	var cart = await commerceApi.CreateCartAsync("customer-1001");

	await commerceApi.AddToCartAsync(cart.Id, catalog[0].Id, 1);
	await commerceApi.AddToCartAsync(cart.Id, catalog[1].Id, 2);

	var order = await commerceApi.CheckoutAsync(
		cart.Id,
		new CheckoutRequest(
			CustomerId: cart.CustomerId,
			SalesChannel: "B2C web storefront",
			ShippingAddress: new Address("100 Commerce Way", "Redmond", "WA", "98052")));

	return new DemoFlowResult(catalog, cart, order);
}

static string BuildHomePage()
{
	return """
<!doctype html>
<html lang="en">
<head>
	<meta charset="utf-8" />
	<meta name="viewport" content="width=device-width, initial-scale=1" />
	<title>Dynamics 365 Headless Commerce Sample</title>
	<style>
		:root {
			color-scheme: light;
			--bg: #f6f1e8;
			--panel: #fffdf8;
			--ink: #1f2937;
			--muted: #5b6472;
			--accent: #0f766e;
			--accent-2: #b45309;
			--border: #d8cdbd;
		}

		body {
			margin: 0;
			font-family: "Segoe UI", Arial, sans-serif;
			background:
				radial-gradient(circle at top left, rgba(15, 118, 110, 0.12), transparent 28%),
				radial-gradient(circle at top right, rgba(180, 83, 9, 0.14), transparent 25%),
				var(--bg);
			color: var(--ink);
		}

		main {
			max-width: 1100px;
			margin: 0 auto;
			padding: 40px 20px 56px;
		}

		.hero {
			background: linear-gradient(135deg, rgba(255, 255, 255, 0.96), rgba(255, 249, 240, 0.95));
			border: 1px solid var(--border);
			border-radius: 24px;
			padding: 32px;
			box-shadow: 0 18px 60px rgba(31, 41, 55, 0.08);
		}

		h1 {
			margin: 0 0 12px;
			font-size: clamp(2rem, 5vw, 3.5rem);
			line-height: 1.05;
			letter-spacing: -0.04em;
		}

		p, li {
			color: var(--muted);
			line-height: 1.65;
			font-size: 1.02rem;
		}

		.grid {
			display: grid;
			grid-template-columns: 1.15fr 0.85fr;
			gap: 20px;
			margin-top: 24px;
		}

		.card {
			background: var(--panel);
			border: 1px solid var(--border);
			border-radius: 20px;
			padding: 22px;
		}

		.card h2 {
			margin-top: 0;
			font-size: 1.35rem;
		}

		.pillrow {
			display: flex;
			flex-wrap: wrap;
			gap: 10px;
			margin: 18px 0 0;
		}

		.pill {
			display: inline-block;
			padding: 8px 12px;
			border-radius: 999px;
			background: rgba(15, 118, 110, 0.1);
			color: var(--accent);
			font-size: 0.94rem;
			font-weight: 600;
		}

		pre.mermaid {
			overflow: auto;
			padding: 14px;
			background: #fffaf2;
			border-radius: 16px;
			border: 1px solid #eadbc8;
		}

		ol {
			padding-left: 1.2rem;
			margin-bottom: 0;
		}

		code {
			background: #f3ede4;
			color: #8a4b05;
			padding: 0.15rem 0.35rem;
			border-radius: 6px;
		}

		a.button {
			display: inline-block;
			margin-top: 16px;
			margin-right: 10px;
			padding: 12px 16px;
			border-radius: 12px;
			text-decoration: none;
			font-weight: 700;
			color: white;
			background: linear-gradient(135deg, var(--accent), #0b4f4a);
		}

		a.button.secondary {
			color: var(--ink);
			background: #f4ebe0;
			border: 1px solid var(--border);
		}

		@media (max-width: 860px) {
			.grid {
				grid-template-columns: 1fr;
			}
		}
	</style>
	<script src="https://cdn.jsdelivr.net/npm/mermaid@11/dist/mermaid.min.js"></script>
	<script>
		mermaid.initialize({ startOnLoad: true, theme: 'base' });
	</script>
</head>
<body>
	<main>
		<section class="hero">
			<span class="pill">ASP.NET Core sample</span>
			<span class="pill">Dynamics 365 headless commerce</span>
			<h1>Storefront logic stays in the web app, commerce rules stay in the backend.</h1>
			<p>
				This sample shows the core headless Commerce pattern used with Dynamics 365: the web app owns the
				experience, while commerce services own catalog, cart, pricing, promotions, taxes, and checkout.
			</p>
			<a class="button" href="/api/demo">View demo JSON</a>
			<a class="button secondary" href="/api/catalog">Browse catalog JSON</a>
		</section>

		<div class="grid">
			<section class="card">
				<h2>Architecture diagram</h2>
				<pre class="mermaid">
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
				</pre>
			</section>

			<section class="card">
				<h2>Step-by-step notes</h2>
				<ol>
					<li>The storefront asks the commerce backend for the catalog, instead of reading product data directly from local UI code.</li>
					<li>The storefront creates a cart for the customer and sends cart mutations to the backend.</li>
					<li>The backend decides pricing, discounts, shipping, and tax so the UI does not duplicate those rules.</li>
					<li>The storefront submits checkout to the backend and receives an order confirmation payload back.</li>
					<li>In a real Dynamics 365 Commerce implementation, only the adapter changes. The web app can stay largely the same.</li>
				</ol>
			</section>
		</div>

		<section class="card" style="margin-top: 20px;">
			<h2>What to look at next</h2>
			<p>
				The sample backend lives inside this app as <code>MockDynamicsCommerceApi</code>. Replace that adapter with real
				Dynamics 365 Commerce calls when you are ready to connect a storefront to a live commerce environment.
			</p>
		</section>
	</main>
</body>
</html>
""";
}

internal interface ICommerceApi
{
	Task<IReadOnlyList<Product>> GetCatalogAsync(CancellationToken cancellationToken = default);

	Task<Cart> CreateCartAsync(string customerId, CancellationToken cancellationToken = default);

	Task AddToCartAsync(string cartId, string productId, int quantity, CancellationToken cancellationToken = default);

	Task<OrderConfirmation> CheckoutAsync(string cartId, CheckoutRequest request, CancellationToken cancellationToken = default);
}

internal sealed class MockDynamicsCommerceApi : ICommerceApi
{
	private readonly IReadOnlyList<Product> catalog = new List<Product>
	{
		new("prod-100", "hd-100", "Headphones", 129.99m),
		new("prod-200", "kbd-200", "Mechanical Keyboard", 89.50m),
		new("prod-300", "mse-300", "Wireless Mouse", 39.00m)
	};

	private readonly Dictionary<string, Cart> carts = new();

	public async Task<IReadOnlyList<Product>> GetCatalogAsync(CancellationToken cancellationToken = default)
	{
		await SimulateApiLatencyAsync(cancellationToken);
		return catalog;
	}

	public async Task<Cart> CreateCartAsync(string customerId, CancellationToken cancellationToken = default)
	{
		await SimulateApiLatencyAsync(cancellationToken);

		var cart = new Cart($"cart-{Guid.NewGuid():N}", customerId, new List<CartLine>());
		carts[cart.Id] = cart;

		return cart;
	}

	public async Task AddToCartAsync(string cartId, string productId, int quantity, CancellationToken cancellationToken = default)
	{
		await SimulateApiLatencyAsync(cancellationToken);

		if (!carts.TryGetValue(cartId, out var cart))
		{
			throw new InvalidOperationException($"Cart '{cartId}' was not found.");
		}

		var product = catalog.Single(item => item.Id == productId);
		cart.Lines.Add(new CartLine(product.Id, product.Name, product.Price, quantity));
	}

	public async Task<OrderConfirmation> CheckoutAsync(string cartId, CheckoutRequest request, CancellationToken cancellationToken = default)
	{
		await SimulateApiLatencyAsync(cancellationToken);

		if (!carts.TryGetValue(cartId, out var cart))
		{
			throw new InvalidOperationException($"Cart '{cartId}' was not found.");
		}

		var subtotal = cart.Lines.Sum(line => line.UnitPrice * line.Quantity);
		var discount = subtotal >= 150m ? Math.Round(subtotal * 0.10m, 2) : 0m;
		var shipping = subtotal >= 200m ? 0m : 9.99m;
		var tax = Math.Round((subtotal - discount + shipping) * 0.0825m, 2);
		var total = subtotal - discount + shipping + tax;

		carts.Remove(cartId);

		return new OrderConfirmation(
			$"ORD-{Random.Shared.Next(100000, 999999)}",
			request.CustomerId,
			request.SalesChannel,
			request.ShippingAddress,
			cart.Lines.ToArray(),
			subtotal,
			discount,
			shipping,
			tax,
			total);
	}

	private static Task SimulateApiLatencyAsync(CancellationToken cancellationToken)
	{
		return Task.Delay(150, cancellationToken);
	}
}

internal sealed record DemoFlowResult(
	IReadOnlyList<Product> Catalog,
	Cart Cart,
	OrderConfirmation Order);

internal sealed record Product(string Id, string Sku, string Name, decimal Price);

internal sealed record Cart(string Id, string CustomerId, List<CartLine> Lines);

internal sealed record CartLine(string ProductId, string ProductName, decimal UnitPrice, int Quantity);

internal sealed record Address(string Street, string City, string State, string PostalCode)
{
	public override string ToString() => $"{Street}, {City}, {State} {PostalCode}";
}

internal sealed record CheckoutRequest(string CustomerId, string SalesChannel, Address ShippingAddress);

internal sealed record OrderConfirmation(
	string OrderNumber,
	string CustomerId,
	string SalesChannel,
	Address ShippingAddress,
	IReadOnlyList<CartLine> Lines,
	decimal Subtotal,
	decimal Discount,
	decimal Shipping,
	decimal Tax,
	decimal Total);
