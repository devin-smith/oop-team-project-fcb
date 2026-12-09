namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// The customer's shopping cart. It only holds lines and adds them up; the rules about what may be added
/// (availability, quantity limits) live in CartService.
/// </summary>
public class Cart
{
    private readonly List<CartLine> _lines = new();

    public IReadOnlyList<CartLine> Lines => _lines;
    public bool IsEmpty => _lines.Count == 0;

    /// <summary>Total number of items (all quantities added together).</summary>
    public int ItemCount => _lines.Sum(line => line.Quantity);

    /// <summary>Sum of the line totals. Not rounded here; rounding happens only when displaying or saving.</summary>
    public decimal Subtotal => _lines.Sum(line => line.LineTotal);

    public CartLine? Find(string productId) => _lines.FirstOrDefault(line => line.Product.Id == productId);

    public void AddLine(CartLine line) => _lines.Add(line);

    public bool RemoveLine(CartLine line) => _lines.Remove(line);

    public void Clear() => _lines.Clear();
}
