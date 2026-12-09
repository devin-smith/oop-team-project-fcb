using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using FountainCityBakery.Branches.CapitalHill.Models;

namespace FountainCityBakery.Branches.CapitalHill.Services
{ 
    public class OrderService
    {
        private readonly String filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "orders.json");

        private List<Order> orders = new List<Order>();

        public void SaveOrder(Order order)
        {
            string? folder = Path.GetDirectoryName(filePath);

            if (folder != null)
            {
                Directory.CreateDirectory(folder);
            }

            orders.Add(order);

            string json = JsonSerializer.Serialize(orders, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(filePath, json);
        }
        public List<Order> GetOrders()
        {
            return orders;
        }


    }
}
