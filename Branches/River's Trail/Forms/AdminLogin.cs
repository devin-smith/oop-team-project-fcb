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
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();
        }
        //AdminTerminalAccess admin = new AdminTerminalAccess();
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox3.Text == "admin123")
            {
                DialogResult = DialogResult.OK;
                AdminTerminalAccess admin = new AdminTerminalAccess();
                admin.ShowDialog();

                Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
