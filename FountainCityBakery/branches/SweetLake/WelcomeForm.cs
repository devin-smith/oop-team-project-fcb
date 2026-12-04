using SweetLakeBakeryChalchi.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SweetLakeBakeryChalchi
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void WelcomeForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CustomerOrderForm form = new CustomerOrderForm();
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CustomerLoginForm form = new CustomerLoginForm();
            form.Show();
        }

        private void btnAdministrator_Click(object sender, EventArgs e)
        {
            AdminLoginForm form = new AdminLoginForm();
            form.Show();
        }
    }
}
