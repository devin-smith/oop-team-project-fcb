using FountainCityBakery.Branches.Cottongin.Models;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// The one place the forms ask for services. Program.cs calls <see cref="Initialize"/> once at startup, which
/// loads the settings and data and creates every service. Forms then read what they need from here and show
/// the results; they never create services or decide business rules themselves.
/// </summary>
public static class AppServices
{
    public static AppSettings Settings { get; private set; } = new();
    public static IClock Clock { get; private set; } = new SystemClock();
    public static DataStore Store { get; private set; } = new();
    public static MenuService Menu { get; private set; } = new(Array.Empty<Product>());
    public static PricingService Pricing { get; private set; } = new(new AppSettings());
    public static SchedulingService Scheduling { get; private set; } = new(new AppSettings());
    public static AccountService Accounts { get; private set; } = null!;
    public static OrderService Orders { get; private set; } = null!;
    public static AdminAuthService AdminAuth { get; private set; } = new(new AdminSettings());

    /// <summary>Friendly text about any data file that could not be loaded, or null when everything loaded.</summary>
    public static string? StartupMessage { get; private set; }

    public static bool IsTestClock => Clock is FixedClock;
    private static bool _started;

/// <summary>Starts the services the first time any form needs them.</summary>
     public static void EnsureInitialized()
     {
    if (_started) return;
    Initialize();
     }
    public static void Initialize()
    {
        var problems = new List<string>();
        void Note(string? message)
        {
            if (message != null) problems.Add(message);
        }

        Store = new DataStore();

        Settings = Store.LoadSettings(out string? settingsError);
        Note(settingsError);

        Clock = Settings.TestClock.Enabled ? (IClock)new FixedClock(Settings.TestClock.Now) : new SystemClock();

        Menu = new MenuService(Store.LoadMenu(out string? menuError));
        Note(menuError);

        Pricing = new PricingService(Settings, new PlanAheadPricingRule(Settings.Pricing));
        Scheduling = new SchedulingService(Settings, new PickupSlotsRule(Settings.Scheduling));

        var customers = Store.LoadCustomers(out string? customersError);
        Note(customersError);
        var orders = Store.LoadOrders(out string? ordersError);
        Note(ordersError);

        AdminAuth = new AdminAuthService(Settings.Admin);
        Accounts = new AccountService(Store, customers);
        Orders = new OrderService(Store, orders, Pricing, Scheduling, Clock);

        SeedData.Ensure(Store, Accounts, Orders, Menu, Pricing);

        StartupMessage = problems.Count == 0 ? null : string.Join(" ", problems);

        _started = true;
    }
}
