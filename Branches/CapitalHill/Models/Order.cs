using System;
using System.Collections.Generic;
using System.Text;

namespace FountainCityBakery.Branches.CapitalHill.Models
{
    public class Order
    {
        // This class is used to create an order object that will be used to store the order information in the database.

        public string OrderId { get; set; } = string.Empty; // Unique identifier for the order

        public string CustomerName { get; set; } = string.Empty; // Name of the customer who placed the order

        public string CustomerEmail { get; set; } = string.Empty; // Email of the customer who placed the order

        public DateTime OrderDate { get; set; } // Date and time when the order was placed

        public List<CartLine> OrderItems { get; set; } = new List<CartLine>(); // List of items in the order

        public decimal Subtotal { get; set; } // Total cost of the items in the order before any discounts

        public decimal Discount { get; set; } // Amount of discount applied to the order

        public decimal FinalTotal { get; set; } // Total cost of the order after discounts


    }
}
