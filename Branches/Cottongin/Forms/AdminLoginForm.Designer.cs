#nullable disable

namespace FountainCityBakery.Branches.Cottongin.Forms
{

partial class AdminLoginForm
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
            pnlBanner = new Panel();
            lblBannerTitle = new Label();
            lblBannerSubtitle = new Label();
            pnlBannerStripe = new Panel();
            lblSection = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblNote = new Label();
            pnlButtonBar = new Panel();
            btnBack = new Button();
            pnlBanner.SuspendLayout();
            pnlButtonBar.SuspendLayout();
            SuspendLayout();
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
            pnlBanner.TabIndex = 0;
            // 
            // lblBannerTitle
            // 
            lblBannerTitle.AutoSize = true;
            lblBannerTitle.Font = new Font("Georgia", 26F, FontStyle.Bold);
            lblBannerTitle.ForeColor = Color.FromArgb(250, 245, 233);
            lblBannerTitle.Location = new Point(24, 10);
            lblBannerTitle.Name = "lblBannerTitle";
            lblBannerTitle.Size = new Size(474, 81);
            lblBannerTitle.TabIndex = 0;
            lblBannerTitle.Text = "Baker Login";
            // 
            // lblBannerSubtitle
            // 
            lblBannerSubtitle.AutoSize = true;
            lblBannerSubtitle.Font = new Font("Segoe UI", 12F);
            lblBannerSubtitle.ForeColor = Color.FromArgb(250, 245, 233);
            lblBannerSubtitle.Location = new Point(28, 58);
            lblBannerSubtitle.Name = "lblBannerSubtitle";
            lblBannerSubtitle.Size = new Size(397, 45);
            lblBannerSubtitle.TabIndex = 1;
            lblBannerSubtitle.Text = "For the bakery owner only.";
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
            // lblSection
            // 
            lblSection.Anchor = AnchorStyles.Top;
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Georgia", 16F, FontStyle.Bold);
            lblSection.ForeColor = Color.FromArgb(90, 108, 46);
            lblSection.Location = new Point(300, 150);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(314, 49);
            lblSection.TabIndex = 1;
            lblSection.Text = "Baker sign in";
            // 
            // lblUsername
            // 
            lblUsername.Anchor = AnchorStyles.Top;
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 12F);
            lblUsername.ForeColor = Color.FromArgb(94, 64, 43);
            lblUsername.Location = new Point(300, 204);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(163, 45);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Top;
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 14F);
            txtUsername.ForeColor = Color.FromArgb(94, 64, 43);
            txtUsername.Location = new Point(300, 232);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(400, 57);
            txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Top;
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 12F);
            lblPassword.ForeColor = Color.FromArgb(94, 64, 43);
            lblPassword.Location = new Point(300, 288);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(153, 45);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top;
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 14F);
            txtPassword.ForeColor = Color.FromArgb(94, 64, 43);
            txtPassword.Location = new Point(300, 316);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(400, 57);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Anchor = AnchorStyles.Top;
            btnLogin.BackColor = Color.FromArgb(46, 111, 158);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI Semibold", 13F);
            btnLogin.ForeColor = Color.FromArgb(250, 245, 233);
            btnLogin.Location = new Point(300, 380);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(400, 56);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Log In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblNote
            // 
            lblNote.Anchor = AnchorStyles.Top;
            lblNote.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNote.ForeColor = Color.FromArgb(184, 84, 36);
            lblNote.Location = new Point(300, 452);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(400, 60);
            lblNote.TabIndex = 7;
            lblNote.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlButtonBar
            // 
            pnlButtonBar.BackColor = Color.FromArgb(238, 228, 205);
            pnlButtonBar.Controls.Add(btnBack);
            pnlButtonBar.Dock = DockStyle.Bottom;
            pnlButtonBar.Location = new Point(0, 636);
            pnlButtonBar.Name = "pnlButtonBar";
            pnlButtonBar.Size = new Size(1000, 84);
            pnlButtonBar.TabIndex = 8;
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
            // AdminLoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(250, 245, 233);
            ClientSize = new Size(1000, 720);
            Controls.Add(pnlBanner);
            Controls.Add(lblSection);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(lblNote);
            Controls.Add(pnlButtonBar);
            Font = new Font("Segoe UI", 12F);
            ForeColor = Color.FromArgb(94, 64, 43);
            MinimumSize = new Size(900, 640);
            Name = "AdminLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - Baker Login";
            pnlBanner.ResumeLayout(false);
            pnlBanner.PerformLayout();
            pnlButtonBar.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBanner;
    private Label lblBannerTitle;
    private Label lblBannerSubtitle;
    private Panel pnlBannerStripe;
    private Label lblSection;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnLogin;
    private Label lblNote;
    private Panel pnlButtonBar;
    private Button btnBack;
}
}
