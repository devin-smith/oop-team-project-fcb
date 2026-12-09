using FountainCityBakery.Branches.CapitalHill.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace FountainCityBakery.Branches.CapitalHill.Services
{
    public class MenuService 
    {

        private List<BakeryItems> items = new List<BakeryItems>();
        // This class is used to create a product object that will be used to store the product information in the database.

        public void LoadSeedData() // This method is used to load the seed data into the menuItems list. It is called when the application starts.
        {
            items.Clear();

            //Regular bakery item
            items.Add(new BakeryItems
            {
                Id = "B001",
                Name = "Chocolate Chip Cookie",
                Price = 1.99m,
                Description = "A classic chocolate chip cookie made with real butter and chocolate chips.",
                Category = "Cookies",
                IsSeasonal = false,
                ImageFileName = "ChocolateChipCookie.jpg"
            });

            //assigned seasonal item
            items.Add(new BakeryItems
            {
                Id = "S002",
                Name = "Apple Cider Donut",
                Price = 12.99m,
                Description = "A classic apple cider donut made with real apple cider and spices.",
                Category = "Seasonal Treats",
                IsSeasonal = true,
                SeasonStartMonth = 9, // September
                SeasonStartDay = 15, // 15th
                SeasonEndMonth = 11, // November
                SeasonEndDay = 30, // 30th
                ImageFileName = "AppleCideerDonut.jpg"
            });

        }

        public List<BakeryItems> GetAvialableItems(DateTime date)   
        {
            return items
                .Where(item => item.IsInStock(date))
                .ToList();
        }

        public List<BakeryItems> GetItemsByCategory(string category, DateTime data)
        {
            return GetAvialableItems(data)
                .Where(item => item.Category == category)
                .ToList();

        }

        public List<string> GetCategories()
        {
            return items
                .Select(item => item.Category)
                .Distinct()
                .OrderBy(category => category)
                .ToList();
        }

    }
}
