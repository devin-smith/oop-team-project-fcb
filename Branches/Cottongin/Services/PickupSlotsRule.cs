using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// O3 Pickup slots. Closed Mondays. Sunday 7:00 a.m. to 1:00 p.m.; other days 7:00 a.m. to 5:30 p.m.
/// Pickups are in 30-minute slots and at most four orders may share a slot.
/// A slot is listed by its START time, so Sunday's last slot starts at 12:30 and weekdays' at 5:00.
/// </summary>
public class PickupSlotsRule : OperationsRule
{
    private readonly SchedulingSettings _settings;

    public PickupSlotsRule(SchedulingSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public override string Label => "O3 Pickup slots";

    public override int CapacityPerSlot => _settings.MaxOrdersPerSlot;

    public override string? GetClosedReason(DateTime date)
    {
        bool closed = _settings.ClosedDays.Contains(date.DayOfWeek.ToString(), StringComparer.OrdinalIgnoreCase);
        return closed ? $"We are closed on {date.DayOfWeek}s." : null;
    }

    public override IReadOnlyList<DateTime> GetSlotStarts(DateTime date)
    {
        var slots = new List<DateTime>();
        if (GetClosedReason(date) != null)
            return slots;

        bool sunday = date.DayOfWeek == DayOfWeek.Sunday;
        TimeSpan open = TimeSpan.Parse(sunday ? _settings.SundayOpen : _settings.WeekdayOpen);
        TimeSpan close = TimeSpan.Parse(sunday ? _settings.SundayClose : _settings.WeekdayClose);
        TimeSpan length = TimeSpan.FromMinutes(_settings.SlotMinutes);

        // A slot only counts if it fits completely before closing time.
        for (TimeSpan start = open; start + length <= close; start += length)
            slots.Add(date.Date + start);

        return slots;
    }
}
