namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>What every customer, guest or account holder, has in common.</summary>
public class Customer
{
    public Customer(string name, string phone, string? email = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A customer needs a name.", nameof(name));
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("A customer needs a phone number.", nameof(phone));

        Name = name.Trim();
        Phone = phone.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
    }

    public string Name { get; }
    public string Phone { get; }
    public string? Email { get; }
}
