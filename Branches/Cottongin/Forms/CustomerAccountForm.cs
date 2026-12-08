using FountainCityBakery.Branches.Cottongin.Models;
using FountainCityBakery.Branches.Cottongin.Services;

namespace FountainCityBakery.Branches.Cottongin.Forms;

/// <summary>
/// Create an account, sign in or out, and see past orders. This form only collects what was typed and shows
/// the message AccountService returns; every check (name, email, phone, password, duplicate email) is made
/// by the services. Layout and colors are in CustomerAccountForm.Designer.cs.
/// </summary>
public partial class CustomerAccountForm : Form
{
    private readonly bool _startWithCreate;

    // The designer needs a form with no required constructor arguments.
    public CustomerAccountForm() : this(false)
    {
    }

    public CustomerAccountForm(bool startWithCreate)
    {
        InitializeComponent();
        UiScale.FitColumns(lvHistory, 5, 4, 3, 3);
        _startWithCreate = startWithCreate;
        if (UiScale.IsDesigning) return;   // let the Visual Studio Designer open this form
        UiScale.ShowTestClock(this);

        Shown += (_, _) => ActiveControl = _startWithCreate ? txtNewName : txtLoginEmail;
        RefreshAccountView();
    }

    private void btnSignIn_Click(object? sender, EventArgs e)
    {
        var result = AppServices.Accounts.SignIn(txtLoginEmail.Text, txtLoginPassword.Text);
        lblMessage.Text = result.Message;

        if (result.Success)
            txtLoginPassword.Clear();

        RefreshAccountView();
    }

    private void btnSignOut_Click(object? sender, EventArgs e)
    {
        AppServices.Accounts.SignOut();
        txtLoginEmail.Clear();
        txtLoginPassword.Clear();
        lblMessage.Text = "You have signed out.";
        RefreshAccountView();
    }

    private void btnCreate_Click(object? sender, EventArgs e)
    {
        var result = AppServices.Accounts.Create(txtNewName.Text, txtNewEmail.Text, txtNewPhone.Text, txtNewPassword.Text);
        lblMessage.Text = result.Message;

        if (result.Success)
        {
            txtNewName.Clear();
            txtNewEmail.Clear();
            txtNewPhone.Clear();
            txtNewPassword.Clear();
        }

        RefreshAccountView();
    }

    /// <summary>Shows the past-orders list for whoever is signed in, and enables Sign Out only when someone is.</summary>
    private void RefreshAccountView()
    {
        lvHistory.Items.Clear();
        var customer = AppServices.Accounts.CurrentCustomer;

        btnSignOut.Enabled = customer != null;

        if (customer == null)
        {
            lblHistoryTitle.Text = "Sign in to see your past orders";
            return;
        }

        lblHistoryTitle.Text = $"Past orders for {customer.Name}";
        foreach (var order in AppServices.Orders.GetHistory(customer.Email!))
        {
            lvHistory.Items.Add(new ListViewItem(new[]
            {
                order.ConfirmationNumber,
                order.Pickup.Start.ToString("ddd MMM d, h:mm tt"),
                order.Status.ToDisplayText(),
                order.Total.ToString("C")
            }));
        }
    }

    private void btnBack_Click(object? sender, EventArgs e) => Close();

    private void btnGuest_Click(object? sender, EventArgs e) => NavigationService.Open(this, new CustomerOrderForm());
}
