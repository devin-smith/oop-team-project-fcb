using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// P5 Plan ahead. Orders placed at least 7 days before pickup get $0.50 off each pie and cake.
/// Orders placed less than 48 hours before pickup add a $5 rush fee.
/// The 7, $0.50, 48 and $5 all come from settings.json, not from this code.
/// </summary>
public class PlanAheadPricingRule : PricingRule
{
    private readonly PricingSettings _settings;

    public PlanAheadPricingRule(PricingSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public override string Label => "P5 Plan ahead";

    public override decimal CalculateDiscount(IReadOnlyList<IPricedLine> lines, DateTime orderTime, DateTime pickup)
    {
        // Exactly 7 days of notice counts ("at least"), so the test is "is NOT less than 7 days".
        TimeSpan notice = pickup - orderTime;
        if (notice < TimeSpan.FromDays(_settings.PlanAheadDays))
            return 0m;

        // The discount is per unit, so 3 pies and 2 cakes are 5 discounted units.
        int discountedUnits = lines
            .Where(line => _settings.PlanAheadCategories.Contains(line.CategoryName, StringComparer.OrdinalIgnoreCase))
            .Sum(line => line.Quantity);

        return discountedUnits * _settings.PlanAheadDiscountPerItem;
    }

    public override decimal CalculateFees(DateTime orderTime, DateTime pickup)
    {
        // "Less than 48 hours" means exactly 48 hours does NOT pay the fee.
        TimeSpan notice = pickup - orderTime;
        return notice < TimeSpan.FromHours(_settings.RushFeeUnderHours) ? _settings.RushFee : 0m;
    }
}
