namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>Money helpers. All money in this app is decimal, never float or double.</summary>
public static class Money
{
    /// <summary>
    /// Rounds to the nearest cent, with exact halves going up (4.2925 to 4.29, 96.565 to 96.57).
    /// C#'s default would round halves to the even digit, which would make 96.565 become 96.56.
    /// Call this only when displaying or saving, never in the middle of a calculation.
    /// </summary>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
