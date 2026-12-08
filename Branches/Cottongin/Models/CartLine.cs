namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// One line in the cart: a product and how many. The price is copied from the product when the line is
/// created, so a later menu price change cannot alter it. Implements <see cref="IPricedLine"/> so the
/// pricing service can price a cart exactly the way it prices a saved order.
/// </summary>
public class CartLine : IPricedLine
{
    private int _quantity;

    public CartLine(Product product, int quantity)
    {
        Product = product ?? throw new ArgumentNullException(nameof(product));
        UnitPrice = product.Price;
        Quantity = quantity;
    }

    public Product Product { get; }
    public decimal UnitPrice { get; }

    public string ProductName => Product.Name;
    public string CategoryName => Product.Category.Name;

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value < 1)
                throw new ArgumentOutOfRangeException(nameof(value), "Quantity must be at least 1.");
            _quantity = value;
        }
    }

    public decimal LineTotal => UnitPrice * Quantity;
}
