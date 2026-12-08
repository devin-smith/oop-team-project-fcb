using System.Text.Json.Serialization;

namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>
/// A customer who chose to create an account. Inherits name, phone and email from <see cref="Customer"/>
/// and adds the saved password. The password itself is never stored: only a salted hash.
/// </summary>
public class AccountCustomer : Customer
{
    [JsonConstructor]
    public AccountCustomer(string name, string phone, string email, string passwordHash, string passwordSalt, DateTime createdAt)
        : base(name, phone, email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("An account needs an email address.", nameof(email));
        if (string.IsNullOrWhiteSpace(passwordHash) || string.IsNullOrWhiteSpace(passwordSalt))
            throw new ArgumentException("An account needs a password hash and salt.", nameof(passwordHash));

        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        CreatedAt = createdAt;
    }

    public string PasswordHash { get; }
    public string PasswordSalt { get; }
    public DateTime CreatedAt { get; }
}
