using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>What happens when someone tries to place an order: it worked (with the saved order) or here is why not.</summary>
public record PlaceOrderResult(bool Success, string Message, Order? Order);

/// <summary>
/// Places orders, gives each one an OBB-YYMMDD-### confirmation number, saves it as Received, and finds a
/// customer's history. Checks every rule itself (empty cart, input, pickup time), so a form can never skip one.
/// </summary>
public class OrderService
{
    private readonly DataStore _store;
    private readonly List<Order> _orders;
    private readonly PricingService _pricing;
    private readonly SchedulingService _scheduling;
    private readonly IClock _clock;

    public OrderService(DataStore store, List<Order> orders, PricingService pricing, SchedulingService scheduling, IClock clock)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _orders = orders ?? throw new ArgumentNullException(nameof(orders));
        _pricing = pricing ?? throw new ArgumentNullException(nameof(pricing));
        _scheduling = scheduling ?? throw new ArgumentNullException(nameof(scheduling));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public IReadOnlyList<Order> AllOrders => _orders;

    public PlaceOrderResult Place(IReadOnlyList<CartLine> lines, string? name, string? phone,
        AccountCustomer? account, DateTime pickup, string? notes)
    {
        if (lines == null || lines.Count == 0)
            return Fail("Your cart is empty. Please add something from the menu first.");

        // A signed-in customer's name and phone come from the account; a guest types them in.
        string customerName = account?.Name ?? (name ?? "").Trim();
        string customerPhone = account?.Phone ?? ValidationService.FormatPhone(phone);

        if (account == null)
        {
            var nameCheck = ValidationService.ValidateName(name);
            if (!nameCheck.Success) return Fail(nameCheck.Message);

            var phoneCheck = ValidationService.ValidatePhone(phone);
            if (!phoneCheck.Success) return Fail(phoneCheck.Message);
        }

        var notesCheck = ValidationService.ValidateNotes(notes);
        if (!notesCheck.Success) return Fail(notesCheck.Message);

        DateTime now = _clock.Now;

        var pickupCheck = _scheduling.ValidatePickup(pickup, now, _orders);
        if (!pickupCheck.Success) return Fail(pickupCheck.Message);

        // Prices are copied into the order lines now, so later menu changes cannot alter this order.
        var items = lines.Select(OrderItem.FromCartLine).ToList();

        // Round only now, when the figures are saved.
        PriceBreakdown price = _pricing.Calculate(items, now, pickup).Rounded();

        var order = new Order(NextConfirmationNumber(now), customerName, customerPhone, account?.Email, now,
            new PickupTime(pickup), notes, OrderStatus.Received, items,
            price.Subtotal, price.Discount, price.Fees, price.Tax, price.Total);

        _orders.Add(order);
        var saved = _store.SaveOrders(_orders);
        if (!saved.Success)
        {
            _orders.Remove(order);
            return Fail(saved.Message);
        }

        return new PlaceOrderResult(true, $"Your order is confirmed. Your confirmation number is {order.ConfirmationNumber}.", order);
    }

    /// <summary>A signed-in customer's orders, newest first. Customers can look at the status but never change it.</summary>
    public IReadOnlyList<Order> GetHistory(string email) =>
        _orders.Where(o => string.Equals(o.AccountEmail, email, StringComparison.OrdinalIgnoreCase))
               .OrderByDescending(o => o.PlacedAt)
               .ToList();

    /// <summary>Adds ready-made orders (the sample data) and saves them.</summary>
    internal void Import(IEnumerable<Order> orders)
    {
        _orders.AddRange(orders);
        _store.SaveOrders(_orders);
    }

    /// <summary>
    /// OBB-YYMMDD-###: the date the order was PLACED, then a counter that restarts at 001 each day.
    /// It uses the highest number already used that day plus one, so cancelled orders never cause a repeat.
    /// </summary>
    private string NextConfirmationNumber(DateTime now)
    {
        string prefix = $"OBB-{now:yyMMdd}-";

        int highest = _orders
            .Where(o => o.ConfirmationNumber.StartsWith(prefix, StringComparison.Ordinal))
            .Select(o => int.TryParse(o.ConfirmationNumber[prefix.Length..], out int n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();

        return prefix + (highest + 1).ToString("000");
    }

    private static PlaceOrderResult Fail(string message) => new(false, message, null);
}
