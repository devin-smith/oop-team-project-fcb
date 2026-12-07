using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FountainCityBakery.Branches.RiversTrail
{
    public partial class OrderSummaryForm : Form
    {
        private readonly List<OrderEntry> orders;
        private static readonly string VariantCardFilePath =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Docs",
                "VarientCard.md.txt");

        public OrderSummaryForm(List<OrderEntry> orders)
        {
            // this is the constructor for the OrderSummaryForm,
            // which initializes the form and its components and sets up the order summary
            // data grid with the provided orders
            InitializeComponent();

            this.orders = new List<OrderEntry>(orders);

            foreach (OrderEntry order in this.orders)
            {
                OrderSumDataGrid.Rows.Add(order.ItemName, order.Quantity, order.Price,
                    order.OrderDate, order.PickupDate, order.Allergens, order.SpecialRequests);
            }
        }

        public void OrderSummaryForm_Load(object sender, EventArgs e)
        {

        }
        private void OrderSumDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void OrderSummaryForm_Load_1(object sender, EventArgs e)
        {

        }

        private void buttonPlaceOrder_Click(object sender, EventArgs e)
        {
            SaveOrdersToFile();

            MessageBox.Show("Your order has been placed.");
            Close();
        }

        private void SaveOrdersToFile()
        {
            string directory = Path.GetDirectoryName(VariantCardFilePath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            StringBuilder output = new StringBuilder();


            // Write the order details to the file in a structured format
            foreach (OrderEntry order in orders)
            {
                output.AppendLine("[ORDER]");
                output.AppendLine("ItemName=" + order.ItemName);
                output.AppendLine("Quantity=" + order.Quantity);
                output.AppendLine("Price=" + order.Price);
                output.AppendLine("OrderDate=" + order.OrderDate);
                output.AppendLine("PickupDate=" + order.PickupDate);
                output.AppendLine("Allergens=" + order.Allergens);
                output.AppendLine("SpecialRequests=" + order.SpecialRequests);
                output.AppendLine("[/ORDER]");
                output.AppendLine();
            }

            File.AppendAllText(VariantCardFilePath, output.ToString());
        }
    }
}
