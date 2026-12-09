using System;
using System.Collections.Generic;
using System.Text;

namespace FountainCityBakery.Branches.CapitalHill.Models
{
    public abstract class BakeryMenuItem  //This class is used to create a product object that will be used to store the product information in the database.
    {

           
        public string Id { get; set; } //IdNumber
        public string Name { get; set; } //Name of the product
        public decimal Price { get; set; } //Price of the product
        public string Description { get; set; } //Description of the product
        public string Category { get; set; } //Category of the product

            
        public int SeasonStartMonth { get; set; } // September
        public int SeasonStartDay { get; set; } // 15
        public int SeasonEndMonth { get; set; } // November        
        public int SeasonEndDay { get; set; } // 30

        public string ImageFileName { get; set; } = string.Empty; //Image file name for the product

        public bool IsSeasonal { get; set; } // when they are in season

            
        protected BakeryMenuItem() //Constructor
        {     
            Id = "";    
            Name = "";
            Description = "";
            Category = "";
        }

            
        public bool IsInStock(DateTime date)    
        {
                
            if (!IsSeasonal)
                
            {
            
                return true;
                
            }

            
            //Use the month and day of the date to determine if the product is in stock.
            
            //For example, if the product is only available in the summer, it will not be in stock in the winter.
            
            int current = date.Month *100 + date.Day;
            
            int start = SeasonStartMonth * 100 + SeasonStartDay; // September 15th
            
            int end = SeasonEndMonth * 100 + SeasonEndDay; // November 30th
                
            if (start <= end)
            {
                return current >= start && current <= end;    
            }
   
            return current >= start || current <= end;
            
        }

        
        public abstract string GetDisplayText();



    }


}
