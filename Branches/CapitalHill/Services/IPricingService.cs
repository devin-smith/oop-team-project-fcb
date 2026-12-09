using System;
using System.Collections.Generic;
using System.Text;

namespace FountainCityBakery.Branches.CapitalHill.Services
{
    public interface IPricingService
    {
        decimal CalculatePrice(decimal subtotal);
    }
}
