using FountainCityBakery.Branches.Cottongin.Models;
using FountainCityBakery.Branches.Cottongin.Services;

namespace FountainCityBakery.Branches.Cottongin.Forms;

/// <summary>
/// Baker console layout prototype using sample data only (the real data arrives in Phase 4).
/// Layout and colors are in AdminConsoleForm.Designer.cs, so edit them with the Visual Studio Designer.
/// </summary>
public partial class AdminConsoleForm : Form
{
    public AdminConsoleForm()
    {
        InitializeComponent();
        if (UiScale.IsDesigning) return;   // let the Visual Studio Designer open this form

        // Only a signed-in baker may see the console.
        if (!AppServices.AdminAuth.IsSignedIn)
        {
            Load += (_, _) => Close();
            return;
        }

        cboStatus.Items.Add("All");
        foreach (string name in Enum.GetNames<OrderStatus>())
            cboStatus.Items.Add(name);
        cboStatus.SelectedIndex = 0;

        AddRow(lvOrders, "1001", "Sample Customer", "Fri", nameof(OrderStatus.Received), "Tree nuts");
        AddRow(lvOrders, "1002", "Church Bake Sale", "Sat", nameof(OrderStatus.Baking), "None");
        AddRow(lvOrders, "1003", "Cafe Order", "Mon", nameof(OrderStatus.Ready), "None");

        // Rows with an allergy stand out so they are never missed.
        lvOrders.Items[0].ForeColor = Color.White;
        lvOrders.Items[0].BackColor = Color.FromArgb(184, 84, 36);

        AddRow(lvProducts, "Sourdough Loaf", "$8.00", "Yes");
        AddRow(lvProducts, "Cinnamon Rolls (dozen)", "$18.00", "Yes");
        AddRow(lvProducts, "Pumpkin Swirl Bread Loaf", "$8.50", "Yes");
        AddRow(lvProducts, "Birthday Cake", "$45.00", "No");

        AddRow(lvCustomers, "Sample Customer", "Account", "(555) 555-0123", "Tree nuts");
        AddRow(lvCustomers, "Guest Order", "Guest", "(555) 555-0199", "None");

        UiScale.FitColumns(lvOrders, 2, 4, 3, 3, 4);
        UiScale.FitColumns(lvProducts, 5, 2, 2);
        UiScale.FitColumns(lvCustomers, 4, 2, 3, 4);
    }

    private static void AddRow(ListView list, params string[] cells) => list.Items.Add(new ListViewItem(cells));

    private void btnToggle_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Product availability will be saved in Phase 4.", "Coming in Phase 4",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnLogOut_Click(object? sender, EventArgs e)
    {
        AppServices.AdminAuth.SignOut();
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        // Closing the window also signs the baker out.
        AppServices.AdminAuth.SignOut();
        base.OnFormClosed(e);
    }
}
