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
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
            this.Size = AdminTheme.FormSize;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Configure login controls
            buttonSignIn.Enabled = true;
            textBoxPassword.UseSystemPasswordChar = true;
            AcceptButton = buttonSignIn;
            labelError.Visible = false;
            labelError.ForeColor = Color.DarkRed;


            // Apply centralized theme
            AdminTheme.Apply(this);
            AdminTheme.ApplyExitButton(buttonExit);

            // Window title
            Text = AdminTheme.CompanyName + " - " + AdminTheme.LoginTitle;

            // Header and branding
            label1.Text = AdminTheme.CompanyName;
            label1.Font = AdminTheme.TitleFont;
            label2.Text = AdminTheme.Tagline;
            label3.Text = AdminTheme.LoginTitle;

            // Login section
            label4.Text = AdminTheme.SignInText;
            label4.Font = AdminTheme.HeadingFont;
            label5.Text = AdminTheme.UsernameText;
            label6.Text = AdminTheme.PasswordText;

            // Sign In button
            buttonSignIn.Text = AdminTheme.SignInText.ToUpper();

            // Header divider
            flowLayoutPanel1.BackColor = AdminTheme.SecondaryColor;
        }

        private void AdminLoginForm_Load(object? sender, EventArgs e)
        {

        }

        private void panel1_Paint(object? sender, PaintEventArgs e)
        {

        }

        private void buttonSignIn_Click(object? sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;

            if (AuthService.ValidateAdmin(username, password))
            {
                labelError.Visible = false;
                textBoxPassword.Clear();

                Hide();

                using (AdminConsoleForm console = new AdminConsoleForm())
                {
                    console.ShowDialog();
                }

                textBoxUsername.Clear();
                textBoxPassword.Clear();

                Show();
                textBoxUsername.Focus();
            }
            else
            {
                labelError.Text = "Invalid username or password.";
                labelError.Visible = true;

                textBoxPassword.Clear();
                textBoxPassword.Focus();
            }
        }

        private void label5_Click(object? sender, EventArgs e)
        {

        }

        private void buttonExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}