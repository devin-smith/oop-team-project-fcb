using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FountainCityBakery.Branches.RiversTrail
{
    public partial class AdminTerminalAccess : Form
    {
        public AdminTerminalAccess()
        {
            InitializeComponent();
        }
        //hello
        private void AdminTerminalAccess_Load(object sender, EventArgs e)
        {

        }

        private void btnCustomerLogin_Click(object sender, EventArgs e)
        {
            CustomerLogin customerLoginForm = new CustomerLogin();
            customerLoginForm.ShowDialog();
            //goes to customer login form
            

        }

        private void buttonCustomerOrders_Click(object sender, EventArgs e)
        {
            OrderSummaryForm orderSummaryForm = new OrderSummaryForm(new List<OrderEntry>());
            orderSummaryForm.ShowDialog();
            //goes to customer orders form
        }

        private void buttonUpdateStatus_Click(object sender, EventArgs e)
        {
            //this button will be used to update the status of orders in the system
            //Its fine
        }
    }
}
