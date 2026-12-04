using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OliveBranchBakes___Fisher.Forms
{
    public partial class FrmOrderSummary : Form
    {
        public FrmOrderSummary()
        {
            InitializeComponent();
        }

        private void BtnEditOrder_Click(object sender, EventArgs e)
        {
            FrmCustomerOrder orderForm = new FrmCustomerOrder();

            this.Hide();

            orderForm.ShowDialog(this);

            this.Show();
        }

        private void BtnReturnToHome_Click(object sender, EventArgs e)
        {
            frmWelcome welcomeForm = new frmWelcome();

            this.Hide();

            welcomeForm.ShowDialog(this);

            this.Close();
        }
    }
}
