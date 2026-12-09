using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using FountainCityBakery.Branches.CapitalHill.Models;
using FountainCityBakery.Branches.CapitalHill.Services;


namespace FountainCityBakery.Branches.CapitalHill.Forms
{
    public partial class FrmCustomerOrder : Form // This form will allow the user to select items from the menu, add them to their cart, and review their order before submitting it.
    {

        public string customerName { get; private set; } = string.Empty;
        public string customerEmail { get; private set; } = string.Empty;


        private MenuService menuService = new MenuService();
        private CartService cartService = new CartService();
        private SchedulingService schedulingService = new SchedulingService();


        public FrmCustomerOrder()
        {
            InitializeComponent();

            menuService.LoadSeedData();
        }

        public FrmCustomerOrder(string customerName, string customerEmail)
        {
            InitializeComponent();

            menuService.LoadSeedData();

            this.customerName = customerName;
            this.customerEmail = customerEmail;
        }


        private void BtnReviewOrder_Click(object sender, EventArgs e)
        {

            /*DateTime orderTime = DateTime.Now;

            bool IsOrderAllowed = schedulingService.IsOrderAllowed(orderTime);

            if (!IsOrderAllowed)
            {
                MessageBox.Show(
                    "Orders are not allowed at this time. Please try again during our operating hours.",
                    "Bakery closed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }*/

            FrmOrderSummary orderSummaryForm = new FrmOrderSummary(cartService, customerName, customerEmail);

            this.Hide();

            orderSummaryForm.ShowDialog(this);

            this.Show();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadMenu() //This method is used to load the menu items into the listbox. It is called when the form is loaded.
        {
            DateTime selectedDate = DateTime.Today;

            var availableItems = menuService.GetAvialableItems(selectedDate);

            if (cmbCategory.SelectedItem != null && cmbCategory.SelectedItem.ToString() != "All Categories")
            {
                string selectedCategory = cmbCategory.SelectedItem.ToString() ?? "";

                availableItems = availableItems
                    .Where(item => item.Category == selectedCategory)
                    .ToList();
            }

            LstMenu.DataSource = null;
            LstMenu.DisplayMember = "Name";
            LstMenu.ValueMember = "Id";
            LstMenu.DataSource = availableItems;
        }

        private void BtnAddToCart_Click(object sender, EventArgs e) //This method is used to add an item to the cart. It is called when the user clicks the "Add to Cart" button.
        {
            BakeryMenuItem? selectedItem = LstMenu.SelectedItem as BakeryMenuItem;

            if (selectedItem == null)
            {
                MessageBox.Show("Please select an item to add to your cart.");
                return;
            }

            int quantity = (int)NudQuantity.Value;

            cartService.AddToCart(selectedItem, quantity);

            RefreshCart();

            MessageBox.Show($"{quantity} x {selectedItem.Name} added to cart.");

            NudQuantity.Value = 1; // Reset quantity to 1 after adding to cart
        }

        private void RefreshCart() // This method is used to refresh the cart listbox and the subtotal label. It is called when the user adds an item to the cart, changes the quantity of an item in the cart, or removes an item from the cart.
        {
            lstCart.Items.Clear();

            foreach (var line in cartService.CartLines)
            {
                lstCart.Items.Add(
                    $"{line.Item.Name} - Quantity: {line.Quantity} - Total: {line.LineTotal:C}");
            }

            LblSubtotal.Text = $"Subtotal: {cartService.subtotal.ToString("C")}";
        }

        private CartLine? GetSelectedCartLine() // This method is used to get the selected cart line from the listbox. It is called when the user clicks the "Change Quantity" or "Remove" button.
        {

            if (lstCart.SelectedIndex < 0)
            {
                return null;

            }

            return cartService.CartLines[lstCart.SelectedIndex];
        }

        private void BtnChangeQuantity_Click(object sender, EventArgs e) //This method is used to change the quantity of an item in the cart. It is called when the user clicks the "Change Quantity" button.
        {
            CartLine? cartLine = GetSelectedCartLine();

            if (cartLine == null)
            {
                MessageBox.Show("Please select an item in the cart to change its quantity.");
                return;
            }


            int newQuantity = (int)NudQuantity.Value;

            cartService.ChangeQuantity(cartLine.Item.Id, newQuantity);
            RefreshCart();

            NudQuantity.Value = 1; // Reset quantity to 1 after changing quantity
        }

        private void BtnRemove_Click(object sender, EventArgs e) //This method is used to remove an item from the cart. It is called when the user clicks the "Remove" button.
        {
            CartLine? cartLine = GetSelectedCartLine();

            if (cartLine == null)
            {
                MessageBox.Show("Please select an item in the cart to remove.");
                return;
            }

            cartService.RemoveItem(cartLine.Item.Id);

            RefreshCart();
        }

        private void LoadCategories() // This method is used to load the categories into the combobox. It is called when the form is loaded.
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All Categories");

            foreach (string category in menuService.GetCategories())
            {
                cmbCategory.Items.Add(category);
            }

            cmbCategory.SelectedIndex = 0;
        }

        private void cmbCategory_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            LoadMenu();
        }

        private void LstMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            BakeryItems? bakeryItems = LstMenu.SelectedItem as BakeryItems;

            if (bakeryItems == null)
            {
                PBGoods.Image = null;
                return;
            }

            if (string.IsNullOrWhiteSpace(bakeryItems.ImageFileName))
            {
                PBGoods.Image = null;
                return;
            }

            string imagePath = System.IO.Path.Combine(Application.StartupPath, "Assets", bakeryItems.ImageFileName);

            if (System.IO.File.Exists(imagePath))
            {
                using (Image img = Image.FromFile(imagePath))
                {
                    Image? OldImage = PBGoods.Image;

                    PBGoods.Image = new Bitmap(img);
                    
                }
            }
            else
            {
                PBGoods.Image = null;
            }

        }

        private void FrmCustomerOrder_Load_1(object sender, EventArgs e)
        {
            LoadCategories();
            LoadMenu();
            RefreshCart();


            NudQuantity.Minimum = 1;
            NudQuantity.Maximum = 50;
            NudQuantity.Value = 1;

            PBGoods.SizeMode = PictureBoxSizeMode.StretchImage;
        }

    }
}
