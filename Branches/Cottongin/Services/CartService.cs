using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// All cart decisions live here: what may be added, how quantities change, and what is dropped when the
/// pickup date changes. The form only passes in what the customer chose and shows the message that comes back.
/// </summary>
public class CartService
{
    /// <summary>Sanity cap per line. (Guest and signed-in quantity limits are a different operations rule.)</summary>
    public const int MaxQuantityPerLine = 99;

    public Cart Cart { get; } = new();

    public ServiceResult Add(Product? product, int quantity, DateTime pickupDate)
    {
        if (product == null)
            return ServiceResult.Fail("Please choose an item from the menu first.");

        if (quantity < 1)
            return ServiceResult.Fail("Quantity must be a whole number of at least 1.");

        if (!product.IsAvailableOn(pickupDate))
            return ServiceResult.Fail($"{product.Name} is not available for pickup on {pickupDate:MMMM d}.");

        var existing = Cart.Find(product.Id);
        if (existing != null)
        {
            // Adding an item that is already in the cart raises its quantity; it never makes a second line.
            int newQuantity = existing.Quantity + quantity;
            if (newQuantity > MaxQuantityPerLine)
                return ServiceResult.Fail($"You can order at most {MaxQuantityPerLine} of one item.");

            existing.Quantity = newQuantity;
            return ServiceResult.Ok($"Updated {product.Name}: now {newQuantity} in your cart.");
        }

        if (quantity > MaxQuantityPerLine)
            return ServiceResult.Fail($"You can order at most {MaxQuantityPerLine} of one item.");

        Cart.AddLine(new CartLine(product, quantity));
        return ServiceResult.Ok($"Added {quantity} x {product.Name} to your cart.");
    }

    public ServiceResult ChangeQuantity(string productId, int quantity)
    {
        var line = Cart.Find(productId);
        if (line == null)
            return ServiceResult.Fail("That item is no longer in your cart.");

        if (quantity < 1 || quantity > MaxQuantityPerLine)
            return ServiceResult.Fail($"Quantity must be a whole number from 1 to {MaxQuantityPerLine}. Use Remove to delete the line.");

        line.Quantity = quantity;
        return ServiceResult.Ok($"{line.Product.Name} is now {quantity} in your cart.");
    }

    public ServiceResult Remove(string productId)
    {
        var line = Cart.Find(productId);
        if (line == null)
            return ServiceResult.Fail("That item is no longer in your cart.");

        Cart.RemoveLine(line);
        return ServiceResult.Ok($"Removed {line.Product.Name} from your cart.");
    }

    /// <summary>
    /// Drops cart lines that are not available on the new pickup date (for example a seasonal item after the
    /// customer moves the date past its season). Returns the names that were removed so the form can tell the customer.
    /// </summary>
    public IReadOnlyList<string> RemoveUnavailable(DateTime pickupDate)
    {
        var unavailable = Cart.Lines.Where(line => !line.Product.IsAvailableOn(pickupDate)).ToList();
        foreach (var line in unavailable)
            Cart.RemoveLine(line);

        return unavailable.Select(line => line.Product.Name).ToList();
    }

    /// <summary>Empty carts cannot be reviewed or ordered.</summary>
    public ServiceResult ValidateForCheckout() =>
        Cart.IsEmpty
            ? ServiceResult.Fail("Your cart is empty. Please add something from the menu first.")
            : ServiceResult.Ok();
}
