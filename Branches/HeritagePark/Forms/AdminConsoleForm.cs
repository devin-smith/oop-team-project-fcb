using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FountainCityBakery.Classes;

namespace FountainCityBakery.Branches.HeritagePark.Forms
{
    public partial class AdminConsoleForm : BaseForm
    {
        public AdminConsoleForm()
        {
            InitializeComponent();

            // Apply centralized theme
            AdminTheme.Apply(this);
            AdminTheme.ApplyExitButton(buttonExit);

            // Standard window properties
            this.Size = AdminTheme.FormSize;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Window title
            Text = AdminTheme.CompanyName + " - Heritage Park";

            // Header and branding
            label1.Text = "Heritage Park Bakery";
            label1.Font = AdminTheme.TitleFont;

            label2.Text = "Serving the Heritage Park Community";
            label3.Text = "Branch Management Console";
            labelWelcome.Text = AdminTheme.WelcomeMessage;

            // Sign Out link
            labelSignOut.Text = AdminTheme.SignOutText;
            labelSignOut.ForeColor = AdminTheme.LinkColor;
            labelSignOut.Cursor = Cursors.Hand;

            // Branch management section
            label6.Text = "Branch Management";
            label6.Font = AdminTheme.HeadingFont;

            // Header divider
            flowLayoutPanel1.BackColor = AdminTheme.SecondaryColor;

            // Management buttons
            buttonBakeryProducts.Text = "Manage Bakery Products";
            buttonCustomerOders.Text = "View Customer Orders";
            buttonUpdateOrderStatus.Text = "Update Order Status";

            // Return button
            buttonExit.Text = "Return to Admin Console";
            buttonExit.BackColor = AdminTheme.AccentColor;

            // Navigation events
            buttonExit.Click += buttonExit_Click;
            labelSignOut.Click += labelSignOut_Click;

            // Sign Out hover effects
            labelSignOut.MouseEnter += (sender, e) =>
                labelSignOut.ForeColor = AdminTheme.LinkHoverColor;

            labelSignOut.MouseLeave += (sender, e) =>
                labelSignOut.ForeColor = AdminTheme.LinkColor;
        }

        private void buttonExit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void labelSignOut_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object? sender, EventArgs e)
        {
        }

        private void label6_Click(object? sender, EventArgs e)
        {
        }

        private void AdminConsoleForm_Load(object? sender, EventArgs e)
        {

        }
    }
}