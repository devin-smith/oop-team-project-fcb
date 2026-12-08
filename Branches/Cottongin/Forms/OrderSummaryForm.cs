using FountainCityBakery.Branches.Cottongin.Models;
using FountainCityBakery.Branches.Cottongin.Services;

namespace FountainCityBakery.Branches.Cottongin.Forms;

/// <summary>
/// Order summary: shows the lines, discount, fees, tax and total, lets the customer pick a pickup time and
/// enter notes, places the order, and shows the confirmation. The numbers come from PricingService, the
/// available times from SchedulingService, and the saving from OrderService; this form only displays them.
/// Layout and colors are in OrderSummaryForm.Designer.cs.
/// </summary>
public partial class OrderSummaryForm : Form
{
    private readonly Cart _cart;
    private readonly DateTime _pickupDate;
    private bool _loadingSlots;

    // The designer needs a form with no required constructor arguments.
    public OrderSummaryForm() : this(new Cart(), DateTime.Today)
    {
    }

    public OrderSummaryForm(Cart cart, DateTime pickupDate)
    {
        InitializeComponent();
        UiScale.FitColumns(lvLines, 5, 2, 3, 3);
        _cart = cart;
        _pickupDate = pickupDate.Date;
        if (UiScale.IsDesigning) return;   // let the Visual Studio Designer open this form
        UiScale.ShowTestClock(this);

        lblPickupDate.Text = $"Pickup date: {_pickupDate:dddd, MMMM d}";
        lblTaxCaption.Text = $"Tax ({AppServices.Settings.TaxRate:P1})";

        FillLines();
        FillCustomer();

        // The test clock lets the hand-calculated test rows run with their exact order times.
        if (AppServices.Clock is FixedClock fixedClock)
        {
            lblTestClock.Visible = true;
            dtpTestClock.Visible = true;
            dtpTestClock.Value = fixedClock.Now;
        }

        RefreshSlots();
        ShowPrice();
    }

    private SlotAvailability? SelectedSlot => cboPickupTime.SelectedItem as SlotAvailability;

    // ---------- Filling the screen ----------

    private void FillLines()
    {
        foreach (var line in _cart.Lines)
        {
            lvLines.Items.Add(new ListViewItem(new[]
            {
                line.ProductName,
                line.Quantity.ToString(),
                line.UnitPrice.ToString("C"),
                line.LineTotal.ToString("C")
            }));
        }
    }

    /// <summary>A signed-in customer's name and phone fill in automatically; a guest types them.</summary>
    private void FillCustomer()
    {
        if (AppServices.Accounts.CurrentCustomer is not { } customer)
            return;

        txtName.Text = customer.Name;
        txtPhone.Text = customer.Phone;
        txtName.ReadOnly = true;
        txtPhone.ReadOnly = true;
        lblNameCaption.Text = "Your name (from your account)";
        lblPhoneCaption.Text = "Phone number (from your account)";
    }

    /// <summary>Lists the pickup times for the chosen date. Full or too-soon times are shown but cannot be picked.</summary>
    private void RefreshSlots()
    {
        _loadingSlots = true;
        cboPickupTime.Items.Clear();

        DateTime now = AppServices.Clock.Now;
        var dateCheck = AppServices.Scheduling.CheckDate(_pickupDate, now);

        if (!dateCheck.Success)
        {
            lblMessage.Text = dateCheck.Message + " Use Back to Edit to change the date.";
        }
        else
        {
            foreach (var slot in AppServices.Scheduling.GetSlots(_pickupDate, now, AppServices.Orders.AllOrders))
                cboPickupTime.Items.Add(slot);

            lblMessage.Text = "Please choose a pickup time.";
        }

        _loadingSlots = false;
    }

    /// <summary>Shows the price once a pickup time is chosen (the plan-ahead rule needs the exact time).</summary>
    private void ShowPrice()
    {
        decimal rawSubtotal = _cart.Lines.Sum(line => line.LineTotal);
        lblSubtotalValue.Text = Money.Round(rawSubtotal).ToString("C");

        var slot = SelectedSlot;
        if (slot == null)
        {
            lblDiscountValue.Text = "";
            lblFeesValue.Text = "";
            lblTaxValue.Text = "";
            lblTotalValue.Text = "Choose a time";
            return;
        }

        PriceBreakdown price = AppServices.Pricing.Calculate(_cart.Lines, AppServices.Clock.Now, slot.Start).Rounded();

        lblSubtotalValue.Text = price.Subtotal.ToString("C");
        lblDiscountValue.Text = price.Discount > 0 ? "-" + price.Discount.ToString("C") : price.Discount.ToString("C");
        lblFeesValue.Text = price.Fees.ToString("C");
        lblTaxValue.Text = price.Tax.ToString("C");
        lblTotalValue.Text = price.Total.ToString("C");
    }

    // ---------- Events ----------

    private void cboPickupTime_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_loadingSlots) return;

        var slot = SelectedSlot;
        if (slot != null && slot.State != SlotState.Open)
        {
            // A full or too-soon time cannot be selected: show the reason and clear the choice.
            var check = AppServices.Scheduling.ValidatePickup(slot.Start, AppServices.Clock.Now, AppServices.Orders.AllOrders);
            lblMessage.Text = check.Message;

            _loadingSlots = true;
            cboPickupTime.SelectedIndex = -1;
            _loadingSlots = false;
        }
        else if (slot != null)
        {
            lblMessage.Text = "";
        }

        ShowPrice();
    }

    private void dtpTestClock_ValueChanged(object? sender, EventArgs e)
    {
        if (AppServices.Clock is not FixedClock fixedClock) return;

        fixedClock.Now = dtpTestClock.Value;
        UiScale.ShowTestClock(this);
        RefreshSlots();
        ShowPrice();
    }

    private void btnPlaceOrder_Click(object? sender, EventArgs e)
    {
        var slot = SelectedSlot;
        if (slot == null)
        {
            lblMessage.Text = "Please choose a pickup time first.";
            return;
        }

        var result = AppServices.Orders.Place(_cart.Lines, txtName.Text, txtPhone.Text,
            AppServices.Accounts.CurrentCustomer, slot.Start, txtNotes.Text);

        if (!result.Success)
        {
            // The slot may have just filled up, so reload the list and then show the reason.
            RefreshSlots();
            ShowPrice();
            lblMessage.Text = result.Message;
            return;
        }

        ShowConfirmation(result.Order!);
    }

    private void ShowConfirmation(Order order)
    {
        lblConfirmNumber.Text = order.ConfirmationNumber;
        lblConfirmDetails.Text =
            $"Pickup: {order.Pickup}\n" +
            $"Status: {order.Status.ToDisplayText()}\n" +
            $"Total: {order.Total:C}\n\n" +
            "Please keep your confirmation number. We cannot wait to see you!";

        // Stop a second click from placing the same order twice.
        btnPlaceOrder.Enabled = false;
        btnBackToEdit.Enabled = false;

        pnlConfirmation.Visible = true;
        pnlConfirmation.BringToFront();
    }

    private void btnConfirmDone_Click(object? sender, EventArgs e) => NavigationService.ReturnToWelcome();

    private void btnBackToEdit_Click(object? sender, EventArgs e) => Close();
}
