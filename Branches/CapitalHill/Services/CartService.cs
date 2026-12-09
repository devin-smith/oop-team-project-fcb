using FountainCityBakery.Branches.CapitalHill.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace FountainCityBakery.Branches.CapitalHill.Services
{
    public class CartService
    {
        private List<CartLine> cartLines = new List<CartLine>();

        public IReadOnlyList<CartLine> CartLines
        {
            get { return cartLines.AsReadOnly(); }
        }


        public decimal subtotal
        {
            get { return cartLines.Sum(line => line.LineTotal); }
        }

        public void AddToCart(BakeryMenuItem item, int quantity) //This method adds an item to the cart. If the item is already in the cart, it increases the quantity.
                                                              //If the item is not in the cart, it adds a new line item to the cart.
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (quantity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least 1.");
            }

            CartLine existingLine = cartLines.FirstOrDefault(line => line.Item.Id == item.Id);

            if (existingLine != null)
            {
                existingLine.Quantity += quantity;
            }
            else
            {
                cartLines.Add(new CartLine(item, quantity));
            }
        }

        public void ChangeQuantity(string itemId, int quantity) //Changes the quantity of an item in the cart.
                                                                //If the item is not in the cart, it throws an exception.
        {
            if (quantity < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(quantity), "Quantity cannot be negative. It must be at least 1.");
            }

            CartLine line = cartLines.FirstOrDefault(x => x.Item.Id == itemId);

            if (line == null)
            {
                throw new InvalidOperationException("Item not found in cart.");
            }
           
            line.Quantity = quantity;
        }

        public void RemoveItem(string itemId) //Removes an item from the cart.
                                              //If the item is not in the cart, it does nothing.
        {
            CartLine line = cartLines.FirstOrDefault(x => x.Item.Id == itemId);
            if (line != null)
            {
                cartLines.Remove(line);
            }
        }

        public void ClearCart() //Clears the cart of all items.
        {
            cartLines.Clear();
        }

    }
}
