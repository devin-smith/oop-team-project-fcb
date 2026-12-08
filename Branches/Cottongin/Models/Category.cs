namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>A menu category such as Breads or Pies. Two categories are equal when their names match (ignoring case).</summary>
public class Category : IEquatable<Category>
{
    public Category(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A category needs a name.", nameof(name));
        Name = name.Trim();
    }

    public string Name { get; }

    public bool Equals(Category? other) =>
        other != null && string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => Equals(obj as Category);

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Name);

    public override string ToString() => Name;
}
