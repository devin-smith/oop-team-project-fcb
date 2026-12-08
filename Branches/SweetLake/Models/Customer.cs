using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FountainCityBakery.Branches.SweetLake.Models
{
 
    public class Customer
    {
        // Customer information will be implemented in a later phase.

        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        // Indicates whether the customer has an account.
        public bool HasAccount { get; set; }

        // Allergy information is safety-critical.
        public string AllergyInformation { get; set; }
    }
}
