using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace FountainCityBakery.Classes
{
    public static class AdminTheme
    {
        // Branding
        public const string CompanyName = "Fountain City Bakery";
        public const string Tagline = "Prattville's Source for Baked Goods";
        public static readonly Size FormSize = new Size(820, 540);

        // Common Text
        public const string WelcomeMessage = "Welcome Back, Admin!";
        public const string SignOutText = "Not you? Sign Out";
        public const string LoginTitle = "Admin Login";
        public const string ConsoleTitle = "Admin Console";
        public const string SignInText = "Sign In";
        public const string UsernameText = "Username";
        public const string PasswordText = "Password";
        public const string BranchHeading = "Choose a Branch";
        public const string ExitText = "Exit";

        // Brand Colors
        public static readonly Color PrimaryColor =
            ColorTranslator.FromHtml("#5A6C2E");

        public static readonly Color SecondaryColor =
            ColorTranslator.FromHtml("#7E827E");

        public static readonly Color AccentColor =
            ColorTranslator.FromHtml("#91002E");

        // Background and Foreground Colors
        public static readonly Color BackgroundColor =
            ColorTranslator.FromHtml("#FAF6EB");

        public static readonly Color ForegroundColor =
            ColorTranslator.FromHtml("#222222");

        public static readonly Color InputBackgroundColor =
            ColorTranslator.FromHtml("#F5F5F5");

        public static readonly Color ButtonTextColor = Color.White;
        public static readonly Color ExitColor = Color.DarkRed;

        // Disabled Button Colors
        public static readonly Color DisabledButtonColor =
            ColorTranslator.FromHtml("#E6E6E6");

        public static readonly Color DisabledButtonTextColor =
            ColorTranslator.FromHtml("#888888");

        // Link Colors
        public static readonly Color LinkColor = AccentColor;
        public static readonly Color LinkHoverColor = PrimaryColor;

        // Typography
        public const string FontFamily = "Segoe UI";

        public static readonly Font DefaultFont =
            new Font(FontFamily, 10F);

        public static readonly Font TitleFont =
            new Font(FontFamily, 18F, FontStyle.Bold);

        public static readonly Font HeadingFont =
            new Font(FontFamily, 14F, FontStyle.Bold);

        public static readonly Font ButtonFont =
            new Font(FontFamily, 11F, FontStyle.Bold);

        // Apply Theme to Form
        public static void Apply(Form form)
        {
            form.BackColor = BackgroundColor;
            form.ForeColor = ForegroundColor;
            form.Font = DefaultFont;

            ApplyControls(form.Controls);
        }

        // Apply Theme to Controls
        private static void ApplyControls(
            Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is Button button)
                {
                    button.UseVisualStyleBackColor = false;
                    button.Font = ButtonFont;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;

                    button.BackColor = button.Enabled
                        ? PrimaryColor
                        : DisabledButtonColor;

                    button.ForeColor = button.Enabled
                        ? ButtonTextColor
                        : DisabledButtonTextColor;

                    button.Cursor = button.Enabled
                        ? Cursors.Hand
                        : Cursors.Default;
                }
                else if (control is TextBox textBox)
                {
                    textBox.BackColor = InputBackgroundColor;
                    textBox.ForeColor = ForegroundColor;
                    textBox.Font = DefaultFont;
                }
                else if (control is LinkLabel link)
                {
                    link.BackColor = Color.Transparent;
                    link.LinkColor = LinkColor;
                    link.ActiveLinkColor = LinkHoverColor;
                    link.VisitedLinkColor = LinkColor;
                    link.Font = DefaultFont;
                }
                else if (control is Label label)
                {
                    label.BackColor = Color.Transparent;
                    label.ForeColor = ForegroundColor;
                }
                else if (control is Panel panel)
                {
                    panel.BackColor = BackgroundColor;
                    panel.ForeColor = ForegroundColor;
                }
                else if (control is PictureBox pictureBox)
                {
                    pictureBox.BackColor = BackgroundColor;
                }

                // Apply styling to nested controls
                if (control.HasChildren)
                {
                    ApplyControls(control.Controls);
                }
            }
        }

        public static void ApplyExitButton(Button button)
        {
            button.BackColor = ExitColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.UseVisualStyleBackColor = false;
        }
    }
}