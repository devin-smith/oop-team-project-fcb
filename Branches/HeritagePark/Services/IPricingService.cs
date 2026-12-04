using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FountainCityBakery.Branches.HeritagePark.Models;

namespace FountainCityBakery.Branches.HeritagePark.Services
{
    public interface IPricingService
    {
        decimal GetTotal(
            List<CartItem> items,
            bool isSignedIn,
            int previousOrders);
    }
}
