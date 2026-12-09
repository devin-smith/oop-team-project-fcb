using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using FountainCityBakery.Classes;

namespace FountainCityBakery.Branches.HeritagePark.Forms
{
    public class BaseForm : Form
    {
        public BaseForm()
        {
            // Apply centralized theme
            AdminTheme.Apply(this);

            // Standard form properties
            this.Size = AdminTheme.FormSize;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}