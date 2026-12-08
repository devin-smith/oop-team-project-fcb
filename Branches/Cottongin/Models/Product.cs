namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// Anything the bakery sells (the "menu item"). This is an abstract class: you can never create a plain
/// Product, only a <see cref="RegularProduct"/> or a <see cref="SeasonalProduct"/>. The two kinds share
/// everything here and differ only in WHEN they are offered, which each subclass decides in IsOfferedOn.
/// </summary>
public abstract class Product
{
    protected Product(string id, string name, string? description, Category category, decimal price, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("A product needs an id.", nameof(id));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A product needs a name.", nameof(name));
        if (price < 0)
            throw new ArgumentException("A product price cannot be negative.", nameof(price));

        Id = id.Trim();
        Name = name.Trim();
        Description = description?.Trim() ?? "";
        Category = category ?? throw new ArgumentNullException(nameof(category));
        Price = price;
        IsActive = isActive;
    }

    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public Category Category { get; }

    /// <summary>Current menu price. Money is always decimal, never float or double.</summary>
    public decimal Price { get; }

    /// <summary>The baker can switch a product off completely, in any season.</summary>
    public bool IsActive { get; set; }

    /// <summary>True when customers may order this product for the given pickup date.</summary>
    public bool IsAvailableOn(DateTime date) => IsActive && IsOfferedOn(date);

    /// <summary>Each kind of product answers: is this offered on that date (ignoring the active switch)?</summary>
    protected abstract bool IsOfferedOn(DateTime date);

    public override string ToString() => $"{Name}   {Price:C}";
}
