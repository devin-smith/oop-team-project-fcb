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

namespace FountainCityBakery.Branches.CapitalHill.Forms //This form will display the order summary and allow the user to edit their order or return to the home page.
{
    public partial class FrmOrderSummary : Form
    {
        private PricingService pricingService = new PricingService(); //This variable will hold the pricing service, which will be used to calculate the final total of the order.

        private OrderService orderService = new OrderService(); //This variable will hold the order service, which will be used to save the order to the database.

        private CartService cartService; //This variable will hold the cart service, which will be passed from the previous form.
        private string customerName; //This variable will hold the customer's name, which will be passed from the previous form.
        private string customerEmail; //This variable will hold the customer's email, which will be passed from the previous form.


        public FrmOrderSummary(CartService cart, string name, string email)
        {
            InitializeComponent();

            cartService = cart;
            customerName = name;
            customerEmail = email;


            LoadOrderItems();
            DisplayPricing();
        }

        private void DisplayPricing() //This method will display the pricing information for the order, including the subtotal, discount, and final total.
        {
            decimal subtotal = cartService.subtotal;

            decimal FinalTotal = pricingService.CalculatePrice(subtotal);

            decimal discountAmount = subtotal - FinalTotal;

            TxtSubtotal.Text = subtotal.ToString("C2");
            TxtDiscount.Text = discountAmount.ToString("C2");
            TxtFinalTotal.Text = FinalTotal.ToString("C2");

            if (subtotal >= 100)
            {
                LblDiscount.Text = "12% Discount Applied";
            }
            else if (subtotal >= 50)
            {
                LblDiscount.Text = "5% Discount Applied";
            }
            else
            {
                LblDiscount.Text = "No Discount Applied";
            }

        }

        private void BtnEditOrder_Click(object sender, EventArgs e) //This button will allow the user to return to the order form to edit their order.
        {
            this.Close();
        }

        private void BtnReturnToHome_Click(object sender, EventArgs e) //This button will return the user to the home page, closing the order summary form.
        {
            frmWelcome welcomeForm = new frmWelcome();

            this.Hide();

            welcomeForm.ShowDialog(this);

            this.Close();
        }

        private void LoadOrderItems() //This method will load the items in the cart into the ListView on the order summary form.
        {
            LstOrderSummary.Items.Clear(); //Clear the ListView before loading new items
            foreach (var item in cartService.CartLines) //Goes through each item in the cart and adds it to the ListView
            {
                ListViewItem listViewItem = new ListViewItem(item.Item.Name);
                listViewItem.SubItems.Add(item.Quantity.ToString());
                listViewItem.SubItems.Add(item.LineTotal.ToString("C2"));
                LstOrderSummary.Items.Add(listViewItem);
            }
        }

        private void BtnConfirmOrder_Click(object sender, EventArgs e)
        {
            //Checks if the cart is empty before confirming the order. If it is empty, it will display a message to the user and return.
            if (cartService.CartLines.Count == 0) 
            {
                MessageBox.Show("Your cart is empty. Please add items to your cart before confirming your order.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //create a new order
            Order newOrder = new Order();

            newOrder.OrderId = Guid.NewGuid().ToString(); // Generate a unique order ID

            newOrder.CustomerName = customerName;
            newOrder.CustomerEmail = customerEmail;

            newOrder.OrderDate = DateTime.Now; // Set the order date to the current date and time
            
            // Add the cart items to the order
            newOrder.OrderItems = cartService.CartLines.ToList(); 

            //Calculate pricing
            newOrder.Subtotal = cartService.subtotal; // Add the pricing information to the order

            newOrder.FinalTotal = pricingService.CalculatePrice(newOrder.Subtotal); // Calculate the final total after discounts

            newOrder.Discount = newOrder.Subtotal - newOrder.FinalTotal; // Calculate the discount amount

            //Save the order in memory
            orderService.SaveOrder(newOrder); // Save the order in memory

            MessageBox.Show("Your order has been confirmed! Thank you for ordering with Olive Branch Bakes.", "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //Clear the cart after confirming the order
            cartService.ClearCart();

            //Clear the Order Summary
            this.Close();
        }
    }
}
