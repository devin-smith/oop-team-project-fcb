#nullable disable

namespace FountainCityBakery.Branches.Cottongin.Forms
{

partial class OrderSummaryForm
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
        this.lblLinesTitle = new Label();
        this.lvLines = new ListView();
        this.colLItem = new ColumnHeader();
        this.colLQty = new ColumnHeader();
        this.colLPrice = new ColumnHeader();
        this.colLTotal = new ColumnHeader();
        this.lblSubtotalCaption = new Label();
        this.lblSubtotalValue = new Label();
        this.lblDiscountCaption = new Label();
        this.lblDiscountValue = new Label();
        this.lblFeesCaption = new Label();
        this.lblFeesValue = new Label();
        this.lblTaxCaption = new Label();
        this.lblTaxValue = new Label();
        this.lblTotalCaption = new Label();
        this.lblTotalValue = new Label();
        this.lblTestClock = new Label();
        this.dtpTestClock = new DateTimePicker();
        this.lblPickupTitle = new Label();
        this.lblPickupDate = new Label();
        this.lblPickupTimeCaption = new Label();
        this.cboPickupTime = new ComboBox();
        this.lblNameCaption = new Label();
        this.txtName = new TextBox();
        this.lblPhoneCaption = new Label();
        this.txtPhone = new TextBox();
        this.lblNotesCaption = new Label();
        this.txtNotes = new TextBox();
        this.lblMessage = new Label();
        this.pnlConfirmation = new Panel();
        this.lblConfirmHeading = new Label();
        this.lblConfirmCaption = new Label();
        this.lblConfirmNumber = new Label();
        this.lblConfirmDetails = new Label();
        this.btnConfirmDone = new Button();
        this.pnlButtonBar = new Panel();
        this.btnBackToEdit = new Button();
        this.btnPlaceOrder = new Button();
        this.pnlBanner = new Panel();
        this.lblBannerTitle = new Label();
        this.lblBannerSubtitle = new Label();
        this.pnlBannerStripe = new Panel();
        this.SuspendLayout();
        this.pnlConfirmation.SuspendLayout();
        this.pnlButtonBar.SuspendLayout();
        this.pnlBanner.SuspendLayout();
        this.pnlBannerStripe.SuspendLayout();

        // lblLinesTitle
        this.lblLinesTitle.Name = "lblLinesTitle";
        this.lblLinesTitle.Location = new Point(24, 112);
        this.lblLinesTitle.Text = "Your Order";
        this.lblLinesTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblLinesTitle.ForeColor = Color.FromArgb(90, 108, 46);
        this.lblLinesTitle.AutoSize = true;
        this.lblLinesTitle.TabIndex = 0;

        // lvLines
        this.lvLines.Name = "lvLines";
        this.lvLines.BackColor = Color.White;
        this.lvLines.BorderStyle = BorderStyle.FixedSingle;
        this.lvLines.Font = new Font("Segoe UI", 12F);
        this.lvLines.ForeColor = Color.FromArgb(94, 64, 43);
        this.lvLines.FullRowSelect = true;
        this.lvLines.GridLines = true;
        this.lvLines.HideSelection = false;
        this.lvLines.Location = new Point(24, 146);
        this.lvLines.MultiSelect = false;
        this.lvLines.Size = new Size(560, 200);
        this.lvLines.UseCompatibleStateImageBehavior = false;
        this.lvLines.View = View.Details;
        this.lvLines.Columns.AddRange(new ColumnHeader[] { this.colLItem, this.colLQty, this.colLPrice, this.colLTotal });
        this.lvLines.TabIndex = 1;

        // lblSubtotalCaption
        this.lblSubtotalCaption.Name = "lblSubtotalCaption";
        this.lblSubtotalCaption.Location = new Point(24, 360);
        this.lblSubtotalCaption.Text = "Subtotal";
        this.lblSubtotalCaption.Font = new Font("Segoe UI", 12F);
        this.lblSubtotalCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblSubtotalCaption.AutoSize = true;
        this.lblSubtotalCaption.TabIndex = 2;

        // lblSubtotalValue
        this.lblSubtotalValue.Name = "lblSubtotalValue";
        this.lblSubtotalValue.Location = new Point(330, 360);
        this.lblSubtotalValue.Text = "";
        this.lblSubtotalValue.Font = new Font("Segoe UI", 12F);
        this.lblSubtotalValue.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblSubtotalValue.AutoSize = false;
        this.lblSubtotalValue.Size = new Size(254, 28);
        this.lblSubtotalValue.TextAlign = ContentAlignment.MiddleRight;
        this.lblSubtotalValue.TabIndex = 3;

