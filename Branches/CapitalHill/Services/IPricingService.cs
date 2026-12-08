using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes___Fisher.Services
{
    public interface IPricingService
    {
        decimal CalculatePrice(decimal subtotal);
    }
}
