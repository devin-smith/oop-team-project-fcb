using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FountainCityBakery.Branches.SweetLake.Forms
{
    public partial class CustomerLoginForm : Form
    {
        public CustomerLoginForm()
        {
            InitializeComponent();
        }

        private void btnContinueGuest_Click(object sender, EventArgs e)
        {
            CustomerOrderForm form = new CustomerOrderForm();
            form.Show();
        }
    }
}
