namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// What a service returns when a customer action might fail: whether it worked, plus a friendly
/// plain-language message the form can show as is. Forms display the message; they never decide.
/// </summary>
public record ServiceResult(bool Success, string Message)
{
    public static ServiceResult Ok(string message = "") => new(true, message);

    public static ServiceResult Fail(string message) => new(false, message);
}
