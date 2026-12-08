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
        this.pnlBanner = new Panel();
        this.lblBannerTitle = new Label();
        this.lblBannerSubtitle = new Label();
        this.pnlBannerStripe = new Panel();
        this.lblSection = new Label();
        this.lblUsername = new Label();
        this.txtUsername = new TextBox();
        this.lblPassword = new Label();
        this.txtPassword = new TextBox();
        this.btnLogin = new Button();
        this.lblNote = new Label();
        this.pnlButtonBar = new Panel();
        this.btnBack = new Button();
        this.SuspendLayout();
        this.pnlBanner.SuspendLayout();
        this.pnlBannerStripe.SuspendLayout();
        this.pnlButtonBar.SuspendLayout();

        // pnlBanner
        this.pnlBanner.Name = "pnlBanner";
        this.pnlBanner.BackColor = Color.FromArgb(90, 108, 46);
        this.pnlBanner.Dock = DockStyle.Top;
        this.pnlBanner.Size = new Size(1000, 100);
        this.pnlBanner.TabIndex = 0;
        this.pnlBanner.Controls.Add(this.lblBannerTitle);
        this.pnlBanner.Controls.Add(this.lblBannerSubtitle);
        this.pnlBanner.Controls.Add(this.pnlBannerStripe);

        // lblBannerTitle
        this.lblBannerTitle.Name = "lblBannerTitle";
        this.lblBannerTitle.Location = new Point(24, 10);
        this.lblBannerTitle.Text = "Baker Login";
        this.lblBannerTitle.Font = new Font("Georgia", 26F, FontStyle.Bold);
        this.lblBannerTitle.ForeColor = Color.FromArgb(250, 245, 233);
        this.lblBannerTitle.AutoSize = true;
        this.lblBannerTitle.TabIndex = 0;

        // lblBannerSubtitle
        this.lblBannerSubtitle.Name = "lblBannerSubtitle";
        this.lblBannerSubtitle.Location = new Point(28, 58);
        this.lblBannerSubtitle.Text = "For the bakery owner only.";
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

        // lblSection
        this.lblSection.Name = "lblSection";
        this.lblSection.Location = new Point(300, 150);
        this.lblSection.Text = "Baker sign in";
        this.lblSection.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblSection.ForeColor = Color.FromArgb(90, 108, 46);
        this.lblSection.AutoSize = true;
        this.lblSection.Anchor = AnchorStyles.Top;
        this.lblSection.TabIndex = 1;

        // lblUsername
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Location = new Point(300, 204);
        this.lblUsername.Text = "Username";
        this.lblUsername.Font = new Font("Segoe UI", 12F);
        this.lblUsername.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblUsername.AutoSize = true;
        this.lblUsername.Anchor = AnchorStyles.Top;
        this.lblUsername.TabIndex = 2;

        // txtUsername
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.BackColor = Color.White;
        this.txtUsername.BorderStyle = BorderStyle.FixedSingle;
        this.txtUsername.Font = new Font("Segoe UI", 14F);
        this.txtUsername.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtUsername.Location = new Point(300, 232);
        this.txtUsername.Size = new Size(400, 34);
        this.txtUsername.Anchor = AnchorStyles.Top;
        this.txtUsername.TabIndex = 3;

        // lblPassword
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Location = new Point(300, 288);
        this.lblPassword.Text = "Password";
        this.lblPassword.Font = new Font("Segoe UI", 12F);
        this.lblPassword.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblPassword.AutoSize = true;
        this.lblPassword.Anchor = AnchorStyles.Top;
        this.lblPassword.TabIndex = 4;

        // txtPassword
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.BackColor = Color.White;
        this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
        this.txtPassword.Font = new Font("Segoe UI", 14F);
        this.txtPassword.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtPassword.Location = new Point(300, 316);
        this.txtPassword.Size = new Size(400, 34);
        this.txtPassword.UseSystemPasswordChar = true;
        this.txtPassword.Anchor = AnchorStyles.Top;
        this.txtPassword.TabIndex = 5;

        // btnLogin
        this.btnLogin.Name = "btnLogin";
        this.btnLogin.BackColor = Color.FromArgb(90, 108, 46);
        this.btnLogin.Cursor = Cursors.Hand;
        this.btnLogin.FlatStyle = FlatStyle.Flat;
        this.btnLogin.FlatAppearance.BorderSize = 0;
        this.btnLogin.Font = new Font("Segoe UI Semibold", 13F);
        this.btnLogin.ForeColor = Color.FromArgb(250, 245, 233);
        this.btnLogin.Location = new Point(300, 380);
        this.btnLogin.Size = new Size(400, 56);
        this.btnLogin.Text = "Log In";
        this.btnLogin.UseVisualStyleBackColor = false;
        this.btnLogin.Anchor = AnchorStyles.Top;
        this.btnLogin.TabIndex = 6;
        this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

        // lblNote
        this.lblNote.Name = "lblNote";
        this.lblNote.Location = new Point(300, 452);
        this.lblNote.Text = "";
        this.lblNote.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblNote.ForeColor = Color.FromArgb(184, 84, 36);
        this.lblNote.AutoSize = false;
        this.lblNote.Size = new Size(400, 60);
        this.lblNote.TextAlign = ContentAlignment.TopCenter;
        this.lblNote.Anchor = AnchorStyles.Top;
        this.lblNote.TabIndex = 7;

        // pnlButtonBar
        this.pnlButtonBar.Name = "pnlButtonBar";
        this.pnlButtonBar.BackColor = Color.FromArgb(238, 228, 205);
        this.pnlButtonBar.Dock = DockStyle.Bottom;
        this.pnlButtonBar.Size = new Size(1000, 84);
        this.pnlButtonBar.TabIndex = 8;
        this.pnlButtonBar.Controls.Add(this.btnBack);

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

        // AdminLoginForm
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.FromArgb(250, 245, 233);
        this.AcceptButton = this.btnLogin;
        this.ClientSize = new Size(1000, 720);
        this.Controls.Add(this.pnlBanner);
        this.Controls.Add(this.lblSection);
        this.Controls.Add(this.lblUsername);
        this.Controls.Add(this.txtUsername);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.btnLogin);
        this.Controls.Add(this.lblNote);
        this.Controls.Add(this.pnlButtonBar);
        this.Font = new Font("Segoe UI", 12F);
        this.ForeColor = Color.FromArgb(94, 64, 43);
        this.MinimumSize = new Size(900, 640);
        this.Name = "AdminLoginForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Olive Branch Bakes - Baker Login";
        this.pnlBanner.ResumeLayout(false);
        this.pnlBannerStripe.ResumeLayout(false);
        this.pnlButtonBar.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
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
