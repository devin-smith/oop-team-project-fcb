using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace FountainCityBakery.Branches.CapitalHill.Services
{
    public  class SchedulingService 
    {   

        public bool IsOrderAllowed(DateTime orderTime)
        {

            if (orderTime.DayOfWeek == DayOfWeek.Monday)
            {
                return false; // Orders are not allowed on Mondays
            }

            if (orderTime.DayOfWeek == DayOfWeek.Sunday)
            {    
                if (orderTime.TimeOfDay < new TimeSpan(7, 0, 0) || orderTime.TimeOfDay > new TimeSpan(13, 0, 0))
                {
                    return false; // Orders are not allowed on Sundays before 7 am or after 1 pm
                }
            
            }

            if (orderTime.DayOfWeek == DayOfWeek.Tuesday || orderTime.DayOfWeek == DayOfWeek.Wednesday || orderTime.DayOfWeek == DayOfWeek.Thursday || orderTime.DayOfWeek == DayOfWeek.Friday || orderTime.DayOfWeek == DayOfWeek.Saturday)
            {
                if (orderTime.TimeOfDay < new TimeSpan(7, 0, 0) || orderTime.TimeOfDay > new TimeSpan(17, 30, 0))
                {
                    return false; // Orders are not allowed on Tuesday, Wednesday, Thursday, or Friday before 7 AM or after 5:30 PM
                }
            }

            // This method is used to determine if an order is allowed based on the order details.
            // For example, it can check if the order is within the allowed time frame, if the order is for a valid item, and if the order meets any other requirements.
            return true; // Placeholder return value
        }

    }
}
