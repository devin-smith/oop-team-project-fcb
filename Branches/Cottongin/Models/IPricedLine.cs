namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// Anything that can be priced: a cart line before the order is placed, or an order line after.
/// PricingService works with this interface, so it never needs to know which of the two it was given.
/// </summary>
public interface IPricedLine
{
    string ProductName { get; }
    string CategoryName { get; }
    decimal UnitPrice { get; }
    int Quantity { get; }
    decimal LineTotal { get; }
}
