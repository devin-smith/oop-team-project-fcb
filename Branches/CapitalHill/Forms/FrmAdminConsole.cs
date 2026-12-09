using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FountainCityBakery.Branches.CapitalHill.Forms
{
    public partial class FrmAdminConsole : Form
    {
        public FrmAdminConsole()
        {
            InitializeComponent();
        }

        private void BtnLogOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