        // lblDiscountCaption
        this.lblDiscountCaption.Name = "lblDiscountCaption";
        this.lblDiscountCaption.Location = new Point(24, 392);
        this.lblDiscountCaption.Text = "Plan-ahead discount";
        this.lblDiscountCaption.Font = new Font("Segoe UI", 12F);
        this.lblDiscountCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblDiscountCaption.AutoSize = true;
        this.lblDiscountCaption.TabIndex = 4;

        // lblDiscountValue
        this.lblDiscountValue.Name = "lblDiscountValue";
        this.lblDiscountValue.Location = new Point(330, 392);
        this.lblDiscountValue.Text = "";
        this.lblDiscountValue.Font = new Font("Segoe UI", 12F);
        this.lblDiscountValue.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblDiscountValue.AutoSize = false;
        this.lblDiscountValue.Size = new Size(254, 28);
        this.lblDiscountValue.TextAlign = ContentAlignment.MiddleRight;
        this.lblDiscountValue.TabIndex = 5;

        // lblFeesCaption
        this.lblFeesCaption.Name = "lblFeesCaption";
        this.lblFeesCaption.Location = new Point(24, 424);
        this.lblFeesCaption.Text = "Rush fee";
        this.lblFeesCaption.Font = new Font("Segoe UI", 12F);
        this.lblFeesCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblFeesCaption.AutoSize = true;
        this.lblFeesCaption.TabIndex = 6;

        // lblFeesValue
        this.lblFeesValue.Name = "lblFeesValue";
        this.lblFeesValue.Location = new Point(330, 424);
        this.lblFeesValue.Text = "";
        this.lblFeesValue.Font = new Font("Segoe UI", 12F);
        this.lblFeesValue.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblFeesValue.AutoSize = false;
        this.lblFeesValue.Size = new Size(254, 28);
        this.lblFeesValue.TextAlign = ContentAlignment.MiddleRight;
        this.lblFeesValue.TabIndex = 7;

        // lblTaxCaption
        this.lblTaxCaption.Name = "lblTaxCaption";
        this.lblTaxCaption.Location = new Point(24, 456);
        this.lblTaxCaption.Text = "Tax";
        this.lblTaxCaption.Font = new Font("Segoe UI", 12F);
        this.lblTaxCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblTaxCaption.AutoSize = true;
        this.lblTaxCaption.TabIndex = 8;

        // lblTaxValue
        this.lblTaxValue.Name = "lblTaxValue";
        this.lblTaxValue.Location = new Point(330, 456);
        this.lblTaxValue.Text = "";
        this.lblTaxValue.Font = new Font("Segoe UI", 12F);
        this.lblTaxValue.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblTaxValue.AutoSize = false;
        this.lblTaxValue.Size = new Size(254, 28);
        this.lblTaxValue.TextAlign = ContentAlignment.MiddleRight;
        this.lblTaxValue.TabIndex = 9;

        // lblTotalCaption
        this.lblTotalCaption.Name = "lblTotalCaption";
        this.lblTotalCaption.Location = new Point(24, 492);
        this.lblTotalCaption.Text = "Total";
        this.lblTotalCaption.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblTotalCaption.ForeColor = Color.FromArgb(90, 108, 46);
        this.lblTotalCaption.AutoSize = true;
        this.lblTotalCaption.TabIndex = 10;

        // lblTotalValue
        this.lblTotalValue.Name = "lblTotalValue";
        this.lblTotalValue.Location = new Point(290, 490);
        this.lblTotalValue.Text = "";
        this.lblTotalValue.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblTotalValue.ForeColor = Color.FromArgb(90, 108, 46);
        this.lblTotalValue.AutoSize = false;
        this.lblTotalValue.Size = new Size(294, 34);
        this.lblTotalValue.TextAlign = ContentAlignment.MiddleRight;
        this.lblTotalValue.TabIndex = 11;

        // lblTestClock
        this.lblTestClock.Name = "lblTestClock";
        this.lblTestClock.Location = new Point(24, 540);
        this.lblTestClock.Text = "TEST MODE: pretend the order is placed at";
        this.lblTestClock.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblTestClock.ForeColor = Color.FromArgb(184, 84, 36);
        this.lblTestClock.AutoSize = true;
        this.lblTestClock.Visible = false;
        this.lblTestClock.TabIndex = 12;

