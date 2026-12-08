using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Knows which products customers can see. It hides inactive products and seasonal products that are
/// out of season on the chosen pickup date. It never touches a form or a control.
/// </summary>
public class MenuService
{
    private readonly List<Product> _products;

    public MenuService(IEnumerable<Product> products)
    {
        _products = (products ?? throw new ArgumentNullException(nameof(products))).ToList();
    }

    /// <summary>Looks a product up by its id (used when building orders from saved data).</summary>
    public Product? Find(string productId) =>
        _products.FirstOrDefault(p => string.Equals(p.Id, productId, StringComparison.OrdinalIgnoreCase));

    /// <summary>Categories that still have at least one product available on this pickup date.</summary>
    public IReadOnlyList<Category> GetCategories(DateTime pickupDate) =>
        _products.Where(p => p.IsAvailableOn(pickupDate))
                 .Select(p => p.Category)
                 .Distinct()
                 .ToList();

    /// <summary>Products available on this pickup date, optionally limited to one category (null = all).</summary>
    public IReadOnlyList<Product> GetProducts(DateTime pickupDate, Category? category = null) =>
        _products.Where(p => p.IsAvailableOn(pickupDate) && (category == null || p.Category.Equals(category)))
                 .ToList();
}
