using System.Text.Json.Serialization;

namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// One placed order. It holds order lines (<see cref="OrderItem"/>) and the money figures calculated by
/// PricingService when the order was placed. Guests have no AccountEmail; signed-in customers do.
/// </summary>
public class Order
{
    [JsonConstructor]
    public Order(string confirmationNumber, string customerName, string customerPhone, string? accountEmail,
        DateTime placedAt, PickupTime pickup, string? notes, OrderStatus status, IReadOnlyList<OrderItem> items,
        decimal subtotal, decimal discount, decimal fees, decimal tax, decimal total)
    {
        if (string.IsNullOrWhiteSpace(confirmationNumber))
            throw new ArgumentException("An order needs a confirmation number.", nameof(confirmationNumber));
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("An order needs a customer name.", nameof(customerName));
        if (string.IsNullOrWhiteSpace(customerPhone))
            throw new ArgumentException("An order needs a phone number.", nameof(customerPhone));
        if (pickup == null)
            throw new ArgumentNullException(nameof(pickup));
        if (items == null || items.Count == 0)
            throw new ArgumentException("An order needs at least one item.", nameof(items));
        if (pickup.Start <= placedAt)
            throw new ArgumentException("Pickup must be after the order was placed.", nameof(pickup));

        ConfirmationNumber = confirmationNumber;
        CustomerName = customerName.Trim();
        CustomerPhone = customerPhone.Trim();
        AccountEmail = string.IsNullOrWhiteSpace(accountEmail) ? null : accountEmail.Trim();
        PlacedAt = placedAt;
        Pickup = pickup;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        Status = status;
        Items = items;
        Subtotal = subtotal;
        Discount = discount;
        Fees = fees;
        Tax = tax;
        Total = total;
    }

    public string ConfirmationNumber { get; }
    public string CustomerName { get; }
    public string CustomerPhone { get; }
    public string? AccountEmail { get; }
    public DateTime PlacedAt { get; }
    public PickupTime Pickup { get; }
    public string? Notes { get; }

    /// <summary>Set to Received when the order is saved. Only staff (Phase 4) will change it.</summary>
    public OrderStatus Status { get; set; }

    public IReadOnlyList<OrderItem> Items { get; }

    // Money figures, rounded to the cent when the order is saved.
    public decimal Subtotal { get; }
    public decimal Discount { get; }
    public decimal Fees { get; }
    public decimal Tax { get; }
    public decimal Total { get; }

    [JsonIgnore]
    public bool IsGuest => AccountEmail == null;
}