        // dtpTestClock
        this.dtpTestClock.Name = "dtpTestClock";
        this.dtpTestClock.CustomFormat = "dddd, MMM d yyyy  h:mm tt";
        this.dtpTestClock.Font = new Font("Segoe UI", 14F);
        this.dtpTestClock.Format = DateTimePickerFormat.Custom;
        this.dtpTestClock.Location = new Point(24, 566);
        this.dtpTestClock.Size = new Size(560, 34);
        this.dtpTestClock.Visible = false;
        this.dtpTestClock.TabIndex = 13;
        this.dtpTestClock.ValueChanged += new System.EventHandler(this.dtpTestClock_ValueChanged);

        // lblPickupTitle
        this.lblPickupTitle.Name = "lblPickupTitle";
        this.lblPickupTitle.Location = new Point(620, 112);
        this.lblPickupTitle.Text = "Pickup & Contact";
        this.lblPickupTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblPickupTitle.ForeColor = Color.FromArgb(90, 108, 46);
        this.lblPickupTitle.AutoSize = true;
        this.lblPickupTitle.TabIndex = 14;

        // lblPickupDate
        this.lblPickupDate.Name = "lblPickupDate";
        this.lblPickupDate.Location = new Point(620, 150);
        this.lblPickupDate.Text = "Pickup date:";
        this.lblPickupDate.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblPickupDate.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblPickupDate.AutoSize = true;
        this.lblPickupDate.TabIndex = 15;

        // lblPickupTimeCaption
        this.lblPickupTimeCaption.Name = "lblPickupTimeCaption";
        this.lblPickupTimeCaption.Location = new Point(620, 184);
        this.lblPickupTimeCaption.Text = "Pickup time";
        this.lblPickupTimeCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblPickupTimeCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblPickupTimeCaption.AutoSize = true;
        this.lblPickupTimeCaption.TabIndex = 16;

        // cboPickupTime
        this.cboPickupTime.Name = "cboPickupTime";
        this.cboPickupTime.BackColor = Color.White;
        this.cboPickupTime.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboPickupTime.Font = new Font("Segoe UI", 14F);
        this.cboPickupTime.ForeColor = Color.FromArgb(94, 64, 43);
        this.cboPickupTime.FormattingEnabled = true;
        this.cboPickupTime.Location = new Point(620, 208);
        this.cboPickupTime.Size = new Size(356, 34);
        this.cboPickupTime.TabIndex = 17;
        this.cboPickupTime.SelectedIndexChanged += new System.EventHandler(this.cboPickupTime_SelectedIndexChanged);

        // lblNameCaption
        this.lblNameCaption.Name = "lblNameCaption";
        this.lblNameCaption.Location = new Point(620, 252);
        this.lblNameCaption.Text = "Your name";
        this.lblNameCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblNameCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblNameCaption.AutoSize = true;
        this.lblNameCaption.TabIndex = 18;

        // txtName
        this.txtName.Name = "txtName";
        this.txtName.BackColor = Color.White;
        this.txtName.BorderStyle = BorderStyle.FixedSingle;
        this.txtName.Font = new Font("Segoe UI", 14F);
        this.txtName.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtName.Location = new Point(620, 276);
        this.txtName.Size = new Size(356, 34);
        this.txtName.TabIndex = 19;

        // lblPhoneCaption
        this.lblPhoneCaption.Name = "lblPhoneCaption";
        this.lblPhoneCaption.Location = new Point(620, 318);
        this.lblPhoneCaption.Text = "Phone number";
        this.lblPhoneCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblPhoneCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblPhoneCaption.AutoSize = true;
        this.lblPhoneCaption.TabIndex = 20;

        // txtPhone
        this.txtPhone.Name = "txtPhone";
        this.txtPhone.BackColor = Color.White;
        this.txtPhone.BorderStyle = BorderStyle.FixedSingle;
        this.txtPhone.Font = new Font("Segoe UI", 14F);
        this.txtPhone.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtPhone.Location = new Point(620, 342);
        this.txtPhone.Size = new Size(356, 34);
        this.txtPhone.TabIndex = 21;

