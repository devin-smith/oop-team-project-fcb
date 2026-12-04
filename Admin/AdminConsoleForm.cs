using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FountainCityBakery.Admin
{
    public partial class AdminConsoleForm : Form
    {
        public AdminConsoleForm()
        {
            InitializeComponent();

            // Register navigation events
            labelSignOut.Click += labelSignOut_Click;
            buttonExit.Click += buttonExit_Click;
            buttonHeritagePark.Click += buttonHeritagePark_Click;

            // Configure Sign Out cursor
            labelSignOut.Cursor = Cursors.Hand;

            // Disable branches not yet integrated
            buttonCottonGin.Enabled = false;
            buttonRiversTrail.Enabled = false;
            buttonSwetLake.Enabled = false;
            buttonCaptialHill.Enabled = false;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void labelSignOut_Click(object sender, EventArgs e)
        {
            Hide();

            using (AdminLoginForm login = new AdminLoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Show();
                }
                else
                {
                    Close();
                }
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonHeritagePark_Click(object sender, EventArgs e)
        {
            Hide();

            try
            {
                using (var branch = new Branches.HeritagePark.Forms.AdminLoginForm())
                {
                    branch.ShowDialog();
                }
            }
            finally
            {
                Show();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}