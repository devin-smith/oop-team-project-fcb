#nullable disable

namespace FountainCityBakery.Branches.Cottongin.Forms
{

partial class CustomerAccountForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblLoginTitle = new Label();
            lblLoginEmail = new Label();
            txtLoginEmail = new TextBox();
            lblLoginPassword = new Label();
            txtLoginPassword = new TextBox();
            btnSignIn = new Button();
            btnSignOut = new Button();
            lblHistoryTitle = new Label();
            lvHistory = new ListView();
            colHOrder = new ColumnHeader();
            colHPickup = new ColumnHeader();
            colHStatus = new ColumnHeader();
            colHTotal = new ColumnHeader();
            lblCreateTitle = new Label();
            lblNewName = new Label();
            txtNewName = new TextBox();
            lblNewEmail = new Label();
            txtNewEmail = new TextBox();
            lblNewPhone = new Label();
            txtNewPhone = new TextBox();
            lblNewPassword = new Label();
            txtNewPassword = new TextBox();
            btnCreate = new Button();
            lblMessage = new Label();
            pnlButtonBar = new Panel();
            btnBack = new Button();
            btnGuest = new Button();
            pnlBanner = new Panel();
            lblBannerTitle = new Label();
            lblBannerSubtitle = new Label();
            pnlBannerStripe = new Panel();
            pnlButtonBar.SuspendLayout();
            pnlBanner.SuspendLayout();
            SuspendLayout();
            // 
            // lblLoginTitle
            // 
            lblLoginTitle.AutoSize = true;
            lblLoginTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
            lblLoginTitle.ForeColor = Color.FromArgb(46, 111, 158);
            lblLoginTitle.Location = new Point(24, 112);
            lblLoginTitle.Name = "lblLoginTitle";
            lblLoginTitle.Size = new Size(180, 49);
            lblLoginTitle.TabIndex = 0;
            lblLoginTitle.Text = "Sign In";
            // 
            // lblLoginEmail
            // 
            lblLoginEmail.AutoSize = true;
            lblLoginEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLoginEmail.ForeColor = Color.FromArgb(94, 64, 43);
            lblLoginEmail.Location = new Point(24, 150);
            lblLoginEmail.Name = "lblLoginEmail";
            lblLoginEmail.Size = new Size(101, 45);
            lblLoginEmail.TabIndex = 1;
            lblLoginEmail.Text = "Email";
            // 
            // txtLoginEmail
            // 
            txtLoginEmail.BackColor = Color.White;
            txtLoginEmail.BorderStyle = BorderStyle.FixedSingle;
            txtLoginEmail.Font = new Font("Segoe UI", 14F);
            txtLoginEmail.ForeColor = Color.FromArgb(94, 64, 43);
            txtLoginEmail.Location = new Point(24, 174);
            txtLoginEmail.Name = "txtLoginEmail";
            txtLoginEmail.Size = new Size(430, 57);
            txtLoginEmail.TabIndex = 2;
            // 
            // lblLoginPassword
            // 
            lblLoginPassword.AutoSize = true;
            lblLoginPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLoginPassword.ForeColor = Color.FromArgb(94, 64, 43);
            lblLoginPassword.Location = new Point(24, 212);
            lblLoginPassword.Name = "lblLoginPassword";
            lblLoginPassword.Size = new Size(163, 45);
            lblLoginPassword.TabIndex = 3;
            lblLoginPassword.Text = "Password";
            // 
            // txtLoginPassword
            // 
            txtLoginPassword.BackColor = Color.White;
            txtLoginPassword.BorderStyle = BorderStyle.FixedSingle;
            txtLoginPassword.Font = new Font("Segoe UI", 14F);
            txtLoginPassword.ForeColor = Color.FromArgb(94, 64, 43);
            txtLoginPassword.Location = new Point(24, 236);
            txtLoginPassword.Name = "txtLoginPassword";
            txtLoginPassword.Size = new Size(430, 57);
            txtLoginPassword.TabIndex = 4;
            txtLoginPassword.UseSystemPasswordChar = true;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = Color.FromArgb(46, 111, 158);
            btnSignIn.Cursor = Cursors.Hand;
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.Font = new Font("Segoe UI Semibold", 13F);
            btnSignIn.ForeColor = Color.FromArgb(250, 245, 233);
            btnSignIn.Location = new Point(24, 284);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(200, 56);
            btnSignIn.TabIndex = 5;
            btnSignIn.Text = "Sign In";
            btnSignIn.UseVisualStyleBackColor = false;
            btnSignIn.Click += btnSignIn_Click;
            // 
            // btnSignOut
            // 
            btnSignOut.BackColor = Color.FromArgb(238, 228, 205);
            btnSignOut.Cursor = Cursors.Hand;
            btnSignOut.FlatAppearance.BorderSize = 0;
            btnSignOut.FlatStyle = FlatStyle.Flat;
            btnSignOut.Font = new Font("Segoe UI Semibold", 13F);
            btnSignOut.ForeColor = Color.FromArgb(94, 64, 43);
            btnSignOut.Location = new Point(240, 284);
            btnSignOut.Name = "btnSignOut";
            btnSignOut.Size = new Size(200, 56);
            btnSignOut.TabIndex = 6;
            btnSignOut.Text = "Sign Out";
            btnSignOut.UseVisualStyleBackColor = false;
            btnSignOut.Click += btnSignOut_Click;
            // 
            // lblHistoryTitle
            // 
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
            lblHistoryTitle.ForeColor = Color.FromArgb(46, 111, 158);
            lblHistoryTitle.Location = new Point(24, 360);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(689, 49);
            lblHistoryTitle.TabIndex = 7;
            lblHistoryTitle.Text = "Sign in to see your past orders";
            // 
            // lvHistory
            // 
            lvHistory.BackColor = Color.White;
            lvHistory.BorderStyle = BorderStyle.FixedSingle;
            lvHistory.Columns.AddRange(new ColumnHeader[] { colHOrder, colHPickup, colHStatus, colHTotal });
            lvHistory.Font = new Font("Segoe UI", 12F);
            lvHistory.ForeColor = Color.FromArgb(94, 64, 43);
            lvHistory.FullRowSelect = true;
            lvHistory.GridLines = true;
            lvHistory.Location = new Point(24, 400);
            lvHistory.MultiSelect = false;
            lvHistory.Name = "lvHistory";
            lvHistory.Size = new Size(456, 220);
            lvHistory.TabIndex = 8;
            lvHistory.UseCompatibleStateImageBehavior = false;
            lvHistory.View = View.Details;
            // 
            // colHOrder
            // 
            colHOrder.Text = "Order #";
            colHOrder.Width = 160;
            // 
            // colHPickup
            // 
            colHPickup.Text = "Pickup";
            colHPickup.Width = 120;
            // 
            // colHStatus
            // 
            colHStatus.Text = "Status";
            colHStatus.Width = 84;
            // 
            // colHTotal
            // 
            colHTotal.Text = "Total";
            colHTotal.Width = 72;
            // 
            // lblCreateTitle
            // 
            lblCreateTitle.AutoSize = true;
            lblCreateTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
            lblCreateTitle.ForeColor = Color.FromArgb(46, 111, 158);
            lblCreateTitle.Location = new Point(520, 112);
            lblCreateTitle.Name = "lblCreateTitle";
            lblCreateTitle.Size = new Size(428, 49);
            lblCreateTitle.TabIndex = 9;
            lblCreateTitle.Text = "Create an Account";
            // 
            // lblNewName
            // 
            lblNewName.AutoSize = true;
            lblNewName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNewName.ForeColor = Color.FromArgb(94, 64, 43);
            lblNewName.Location = new Point(520, 150);
            lblNewName.Name = "lblNewName";
            lblNewName.Size = new Size(179, 45);
            lblNewName.TabIndex = 10;
            lblNewName.Text = "Your name";
            // 
            // txtNewName
            // 
            txtNewName.BackColor = Color.White;
            txtNewName.BorderStyle = BorderStyle.FixedSingle;
            txtNewName.Font = new Font("Segoe UI", 14F);
            txtNewName.ForeColor = Color.FromArgb(94, 64, 43);
            txtNewName.Location = new Point(520, 174);
            txtNewName.Name = "txtNewName";
            txtNewName.Size = new Size(456, 57);
            txtNewName.TabIndex = 11;
            // 
            // lblNewEmail
            // 
            lblNewEmail.AutoSize = true;
            lblNewEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNewEmail.ForeColor = Color.FromArgb(94, 64, 43);
            lblNewEmail.Location = new Point(520, 212);
            lblNewEmail.Name = "lblNewEmail";
            lblNewEmail.Size = new Size(101, 45);
            lblNewEmail.TabIndex = 12;
            lblNewEmail.Text = "Email";
            // 
            // txtNewEmail
            // 
            txtNewEmail.BackColor = Color.White;
            txtNewEmail.BorderStyle = BorderStyle.FixedSingle;
            txtNewEmail.Font = new Font("Segoe UI", 14F);
            txtNewEmail.ForeColor = Color.FromArgb(94, 64, 43);
            txtNewEmail.Location = new Point(520, 236);
            txtNewEmail.Name = "txtNewEmail";
            txtNewEmail.Size = new Size(456, 57);
            txtNewEmail.TabIndex = 13;
            // 
            // lblNewPhone
            // 
            lblNewPhone.AutoSize = true;
            lblNewPhone.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNewPhone.ForeColor = Color.FromArgb(94, 64, 43);
            lblNewPhone.Location = new Point(520, 274);
            lblNewPhone.Name = "lblNewPhone";
            lblNewPhone.Size = new Size(241, 45);
            lblNewPhone.TabIndex = 14;
            lblNewPhone.Text = "Phone number";
            // 
            // txtNewPhone
            // 
            txtNewPhone.BackColor = Color.White;
            txtNewPhone.BorderStyle = BorderStyle.FixedSingle;
            txtNewPhone.Font = new Font("Segoe UI", 14F);
            txtNewPhone.ForeColor = Color.FromArgb(94, 64, 43);
            txtNewPhone.Location = new Point(520, 298);
            txtNewPhone.Name = "txtNewPhone";
            txtNewPhone.Size = new Size(456, 57);
            txtNewPhone.TabIndex = 15;
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNewPassword.ForeColor = Color.FromArgb(94, 64, 43);
            lblNewPassword.Location = new Point(520, 336);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(714, 45);
            lblNewPassword.TabIndex = 16;
            lblNewPassword.Text = "Password (8+ characters, at least one number)";
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = Color.White;
            txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewPassword.Font = new Font("Segoe UI", 14F);
            txtNewPassword.ForeColor = Color.FromArgb(94, 64, 43);
            txtNewPassword.Location = new Point(520, 360);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(456, 57);
            txtNewPassword.TabIndex = 17;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(222, 168, 62);
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI Semibold", 13F);
            btnCreate.ForeColor = Color.FromArgb(94, 64, 43);
            btnCreate.Location = new Point(520, 416);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(240, 56);
            btnCreate.TabIndex = 18;
            btnCreate.Text = "Create Account";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // lblMessage
            // 
            lblMessage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMessage.ForeColor = Color.FromArgb(184, 84, 36);
            lblMessage.Location = new Point(520, 490);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(456, 130);
            lblMessage.TabIndex = 19;
            // 
            // pnlButtonBar
            // 
            pnlButtonBar.BackColor = Color.FromArgb(238, 228, 205);
            pnlButtonBar.Controls.Add(btnBack);
            pnlButtonBar.Controls.Add(btnGuest);
            pnlButtonBar.Dock = DockStyle.Bottom;
            pnlButtonBar.Location = new Point(0, 636);
            pnlButtonBar.Name = "pnlButtonBar";
            pnlButtonBar.Size = new Size(1000, 84);
            pnlButtonBar.TabIndex = 20;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(238, 228, 205);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Semibold", 13F);
            btnBack.ForeColor = Color.FromArgb(94, 64, 43);
            btnBack.Location = new Point(18, 14);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 56);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnGuest
            // 
            btnGuest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGuest.BackColor = Color.FromArgb(238, 228, 205);
            btnGuest.Cursor = Cursors.Hand;
            btnGuest.FlatAppearance.BorderSize = 0;
            btnGuest.FlatStyle = FlatStyle.Flat;
            btnGuest.Font = new Font("Segoe UI Semibold", 13F);
            btnGuest.ForeColor = Color.FromArgb(94, 64, 43);
            btnGuest.Location = new Point(752, 14);
            btnGuest.Name = "btnGuest";
            btnGuest.Size = new Size(230, 56);
            btnGuest.TabIndex = 1;
            btnGuest.Text = "Continue as Guest";
            btnGuest.UseVisualStyleBackColor = false;
            btnGuest.Click += btnGuest_Click;
            // 
            // pnlBanner
            // 
            pnlBanner.BackColor = Color.FromArgb(46, 111, 158);
            pnlBanner.Controls.Add(lblBannerTitle);
            pnlBanner.Controls.Add(lblBannerSubtitle);
            pnlBanner.Controls.Add(pnlBannerStripe);
            pnlBanner.Dock = DockStyle.Top;
            pnlBanner.Location = new Point(0, 0);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Size = new Size(1000, 100);
            pnlBanner.TabIndex = 21;
            // 
            // lblBannerTitle
            // 
            lblBannerTitle.AutoSize = true;
            lblBannerTitle.Font = new Font("Georgia", 26F, FontStyle.Bold);
            lblBannerTitle.ForeColor = Color.FromArgb(250, 245, 233);
            lblBannerTitle.Location = new Point(24, 10);
            lblBannerTitle.Name = "lblBannerTitle";
            lblBannerTitle.Size = new Size(527, 81);
            lblBannerTitle.TabIndex = 0;
            lblBannerTitle.Text = "Your Account";
            // 
            // lblBannerSubtitle
            // 
            lblBannerSubtitle.AutoSize = true;
            lblBannerSubtitle.Font = new Font("Segoe UI", 12F);
            lblBannerSubtitle.ForeColor = Color.FromArgb(250, 245, 233);
            lblBannerSubtitle.Location = new Point(28, 58);
            lblBannerSubtitle.Name = "lblBannerSubtitle";
            lblBannerSubtitle.Size = new Size(810, 45);
            lblBannerSubtitle.TabIndex = 1;
            lblBannerSubtitle.Text = "An account is optional. You can always order as a guest.";
            // 
            // pnlBannerStripe
            // 
            pnlBannerStripe.BackColor = Color.FromArgb(222, 168, 62);
            pnlBannerStripe.Dock = DockStyle.Bottom;
            pnlBannerStripe.Location = new Point(0, 94);
            pnlBannerStripe.Name = "pnlBannerStripe";
            pnlBannerStripe.Size = new Size(1000, 6);
            pnlBannerStripe.TabIndex = 2;
            // 
            // CustomerAccountForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(250, 245, 233);
            ClientSize = new Size(1000, 720);
            Controls.Add(lblLoginTitle);
            Controls.Add(lblLoginEmail);
            Controls.Add(txtLoginEmail);
            Controls.Add(lblLoginPassword);
            Controls.Add(txtLoginPassword);
            Controls.Add(btnSignIn);
            Controls.Add(btnSignOut);
            Controls.Add(lblHistoryTitle);
            Controls.Add(lvHistory);
            Controls.Add(lblCreateTitle);
            Controls.Add(lblNewName);
            Controls.Add(txtNewName);
            Controls.Add(lblNewEmail);
            Controls.Add(txtNewEmail);
            Controls.Add(lblNewPhone);
            Controls.Add(txtNewPhone);
            Controls.Add(lblNewPassword);
            Controls.Add(txtNewPassword);
            Controls.Add(btnCreate);
            Controls.Add(lblMessage);
            Controls.Add(pnlButtonBar);
            Controls.Add(pnlBanner);
            Font = new Font("Segoe UI", 12F);
            ForeColor = Color.FromArgb(94, 64, 43);
            MinimumSize = new Size(900, 640);
            Name = "CustomerAccountForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - Account";
            pnlButtonBar.ResumeLayout(false);
            pnlBanner.ResumeLayout(false);
            pnlBanner.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLoginTitle;
    private Label lblLoginEmail;
    private TextBox txtLoginEmail;
    private Label lblLoginPassword;
    private TextBox txtLoginPassword;
    private Button btnSignIn;
    private Button btnSignOut;
    private Label lblHistoryTitle;
    private ListView lvHistory;
    private ColumnHeader colHOrder;
    private ColumnHeader colHPickup;
    private ColumnHeader colHStatus;
    private ColumnHeader colHTotal;
    private Label lblCreateTitle;
    private Label lblNewName;
    private TextBox txtNewName;
    private Label lblNewEmail;
    private TextBox txtNewEmail;
    private Label lblNewPhone;
    private TextBox txtNewPhone;
    private Label lblNewPassword;
    private TextBox txtNewPassword;
    private Button btnCreate;
    private Label lblMessage;
    private Panel pnlButtonBar;
    private Button btnBack;
    private Button btnGuest;
    private Panel pnlBanner;
    private Label lblBannerTitle;
    private Label lblBannerSubtitle;
    private Panel pnlBannerStripe;
}
}
