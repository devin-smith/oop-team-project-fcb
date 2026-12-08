using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Abstract base for the one pricing rule a bakery variant uses. PricingService does the parts every
/// variant shares (line totals, subtotal, tax) and asks the rule for the two parts that differ:
/// the discount and the fees. Each variant overrides both methods.
/// </summary>
public abstract class PricingRule
{
    public abstract string Label { get; }

    /// <summary>Dollars taken off the subtotal (zero when the rule does not apply).</summary>
    public abstract decimal CalculateDiscount(IReadOnlyList<IPricedLine> lines, DateTime orderTime, DateTime pickup);

    /// <summary>Dollars of fees added after the discount (zero when the rule does not apply).</summary>
    public abstract decimal CalculateFees(DateTime orderTime, DateTime pickup);
}
