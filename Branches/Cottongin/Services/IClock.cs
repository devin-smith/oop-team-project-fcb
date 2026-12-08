namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// "What time is it?" as an interface. Services ask the clock instead of calling DateTime.Now directly,
/// so the app can use the real clock (<see cref="SystemClock"/>) or a pretend one (<see cref="FixedClock"/>)
/// without any service changing.
/// </summary>
public interface IClock
{
    DateTime Now { get; }
}

/// <summary>The real time.</summary>
public class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}

/// <summary>A clock that stays at whatever time it is given. Used for the hand-calculated test rows.</summary>
public class FixedClock : IClock
{
    public FixedClock(DateTime now)
    {
        Now = now;
    }

    public DateTime Now { get; set; }
}
