using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LukeAdminRedo
{
    public partial class Form1LukeAdmin : Form
    {
        public Form1LukeAdmin()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1LukeAdmin form1LukeAdmin = new Form1LukeAdmin();
            form1LukeAdmin.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //this is where the password is checked and if it is correct, the user is taken to the next form
            //super safe Admin password is "admin1234" Username is "admin"

            if (txtUser.Text == "admin" && txtPass.Text == "admin1234")
            {
                //if the username and password are correct, the user is taken to the next form
                BakeryDirectory bakeryDirectory = new BakeryDirectory();
                bakeryDirectory.Show();
                this.Hide();
            }
            else
            {
                //if the username and password are incorrect, the user is shown an error message
                MessageBox.Show("Incorrect username or password. Please try again.");
            }

        }
    }
}
