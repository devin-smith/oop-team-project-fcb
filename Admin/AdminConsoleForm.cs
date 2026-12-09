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

namespace FountainCityBakery.Admin
{
    public partial class AdminConsoleForm : Form
    {
        public AdminConsoleForm()
        {
            InitializeComponent();

            // Configure branch availability
            buttonHeritagePark.Enabled = true;
            buttonCottonGin.Enabled = false;
            buttonRiversTrail.Enabled = true;
            buttonSwetLake.Enabled = false;
            buttonCaptialHill.Enabled = true;
            buttonCootersPond.Enabled = false;

            // Apply centralized theme
            AdminTheme.Apply(this);

            // Window title
            Text = AdminTheme.CompanyName + " - " + AdminTheme.ConsoleTitle;

            // Header and branding
            label1.Text = AdminTheme.CompanyName;
            label1.Font = AdminTheme.TitleFont;
            label2.Text = AdminTheme.Tagline;
            label3.Text = AdminTheme.ConsoleTitle;
            labelWelcome.Text = AdminTheme.WelcomeMessage;

            // Sign Out link
            labelSignOut.Text = AdminTheme.SignOutText;
            labelSignOut.ForeColor = AdminTheme.LinkColor;
            labelSignOut.Cursor = Cursors.Hand;

            // Branch section
            label6.Text = AdminTheme.BranchHeading;
            label6.Font = AdminTheme.HeadingFont;

            // Header divider
            flowLayoutPanel1.BackColor = AdminTheme.SecondaryColor;

            // Exit button
            buttonExit.Text = AdminTheme.ExitText;
            buttonExit.BackColor = AdminTheme.AccentColor;

            // Register navigation events
            labelSignOut.Click += labelSignOut_Click;
            buttonExit.Click += buttonExit_Click;
            buttonHeritagePark.Click += buttonHeritagePark_Click;

            // Sign Out hover effects
            labelSignOut.MouseEnter += (sender, e) =>
                labelSignOut.ForeColor = AdminTheme.LinkHoverColor;

            labelSignOut.MouseLeave += (sender, e) =>
                labelSignOut.ForeColor = AdminTheme.LinkColor;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void labelSignOut_Click(object sender, EventArgs e)
        {
            Hide();

            using (AdminLoginForm login = new AdminLoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Show();
                }
                else
                {
                    Close();
                }
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonHeritagePark_Click(object sender, EventArgs e)
        {
            Hide();

            try
            {
                using (var branch = new Branches.HeritagePark.Forms.AdminLoginForm())
                {
                    branch.ShowDialog();
                }
            }
            finally
            {
                Show();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void buttonRiversTrail_Click(object sender, EventArgs e)
        {
            Hide();

            try
            {
                using (var branch = new Branches.HeritagePark.Forms.AdminLoginForm())
                {
                    branch.ShowDialog();
                }
            }
            finally
            {
                Show();
            }
        }

        private void buttonCaptialHill_Click(object sender, EventArgs e)
        {
            Hide();

            try
            {
                using (var branch = new Branches.CapitalHill.Forms.FrmAdminLogin()) //CapitalHill branch form should be used here
                {
                    branch.ShowDialog();
                }
            }
            finally
            {
                Show();
            }
        }

        private void buttonCottonGin_Click(object sender, EventArgs e)
        {
            Hide();
            try
            {
                using (var branch = new Branches.Cottongin.Forms.AdminLoginForm())
                {
                    branch.ShowDialog();
                }
            }
            finally
            {
                Show();
            }
        }

        private void buttonCaptialHill_Click(object sender, EventArgs e)
        {
            Hide();

            try
            {
                using (var branch = new Branches.SweetLake.Forms.AdminLoginForm())
                {
                    branch.ShowDialog();
                }
            }
            finally
            {
                Show();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}