        // lblNotesCaption
        this.lblNotesCaption.Name = "lblNotesCaption";
        this.lblNotesCaption.Location = new Point(620, 384);
        this.lblNotesCaption.Text = "Notes (please include any allergies)";
        this.lblNotesCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblNotesCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblNotesCaption.AutoSize = true;
        this.lblNotesCaption.TabIndex = 22;

        // txtNotes
        this.txtNotes.Name = "txtNotes";
        this.txtNotes.BackColor = Color.White;
        this.txtNotes.BorderStyle = BorderStyle.FixedSingle;
        this.txtNotes.Font = new Font("Segoe UI", 14F);
        this.txtNotes.ForeColor = Color.FromArgb(94, 64, 43);
        this.txtNotes.Location = new Point(620, 408);
        this.txtNotes.Size = new Size(356, 70);
        this.txtNotes.Multiline = true;
        this.txtNotes.ScrollBars = ScrollBars.Vertical;
        this.txtNotes.TabIndex = 23;

        // lblMessage
        this.lblMessage.Name = "lblMessage";
        this.lblMessage.Location = new Point(620, 490);
        this.lblMessage.Text = "";
        this.lblMessage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblMessage.ForeColor = Color.FromArgb(184, 84, 36);
        this.lblMessage.AutoSize = false;
        this.lblMessage.Size = new Size(356, 136);
        this.lblMessage.TabIndex = 24;

        // pnlConfirmation
        this.pnlConfirmation.Name = "pnlConfirmation";
        this.pnlConfirmation.BackColor = Color.FromArgb(250, 245, 233);
        this.pnlConfirmation.Location = new Point(0, 106);
        this.pnlConfirmation.Size = new Size(1000, 530);
        this.pnlConfirmation.Visible = false;
        this.pnlConfirmation.TabIndex = 25;
        this.pnlConfirmation.Controls.Add(this.lblConfirmHeading);
        this.pnlConfirmation.Controls.Add(this.lblConfirmCaption);
        this.pnlConfirmation.Controls.Add(this.lblConfirmNumber);
        this.pnlConfirmation.Controls.Add(this.lblConfirmDetails);
        this.pnlConfirmation.Controls.Add(this.btnConfirmDone);

        // lblConfirmHeading
        this.lblConfirmHeading.Name = "lblConfirmHeading";
        this.lblConfirmHeading.Location = new Point(150, 50);
        this.lblConfirmHeading.Text = "Thank you! Your order is confirmed.";
        this.lblConfirmHeading.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblConfirmHeading.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblConfirmHeading.AutoSize = false;
        this.lblConfirmHeading.Size = new Size(700, 44);
        this.lblConfirmHeading.TextAlign = ContentAlignment.MiddleCenter;
        this.lblConfirmHeading.TabIndex = 0;

        // lblConfirmCaption
        this.lblConfirmCaption.Name = "lblConfirmCaption";
        this.lblConfirmCaption.Location = new Point(150, 110);
        this.lblConfirmCaption.Text = "Your confirmation number";
        this.lblConfirmCaption.Font = new Font("Segoe UI", 12F);
        this.lblConfirmCaption.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblConfirmCaption.AutoSize = false;
        this.lblConfirmCaption.Size = new Size(700, 30);
        this.lblConfirmCaption.TextAlign = ContentAlignment.MiddleCenter;
        this.lblConfirmCaption.TabIndex = 1;

        // lblConfirmNumber
        this.lblConfirmNumber.Name = "lblConfirmNumber";
        this.lblConfirmNumber.Location = new Point(150, 142);
        this.lblConfirmNumber.Text = "";
        this.lblConfirmNumber.Font = new Font("Georgia", 26F, FontStyle.Bold);
        this.lblConfirmNumber.ForeColor = Color.FromArgb(90, 108, 46);
        this.lblConfirmNumber.AutoSize = false;
        this.lblConfirmNumber.Size = new Size(700, 60);
        this.lblConfirmNumber.TextAlign = ContentAlignment.MiddleCenter;
        this.lblConfirmNumber.TabIndex = 2;

        // lblConfirmDetails
        this.lblConfirmDetails.Name = "lblConfirmDetails";
        this.lblConfirmDetails.Location = new Point(150, 220);
        this.lblConfirmDetails.Text = "";
        this.lblConfirmDetails.Font = new Font("Segoe UI", 12F);
        this.lblConfirmDetails.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblConfirmDetails.AutoSize = false;
        this.lblConfirmDetails.Size = new Size(700, 160);
        this.lblConfirmDetails.TextAlign = ContentAlignment.TopCenter;
        this.lblConfirmDetails.TabIndex = 3;

