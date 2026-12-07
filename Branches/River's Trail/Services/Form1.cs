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
    public partial class Form1 : Form
    {

        //Week 2-3B: asbstract classes for models, category browsing, seasonal visibility, cart add/change/remove, and running subtotal.

        //make a menu that shows depending on the date

        //make the date mand first 

        // king cake item would only be shown from 1-6 to 3-4
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CustomerLogin customerLoginForm = new CustomerLogin();
            customerLoginForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CustomerOrderingForm customerOrderingForm = new CustomerOrderingForm();
            customerOrderingForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AdminLogin adminLoginForm = new AdminLogin();
            adminLoginForm.Show();
        }
    }
}
