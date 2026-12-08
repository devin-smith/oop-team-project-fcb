namespace FountainCityBakery.Branches.Cottongin.Models;

public enum SlotState
{
    Open,
    Full,
    TooSoon
}

/// <summary>One pickup time slot and whether a customer can choose it. Its text is what the list box shows.</summary>
public record SlotAvailability(DateTime Start, int Booked, int Capacity, SlotState State)
{
    public override string ToString()
    {
        string time = Start.ToString("h:mm tt");
        return State switch
        {
            SlotState.Full => $"{time}  (full)",
            SlotState.TooSoon => $"{time}  (too soon)",
            _ => time
        };
    }
}
