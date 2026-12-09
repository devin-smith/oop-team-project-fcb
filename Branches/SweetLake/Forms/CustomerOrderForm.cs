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
    public partial class CustomerOrderForm : Form
    {
        public CustomerOrderForm()
        {
            InitializeComponent();
        }

        private void btnReviewOrder_Click(object sender, EventArgs e)
        {
            OrderSummaryForm form = new OrderSummaryForm();
            form.Show();
        }
    }
}