        // btnConfirmDone
        this.btnConfirmDone.Name = "btnConfirmDone";
        this.btnConfirmDone.BackColor = Color.FromArgb(90, 108, 46);
        this.btnConfirmDone.Cursor = Cursors.Hand;
        this.btnConfirmDone.FlatStyle = FlatStyle.Flat;
        this.btnConfirmDone.FlatAppearance.BorderSize = 0;
        this.btnConfirmDone.Font = new Font("Segoe UI Semibold", 13F);
        this.btnConfirmDone.ForeColor = Color.FromArgb(250, 245, 233);
        this.btnConfirmDone.Location = new Point(360, 400);
        this.btnConfirmDone.Size = new Size(280, 56);
        this.btnConfirmDone.Text = "Back to Welcome";
        this.btnConfirmDone.UseVisualStyleBackColor = false;
        this.btnConfirmDone.TabIndex = 4;
        this.btnConfirmDone.Click += new System.EventHandler(this.btnConfirmDone_Click);

        // pnlButtonBar
        this.pnlButtonBar.Name = "pnlButtonBar";
        this.pnlButtonBar.BackColor = Color.FromArgb(238, 228, 205);
        this.pnlButtonBar.Dock = DockStyle.Bottom;
        this.pnlButtonBar.Size = new Size(1000, 84);
        this.pnlButtonBar.TabIndex = 26;
        this.pnlButtonBar.Controls.Add(this.btnBackToEdit);
        this.pnlButtonBar.Controls.Add(this.btnPlaceOrder);

        // btnBackToEdit
        this.btnBackToEdit.Name = "btnBackToEdit";
        this.btnBackToEdit.BackColor = Color.FromArgb(238, 228, 205);
        this.btnBackToEdit.Cursor = Cursors.Hand;
        this.btnBackToEdit.FlatStyle = FlatStyle.Flat;
        this.btnBackToEdit.FlatAppearance.BorderSize = 0;
        this.btnBackToEdit.Font = new Font("Segoe UI Semibold", 13F);
        this.btnBackToEdit.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnBackToEdit.Location = new Point(18, 14);
        this.btnBackToEdit.Size = new Size(190, 56);
        this.btnBackToEdit.Text = "Back to Edit";
        this.btnBackToEdit.UseVisualStyleBackColor = false;
        this.btnBackToEdit.TabIndex = 0;
        this.btnBackToEdit.Click += new System.EventHandler(this.btnBackToEdit_Click);

