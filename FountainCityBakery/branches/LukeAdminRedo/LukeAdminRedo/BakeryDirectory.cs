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
    public partial class BakeryDirectory : Form
    {
        public BakeryDirectory()
        {
            InitializeComponent();
            // This is where we can set the text of the label to include the user's name
            // HelloLbl.Text = "Hello, " + LoginForm.userName + "!";
        }

        private void BakeryDirectory_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            BakeryDirectory bakeryDirectory = new BakeryDirectory();
            bakeryDirectory.Close();
        }
    }
}
