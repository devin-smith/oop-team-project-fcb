using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace FountainCityBakery.Branches.HeritagePark.Forms
{
    public partial class AdminLoginForm : BaseForm
    {
        public AdminLoginForm()
        {
            InitializeComponent();

            // Enable navigation buttons
            buttonLogin.Enabled = true;
            buttonPreviousConsole.Enabled = true;

            // Configure form
            Text = "Heritage Park - Administrator Login";
            buttonPreviousConsole.Text = "Back to Console";
            AcceptButton = buttonLogin;

            // Register login event
            buttonLogin.Click += buttonLogin_Click;
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = textUsername.Text.Trim();
            string password = textPassword.Text;

            if (username == "admin" && password == "admin123")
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

        private void buttonPreviousConsole_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLogin_Click_1(object sender, EventArgs e)
        {

        }
    }
}