        // btnPlaceOrder
        this.btnPlaceOrder.Name = "btnPlaceOrder";
        this.btnPlaceOrder.BackColor = Color.FromArgb(90, 108, 46);
        this.btnPlaceOrder.Cursor = Cursors.Hand;
        this.btnPlaceOrder.FlatStyle = FlatStyle.Flat;
        this.btnPlaceOrder.FlatAppearance.BorderSize = 0;
        this.btnPlaceOrder.Font = new Font("Segoe UI Semibold", 13F);
        this.btnPlaceOrder.ForeColor = Color.FromArgb(250, 245, 233);
        this.btnPlaceOrder.Location = new Point(792, 14);
        this.btnPlaceOrder.Size = new Size(190, 56);
        this.btnPlaceOrder.Text = "Place Order";
        this.btnPlaceOrder.UseVisualStyleBackColor = false;
        this.btnPlaceOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnPlaceOrder.TabIndex = 1;
        this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);

        // pnlBanner
        this.pnlBanner.Name = "pnlBanner";
        this.pnlBanner.BackColor = Color.FromArgb(90, 108, 46);
        this.pnlBanner.Dock = DockStyle.Top;
        this.pnlBanner.Size = new Size(1000, 100);
        this.pnlBanner.TabIndex = 27;
        this.pnlBanner.Controls.Add(this.lblBannerTitle);
        this.pnlBanner.Controls.Add(this.lblBannerSubtitle);
        this.pnlBanner.Controls.Add(this.pnlBannerStripe);

        // lblBannerTitle
        this.lblBannerTitle.Name = "lblBannerTitle";
        this.lblBannerTitle.Location = new Point(24, 10);
        this.lblBannerTitle.Text = "Order Summary";
        this.lblBannerTitle.Font = new Font("Georgia", 26F, FontStyle.Bold);
        this.lblBannerTitle.ForeColor = Color.FromArgb(250, 245, 233);
        this.lblBannerTitle.AutoSize = true;
        this.lblBannerTitle.TabIndex = 0;

        // lblBannerSubtitle
        this.lblBannerSubtitle.Name = "lblBannerSubtitle";
        this.lblBannerSubtitle.Location = new Point(28, 58);
        this.lblBannerSubtitle.Text = "Check your order, choose a pickup time, and place it.";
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

        // colLItem
        this.colLItem.Text = "Item";
        this.colLItem.Width = 230;

        // colLQty
        this.colLQty.Text = "Qty";
        this.colLQty.Width = 60;

        // colLPrice
        this.colLPrice.Text = "Price";
        this.colLPrice.Width = 110;

        // colLTotal
        this.colLTotal.Text = "Line total";
        this.colLTotal.Width = 120;

        // OrderSummaryForm
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.FromArgb(250, 245, 233);
        this.ClientSize = new Size(1000, 720);
        this.Controls.Add(this.lblLinesTitle);
        this.Controls.Add(this.lvLines);
        this.Controls.Add(this.lblSubtotalCaption);
        this.Controls.Add(this.lblSubtotalValue);
        this.Controls.Add(this.lblDiscountCaption);
        this.Controls.Add(this.lblDiscountValue);
        this.Controls.Add(this.lblFeesCaption);
        this.Controls.Add(this.lblFeesValue);
        this.Controls.Add(this.lblTaxCaption);
        this.Controls.Add(this.lblTaxValue);
        this.Controls.Add(this.lblTotalCaption);
        this.Controls.Add(this.lblTotalValue);
        this.Controls.Add(this.lblTestClock);
        this.Controls.Add(this.dtpTestClock);
        this.Controls.Add(this.lblPickupTitle);
        this.Controls.Add(this.lblPickupDate);
        this.Controls.Add(this.lblPickupTimeCaption);
        this.Controls.Add(this.cboPickupTime);
        this.Controls.Add(this.lblNameCaption);
        this.Controls.Add(this.txtName);
        this.Controls.Add(this.lblPhoneCaption);
        this.Controls.Add(this.txtPhone);
        this.Controls.Add(this.lblNotesCaption);
        this.Controls.Add(this.txtNotes);
        this.Controls.Add(this.lblMessage);
        this.Controls.Add(this.pnlConfirmation);
        this.Controls.Add(this.pnlButtonBar);
        this.Controls.Add(this.pnlBanner);
        this.Font = new Font("Segoe UI", 12F);
        this.ForeColor = Color.FromArgb(94, 64, 43);
        this.MinimumSize = new Size(900, 640);
        this.Name = "OrderSummaryForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Olive Branch Bakes - Order Summary";
        this.pnlConfirmation.ResumeLayout(false);
        this.pnlButtonBar.ResumeLayout(false);
        this.pnlBanner.ResumeLayout(false);
        this.pnlBannerStripe.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private Label lblLinesTitle;
    private ListView lvLines;
    private ColumnHeader colLItem;
    private ColumnHeader colLQty;
    private ColumnHeader colLPrice;
    private ColumnHeader colLTotal;
    private Label lblSubtotalCaption;
    private Label lblSubtotalValue;
    private Label lblDiscountCaption;
    private Label lblDiscountValue;
    private Label lblFeesCaption;
    private Label lblFeesValue;
    private Label lblTaxCaption;
    private Label lblTaxValue;
    private Label lblTotalCaption;
    private Label lblTotalValue;
    private Label lblTestClock;
    private DateTimePicker dtpTestClock;
    private Label lblPickupTitle;
    private Label lblPickupDate;
    private Label lblPickupTimeCaption;
    private ComboBox cboPickupTime;
    private Label lblNameCaption;
    private TextBox txtName;
    private Label lblPhoneCaption;
    private TextBox txtPhone;
    private Label lblNotesCaption;
    private TextBox txtNotes;
    private Label lblMessage;
    private Panel pnlConfirmation;
    private Label lblConfirmHeading;
    private Label lblConfirmCaption;
    private Label lblConfirmNumber;
    private Label lblConfirmDetails;
    private Button btnConfirmDone;
    private Panel pnlButtonBar;
    private Button btnBackToEdit;
    private Button btnPlaceOrder;
    private Panel pnlBanner;
    private Label lblBannerTitle;
    private Label lblBannerSubtitle;
    private Panel pnlBannerStripe;
}
}
