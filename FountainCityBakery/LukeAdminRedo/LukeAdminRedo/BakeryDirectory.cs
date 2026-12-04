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

        private void btnCootersPond_Click(object sender, EventArgs e)
        {
            //for cooters pond, we will open a new form that will show the menu for that bakery
        }

        private void btnCottonGin_Click(object sender, EventArgs e)
        {
            //for cotton gin, we will open a new form that will show the menu for that bakery
        }

        private void btnCaptialHill_Click(object sender, EventArgs e)
        {
            //for capital hill, we will open a new form that will show the menu for that bakery
        }

        private void btnHeritagePark_Click(object sender, EventArgs e)
        {
            //for heritage park, we will open a new form that will show the menu for that bakery
        }

        private void btnRiversTrail_Click(object sender, EventArgs e)
        {
            //for rivers trail, we will open a new form that will show the menu for that bakery
            Application.Run(new Olive)

        }

        private void btnSweetLake_Click(object sender, EventArgs e)
        {
            //for sweet lake, we will open a new form that will show the menu for that bakery
        }
    }
}
