using System.Text.Json.Serialization;

namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// One line of a placed order. The product name, category and price are COPIED in when the order is placed,
/// so changing the menu later never changes past orders.
/// </summary>
public class OrderItem : IPricedLine
{
    [JsonConstructor]
    public OrderItem(string productId, string productName, string categoryName, decimal unitPrice, int quantity)
    {
        if (string.IsNullOrWhiteSpace(productId))
            throw new ArgumentException("An order line needs a product id.", nameof(productId));
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("An order line needs a product name.", nameof(productName));
        if (unitPrice < 0)
            throw new ArgumentException("A price cannot be negative.", nameof(unitPrice));
        if (quantity < 1)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least 1.");

        ProductId = productId;
        ProductName = productName;
        CategoryName = categoryName ?? "";
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public string ProductId { get; }
    public string ProductName { get; }
    public string CategoryName { get; }
    public decimal UnitPrice { get; }
    public int Quantity { get; }

    [JsonIgnore]
    public decimal LineTotal => UnitPrice * Quantity;

    public static OrderItem FromCartLine(CartLine line) =>
        new(line.Product.Id, line.Product.Name, line.Product.Category.Name, line.UnitPrice, line.Quantity);
}
