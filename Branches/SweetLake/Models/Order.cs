using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FountainCityBakery.Branches.SweetLake.Models
{
    public class Order
    {
        // Order processing and status logic will be implemented later.

        public Customer Customer { get; set; }

        public List<OrderItem> Items { get; set; }

        public string OrderStatus { get; set; }
    }
}
