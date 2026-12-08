#nullable disable

namespace FountainCityBakery.Branches.Cottongin.Forms
{

partial class ProjectInfoForm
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
        this.lblProjectNameCaption = new Label();
        this.lblProjectNameValue = new Label();
        this.lblStudentNameCaption = new Label();
        this.lblStudentNameValue = new Label();
        this.lblPhaseCaption = new Label();
        this.lblPhaseValue = new Label();
        this.lblClassNameCaption = new Label();
        this.lblClassNameValue = new Label();
        this.lblDateCaption = new Label();
        this.lblDateValue = new Label();
        this.lblDescriptionCaption = new Label();
        this.lblDescriptionValue = new Label();
        this.pnlButtonBar = new Panel();
        this.btnClose = new Button();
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
        this.lblBannerTitle.Text = "Project Information";
        this.lblBannerTitle.Font = new Font("Georgia", 26F, FontStyle.Bold);
        this.lblBannerTitle.ForeColor = Color.FromArgb(250, 245, 233);
        this.lblBannerTitle.AutoSize = true;
        this.lblBannerTitle.TabIndex = 0;

        // lblBannerSubtitle
        this.lblBannerSubtitle.Name = "lblBannerSubtitle";
        this.lblBannerSubtitle.Location = new Point(28, 58);
        this.lblBannerSubtitle.Text = "About this application.";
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

        // lblProjectNameCaption
        this.lblProjectNameCaption.Name = "lblProjectNameCaption";
        this.lblProjectNameCaption.Location = new Point(60, 140);
        this.lblProjectNameCaption.Text = "Project name:";
        this.lblProjectNameCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblProjectNameCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblProjectNameCaption.AutoSize = true;
        this.lblProjectNameCaption.TabIndex = 1;

        // lblProjectNameValue
        this.lblProjectNameValue.Name = "lblProjectNameValue";
        this.lblProjectNameValue.Location = new Point(330, 140);
        this.lblProjectNameValue.Text = "";
        this.lblProjectNameValue.Font = new Font("Segoe UI", 12F);
        this.lblProjectNameValue.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblProjectNameValue.AutoSize = false;
        this.lblProjectNameValue.Size = new Size(600, 30);
        this.lblProjectNameValue.TabIndex = 2;

        // lblStudentNameCaption
        this.lblStudentNameCaption.Name = "lblStudentNameCaption";
        this.lblStudentNameCaption.Location = new Point(60, 192);
        this.lblStudentNameCaption.Text = "Student name:";
        this.lblStudentNameCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblStudentNameCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblStudentNameCaption.AutoSize = true;
        this.lblStudentNameCaption.TabIndex = 3;

        // lblStudentNameValue
        this.lblStudentNameValue.Name = "lblStudentNameValue";
        this.lblStudentNameValue.Location = new Point(330, 192);
        this.lblStudentNameValue.Text = "";
        this.lblStudentNameValue.Font = new Font("Segoe UI", 12F);
        this.lblStudentNameValue.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblStudentNameValue.AutoSize = false;
        this.lblStudentNameValue.Size = new Size(600, 30);
        this.lblStudentNameValue.TabIndex = 4;

        // lblPhaseCaption
        this.lblPhaseCaption.Name = "lblPhaseCaption";
        this.lblPhaseCaption.Location = new Point(60, 244);
        this.lblPhaseCaption.Text = "Current phase:";
        this.lblPhaseCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblPhaseCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblPhaseCaption.AutoSize = true;
        this.lblPhaseCaption.TabIndex = 5;

        // lblPhaseValue
        this.lblPhaseValue.Name = "lblPhaseValue";
        this.lblPhaseValue.Location = new Point(330, 244);
        this.lblPhaseValue.Text = "";
        this.lblPhaseValue.Font = new Font("Segoe UI", 12F);
        this.lblPhaseValue.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblPhaseValue.AutoSize = false;
        this.lblPhaseValue.Size = new Size(600, 30);
        this.lblPhaseValue.TabIndex = 6;

        // lblClassNameCaption
        this.lblClassNameCaption.Name = "lblClassNameCaption";
        this.lblClassNameCaption.Location = new Point(60, 296);
        this.lblClassNameCaption.Text = "Class name and number:";
        this.lblClassNameCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblClassNameCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblClassNameCaption.AutoSize = true;
        this.lblClassNameCaption.TabIndex = 7;

        // lblClassNameValue
        this.lblClassNameValue.Name = "lblClassNameValue";
        this.lblClassNameValue.Location = new Point(330, 296);
        this.lblClassNameValue.Text = "";
        this.lblClassNameValue.Font = new Font("Segoe UI", 12F);
        this.lblClassNameValue.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblClassNameValue.AutoSize = false;
        this.lblClassNameValue.Size = new Size(600, 30);
        this.lblClassNameValue.TabIndex = 8;

