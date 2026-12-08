#nullable disable

namespace FountainCityBakery.Branches.Cottongin.Forms
{

partial class WelcomeForm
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
        this.lblIntro = new Label();
        this.btnStartOrder = new Button();
        this.btnSignIn = new Button();
        this.btnCreateAccount = new Button();
        this.btnAdmin = new Button();
        this.btnAbout = new Button();
        this.btnExit = new Button();
        this.lblStatus = new Label();
        this.pnlBanner = new Panel();
        this.lblBannerTitle = new Label();
        this.lblBannerSubtitle = new Label();
        this.pnlBannerStripe = new Panel();
        this.SuspendLayout();
        this.pnlBanner.SuspendLayout();
        this.pnlBannerStripe.SuspendLayout();

        // lblIntro
        this.lblIntro.Name = "lblIntro";
        this.lblIntro.Location = new Point(290, 136);
        this.lblIntro.Text = "Fresh-baked with care, straight from our kitchen to your table.";
        this.lblIntro.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblIntro.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblIntro.AutoSize = false;
        this.lblIntro.Size = new Size(420, 70);
        this.lblIntro.TextAlign = ContentAlignment.TopCenter;
        this.lblIntro.TabIndex = 0;

        // btnStartOrder
        this.btnStartOrder.Name = "btnStartOrder";
        this.btnStartOrder.BackColor = Color.FromArgb(90, 108, 46);
        this.btnStartOrder.Cursor = Cursors.Hand;
        this.btnStartOrder.FlatStyle = FlatStyle.Flat;
        this.btnStartOrder.FlatAppearance.BorderSize = 0;
        this.btnStartOrder.Font = new Font("Segoe UI Semibold", 13F);
        this.btnStartOrder.ForeColor = Color.FromArgb(250, 245, 233);
        this.btnStartOrder.Location = new Point(310, 210);
        this.btnStartOrder.Size = new Size(380, 56);
        this.btnStartOrder.Text = "Start a Guest Order";
        this.btnStartOrder.UseVisualStyleBackColor = false;
        this.btnStartOrder.Anchor = AnchorStyles.Top;
        this.btnStartOrder.TabIndex = 1;
        this.btnStartOrder.Click += new System.EventHandler(this.btnStartOrder_Click);

