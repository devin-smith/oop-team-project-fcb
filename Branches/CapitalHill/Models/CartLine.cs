using System;
using System.Collections.Generic;
using System.Text;

namespace FountainCityBakery.Branches.CapitalHill.Models
{
    public class CartLine
    {
        public BakeryMenuItem Item { get; set; }

        public int Quantity { get; set; }

        public decimal LineTotal // This property calculates the total price for the line item based on the quantity and the price of the item.
        {
            get 
            { 
                return Item.Price * Quantity; 
            }
        }

        public CartLine(BakeryMenuItem item, int quantity) // This constructor initializes a new instance of the CartLine class with the specified item and quantity.
        {
            Item = item;
            Quantity = quantity;
        }

    }
}