        // lblDateCaption
        this.lblDateCaption.Name = "lblDateCaption";
        this.lblDateCaption.Location = new Point(60, 348);
        this.lblDateCaption.Text = "Today's date:";
        this.lblDateCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblDateCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblDateCaption.AutoSize = true;
        this.lblDateCaption.TabIndex = 9;

        // lblDateValue
        this.lblDateValue.Name = "lblDateValue";
        this.lblDateValue.Location = new Point(330, 348);
        this.lblDateValue.Text = "";
        this.lblDateValue.Font = new Font("Segoe UI", 12F);
        this.lblDateValue.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblDateValue.AutoSize = false;
        this.lblDateValue.Size = new Size(600, 30);
        this.lblDateValue.TabIndex = 10;

        // lblDescriptionCaption
        this.lblDescriptionCaption.Name = "lblDescriptionCaption";
        this.lblDescriptionCaption.Location = new Point(60, 400);
        this.lblDescriptionCaption.Text = "Project description:";
        this.lblDescriptionCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblDescriptionCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblDescriptionCaption.AutoSize = true;
        this.lblDescriptionCaption.TabIndex = 11;

        // lblDescriptionValue
        this.lblDescriptionValue.Name = "lblDescriptionValue";
        this.lblDescriptionValue.Location = new Point(330, 400);
        this.lblDescriptionValue.Text = "";
        this.lblDescriptionValue.Font = new Font("Segoe UI", 12F);
        this.lblDescriptionValue.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblDescriptionValue.AutoSize = false;
        this.lblDescriptionValue.Size = new Size(600, 150);
        this.lblDescriptionValue.TabIndex = 12;

        // pnlButtonBar
        this.pnlButtonBar.Name = "pnlButtonBar";
        this.pnlButtonBar.BackColor = Color.FromArgb(238, 228, 205);
        this.pnlButtonBar.Dock = DockStyle.Bottom;
        this.pnlButtonBar.Size = new Size(1000, 84);
        this.pnlButtonBar.TabIndex = 13;
        this.pnlButtonBar.Controls.Add(this.btnClose);

        // btnClose
        this.btnClose.Name = "btnClose";
        this.btnClose.BackColor = Color.FromArgb(238, 228, 205);
        this.btnClose.Cursor = Cursors.Hand;
        this.btnClose.FlatStyle = FlatStyle.Flat;
        this.btnClose.FlatAppearance.BorderSize = 0;
        this.btnClose.Font = new Font("Segoe UI Semibold", 13F);
        this.btnClose.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnClose.Location = new Point(18, 14);
        this.btnClose.Size = new Size(150, 56);
        this.btnClose.Text = "Close";
        this.btnClose.UseVisualStyleBackColor = false;
        this.btnClose.TabIndex = 0;
        this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

        // ProjectInfoForm
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.FromArgb(250, 245, 233);
        this.AcceptButton = this.btnClose;
        this.ClientSize = new Size(1000, 720);
        this.Controls.Add(this.pnlBanner);
        this.Controls.Add(this.lblProjectNameCaption);
        this.Controls.Add(this.lblProjectNameValue);
        this.Controls.Add(this.lblStudentNameCaption);
        this.Controls.Add(this.lblStudentNameValue);
        this.Controls.Add(this.lblPhaseCaption);
        this.Controls.Add(this.lblPhaseValue);
        this.Controls.Add(this.lblClassNameCaption);
        this.Controls.Add(this.lblClassNameValue);
        this.Controls.Add(this.lblDateCaption);
        this.Controls.Add(this.lblDateValue);
        this.Controls.Add(this.lblDescriptionCaption);
        this.Controls.Add(this.lblDescriptionValue);
        this.Controls.Add(this.pnlButtonBar);
        this.Font = new Font("Segoe UI", 12F);
        this.ForeColor = Color.FromArgb(94, 64, 43);
        this.MinimumSize = new Size(900, 640);
        this.Name = "ProjectInfoForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Olive Branch Bakes - Project Information";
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
    private Label lblProjectNameCaption;
    private Label lblProjectNameValue;
    private Label lblStudentNameCaption;
    private Label lblStudentNameValue;
    private Label lblPhaseCaption;
    private Label lblPhaseValue;
    private Label lblClassNameCaption;
    private Label lblClassNameValue;
    private Label lblDateCaption;
    private Label lblDateValue;
    private Label lblDescriptionCaption;
    private Label lblDescriptionValue;
    private Panel pnlButtonBar;
    private Button btnClose;
}
}
