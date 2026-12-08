namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// The only values an order's status can have (an enum, so a typo like "Redy" can never be saved).
/// Every new order is saved as Received. Customers can view the status but cannot change it;
/// staff controls arrive in Phase 4.
/// </summary>
public enum OrderStatus
{
    Received,
    Baking,
    Ready,
    PickedUp,
    Cancelled
}

public static class OrderStatusExtensions
{
    /// <summary>Friendly text for screens ("Picked Up" instead of "PickedUp").</summary>
    public static string ToDisplayText(this OrderStatus status) =>
        status == OrderStatus.PickedUp ? "Picked Up" : status.ToString();
}
