using System.Text.Json.Serialization;

namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// The date and time a customer will collect an order. Seconds are dropped, so a time such as 2:00 PM
/// always compares equal to the 2:00 PM slot. Which times are allowed is decided by SchedulingService.
/// </summary>
public class PickupTime
{
    [JsonConstructor]
    public PickupTime(DateTime start)
    {
        if (start == default)
            throw new ArgumentException("A pickup time is required.", nameof(start));

        Start = new DateTime(start.Year, start.Month, start.Day, start.Hour, start.Minute, 0);
    }

    public DateTime Start { get; }

    [JsonIgnore]
    public DateTime Date => Start.Date;

    public override string ToString() => Start.ToString("ddd, MMM d 'at' h:mm tt");
}
