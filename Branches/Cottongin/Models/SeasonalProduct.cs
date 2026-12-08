namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// A product that is only orderable during its season (for example the pumpkin swirl bread loaf,
/// October 1 to November 30). The season dates come from the menu data file, never from a form.
/// </summary>
public class SeasonalProduct : Product
{
    public SeasonalProduct(string id, string name, string? description, Category category, decimal price,
        SeasonDate seasonStart, SeasonDate seasonEnd, bool isActive = true)
        : base(id, name, description, category, price, isActive)
    {
        SeasonStart = seasonStart;
        SeasonEnd = seasonEnd;
    }

    public SeasonDate SeasonStart { get; }
    public SeasonDate SeasonEnd { get; }

    /// <summary>True for seasons such as Nov 15 to Jan 5 that run over New Year.</summary>
    public bool CrossesNewYear => SeasonStart.CompareTo(SeasonEnd) > 0;

    protected override bool IsOfferedOn(DateTime date)
    {
        var day = SeasonDate.From(date);

        // Normal season (start comes before end in the calendar year): the day must be between the two.
        if (!CrossesNewYear)
            return day.CompareTo(SeasonStart) >= 0 && day.CompareTo(SeasonEnd) <= 0;

        // Season that crosses New Year: the day is in season if it is after the start OR before the end.
        return day.CompareTo(SeasonStart) >= 0 || day.CompareTo(SeasonEnd) <= 0;
    }
}
