using System.Text.Json;
using System.Text.Json.Serialization;
using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Saves and loads everything as JSON so data survives closing the app.
/// Menu and settings ship with the program (Data/menu.json, Data/settings.json) and are read from there.
/// Customer accounts and orders change while the bakery runs, so they are saved in the user's own data folder
/// (AppData\Local\OliveBranchBakes), which a rebuild of the project never overwrites.
/// A missing or damaged file never crashes the app: callers get a friendly message instead.
/// </summary>
public class DataStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public DataStore(string? userDataFolder = null)
    {
        UserDataFolder = userDataFolder ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OliveBranchBakes");
    }

    public string UserDataFolder { get; }

    private string CustomersPath => Path.Combine(UserDataFolder, "customers.json");
    private string OrdersPath => Path.Combine(UserDataFolder, "orders.json");

    /// <summary>False the very first time the app runs, which is when sample data is created.</summary>
    public bool HasSavedData => File.Exists(CustomersPath) && File.Exists(OrdersPath);

    public AppSettings LoadSettings(out string? error)
    {
        error = null;
        string path = Path.Combine(AppContext.BaseDirectory, "Data", "settings.json");

        if (!File.Exists(path))
        {
            error = "The settings file was not found, so standard bakery settings are being used.";
            return new AppSettings();
        }

        try
        {
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path), Options) ?? new AppSettings();
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            error = "The settings file could not be read, so standard bakery settings are being used.";
            return new AppSettings();
        }
    }

    public List<Product> LoadMenu(out string? error) => MenuDataLoader.Load(out error);

    public List<AccountCustomer> LoadCustomers(out string? error) =>
        LoadList<AccountCustomer>(CustomersPath, "customer accounts", out error);

    public List<Order> LoadOrders(out string? error) =>
        LoadList<Order>(OrdersPath, "saved orders", out error);

    public ServiceResult SaveCustomers(IEnumerable<AccountCustomer> customers) => SaveList(CustomersPath, customers);

    public ServiceResult SaveOrders(IEnumerable<Order> orders) => SaveList(OrdersPath, orders);

    private static List<T> LoadList<T>(string path, string what, out string? error)
    {
        error = null;
        if (!File.Exists(path))
            return new List<T>();

        try
        {
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), Options) ?? new List<T>();
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or ArgumentException)
        {
            error = $"The {what} file could not be read, so a backup copy was made and the app started without it.";
            try { File.Copy(path, path + ".bak", true); }
            catch (IOException) { /* the backup is a courtesy; keep going */ }
            return new List<T>();
        }
    }

    private ServiceResult SaveList<T>(string path, IEnumerable<T> items)
    {
        try
        {
            Directory.CreateDirectory(UserDataFolder);

            // Write to a temporary file first, then swap it in, so a crash mid-save cannot leave a half-written file.
            string temp = path + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(items.ToList(), Options));
            File.Move(temp, path, overwrite: true);
            return ServiceResult.Ok();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return ServiceResult.Fail("We could not save your information. Please check that the disk has space and try again.");
        }
    }
}
