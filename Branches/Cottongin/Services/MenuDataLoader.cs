using System.Text.Json;
using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Reads Data/menu.json (copied next to the program). Season dates and prices live in that file, not in code.
/// A missing or damaged file never crashes the app: you get whatever loaded plus a friendly message.
/// </summary>
public static class MenuDataLoader
{
    public static string DefaultPath => Path.Combine(AppContext.BaseDirectory, "Data", "menu.json");

    public static List<Product> Load(out string? error, string? path = null)
    {
        path ??= DefaultPath;
        var products = new List<Product>();
        error = null;

        if (!File.Exists(path))
        {
            error = "The menu file could not be found, so the menu is empty. Please tell the baker.";
            return products;
        }

        MenuFile? file;
        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            file = JsonSerializer.Deserialize<MenuFile>(File.ReadAllText(path), options);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            error = "The menu file could not be read, so the menu is empty. Please tell the baker.";
            return products;
        }

        var categories = new Dictionary<string, Category>(StringComparer.OrdinalIgnoreCase);
        var skipped = new List<string>();

        foreach (var record in file?.Items ?? new List<MenuRecord>())
        {
            try
            {
                var categoryName = record.Category ?? "";
                if (!categories.TryGetValue(categoryName, out var category))
                {
                    category = new Category(categoryName);
                    categories[categoryName] = category;
                }

                if (!string.IsNullOrWhiteSpace(record.SeasonStart) && !string.IsNullOrWhiteSpace(record.SeasonEnd))
                {
                    products.Add(new SeasonalProduct(record.Id ?? "", record.Name ?? "", record.Description, category,
                        record.Price, SeasonDate.Parse(record.SeasonStart), SeasonDate.Parse(record.SeasonEnd), record.Active));
                }
                else
                {
                    products.Add(new RegularProduct(record.Id ?? "", record.Name ?? "", record.Description, category,
                        record.Price, record.Active));
                }
            }
            catch (Exception ex) when (ex is ArgumentException or FormatException)
            {
                skipped.Add(string.IsNullOrWhiteSpace(record.Name) ? "(unnamed item)" : record.Name);
            }
        }

        if (skipped.Count > 0)
            error = "Some menu items could not be loaded: " + string.Join(", ", skipped) + ".";

        return products;
    }

    // Shapes that match the JSON file. They are only used while loading.
    private class MenuFile
    {
        public List<MenuRecord>? Items { get; set; }
    }

    private class MenuRecord
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public bool Active { get; set; } = true;
        public string? SeasonStart { get; set; }
        public string? SeasonEnd { get; set; }
    }
}
