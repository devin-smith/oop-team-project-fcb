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
    public partial class AdminLoginForm : BaseForm
    {
        public AdminLoginForm()
        {
            InitializeComponent();

            // Apply centralized theme
            AdminTheme.Apply(this);
            AdminTheme.ApplyExitButton(buttonPreviousConsole);

            // Enable navigation buttons
            buttonLogin.Enabled = true;
            buttonPreviousConsole.Enabled = true;

            // Configure form
            Text = AdminTheme.CompanyName + " - Heritage Park Login";

            buttonLogin.Text = AdminTheme.SignInText.ToUpper();
            buttonPreviousConsole.Text = "BACK TO CONSOLE";

            AcceptButton = buttonLogin;
            textPassword.UseSystemPasswordChar = true;

            // Register login event
            buttonLogin.Click -= buttonLogin_Click;
            buttonLogin.Click += buttonLogin_Click;

            // Register navigation event
            buttonPreviousConsole.Click -= buttonPreviousConsole_Click;
            buttonPreviousConsole.Click += buttonPreviousConsole_Click;
        }

        private void buttonLogin_Click(object? sender, EventArgs e)
        {
            string username = textUsername.Text.Trim();
            string password = textPassword.Text;

            if (AuthService.ValidateBranch("HeritagePark", username, password))
            {
                Hide();

                using (AdminConsoleForm consoleForm = new AdminConsoleForm())
                {
                    consoleForm.ShowDialog();
                }

                Close();
            }
            else
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textPassword.Clear();
                textPassword.Focus();
            }
        }

        private void buttonPreviousConsole_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void textPassword_TextChanged(object? sender, EventArgs e)
        {
        }

    }
}