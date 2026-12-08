using FountainCityBakery.Branches.Cottongin.Services;

namespace FountainCityBakery.Branches.Cottongin.Forms;

/// <summary>
/// Home screen: guest order, sign in, create account, and the Administrator button (Phase 4).
/// Layout and colors are in WelcomeForm.Designer.cs.
/// </summary>
public partial class WelcomeForm : Form
{
    public WelcomeForm()
    {
        InitializeComponent();
        if (UiScale.IsDesigning) return;   // let the Visual Studio Designer open this form
        UiScale.ShowTestClock(this);

        // Refresh the status line every time this form comes back into view (after signing in, for example).
        Activated += (_, _) => RefreshStatus();
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        var lines = new List<string>();

        if (AppServices.Accounts?.CurrentCustomer is { } customer)
            lines.Add($"Signed in as {customer.Name}.");

        if (AppServices.IsTestClock)
            lines.Add($"TEST CLOCK is on: the app thinks it is {AppServices.Clock.Now:dddd, MMM d, yyyy h:mm tt}.");

        if (AppServices.StartupMessage != null)
            lines.Add(AppServices.StartupMessage);

        lblStatus.Text = string.Join("   |   ", lines);
    }

    private void btnStartOrder_Click(object? sender, EventArgs e) => NavigationService.Open(this, new CustomerOrderForm());

    private void btnSignIn_Click(object? sender, EventArgs e) => NavigationService.Open(this, new CustomerAccountForm());

    private void btnCreateAccount_Click(object? sender, EventArgs e) => NavigationService.Open(this, new CustomerAccountForm(startWithCreate: true));

    private void btnAdmin_Click(object? sender, EventArgs e) => NavigationService.Open(this, new AdminLoginForm());

    private void btnAbout_Click(object? sender, EventArgs e) => NavigationService.Open(this, new ProjectInfoForm());

    private void btnExit_Click(object? sender, EventArgs e) => Application.Exit();
}
