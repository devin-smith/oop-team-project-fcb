using FountainCityBakery.Branches.Cottongin.Services;

namespace FountainCityBakery.Branches.Cottongin.Forms;

/// <summary>
/// Baker (administrator) login prototype. Real authentication arrives in Phase 4 (see AdminAuthService).
/// Layout and colors are in AdminLoginForm.Designer.cs, so edit them with the Visual Studio Designer.
/// </summary>
public partial class AdminLoginForm : Form
{
    public AdminLoginForm()
    {
        InitializeComponent();
        
        if (UiScale.IsDesigning) return;   // keep the Visual Studio Designer working
    AppServices.EnsureInitialized();
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        var result = AppServices.AdminAuth.SignIn(txtUsername.Text, txtPassword.Text);
        txtPassword.Clear();

        if (!result.Success)
        {
            lblNote.Text = result.Message;
            txtPassword.Focus();
            return;
        }

        lblNote.Text = "";
        txtUsername.Clear();
        NavigationService.Open(this, new AdminConsoleForm());
    }

    private void btnBack_Click(object? sender, EventArgs e) => Close();
}
