using System.Security.Cryptography;
using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Checks the baker's username and password for the admin console. The password is never stored: settings.json
/// holds a salt and a hash, and sign-in hashes what was typed and compares the two (same method as customer accounts).
/// The login screen only shows the message this service returns.
/// </summary>
public class AdminAuthService
{
    private const int Iterations = 100_000;
    private const int HashSize = 32;

    private readonly AdminSettings _settings;

    public AdminAuthService(AdminSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public Administrator? CurrentAdmin { get; private set; }

    public bool IsSignedIn => CurrentAdmin != null;

    public ServiceResult SignIn(string? username, string? password)
    {
        // The same message for a wrong username or a wrong password, so nobody can learn which one was right.
        const string failed = "That username or password is not correct.";

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            return ServiceResult.Fail("Please enter your username and password.");

        // Usernames ignore capital letters; passwords do not.
        bool usernameMatches = string.Equals(username.Trim(), _settings.Username, StringComparison.OrdinalIgnoreCase);
        if (!usernameMatches || !PasswordMatches(password))
            return ServiceResult.Fail(failed);

        CurrentAdmin = new Administrator(_settings.Username);
        return ServiceResult.Ok();
    }

    public void SignOut() => CurrentAdmin = null;

    private bool PasswordMatches(string password)
    {
        try
        {
            byte[] salt = Convert.FromBase64String(_settings.PasswordSalt);
            byte[] expected = Convert.FromBase64String(_settings.PasswordHash);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        }
        catch (FormatException)
        {
            return false;   // missing or damaged admin settings: nobody can sign in
        }
    }
}
