using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace The_FATMufinmen_OOP_admin_test
{
    public partial class BakeryDirectory : Form
    {
        public BakeryDirectory()
        {
            InitializeComponent();
            //admin is placeholder change to admin name when login is implemented
            textBox1.Text = "Welcome Back, Admin! Please Select a bakery You Would like to visit.";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

       
    }
}
