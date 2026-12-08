using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FountainCityBakery.Branches.RiversTrail
{
    public partial class CustomerAccountCreation : Form
    {
        public CustomerAccountCreation()
        {
            // this is the constructor for the CustomerAccountCreation form, which initializes the form and its components pretty cool if you ask me

            InitializeComponent();
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                // If either the username or password is empty, show a message box and return
                MessageBox.Show("Please enter a username and password.", "Missing details",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username.Contains("|"))
            {
                // If the username contains the | character, show a message box and return
                MessageBox.Show("The username cannot contain the | character.", "Invalid username",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // If the username and password are valid, save the new account to the Users.md file

            string usersFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Users.md");

            try
            {
                // Check if the user already exists in the file
                if (File.Exists(usersFilePath))
                {
                    foreach (string line in File.ReadAllLines(usersFilePath))
                    {
                        string[] accountDetails = line.Split(new[] { '|' }, 2);

                        if (accountDetails.Length > 0 &&
                            string.Equals(accountDetails[0].Trim(), username, StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("This user already exists.", "Account already exists",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                }

                File.AppendAllText(usersFilePath, username + "|" + password + Environment.NewLine,
                    Encoding.UTF8);

                MessageBox.Show("Account created successfully.", "Account created",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBoxUsername.Clear();
                textBoxPassword.Clear();
            }
            catch (IOException)
            {
                MessageBox.Show("The account could not be saved. Please try again.", "Save error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("The application does not have permission to save the account.", "Save error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            CustomerAccountCreation customerAccountCreation = new CustomerAccountCreation();
            customerAccountCreation.Close();
           Form1 form1 = new Form1();
           form1.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            CustomerAccountCreation customerAccountCreation = new CustomerAccountCreation();
            customerAccountCreation.Close();
            CustomerLogin customerLogin = new CustomerLogin();
            customerLogin.Show();
        }
    }
}
