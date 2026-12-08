using System.Security.Cryptography;
using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Creates accounts, signs customers in and out, and stores passwords as salted hashes (never plain text).
/// Email addresses are unique regardless of upper or lower case.
/// </summary>
public class AccountService
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;

    private readonly DataStore _store;
    private readonly List<AccountCustomer> _accounts;

    public AccountService(DataStore store, List<AccountCustomer> accounts)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
    }

    /// <summary>The signed-in customer, or null for a guest.</summary>
    public AccountCustomer? CurrentCustomer { get; private set; }

    public bool IsSignedIn => CurrentCustomer != null;

    public ServiceResult Create(string? name, string? email, string? phone, string? password, bool signIn = true)
    {
        foreach (var check in new[]
        {
            ValidationService.ValidateName(name),
            ValidationService.ValidateEmail(email),
            ValidationService.ValidatePhone(phone),
            ValidationService.ValidatePassword(password)
        })
        {
            if (!check.Success)
                return check;
        }

        string cleanEmail = email!.Trim();
        if (FindByEmail(cleanEmail) != null)
            return ServiceResult.Fail("An account with that email already exists. Please sign in instead.");

        // A new random salt for every account means two people with the same password get different hashes.
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        string hash = Hash(password!, salt);

        var account = new AccountCustomer(name!.Trim(), ValidationService.FormatPhone(phone), cleanEmail,
            hash, Convert.ToBase64String(salt), DateTime.Now);

        _accounts.Add(account);
        var saved = _store.SaveCustomers(_accounts);
        if (!saved.Success)
        {
            _accounts.Remove(account);
            return saved;
        }

        if (signIn)
            CurrentCustomer = account;

        return ServiceResult.Ok(signIn
            ? $"Your account is ready, {account.Name}. You are signed in."
            : "Account created.");
    }

    public ServiceResult SignIn(string? email, string? password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            return ServiceResult.Fail("Please enter your email and password.");

        var account = FindByEmail(email.Trim());

        // The same message for "no such email" and "wrong password" so the screen never reveals which emails exist.
        if (account == null || !PasswordMatches(account, password))
            return ServiceResult.Fail("That email and password do not match. Please try again.");

        CurrentCustomer = account;
        return ServiceResult.Ok($"Welcome back, {account.Name}!");
    }

    public void SignOut() => CurrentCustomer = null;

    private AccountCustomer? FindByEmail(string email) =>
        _accounts.FirstOrDefault(a => string.Equals(a.Email, email, StringComparison.OrdinalIgnoreCase));

    private static string Hash(string password, byte[] salt) =>
        Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize));

    private static bool PasswordMatches(AccountCustomer account, string password)
    {
        byte[] salt = Convert.FromBase64String(account.PasswordSalt);
        byte[] expected = Convert.FromBase64String(account.PasswordHash);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

        // Compares every byte even after a mismatch, so timing does not leak how close a guess was.
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}
