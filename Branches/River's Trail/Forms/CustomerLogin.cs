using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FountainCityBakery.Branches.RiversTrail
{
    public partial class CustomerLogin : Form
    {
        public CustomerLogin()
        {
            InitializeComponent();
        }
        public bool IsLoggedIn { get; private set; } = false;
        //public int PreviousOrderCount { get; set; } = 0;

        // make it so that if a person is logged in, they can access the ordering form
        //If the user doesnt exist in a list of users, they are asked if they want to make a new user
        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox3.Text;
            string usersFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Users.md");
            bool validLogin = false;

            try
            {
                if (File.Exists(usersFilePath))
                {
                    // Read the user file and check if the username and password match
                    foreach (string line in File.ReadAllLines(usersFilePath))
                    {
                        string[] accountDetails = line.Split(new[] { '|' }, 2);

                        if (accountDetails.Length == 2 &&
                            string.Equals(accountDetails[0].Trim(), username, StringComparison.OrdinalIgnoreCase) &&
                            accountDetails[1] == password)
                        {
                            validLogin = true;
                            break;
                        }
                    }
                }

                if (!validLogin)
                {
                    // If the login is not valid, set IsLoggedIn to false and show a message box
                    IsLoggedIn = false;
                    MessageBox.Show("This user doesn't exist or the password is incorrect.", "Login failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                IsLoggedIn = true;
                CustomerOrderingForm cust = new CustomerOrderingForm();
                cust.Show();
            }
            catch (IOException)
            {
                // If there is an error reading the user file, set IsLoggedIn to false and show a message box
                IsLoggedIn = false;
                MessageBox.Show("The user file could not be read. Please try again.", "Login error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //exit button
            CustomerLogin customerLogin = new CustomerLogin();
            customerLogin.Close();
        }

        private void buttonCreateAccount_Click(object sender, EventArgs e)
        {
            CustomerAccountCreation customerAccountCreation = new CustomerAccountCreation();
            customerAccountCreation.Show();
            
        }

        private void CustomerLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
