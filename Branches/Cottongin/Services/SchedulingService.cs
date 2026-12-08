using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Decides whether a pickup is allowed. The shared checks live here (blocked days, 24-hour minimum, 30-day
/// maximum, full slots) and the variant's opening hours, slots and capacity come from its
/// <see cref="OperationsRule"/> (O3 Pickup slots). Never touches a form.
/// </summary>
public class SchedulingService
{
    private readonly SchedulingSettings _settings;
    private readonly OperationsRule _rule;

    public SchedulingService(AppSettings settings, OperationsRule? rule = null)
    {
        _settings = (settings ?? throw new ArgumentNullException(nameof(settings))).Scheduling;
        _rule = rule ?? new PickupSlotsRule(_settings);
    }

    public string RuleLabel => _rule.Label;

    /// <summary>The soonest a customer may collect: the minimum lead time after ordering.</summary>
    public DateTime EarliestPickup(DateTime now) => now.AddHours(_settings.MinLeadHours);

    /// <summary>Checks a whole day: not a blocked holiday, open that day, not too far ahead, not already too soon.</summary>
    public ServiceResult CheckDate(DateTime date, DateTime now)
    {
        date = date.Date;

        if (IsBlockedDate(date, out string blockedName))
            return ServiceResult.Fail($"We are closed on {blockedName}. Please choose another day.");

        string? closedReason = _rule.GetClosedReason(date);
        if (closedReason != null)
            return ServiceResult.Fail($"{closedReason} Please choose another day.");

        if (date > now.Date.AddDays(_settings.MaxAdvanceDays))
            return ServiceResult.Fail($"Pickup can be at most {_settings.MaxAdvanceDays} days ahead. Please choose an earlier date.");

        var slots = _rule.GetSlotStarts(date);
        if (slots.Count > 0 && slots[^1] < EarliestPickup(now))
            return ServiceResult.Fail(TooSoonMessage(now));

        return ServiceResult.Ok();
    }

    /// <summary>Every slot on a date, marked Open, Full, or TooSoon. Empty when the whole day is not allowed.</summary>
    public IReadOnlyList<SlotAvailability> GetSlots(DateTime date, DateTime now, IEnumerable<Order> existingOrders)
    {
        var result = new List<SlotAvailability>();
        if (!CheckDate(date, now).Success)
            return result;

        DateTime earliest = EarliestPickup(now);
        var orders = existingOrders.Where(o => o.Status != OrderStatus.Cancelled).ToList();

        foreach (DateTime start in _rule.GetSlotStarts(date))
        {
            int booked = CountOrdersInSlot(start, orders);
            SlotState state = start < earliest ? SlotState.TooSoon
                            : booked >= _rule.CapacityPerSlot ? SlotState.Full
                            : SlotState.Open;
            result.Add(new SlotAvailability(start, booked, _rule.CapacityPerSlot, state));
        }

        return result;
    }

    /// <summary>The full check for one pickup time, in the order a customer would run into the problems.</summary>
    public ServiceResult ValidatePickup(DateTime pickup, DateTime now, IEnumerable<Order> existingOrders)
    {
        var dateCheck = CheckDate(pickup.Date, now);
        if (!dateCheck.Success)
            return dateCheck;

        if (!_rule.GetSlotStarts(pickup.Date).Contains(pickup))
            return ServiceResult.Fail("Please choose one of the available pickup times.");

        if (pickup < EarliestPickup(now))
            return ServiceResult.Fail(TooSoonMessage(now));

        if (pickup > now.AddDays(_settings.MaxAdvanceDays))
            return ServiceResult.Fail($"Pickup can be at most {_settings.MaxAdvanceDays} days ahead. Please choose an earlier time.");

        int booked = CountOrdersInSlot(pickup, existingOrders.Where(o => o.Status != OrderStatus.Cancelled));
        if (booked >= _rule.CapacityPerSlot)
            return ServiceResult.Fail("That pickup time is full. Please choose another time.");

        return ServiceResult.Ok();
    }

    private static int CountOrdersInSlot(DateTime slotStart, IEnumerable<Order> orders) =>
        orders.Count(o => o.Pickup.Start == slotStart);

    private string TooSoonMessage(DateTime now) =>
        $"Pickup must be at least {_settings.MinLeadHours} hours after you order. The earliest time is {EarliestPickup(now):dddd, MMMM d 'at' h:mm tt}.";

    /// <summary>Thanksgiving Day (4th Thursday of November) and any month-day in the settings, such as 12-25.</summary>
    private bool IsBlockedDate(DateTime date, out string name)
    {
        name = "";

        if (_settings.BlockThanksgiving && date == Thanksgiving(date.Year))
        {
            name = "Thanksgiving Day";
            return true;
        }

        foreach (string text in _settings.BlockedMonthDays)
        {
            var blocked = SeasonDate.Parse(text);
            if (blocked.Month == date.Month && blocked.Day == date.Day)
            {
                name = date.Month == 12 && date.Day == 25 ? "December 25" : date.ToString("MMMM d");
                return true;
            }
        }

        return false;
    }

    private static DateTime Thanksgiving(int year)
    {
        var firstOfNovember = new DateTime(year, 11, 1);
        int daysToFirstThursday = ((int)DayOfWeek.Thursday - (int)firstOfNovember.DayOfWeek + 7) % 7;
        return firstOfNovember.AddDays(daysToFirstThursday + 21);   // first Thursday + 3 weeks = fourth Thursday
    }
}
