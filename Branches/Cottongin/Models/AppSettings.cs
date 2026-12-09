namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// Tax, pricing, and operations settings loaded from Data/settings.json. Keeping them in data means the
/// baker's numbers can change without touching code. The values here are only fallbacks if the file is missing.
/// </summary>
public class AppSettings
{
    public decimal TaxRate { get; set; } = 0.085m;
    public PricingSettings Pricing { get; set; } = new();
    public SchedulingSettings Scheduling { get; set; } = new();
    public TestClockSettings TestClock { get; set; } = new();
    public AdminSettings Admin { get; set; } = new();
}

/// <summary>
/// The baker's sign-in. Only a salted hash of the password is stored here, never the password itself.
/// (The salt and hash are made the same way as for customer accounts: PBKDF2, SHA-256, 100,000 rounds.)
/// </summary>
public class AdminSettings
{
    public string Username { get; set; } = "";
    public string PasswordSalt { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

/// <summary>Numbers for the P5 Plan ahead pricing rule.</summary>
public class PricingSettings
{
    /// <summary>Orders placed at least this many days before pickup get the plan-ahead discount.</summary>
    public int PlanAheadDays { get; set; } = 7;

    /// <summary>Dollars off each unit in a discounted category.</summary>
    public decimal PlanAheadDiscountPerItem { get; set; } = 0.50m;

    public List<string> PlanAheadCategories { get; set; } = new() { "Pies", "Cakes" };

    /// <summary>Orders placed less than this many hours before pickup pay the rush fee.</summary>
    public int RushFeeUnderHours { get; set; } = 48;

    public decimal RushFee { get; set; } = 5.00m;
}

/// <summary>Numbers for the O3 Pickup slots rule and the general pickup rules.</summary>
public class SchedulingSettings
{
    public List<string> ClosedDays { get; set; } = new() { "Monday" };
    public string WeekdayOpen { get; set; } = "07:00";
    public string WeekdayClose { get; set; } = "17:30";
    public string SundayOpen { get; set; } = "07:00";
    public string SundayClose { get; set; } = "13:00";
    public int SlotMinutes { get; set; } = 30;
    public int MaxOrdersPerSlot { get; set; } = 4;

    public int MinLeadHours { get; set; } = 24;
    public int MaxAdvanceDays { get; set; } = 30;

    /// <summary>Month-day text such as "12-25".</summary>
    public List<string> BlockedMonthDays { get; set; } = new() { "12-25" };
    public bool BlockThanksgiving { get; set; } = true;
}

/// <summary>
/// Lets the developer pretend it is a certain moment so the hand-calculated test rows (which need exact
/// order times) can be run live. Off by default; the app then uses the real clock.
/// </summary>
public class TestClockSettings
{
    public bool Enabled { get; set; }
    public DateTime Now { get; set; } = new(2026, 10, 27, 10, 0, 0);
}
