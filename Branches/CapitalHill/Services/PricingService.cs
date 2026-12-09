using System;
using System.Collections.Generic;
using System.Text;

namespace FountainCityBakery.Branches.CapitalHill.Services
{
    public class PricingService : IPricingService // This class is used to calculate the price of an order based on the order details.
    {

        public decimal CalculatePrice(decimal subtotal) 
        {
            if (subtotal >= 100)
            {
                //subtotal *= 0.88m; // Apply a 12% discount for orders over $100

                decimal discountAmount = subtotal * 0.12m; // Calculate the discount amount

                subtotal -= discountAmount; // Subtract the discount amount from the subtotal

            }

            else if (subtotal >= 50)
            {
                //subtotal *= 0.95m; // Apply a 5% discount for orders between $50 and $100

                decimal discountAmount = subtotal * 0.05m; // Calculate the discount amount

                subtotal -= discountAmount; // Subtract the discount amount from the subtotal
            }

            else
            {
                subtotal *= 1.00m; // No discount for orders under $50
            }

            // This method is used to calculate the price of an order based on the order details.
            // For example, it can calculate the price based on the number of items, the type of items, and any applicable discounts.
            return subtotal; // Placeholder return value
        }


    }
}
