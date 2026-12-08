using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FountainCityBakery.Branches.RiversTrail
{
    public partial class CustomerOrderingForm : Form
    {
        private readonly Dictionary<string, decimal> menuPrices = new Dictionary<string, decimal>
        {
            { "King Cake", 32.00m },
            { "Peanut Butter Cookie", 1.50m },
            { "Chocolate Chip Cookie", 1.25m },
            { "Oatmeal Raisin Cookie", 1.75m },
            { "Sugar Cookie", 1.00m },
            { "Double Chocolate Cookie", 2.00m },
            { "Snickerdoodle Cookie", 1.50m },
            { "Red Velvet Cupcake", 3.50m },
            { "Chocolate Cupcake", 3.25m },
            { "Vanilla Cake Slice", 4.50m },
            { "Cheesecake Slice", 5.50m },
            { "Apple Turnover", 3.25m },
            { "Blueberry Muffin", 2.75m },
            { "Cinnamon Roll", 3.50m },
            { "Croissant", 3.00m },
            { "Sourdough Loaf", 6.00m },
        };

        private readonly Dictionary<string, string> menuCategories = new Dictionary<string, string>
        {
            { "King Cake", "Cakes" },
            { "Peanut Butter Cookie", "Cookies" },
            { "Chocolate Chip Cookie", "Cookies" },
            { "Oatmeal Raisin Cookie", "Cookies" },
            { "Sugar Cookie", "Cookies" },
            { "Double Chocolate Cookie", "Cookies" },
            { "Snickerdoodle Cookie", "Cookies" },
            { "Red Velvet Cupcake", "Cakes" },
            { "Chocolate Cupcake", "Cakes" },
            { "Vanilla Cake Slice", "Cakes" },
            { "Cheesecake Slice", "Cakes" },
            { "Apple Turnover", "Pastries" },
            { "Blueberry Muffin", "Muffins" },
            { "Cinnamon Roll", "Pastries" },
            { "Croissant", "Pastries" },
            { "Sourdough Loaf", "Breads" },
        };

        private ComboBox comboBoxCategoryFilter;
        private TextBox textBoxMenuSearch;
        List<string> MenuItems = new List<string>();
        private readonly List<OrderEntry> cartItems = new List<OrderEntry>();
        private readonly List<OrderEntry> previousOrders = new List<OrderEntry>();

        private static readonly string VariantCardFilePath =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Docs",
                "VarientCard.md.txt");

        public CustomerOrderingForm()
        {
            InitializeComponent();
            LoadPreviousOrders();
            CreateMenuBrowsingControls();
            PopulateCategoryFilter();
            listView1.View = View.List;
            UpdateMenuItems();
            UpdateKingCakeAvailability();
        }

        public int OrderNum { get; set; }
        public decimal Price { get; set; } 

        public string ItemName { get; set; }

        public string OrderDate { get; set; }

        public string SpecialRequests { get; set; }

        public string alergies { get; set; }


        public string PickupDate { get; set; }

        public void buttonCustomerOrderingFormBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void CustomerOrderingForm_Load(object sender, EventArgs e)
        {
            comboBoxOrders.SelectedIndex = 0; // Set the default selected index to the first item
        }



        private void comboBoxOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedItem = comboBoxOrders.SelectedItem as string;

            if (string.IsNullOrEmpty(selectedItem) || !menuPrices.ContainsKey(selectedItem))
            {
                Price = 0.00m;
                return;
            }

            if (selectedItem == "King Cake" && !IsKingCakeAvailable())
            {
                comboBoxOrders.SelectedIndex = 0;
                return;
            }

            Price = menuPrices[selectedItem] * OrderNum;
        }
        private void comboBoxOrders_addItems(object sender, EventArgs e)
        {
           
            comboBoxOrders.Show();
        }
        private void buttonCustomerOrderingFormConfirm_Click(object sender, EventArgs e)
        {
            if (HasCurrentOrder() && !AddCurrentOrderToCart())
            {
                return;
            }

            if (cartItems.Count == 0)
            {
                MessageBox.Show("Add at least one item before confirming the order.");
                return;
            }

            OrderSummaryForm orderSummaryForm = new OrderSummaryForm(cartItems);
            orderSummaryForm.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void customerOrderingFormBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            // Menu items are now populated by UpdateMenuItems().
        }

        private void textBoxPrice_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBoxAmount.Text, out int orderNumber))
            {
                OrderNum = orderNumber;
            }
            else
            {
                OrderNum = 0;
            }
        }

        private bool HasCurrentOrder()
        {
            return comboBoxOrders.SelectedIndex > 0 && !string.IsNullOrWhiteSpace(textBoxAmount.Text);
        }

        private bool AddCurrentOrderToCart()
        {
            if (comboBoxOrders.SelectedIndex <= 0)
            {
                MessageBox.Show("Select an item before adding it to the cart.");
                return false;
            }

            int quantity;
            if (!int.TryParse(textBoxAmount.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Enter a valid item amount.");
                return false;
            }

            string itemName = comboBoxOrders.SelectedItem.ToString();

            if (!menuPrices.ContainsKey(itemName))
            {
                MessageBox.Show("Select a valid menu item.");
                return false;
            }

            if (itemName == "King Cake" && !IsKingCakeAvailable())
            {
                MessageBox.Show("King Cake is only available from January 6 through March 4.");
                return false;
            }

            OrderEntry order = new OrderEntry
            {
                ItemName = itemName,
                Quantity = quantity,
                Price = menuPrices[itemName] * quantity,
                OrderDate = dateTimePickerOrderDate.Value.ToString("MM/dd/yyyy"),
                PickupDate = dateTimePickerPickupDate.Value.ToString("MM/dd/yyyy"),
                Allergens = textBoxAllergens.Text,
                SpecialRequests = textBoxSpecialRequests.Text
            };

            cartItems.Add(order);
            listViewCart.Items.Add(order.ItemName + " x" + order.Quantity + " - " + order.Price.ToString("C"));
            ResetCurrentOrderFields();
            return true;
        }

        private void ResetCurrentOrderFields()
        {
            comboBoxOrders.SelectedIndex = 0;
            textBoxAmount.Clear();
            textBoxAllergens.Clear();
            textBoxSpecialRequests.Clear();
        }

        private void SaveOrderEntriesToFile(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            StringBuilder output = new StringBuilder();

            foreach (OrderEntry order in cartItems)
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

            File.AppendAllText(filePath, output.ToString());
        }

        private void LoadPreviousOrders()
        {
            if (!File.Exists(VariantCardFilePath))
            {
                return;
            }

            string[] lines = File.ReadAllLines(VariantCardFilePath);
            OrderEntry currentOrder = null;

            // Parse the lines and create OrderEntry objects for each order
            foreach (string line in lines)
            {
                if (line == "[ORDER]")
                {
                    currentOrder = new OrderEntry();
                }
                else if (line == "[/ORDER]" && currentOrder != null)
                {
                    previousOrders.Add(currentOrder);
                    currentOrder = null;
                }
                else if (currentOrder != null)
                {
                    int separatorIndex = line.IndexOf('=');

                    if (separatorIndex < 0)
                    {
                        continue;
                    }

                    string propertyName = line.Substring(0, separatorIndex);
                    string value = line.Substring(separatorIndex + 1);
                    // Set the property of currentOrder based on the propertyName and value 
                    switch (propertyName)
                    {
                        case "ItemName":
                            currentOrder.ItemName = value;
                            break;
                        case "Quantity":
                            int.TryParse(value, out int quantity);
                            currentOrder.Quantity = quantity;
                            break;
                        case "Price":
                            decimal.TryParse(value, out decimal price);
                            currentOrder.Price = price;
                            break;
                        case "OrderDate":
                            currentOrder.OrderDate = value;
                            break;
                        case "PickupDate":
                            currentOrder.PickupDate = value;
                            break;
                        case "Allergens":
                            currentOrder.Allergens = value;
                            break;
                        case "SpecialRequests":
                            currentOrder.SpecialRequests = value;
                            break;
                    }
                }
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void dateTimePickerOrderDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateKingCakeAvailability();
        }

        private bool IsKingCakeAvailable()
        {
            // Check if the current date is between January 6 and March 4 :0
            DateTime orderDate = dateTimePickerOrderDate.Value.Date;
            DateTime seasonStart = new DateTime(orderDate.Year, 1, 6);
            DateTime seasonEnd = new DateTime(orderDate.Year, 3, 4);

            return orderDate >= seasonStart && orderDate <= seasonEnd;
        }

        private void UpdateKingCakeAvailability()
        {
            foreach (ListViewItem menuItem in listView1.Items)
            {
                string itemName = menuItem.Tag as string;
                menuItem.ForeColor = itemName == "King Cake" && !IsKingCakeAvailable()
                    ? Color.Gray
                    : Color.Black;
            }

            listView1.Invalidate();
            listView1.Update();
        }

        private void buttonCustomerOrderingFormExit_Click(object sender, EventArgs e)
        {
            CustomerOrderingForm.ActiveForm.Close();
        }

        private void buttonAddToCart_Click(object sender, EventArgs e)
        {
            AddCurrentOrderToCart();
        }

        private void CreateMenuBrowsingControls()
        {
            // Create a label for the category filter
            Label categoryLabel = new Label
            {

                
                AutoSize = true,
                Text = "Category:",
                Location = new Point(350, 12)
            };

            comboBoxCategoryFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(350, 32),
                Width = 180
            };
            comboBoxCategoryFilter.SelectedIndexChanged += MenuFilterChanged;

            Label searchLabel = new Label
            {
                AutoSize = true,
                Text = "Search menu:",
                Location = new Point(550, 12)
            };

            textBoxMenuSearch = new TextBox
            {
                Location = new Point(550, 32),
                Width = 180
            };
            textBoxMenuSearch.TextChanged += MenuFilterChanged;

            Controls.Add(categoryLabel);
            Controls.Add(comboBoxCategoryFilter);
            Controls.Add(searchLabel);
            Controls.Add(textBoxMenuSearch);
        }

        private void PopulateCategoryFilter()
        {
            comboBoxCategoryFilter.Items.Clear();
            comboBoxCategoryFilter.Items.Add("All categories");

            foreach (string category in menuCategories.Values.Distinct().OrderBy(value => value))
            {
                comboBoxCategoryFilter.Items.Add(category);
            }

            comboBoxCategoryFilter.SelectedIndex = 0;
        }

        private void MenuFilterChanged(object sender, EventArgs e)
        {
            UpdateMenuItems();
        }

        private void UpdateMenuItems()
        {
            // Get the selected category and search text
            string selectedCategory = comboBoxCategoryFilter == null
                ? "All categories"
                : comboBoxCategoryFilter.SelectedItem as string;
            string searchText = textBoxMenuSearch == null
                ? string.Empty
                : textBoxMenuSearch.Text.Trim();

            IEnumerable<string> filteredItems = menuPrices.Keys
                .Where(item => selectedCategory == "All categories" ||
                               menuCategories[item] == selectedCategory)
                .Where(item => string.IsNullOrWhiteSpace(searchText) ||
                               item.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(item => item);


            // Update the comboBoxOrders and listView1 with the filtered items
            comboBoxOrders.Items.Clear();
            comboBoxOrders.Items.Add("Select an item");
            comboBoxOrders.Items.AddRange(filteredItems.ToArray());
            comboBoxOrders.SelectedIndex = 0;

            listView1.Items.Clear();
            foreach (string item in filteredItems)
            {
                ListViewItem menuItem = new ListViewItem(item + "      " + menuPrices[item].ToString("C"))
                {
                    Tag = item
                };
                listView1.Items.Add(menuItem);
            }

            UpdateKingCakeAvailability();
        }
    }
}
