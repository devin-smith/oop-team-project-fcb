using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Prices a cart or an order. It never touches a form or control. The steps, in the order the assignment gives:
/// line totals, subtotal, discount, then fees, then tax on (discounted subtotal + fees), then total.
/// Nothing is rounded here; callers round with <see cref="PriceBreakdown.Rounded"/> when showing or saving.
/// </summary>
public class PricingService
{
    private readonly AppSettings _settings;
    private readonly PricingRule _rule;

    /// <param name="rule">The variant's pricing rule. Defaults to P5 Plan ahead.</param>
    public PricingService(AppSettings settings, PricingRule? rule = null)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _rule = rule ?? new PlanAheadPricingRule(settings.Pricing);
    }

    public string RuleLabel => _rule.Label;

    public PriceBreakdown Calculate(IEnumerable<IPricedLine> lines, DateTime orderTime, DateTime pickup)
    {
        var lineList = lines.ToList();

        decimal subtotal = lineList.Sum(line => line.LineTotal);

        // A discount can never take more than the whole subtotal.
        decimal discount = Math.Min(_rule.CalculateDiscount(lineList, orderTime, pickup), subtotal);
        decimal fees = _rule.CalculateFees(orderTime, pickup);

        decimal taxable = subtotal - discount + fees;
        decimal tax = taxable * _settings.TaxRate;

        return new PriceBreakdown(subtotal, discount, fees, tax, taxable + tax);
    }
}
