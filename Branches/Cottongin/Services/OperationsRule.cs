namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Abstract base for the one operations rule a bakery variant uses. SchedulingService does the checks every
/// variant shares (24-hour minimum, 30-day maximum, blocked holidays) and asks the rule how that variant
/// opens, closes, and limits pickups. Each variant overrides these members.
/// </summary>
public abstract class OperationsRule
{
    public abstract string Label { get; }

    /// <summary>The most orders allowed in one pickup slot.</summary>
    public abstract int CapacityPerSlot { get; }

    /// <summary>Why the bakery is closed on this date, or null when it is open.</summary>
    public abstract string? GetClosedReason(DateTime date);

    /// <summary>Start time of every pickup slot on this date (empty when closed).</summary>
    public abstract IReadOnlyList<DateTime> GetSlotStarts(DateTime date);
}
