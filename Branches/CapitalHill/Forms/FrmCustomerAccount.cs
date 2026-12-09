using FountainCityBakery.Branches.CapitalHill.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FountainCityBakery.Branches.CapitalHill.Forms
{
    public partial class FrmCustomerAccount : Form
    {
        public FrmCustomerAccount()
        {
            InitializeComponent();
        }

        private void BtnContinueToOrder_Click(object sender, EventArgs e)
        {
            // Validate the email and name fields
            if (string.IsNullOrWhiteSpace(TxtboxCustomerEmail.Text) || string.IsNullOrWhiteSpace(TxtboxCustomerName.Text))
            {
                MessageBox.Show("Please enter both your email address and name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Proceed to the order summary form
            FrmCustomerOrder orderform = new FrmCustomerOrder(TxtboxCustomerName.Text, TxtboxCustomerEmail.Text);

            this.Hide();

            orderform.ShowDialog(this);

            this.Close();

        }

        private void BtnBackToMenu_Click(object sender, EventArgs e)
        { 
            this.Close();
        }
    }
}
