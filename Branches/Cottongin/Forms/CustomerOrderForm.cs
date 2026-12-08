using FountainCityBakery.Branches.Cottongin.Models;
using FountainCityBakery.Branches.Cottongin.Services;

namespace FountainCityBakery.Branches.Cottongin.Forms;

/// <summary>
/// Customer ordering form: browse categories, see only what is available on the chosen pickup date,
/// build a cart, and watch the running subtotal. Layout, colors, and fonts are in
/// CustomerOrderForm.Designer.cs (Properties window). This file only collects input and shows results;
/// every decision is made by MenuService and CartService.
/// </summary>
public partial class CustomerOrderForm : Form
{
    private const string DefaultDescription = "Select an item to see its description.";

    private readonly CartService _cart = new();
    private List<Category> _shownCategories = new();
    private bool _refreshing;

    public CustomerOrderForm()
    {
        InitializeComponent();

        // Row heights and column widths do not scale on their own, so set them here.
        UiScale.SetRowHeight(lstCategories);
        UiScale.SetRowHeight(lstProducts);
        UiScale.FitColumns(lvCart, 5, 2, 3);
        if (UiScale.IsDesigning) return;   // let the Visual Studio Designer open this form
        UiScale.ShowTestClock(this);

        // Setting the date raises ValueChanged, which fills the category and menu lists.
        dtpPickup.Value = DateTime.Today.AddDays(2);
        RefreshCategories();
        RefreshCart();

        if (AppServices.StartupMessage != null)
            lblMessage.Text = AppServices.StartupMessage;
    }

    private DateTime PickupDate => dtpPickup.Value.Date;

    private Category? SelectedCategory =>
        lstCategories.SelectedIndex > 0 && lstCategories.SelectedIndex <= _shownCategories.Count
            ? _shownCategories[lstCategories.SelectedIndex - 1]
            : null;

    private CartLine? SelectedLine =>
        lvCart.SelectedItems.Count > 0 ? lvCart.SelectedItems[0].Tag as CartLine : null;

    // ---------- Refresh helpers ----------

    private void RefreshCategories()
    {
        var previous = SelectedCategory;
        _refreshing = true;

        _shownCategories = AppServices.Menu.GetCategories(PickupDate).ToList();
        lstCategories.Items.Clear();
        lstCategories.Items.Add("All items");
        foreach (var category in _shownCategories)
            lstCategories.Items.Add(category.Name);

        // Keep the same category selected if it still has items on this date; otherwise fall back to "All items".
        lstCategories.SelectedIndex = previous == null ? 0 : _shownCategories.IndexOf(previous) + 1;

        _refreshing = false;
        RefreshProducts();
    }

    private void RefreshProducts()
    {
        lstProducts.Items.Clear();
        foreach (var product in AppServices.Menu.GetProducts(PickupDate, SelectedCategory))
            lstProducts.Items.Add(product);

        lblDescription.Text = DefaultDescription;
    }

    private void RefreshCart()
    {
        string? selectedId = SelectedLine?.Product.Id;

        lvCart.BeginUpdate();
        lvCart.Items.Clear();
        foreach (var line in _cart.Cart.Lines)
        {
            var row = new ListViewItem(new[] { line.Product.Name, line.Quantity.ToString(), line.LineTotal.ToString("C") })
            {
                Tag = line
            };
            lvCart.Items.Add(row);
            if (line.Product.Id == selectedId)
                row.Selected = true;
        }
        lvCart.EndUpdate();

        lblSubtotal.Text = $"Subtotal: {_cart.Cart.Subtotal:C}";
        lblCartCount.Text = $"Items in cart: {_cart.Cart.ItemCount}";
    }

    // ---------- Menu events ----------

    private void dtpPickup_ValueChanged(object? sender, EventArgs e)
    {
        if (UiScale.IsDesigning) return;

        // A seasonal item already in the cart may be out of season on the new date.
        var removed = _cart.RemoveUnavailable(PickupDate);

        RefreshCategories();
        RefreshCart();

        lblMessage.Text = removed.Count == 0
            ? ""
            : $"Removed from your cart because it is not available on {PickupDate:MMMM d}: {string.Join(", ", removed)}.";
    }

    private void lstCategories_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_refreshing) return;
        RefreshProducts();
    }

    private void lstProducts_SelectedIndexChanged(object? sender, EventArgs e)
    {
        lblDescription.Text = lstProducts.SelectedItem is Product product ? product.Description : DefaultDescription;
    }

    // Draws list rows 40 px tall so they are easy to tap on a tablet. Colors come from the list's own properties.
    private void lstDrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        var list = (ListBox)sender!;
        e.DrawBackground();
        var textArea = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
        TextRenderer.DrawText(e.Graphics, list.Items[e.Index].ToString(), e.Font ?? list.Font, textArea, e.ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        e.DrawFocusRectangle();
    }

    // ---------- Cart events ----------

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        var result = _cart.Add(lstProducts.SelectedItem as Product, (int)nudQty.Value, PickupDate);
        lblMessage.Text = result.Message;
        RefreshCart();
    }

    private void lvCart_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (SelectedLine is { } line)
            nudCartQty.Value = Math.Min(line.Quantity, nudCartQty.Maximum);
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (SelectedLine is not { } line)
        {
            lblMessage.Text = "Select an item in your cart first.";
            return;
        }

        lblMessage.Text = _cart.ChangeQuantity(line.Product.Id, (int)nudCartQty.Value).Message;
        RefreshCart();
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (SelectedLine is not { } line)
        {
            lblMessage.Text = "Select an item in your cart first.";
            return;
        }

        lblMessage.Text = _cart.Remove(line.Product.Id).Message;
        RefreshCart();
    }

    // ---------- Navigation ----------

    private void btnBack_Click(object? sender, EventArgs e) => Close();

    private void btnAccount_Click(object? sender, EventArgs e) => NavigationService.Open(this, new CustomerAccountForm());

    private void btnReview_Click(object? sender, EventArgs e)
    {
        var check = _cart.ValidateForCheckout();
        if (!check.Success)
        {
            lblMessage.Text = check.Message;
            return;
        }

        NavigationService.Open(this, new OrderSummaryForm(_cart.Cart, PickupDate));
    }
}
