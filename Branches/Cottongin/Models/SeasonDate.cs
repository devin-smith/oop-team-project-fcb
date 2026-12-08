namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// A month and day with no year, such as 10-01. Seasons repeat every year, so the menu data stores
/// season dates this way instead of as full dates.
/// </summary>
public readonly struct SeasonDate : IComparable<SeasonDate>
{
    public SeasonDate(int month, int day)
    {
        // Year 2000 is a leap year, so February 29 counts as valid.
        if (month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(2000, month))
            throw new ArgumentException($"{month}-{day} is not a valid month and day.");

        Month = month;
        Day = day;
    }

    public int Month { get; }
    public int Day { get; }

    public static SeasonDate From(DateTime date) => new(date.Month, date.Day);

    /// <summary>Reads text in the form MM-dd, for example "10-01".</summary>
    public static SeasonDate Parse(string text)
    {
        var parts = (text ?? "").Split('-');
        if (parts.Length != 2 || !int.TryParse(parts[0], out var month) || !int.TryParse(parts[1], out var day))
            throw new FormatException($"Season date \"{text}\" must look like MM-dd, for example 10-01.");

        return new SeasonDate(month, day);
    }

    // Month first, then day, so 11-30 is later than 10-01 and 01-05 is earlier than 11-15.
    public int CompareTo(SeasonDate other) => (Month * 100 + Day).CompareTo(other.Month * 100 + other.Day);

    public override string ToString() => $"{Month:00}-{Day:00}";
}
