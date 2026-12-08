namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>A product that is on the menu all year (as long as it is active).</summary>
public class RegularProduct : Product
{
    public RegularProduct(string id, string name, string? description, Category category, decimal price, bool isActive = true)
        : base(id, name, description, category, price, isActive)
    {
    }

    protected override bool IsOfferedOn(DateTime date) => true;
}
