using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FountainCityBakery.Services
{
    public static class BakeryInitializer
    {
        public static void Initialize()
        {
            var dataStore = new DataStore();

            // Create sample records if no saved data exists.
            if (!dataStore.DataFileExists())
            {
                var seedData = SeedData.Create();
                dataStore.Save(seedData);
            }
            else
            {
                // Load existing data without overwriting it.
                dataStore.Load();
            }
        }
    }
}