namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// The result of pricing a cart or order. Values are NOT rounded until <see cref="Rounded"/> is called,
/// which happens only when the figures are shown or saved.
/// </summary>
public record PriceBreakdown(decimal Subtotal, decimal Discount, decimal Fees, decimal Tax, decimal Total)
{
    public PriceBreakdown Rounded() =>
        new(Money.Round(Subtotal), Money.Round(Discount), Money.Round(Fees), Money.Round(Tax), Money.Round(Total));
}
