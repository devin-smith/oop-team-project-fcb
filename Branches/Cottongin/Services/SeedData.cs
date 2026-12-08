using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Creates the sample data the first time the app runs: three customer accounts (password Bakery2026) and
/// eight orders across five pickup dates. Three of the orders share the Fri Oct 30 2:00 PM slot, which is the
/// setup the T6 and T7 operations-rule tests need. Delete the OliveBranchBakes folder in AppData\Local to start fresh.
/// </summary>
internal static class SeedData
{
    public static void Ensure(DataStore store, AccountService accounts, OrderService orders, MenuService menu, PricingService pricing)
    {
        if (store.HasSavedData)
            return;

        const string password = "Bakery2026";
        accounts.Create("Maria Lopez", "maria.lopez@example.com", "501-555-0101", password, signIn: false);
        accounts.Create("James Carter", "james.carter@example.com", "501-555-0102", password, signIn: false);
        accounts.Create("Priya Shah", "priya.shah@example.com", "501-555-0103", password, signIn: false);

        var counters = new Dictionary<string, int>();

        Order? Make(string name, string phone, string? email, DateTime placed, DateTime pickup, string? notes,
            OrderStatus status, params (string ProductId, int Quantity)[] wanted)
        {
            var items = new List<OrderItem>();
            foreach (var (productId, quantity) in wanted)
            {
                var product = menu.Find(productId);
                if (product != null)
                    items.Add(new OrderItem(product.Id, product.Name, product.Category.Name, product.Price, quantity));
            }

            if (items.Count == 0)
                return null;   // the menu did not load, so there is nothing to build an order from

            PriceBreakdown price = pricing.Calculate(items, placed, pickup).Rounded();

            string prefix = $"OBB-{placed:yyMMdd}-";
            counters[prefix] = counters.GetValueOrDefault(prefix) + 1;

            return new Order(prefix + counters[prefix].ToString("000"), name, phone, email, placed, new PickupTime(pickup),
                notes, status, items, price.Subtotal, price.Discount, price.Fees, price.Tax, price.Total);
        }

        var seeds = new List<Order?>
        {
            Make("Maria Lopez", "501-555-0101", "maria.lopez@example.com", new(2026, 10, 20, 9, 15, 0), new(2026, 10, 30, 14, 0, 0),
                null, OrderStatus.Received, ("apple-pie-9", 1), ("sourdough-loaf", 1)),
            Make("Tom Becker", "501-555-0142", null, new(2026, 10, 21, 11, 30, 0), new(2026, 10, 30, 14, 0, 0),
                null, OrderStatus.Received, ("chocolate-chip-cookie", 6)),
            Make("James Carter", "501-555-0102", "james.carter@example.com", new(2026, 10, 22, 16, 5, 0), new(2026, 10, 30, 14, 0, 0),
                null, OrderStatus.Received, ("cinnamon-roll", 4)),
            Make("Priya Shah", "501-555-0103", "priya.shah@example.com", new(2026, 10, 17, 8, 40, 0), new(2026, 10, 29, 11, 0, 0),
                "Happy birthday Ava. Please, no nuts.", OrderStatus.Baking, ("custom-decorated-cake", 1)),
            Make("Linda Park", "501-555-0177", null, new(2026, 10, 24, 13, 20, 0), new(2026, 10, 31, 9, 0, 0),
                null, OrderStatus.Received, ("sourdough-loaf", 2), ("honey-butter-jar", 1)),
            Make("Maria Lopez", "501-555-0101", "maria.lopez@example.com", new(2026, 10, 26, 18, 45, 0), new(2026, 11, 3, 10, 0, 0),
                null, OrderStatus.Received, ("pumpkin-swirl-loaf", 2)),
            Make("Daniel Green", "501-555-0163", null, new(2026, 10, 26, 20, 10, 0), new(2026, 11, 3, 13, 30, 0),
                null, OrderStatus.Received, ("cherry-pie-9", 1)),
            Make("James Carter", "501-555-0102", "james.carter@example.com", new(2026, 10, 25, 12, 0, 0), new(2026, 11, 4, 8, 0, 0),
                null, OrderStatus.Received, ("blueberry-muffin", 12))
        };

        var built = seeds.OfType<Order>().ToList();
        if (built.Count > 0)
            orders.Import(built);
    }
}
