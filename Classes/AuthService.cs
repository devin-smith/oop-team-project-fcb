using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FountainCityBakery.Classes
{
    public static class AuthService
    {
        // Main admin credentials
        private const string AdminUsername = "admin";
        private const string AdminPassword = "admin123";

        // Individual branch credentials
        private static readonly Dictionary<string, (string Username, string Password)>
            BranchCredentials = new()
        {
            { "HeritagePark", ("heritageadmin", "heritageadmin123") },
            { "CootersPond", ("cootersadmin", "cooters123") }
        };

        // Validate main admin login
        public static bool ValidateAdmin(string username, string password)
        {
            return username == AdminUsername &&
                   password == AdminPassword;
        }

        // Validate individual branch login
        public static bool ValidateBranch(
            string branchName, string username, string password)
        {
            if (BranchCredentials.TryGetValue(branchName, out var credentials))
            {
                return username == credentials.Username &&
                       password == credentials.Password;
            }

            return false;
        }
    }
}