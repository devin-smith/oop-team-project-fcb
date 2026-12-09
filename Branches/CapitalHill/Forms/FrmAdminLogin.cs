using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FountainCityBakery.Branches.CapitalHill.Forms
{
    public partial class FrmAdminLogin : Form
    {
        public FrmAdminLogin()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // Validate the email and name fields
            if (string.IsNullOrWhiteSpace(TxtboxUsername.Text) || string.IsNullOrWhiteSpace(TxtboxPassword.Text))
            {
                MessageBox.Show("Please enter both your Username and Password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Proceed to the order summary form
            FrmAdminConsole adminConsoleForm = new FrmAdminConsole();
            adminConsoleForm.Show();

            this.Close();
        }

        private void BtnCancelLoginIn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