        // btnSignIn
        this.btnSignIn.Name = "btnSignIn";
        this.btnSignIn.BackColor = Color.FromArgb(222, 168, 62);
        this.btnSignIn.Cursor = Cursors.Hand;
        this.btnSignIn.FlatStyle = FlatStyle.Flat;
        this.btnSignIn.FlatAppearance.BorderSize = 0;
        this.btnSignIn.Font = new Font("Segoe UI Semibold", 13F);
        this.btnSignIn.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnSignIn.Location = new Point(310, 276);
        this.btnSignIn.Size = new Size(380, 56);
        this.btnSignIn.Text = "Sign In";
        this.btnSignIn.UseVisualStyleBackColor = false;
        this.btnSignIn.Anchor = AnchorStyles.Top;
        this.btnSignIn.TabIndex = 2;
        this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);

        // btnCreateAccount
        this.btnCreateAccount.Name = "btnCreateAccount";
        this.btnCreateAccount.BackColor = Color.FromArgb(222, 168, 62);
        this.btnCreateAccount.Cursor = Cursors.Hand;
        this.btnCreateAccount.FlatStyle = FlatStyle.Flat;
        this.btnCreateAccount.FlatAppearance.BorderSize = 0;
        this.btnCreateAccount.Font = new Font("Segoe UI Semibold", 13F);
        this.btnCreateAccount.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnCreateAccount.Location = new Point(310, 342);
        this.btnCreateAccount.Size = new Size(380, 56);
        this.btnCreateAccount.Text = "Create an Account";
        this.btnCreateAccount.UseVisualStyleBackColor = false;
        this.btnCreateAccount.Anchor = AnchorStyles.Top;
        this.btnCreateAccount.TabIndex = 3;
        this.btnCreateAccount.Click += new System.EventHandler(this.btnCreateAccount_Click);

        // btnAdmin
        this.btnAdmin.Name = "btnAdmin";
        this.btnAdmin.BackColor = Color.FromArgb(238, 228, 205);
        this.btnAdmin.Cursor = Cursors.Hand;
        this.btnAdmin.FlatStyle = FlatStyle.Flat;
        this.btnAdmin.FlatAppearance.BorderSize = 0;
        this.btnAdmin.Font = new Font("Segoe UI Semibold", 13F);
        this.btnAdmin.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnAdmin.Location = new Point(310, 408);
        this.btnAdmin.Size = new Size(380, 56);
        this.btnAdmin.Text = "Baker Login";
        this.btnAdmin.UseVisualStyleBackColor = false;
        this.btnAdmin.Anchor = AnchorStyles.Top;
        this.btnAdmin.TabIndex = 4;
        this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);

        // btnAbout
        this.btnAbout.Name = "btnAbout";
        this.btnAbout.BackColor = Color.FromArgb(238, 228, 205);
        this.btnAbout.Cursor = Cursors.Hand;
        this.btnAbout.FlatStyle = FlatStyle.Flat;
        this.btnAbout.FlatAppearance.BorderSize = 0;
        this.btnAbout.Font = new Font("Segoe UI Semibold", 13F);
        this.btnAbout.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnAbout.Location = new Point(310, 474);
        this.btnAbout.Size = new Size(380, 56);
        this.btnAbout.Text = "About This Project";
        this.btnAbout.UseVisualStyleBackColor = false;
        this.btnAbout.Anchor = AnchorStyles.Top;
        this.btnAbout.TabIndex = 5;
        this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);

        // btnExit
        this.btnExit.Name = "btnExit";
        this.btnExit.BackColor = Color.FromArgb(238, 228, 205);
        this.btnExit.Cursor = Cursors.Hand;
        this.btnExit.FlatStyle = FlatStyle.Flat;
        this.btnExit.FlatAppearance.BorderSize = 0;
        this.btnExit.Font = new Font("Segoe UI Semibold", 13F);
        this.btnExit.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnExit.Location = new Point(310, 540);
        this.btnExit.Size = new Size(380, 56);
        this.btnExit.Text = "Exit";
        this.btnExit.UseVisualStyleBackColor = false;
        this.btnExit.Anchor = AnchorStyles.Top;
        this.btnExit.TabIndex = 6;
        this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

        // lblStatus
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Location = new Point(0, 106);
        this.lblStatus.Text = "";
        this.lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblStatus.ForeColor = Color.FromArgb(184, 84, 36);
        this.lblStatus.AutoSize = false;
        this.lblStatus.Size = new Size(1000, 30);
        this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        this.lblStatus.Anchor = AnchorStyles.Top;
        this.lblStatus.TabIndex = 7;

        // pnlBanner
        this.pnlBanner.Name = "pnlBanner";
        this.pnlBanner.BackColor = Color.FromArgb(90, 108, 46);
        this.pnlBanner.Dock = DockStyle.Top;
        this.pnlBanner.Size = new Size(1000, 100);
        this.pnlBanner.TabIndex = 8;
        this.pnlBanner.Controls.Add(this.lblBannerTitle);
        this.pnlBanner.Controls.Add(this.lblBannerSubtitle);
        this.pnlBanner.Controls.Add(this.pnlBannerStripe);

        // lblBannerTitle
        this.lblBannerTitle.Name = "lblBannerTitle";
        this.lblBannerTitle.Location = new Point(24, 10);
        this.lblBannerTitle.Text = "Olive Branch Bakes";
        this.lblBannerTitle.Font = new Font("Georgia", 26F, FontStyle.Bold);
        this.lblBannerTitle.ForeColor = Color.FromArgb(250, 245, 233);
        this.lblBannerTitle.AutoSize = true;
        this.lblBannerTitle.TabIndex = 0;

        // lblBannerSubtitle
        this.lblBannerSubtitle.Name = "lblBannerSubtitle";
        this.lblBannerSubtitle.Location = new Point(28, 58);
        this.lblBannerSubtitle.Text = "Welcome! Let's get your order started.";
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

        // WelcomeForm
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.FromArgb(250, 245, 233);
        this.AcceptButton = this.btnStartOrder;
        this.ClientSize = new Size(1000, 720);
        this.Controls.Add(this.lblIntro);
        this.Controls.Add(this.btnStartOrder);
        this.Controls.Add(this.btnSignIn);
        this.Controls.Add(this.btnCreateAccount);
        this.Controls.Add(this.btnAdmin);
        this.Controls.Add(this.btnAbout);
        this.Controls.Add(this.btnExit);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.pnlBanner);
        this.Font = new Font("Segoe UI", 12F);
        this.ForeColor = Color.FromArgb(94, 64, 43);
        this.MinimumSize = new Size(900, 640);
        this.Name = "WelcomeForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Olive Branch Bakes - Welcome";
        this.pnlBanner.ResumeLayout(false);
        this.pnlBannerStripe.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private Label lblIntro;
    private Button btnStartOrder;
    private Button btnSignIn;
    private Button btnCreateAccount;
    private Button btnAdmin;
    private Button btnAbout;
    private Button btnExit;
    private Label lblStatus;
    private Panel pnlBanner;
    private Label lblBannerTitle;
    private Label lblBannerSubtitle;
    private Panel pnlBannerStripe;
}
}
