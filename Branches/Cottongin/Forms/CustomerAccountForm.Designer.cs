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
        this.lblLoginTitle = new Label();
        this.lblLoginEmail = new Label();
        this.txtLoginEmail = new TextBox();
        this.lblLoginPassword = new Label();
        this.txtLoginPassword = new TextBox();
        this.btnSignIn = new Button();
        this.btnSignOut = new Button();
        this.lblHistoryTitle = new Label();
        this.lvHistory = new ListView();
        this.colHOrder = new ColumnHeader();
        this.colHPickup = new ColumnHeader();
        this.colHStatus = new ColumnHeader();
        this.colHTotal = new ColumnHeader();
        this.lblCreateTitle = new Label();
        this.lblNewName = new Label();
        this.txtNewName = new TextBox();
        this.lblNewEmail = new Label();
        this.txtNewEmail = new TextBox();
        this.lblNewPhone = new Label();
        this.txtNewPhone = new TextBox();
        this.lblNewPassword = new Label();
        this.txtNewPassword = new TextBox();
        this.btnCreate = new Button();
        this.lblMessage = new Label();
        this.pnlButtonBar = new Panel();
        this.btnBack = new Button();
        this.btnGuest = new Button();
        this.pnlBanner = new Panel();
        this.lblBannerTitle = new Label();
        this.lblBannerSubtitle = new Label();
        this.pnlBannerStripe = new Panel();
        this.SuspendLayout();
        this.pnlButtonBar.SuspendLayout();
        this.pnlBanner.SuspendLayout();
        this.pnlBannerStripe.SuspendLayout();

        // lblLoginTitle
        this.lblLoginTitle.Name = "lblLoginTitle";
        this.lblLoginTitle.Location = new Point(24, 112);
        this.lblLoginTitle.Text = "Sign In";
        this.lblLoginTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblLoginTitle.ForeColor = Color.FromArgb(90, 108, 46);
        this.lblLoginTitle.AutoSize = true;
        this.lblLoginTitle.TabIndex = 0;

        // lblLoginEmail
        this.lblLoginEmail.Name = "lblLoginEmail";
        this.lblLoginEmail.Location = new Point(24, 150);
        this.lblLoginEmail.Text = "Email";
        this.lblLoginEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblLoginEmail.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblLoginEmail.AutoSize = true;
        this.lblLoginEmail.TabIndex = 1;

        // txtLoginEmail
        this.txtLoginEmail.Name = "txtLoginEmail";
        this.txtLoginEmail.BackColor = Color.White;
        this.txtLoginEmail.BorderStyle = BorderStyle.FixedSingle;
        this.txtLoginEmail.Font = new Font("Segoe UI", 14F);
        this.txtLoginEmail.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtLoginEmail.Location = new Point(24, 174);
        this.txtLoginEmail.Size = new Size(430, 34);
        this.txtLoginEmail.TabIndex = 2;

        // lblLoginPassword
        this.lblLoginPassword.Name = "lblLoginPassword";
        this.lblLoginPassword.Location = new Point(24, 212);
        this.lblLoginPassword.Text = "Password";
        this.lblLoginPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblLoginPassword.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblLoginPassword.AutoSize = true;
        this.lblLoginPassword.TabIndex = 3;

        // txtLoginPassword
        this.txtLoginPassword.Name = "txtLoginPassword";
        this.txtLoginPassword.BackColor = Color.White;
        this.txtLoginPassword.BorderStyle = BorderStyle.FixedSingle;
        this.txtLoginPassword.Font = new Font("Segoe UI", 14F);
        this.txtLoginPassword.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtLoginPassword.Location = new Point(24, 236);
        this.txtLoginPassword.Size = new Size(430, 34);
        this.txtLoginPassword.UseSystemPasswordChar = true;
        this.txtLoginPassword.TabIndex = 4;

        // btnSignIn
        this.btnSignIn.Name = "btnSignIn";
        this.btnSignIn.BackColor = Color.FromArgb(90, 108, 46);
        this.btnSignIn.Cursor = Cursors.Hand;
        this.btnSignIn.FlatStyle = FlatStyle.Flat;
        this.btnSignIn.FlatAppearance.BorderSize = 0;
        this.btnSignIn.Font = new Font("Segoe UI Semibold", 13F);
        this.btnSignIn.ForeColor = Color.FromArgb(250, 245, 233);
        this.btnSignIn.Location = new Point(24, 284);
        this.btnSignIn.Size = new Size(200, 56);
        this.btnSignIn.Text = "Sign In";
        this.btnSignIn.UseVisualStyleBackColor = false;
        this.btnSignIn.TabIndex = 5;
        this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);

        // btnSignOut
        this.btnSignOut.Name = "btnSignOut";
        this.btnSignOut.BackColor = Color.FromArgb(238, 228, 205);
        this.btnSignOut.Cursor = Cursors.Hand;
        this.btnSignOut.FlatStyle = FlatStyle.Flat;
        this.btnSignOut.FlatAppearance.BorderSize = 0;
        this.btnSignOut.Font = new Font("Segoe UI Semibold", 13F);
        this.btnSignOut.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnSignOut.Location = new Point(240, 284);
        this.btnSignOut.Size = new Size(200, 56);
        this.btnSignOut.Text = "Sign Out";
        this.btnSignOut.UseVisualStyleBackColor = false;
        this.btnSignOut.TabIndex = 6;
        this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);

        // lblHistoryTitle
        this.lblHistoryTitle.Name = "lblHistoryTitle";
        this.lblHistoryTitle.Location = new Point(24, 360);
        this.lblHistoryTitle.Text = "Sign in to see your past orders";
        this.lblHistoryTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblHistoryTitle.ForeColor = Color.FromArgb(90, 108, 46);
        this.lblHistoryTitle.AutoSize = true;
        this.lblHistoryTitle.TabIndex = 7;

        // lvHistory
        this.lvHistory.Name = "lvHistory";
        this.lvHistory.BackColor = Color.White;
        this.lvHistory.BorderStyle = BorderStyle.FixedSingle;
        this.lvHistory.Font = new Font("Segoe UI", 12F);
        this.lvHistory.ForeColor = Color.FromArgb(94, 64, 43);
        this.lvHistory.FullRowSelect = true;
        this.lvHistory.GridLines = true;
        this.lvHistory.HideSelection = false;
        this.lvHistory.Location = new Point(24, 400);
        this.lvHistory.MultiSelect = false;
        this.lvHistory.Size = new Size(456, 220);
        this.lvHistory.UseCompatibleStateImageBehavior = false;
        this.lvHistory.View = View.Details;
        this.lvHistory.Columns.AddRange(new ColumnHeader[] { this.colHOrder, this.colHPickup, this.colHStatus, this.colHTotal });
        this.lvHistory.TabIndex = 8;

        // lblCreateTitle
        this.lblCreateTitle.Name = "lblCreateTitle";
        this.lblCreateTitle.Location = new Point(520, 112);
        this.lblCreateTitle.Text = "Create an Account";
        this.lblCreateTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblCreateTitle.ForeColor = Color.FromArgb(90, 108, 46);
        this.lblCreateTitle.AutoSize = true;
        this.lblCreateTitle.TabIndex = 9;

        // lblNewName
        this.lblNewName.Name = "lblNewName";
        this.lblNewName.Location = new Point(520, 150);
        this.lblNewName.Text = "Your name";
        this.lblNewName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblNewName.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblNewName.AutoSize = true;
        this.lblNewName.TabIndex = 10;

        // txtNewName
        this.txtNewName.Name = "txtNewName";
        this.txtNewName.BackColor = Color.White;
        this.txtNewName.BorderStyle = BorderStyle.FixedSingle;
        this.txtNewName.Font = new Font("Segoe UI", 14F);
        this.txtNewName.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtNewName.Location = new Point(520, 174);
        this.txtNewName.Size = new Size(456, 34);
        this.txtNewName.TabIndex = 11;

        // lblNewEmail
        this.lblNewEmail.Name = "lblNewEmail";
        this.lblNewEmail.Location = new Point(520, 212);
        this.lblNewEmail.Text = "Email";
        this.lblNewEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblNewEmail.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblNewEmail.AutoSize = true;
        this.lblNewEmail.TabIndex = 12;

        // txtNewEmail
        this.txtNewEmail.Name = "txtNewEmail";
        this.txtNewEmail.BackColor = Color.White;
        this.txtNewEmail.BorderStyle = BorderStyle.FixedSingle;
        this.txtNewEmail.Font = new Font("Segoe UI", 14F);
        this.txtNewEmail.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtNewEmail.Location = new Point(520, 236);
        this.txtNewEmail.Size = new Size(456, 34);
        this.txtNewEmail.TabIndex = 13;

        // lblNewPhone
        this.lblNewPhone.Name = "lblNewPhone";
        this.lblNewPhone.Location = new Point(520, 274);
        this.lblNewPhone.Text = "Phone number";
        this.lblNewPhone.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblNewPhone.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblNewPhone.AutoSize = true;
        this.lblNewPhone.TabIndex = 14;

        // txtNewPhone
        this.txtNewPhone.Name = "txtNewPhone";
        this.txtNewPhone.BackColor = Color.White;
        this.txtNewPhone.BorderStyle = BorderStyle.FixedSingle;
        this.txtNewPhone.Font = new Font("Segoe UI", 14F);
        this.txtNewPhone.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtNewPhone.Location = new Point(520, 298);
        this.txtNewPhone.Size = new Size(456, 34);
        this.txtNewPhone.TabIndex = 15;

        // lblNewPassword
        this.lblNewPassword.Name = "lblNewPassword";
        this.lblNewPassword.Location = new Point(520, 336);
        this.lblNewPassword.Text = "Password (8+ characters, at least one number)";
        this.lblNewPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblNewPassword.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblNewPassword.AutoSize = true;
        this.lblNewPassword.TabIndex = 16;

        // txtNewPassword
        this.txtNewPassword.Name = "txtNewPassword";
        this.txtNewPassword.BackColor = Color.White;
        this.txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
        this.txtNewPassword.Font = new Font("Segoe UI", 14F);
        this.txtNewPassword.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtNewPassword.Location = new Point(520, 360);
        this.txtNewPassword.Size = new Size(456, 34);
        this.txtNewPassword.UseSystemPasswordChar = true;
        this.txtNewPassword.TabIndex = 17;

        // btnCreate
        this.btnCreate.Name = "btnCreate";
        this.btnCreate.BackColor = Color.FromArgb(222, 168, 62);
        this.btnCreate.Cursor = Cursors.Hand;
        this.btnCreate.FlatStyle = FlatStyle.Flat;
        this.btnCreate.FlatAppearance.BorderSize = 0;
        this.btnCreate.Font = new Font("Segoe UI Semibold", 13F);
        this.btnCreate.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnCreate.Location = new Point(520, 416);
        this.btnCreate.Size = new Size(240, 56);
        this.btnCreate.Text = "Create Account";
        this.btnCreate.UseVisualStyleBackColor = false;
        this.btnCreate.TabIndex = 18;
        this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);

        // lblMessage
        this.lblMessage.Name = "lblMessage";
        this.lblMessage.Location = new Point(520, 490);
        this.lblMessage.Text = "";
        this.lblMessage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblMessage.ForeColor = Color.FromArgb(184, 84, 36);
        this.lblMessage.AutoSize = false;
        this.lblMessage.Size = new Size(456, 130);
        this.lblMessage.TabIndex = 19;

        // pnlButtonBar
        this.pnlButtonBar.Name = "pnlButtonBar";
        this.pnlButtonBar.BackColor = Color.FromArgb(238, 228, 205);
        this.pnlButtonBar.Dock = DockStyle.Bottom;
        this.pnlButtonBar.Size = new Size(1000, 84);
        this.pnlButtonBar.TabIndex = 20;
        this.pnlButtonBar.Controls.Add(this.btnBack);
        this.pnlButtonBar.Controls.Add(this.btnGuest);

        // btnBack
        this.btnBack.Name = "btnBack";
        this.btnBack.BackColor = Color.FromArgb(238, 228, 205);
        this.btnBack.Cursor = Cursors.Hand;
        this.btnBack.FlatStyle = FlatStyle.Flat;
        this.btnBack.FlatAppearance.BorderSize = 0;
        this.btnBack.Font = new Font("Segoe UI Semibold", 13F);
        this.btnBack.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnBack.Location = new Point(18, 14);
        this.btnBack.Size = new Size(150, 56);
        this.btnBack.Text = "Back";
        this.btnBack.UseVisualStyleBackColor = false;
        this.btnBack.TabIndex = 0;
        this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

        // btnGuest
        this.btnGuest.Name = "btnGuest";
        this.btnGuest.BackColor = Color.FromArgb(238, 228, 205);
        this.btnGuest.Cursor = Cursors.Hand;
        this.btnGuest.FlatStyle = FlatStyle.Flat;
        this.btnGuest.FlatAppearance.BorderSize = 0;
        this.btnGuest.Font = new Font("Segoe UI Semibold", 13F);
        this.btnGuest.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnGuest.Location = new Point(752, 14);
        this.btnGuest.Size = new Size(230, 56);
        this.btnGuest.Text = "Continue as Guest";
        this.btnGuest.UseVisualStyleBackColor = false;
        this.btnGuest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnGuest.TabIndex = 1;
        this.btnGuest.Click += new System.EventHandler(this.btnGuest_Click);

        // pnlBanner
        this.pnlBanner.Name = "pnlBanner";
        this.pnlBanner.BackColor = Color.FromArgb(90, 108, 46);
        this.pnlBanner.Dock = DockStyle.Top;
        this.pnlBanner.Size = new Size(1000, 100);
        this.pnlBanner.TabIndex = 21;
        this.pnlBanner.Controls.Add(this.lblBannerTitle);
        this.pnlBanner.Controls.Add(this.lblBannerSubtitle);
        this.pnlBanner.Controls.Add(this.pnlBannerStripe);

        // lblBannerTitle
        this.lblBannerTitle.Name = "lblBannerTitle";
        this.lblBannerTitle.Location = new Point(24, 10);
        this.lblBannerTitle.Text = "Your Account";
        this.lblBannerTitle.Font = new Font("Georgia", 26F, FontStyle.Bold);
        this.lblBannerTitle.ForeColor = Color.FromArgb(250, 245, 233);
        this.lblBannerTitle.AutoSize = true;
        this.lblBannerTitle.TabIndex = 0;

        // lblBannerSubtitle
        this.lblBannerSubtitle.Name = "lblBannerSubtitle";
        this.lblBannerSubtitle.Location = new Point(28, 58);
        this.lblBannerSubtitle.Text = "An account is optional. You can always order as a guest.";
        this.lblBannerSubtitle.Font = new Font("Segoe UI", 12F);
        this.lblBannerSubtitle.ForeColor = Color.FromArgb(250, 245, 233);
        this.lblBannerSubtitle.AutoSize = true;
        this.lblBannerSubtitle.TabIndex = 1;

        // pnlBannerStripe
        this.pnlBannerStripe.Name = "pnlBannerStripe";
        this.pnlBannerStripe.BackColor = Color.FromArgb(222, 168, 62);
        this.pnlBannerStripe.Dock = DockStyle.Bottom;
        this.pnlBannerStripe.Size = new Size(1000, 6);
        this.pnlBannerStripe.TabIndex = 2;

        // colHOrder
        this.colHOrder.Text = "Order #";
        this.colHOrder.Width = 160;

        // colHPickup
        this.colHPickup.Text = "Pickup";
        this.colHPickup.Width = 120;

        // colHStatus
        this.colHStatus.Text = "Status";
        this.colHStatus.Width = 84;

        // colHTotal
        this.colHTotal.Text = "Total";
        this.colHTotal.Width = 72;

        // CustomerAccountForm
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.FromArgb(250, 245, 233);
        this.ClientSize = new Size(1000, 720);
        this.Controls.Add(this.lblLoginTitle);
        this.Controls.Add(this.lblLoginEmail);
        this.Controls.Add(this.txtLoginEmail);
        this.Controls.Add(this.lblLoginPassword);
        this.Controls.Add(this.txtLoginPassword);
        this.Controls.Add(this.btnSignIn);
        this.Controls.Add(this.btnSignOut);
        this.Controls.Add(this.lblHistoryTitle);
        this.Controls.Add(this.lvHistory);
        this.Controls.Add(this.lblCreateTitle);
        this.Controls.Add(this.lblNewName);
        this.Controls.Add(this.txtNewName);
        this.Controls.Add(this.lblNewEmail);
        this.Controls.Add(this.txtNewEmail);
        this.Controls.Add(this.lblNewPhone);
        this.Controls.Add(this.txtNewPhone);
        this.Controls.Add(this.lblNewPassword);
        this.Controls.Add(this.txtNewPassword);
        this.Controls.Add(this.btnCreate);
        this.Controls.Add(this.lblMessage);
        this.Controls.Add(this.pnlButtonBar);
        this.Controls.Add(this.pnlBanner);
        this.Font = new Font("Segoe UI", 12F);
        this.ForeColor = Color.FromArgb(94, 64, 43);
        this.MinimumSize = new Size(900, 640);
        this.Name = "CustomerAccountForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Olive Branch Bakes - Account";
        this.pnlButtonBar.ResumeLayout(false);
        this.pnlBanner.ResumeLayout(false);
        this.pnlBannerStripe.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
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
