using System;
using System.Collections.Generic;
using System.Text;

namespace FountainCityBakery.Branches.CapitalHill.Models
{
    public class BakeryItems : BakeryMenuItem
    {
        // This class is used to create a product object that will be used to store the product information in the database.

        public BakeryItems()
        {
        }

        public override string GetDisplayText()
        {
            return Name + " - " + Price.ToString("C") + " - " + Description;
        }


    }
}
