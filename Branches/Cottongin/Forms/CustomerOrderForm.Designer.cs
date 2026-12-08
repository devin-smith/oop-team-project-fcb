#nullable disable

namespace FountainCityBakery.Branches.Cottongin.Forms
{

partial class CustomerOrderForm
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
        this.lblPickupCaption = new Label();
        this.dtpPickup = new DateTimePicker();
        this.lblCategories = new Label();
        this.lstCategories = new ListBox();
        this.lblMenu = new Label();
        this.lstProducts = new ListBox();
        this.lblDescription = new Label();
        this.lblQty = new Label();
        this.nudQty = new NumericUpDown();
        this.btnAdd = new Button();
        this.lblMessage = new Label();
        this.lblCartTitle = new Label();
        this.lvCart = new ListView();
        this.colCartItem = new ColumnHeader();
        this.colCartQty = new ColumnHeader();
        this.colCartTotal = new ColumnHeader();
        this.lblChange = new Label();
        this.nudCartQty = new NumericUpDown();
        this.btnUpdate = new Button();
        this.btnRemove = new Button();
        this.lblSubtotal = new Label();
        this.lblCartCount = new Label();
        this.pnlButtonBar = new Panel();
        this.btnBack = new Button();
        this.btnAccount = new Button();
        this.btnReview = new Button();
        this.pnlBanner = new Panel();
        this.lblBannerTitle = new Label();
        this.lblBannerSubtitle = new Label();
        this.pnlBannerStripe = new Panel();
        ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudCartQty)).BeginInit();
        this.SuspendLayout();
        this.pnlButtonBar.SuspendLayout();
        this.pnlBanner.SuspendLayout();
        this.pnlBannerStripe.SuspendLayout();

        // lblPickupCaption
        this.lblPickupCaption.Name = "lblPickupCaption";
        this.lblPickupCaption.Location = new Point(24, 112);
        this.lblPickupCaption.Text = "Pickup date (the menu shows what is available that day)";
        this.lblPickupCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblPickupCaption.AutoSize = true;
        this.lblPickupCaption.TabIndex = 0;

        // dtpPickup
        this.dtpPickup.Name = "dtpPickup";
        this.dtpPickup.Font = new Font("Segoe UI", 14F);
        this.dtpPickup.Format = DateTimePickerFormat.Long;
        this.dtpPickup.Location = new Point(24, 138);
        this.dtpPickup.Size = new Size(526, 34);
        this.dtpPickup.TabIndex = 1;
        this.dtpPickup.ValueChanged += new System.EventHandler(this.dtpPickup_ValueChanged);

        // lblCategories
        this.lblCategories.Name = "lblCategories";
        this.lblCategories.Location = new Point(24, 186);
        this.lblCategories.Text = "Categories";
        this.lblCategories.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblCategories.AutoSize = true;
        this.lblCategories.TabIndex = 2;

        // lstCategories
        this.lstCategories.Name = "lstCategories";
        this.lstCategories.BackColor = Color.White;
        this.lstCategories.BorderStyle = BorderStyle.FixedSingle;
        this.lstCategories.DrawMode = DrawMode.OwnerDrawFixed;
        this.lstCategories.Font = new Font("Segoe UI", 12F);
        this.lstCategories.ForeColor = Color.FromArgb(94, 64, 43);
        this.lstCategories.IntegralHeight = false;
        this.lstCategories.ItemHeight = 40;
        this.lstCategories.Location = new Point(24, 212);
        this.lstCategories.Size = new Size(180, 250);
        this.lstCategories.TabIndex = 3;
        this.lstCategories.DrawItem += new DrawItemEventHandler(this.lstDrawItem);
        this.lstCategories.SelectedIndexChanged += new System.EventHandler(this.lstCategories_SelectedIndexChanged);

        // lblMenu
        this.lblMenu.Name = "lblMenu";
        this.lblMenu.Location = new Point(220, 186);
        this.lblMenu.Text = "Menu";
        this.lblMenu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblMenu.AutoSize = true;
        this.lblMenu.TabIndex = 4;

        // lstProducts
        this.lstProducts.Name = "lstProducts";
        this.lstProducts.BackColor = Color.White;
        this.lstProducts.BorderStyle = BorderStyle.FixedSingle;
        this.lstProducts.DrawMode = DrawMode.OwnerDrawFixed;
        this.lstProducts.Font = new Font("Segoe UI", 12F);
        this.lstProducts.ForeColor = Color.FromArgb(94, 64, 43);
        this.lstProducts.IntegralHeight = false;
        this.lstProducts.ItemHeight = 40;
        this.lstProducts.Location = new Point(220, 212);
        this.lstProducts.Size = new Size(330, 250);
        this.lstProducts.TabIndex = 5;
        this.lstProducts.DrawItem += new DrawItemEventHandler(this.lstDrawItem);
        this.lstProducts.SelectedIndexChanged += new System.EventHandler(this.lstProducts_SelectedIndexChanged);

        // lblDescription
        this.lblDescription.Name = "lblDescription";
        this.lblDescription.Location = new Point(220, 468);
        this.lblDescription.Text = "Select an item to see its description.";
        this.lblDescription.Font = new Font("Segoe UI", 12F);
        this.lblDescription.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblDescription.AutoSize = false;
        this.lblDescription.Size = new Size(330, 50);
        this.lblDescription.TabIndex = 6;

        // lblQty
        this.lblQty.Name = "lblQty";
        this.lblQty.Location = new Point(220, 538);
        this.lblQty.Text = "Quantity";
        this.lblQty.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblQty.AutoSize = true;
        this.lblQty.TabIndex = 7;

        // nudQty
        this.nudQty.Name = "nudQty";
        this.nudQty.Font = new Font("Segoe UI", 14F);
        this.nudQty.ForeColor = Color.FromArgb(94, 64, 43);
        this.nudQty.Location = new Point(310, 534);
        this.nudQty.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
        this.nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudQty.Size = new Size(90, 34);
        this.nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudQty.TabIndex = 8;

        // btnAdd
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.BackColor = Color.FromArgb(222, 168, 62);
        this.btnAdd.Cursor = Cursors.Hand;
        this.btnAdd.FlatStyle = FlatStyle.Flat;
        this.btnAdd.FlatAppearance.BorderSize = 0;
        this.btnAdd.Font = new Font("Segoe UI Semibold", 13F);
        this.btnAdd.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnAdd.Location = new Point(410, 524);
        this.btnAdd.Size = new Size(140, 56);
        this.btnAdd.Text = "Add to Cart";
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.TabIndex = 9;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

        // lblMessage
        this.lblMessage.Name = "lblMessage";
        this.lblMessage.Location = new Point(24, 584);
        this.lblMessage.Text = "";
        this.lblMessage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblMessage.ForeColor = Color.FromArgb(184, 84, 36);
        this.lblMessage.AutoSize = false;
        this.lblMessage.Size = new Size(526, 44);
        this.lblMessage.TextAlign = ContentAlignment.MiddleLeft;
        this.lblMessage.TabIndex = 10;

        // lblCartTitle
        this.lblCartTitle.Name = "lblCartTitle";
        this.lblCartTitle.Location = new Point(570, 112);
        this.lblCartTitle.Text = "Your Cart";
        this.lblCartTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblCartTitle.ForeColor = Color.FromArgb(90, 108, 46);
        this.lblCartTitle.AutoSize = true;
        this.lblCartTitle.TabIndex = 11;

        // lvCart
        this.lvCart.Name = "lvCart";
        this.lvCart.BackColor = Color.White;
        this.lvCart.BorderStyle = BorderStyle.FixedSingle;
        this.lvCart.Font = new Font("Segoe UI", 12F);
        this.lvCart.ForeColor = Color.FromArgb(94, 64, 43);
        this.lvCart.FullRowSelect = true;
        this.lvCart.GridLines = true;
        this.lvCart.HideSelection = false;
        this.lvCart.Location = new Point(570, 150);
        this.lvCart.MultiSelect = false;
        this.lvCart.Size = new Size(406, 290);
        this.lvCart.UseCompatibleStateImageBehavior = false;
        this.lvCart.View = View.Details;
        this.lvCart.Columns.AddRange(new ColumnHeader[] { this.colCartItem, this.colCartQty, this.colCartTotal });
        this.lvCart.TabIndex = 12;
        this.lvCart.SelectedIndexChanged += new System.EventHandler(this.lvCart_SelectedIndexChanged);

        // lblChange
        this.lblChange.Name = "lblChange";
        this.lblChange.Location = new Point(570, 460);
        this.lblChange.Text = "Change quantity";
        this.lblChange.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblChange.AutoSize = true;
        this.lblChange.TabIndex = 13;

        // nudCartQty
        this.nudCartQty.Name = "nudCartQty";
        this.nudCartQty.Font = new Font("Segoe UI", 14F);
        this.nudCartQty.ForeColor = Color.FromArgb(94, 64, 43);
        this.nudCartQty.Location = new Point(730, 454);
        this.nudCartQty.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
        this.nudCartQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudCartQty.Size = new Size(90, 34);
        this.nudCartQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudCartQty.TabIndex = 14;

        // btnUpdate
        this.btnUpdate.Name = "btnUpdate";
        this.btnUpdate.BackColor = Color.FromArgb(222, 168, 62);
        this.btnUpdate.Cursor = Cursors.Hand;
        this.btnUpdate.FlatStyle = FlatStyle.Flat;
        this.btnUpdate.FlatAppearance.BorderSize = 0;
        this.btnUpdate.Font = new Font("Segoe UI Semibold", 13F);
        this.btnUpdate.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnUpdate.Location = new Point(570, 504);
        this.btnUpdate.Size = new Size(196, 56);
        this.btnUpdate.Text = "Update";
        this.btnUpdate.UseVisualStyleBackColor = false;
        this.btnUpdate.TabIndex = 15;
        this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

        // btnRemove
        this.btnRemove.Name = "btnRemove";
        this.btnRemove.BackColor = Color.FromArgb(238, 228, 205);
        this.btnRemove.Cursor = Cursors.Hand;
        this.btnRemove.FlatStyle = FlatStyle.Flat;
        this.btnRemove.FlatAppearance.BorderSize = 0;
        this.btnRemove.Font = new Font("Segoe UI Semibold", 13F);
        this.btnRemove.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnRemove.Location = new Point(780, 504);
        this.btnRemove.Size = new Size(196, 56);
        this.btnRemove.Text = "Remove";
        this.btnRemove.UseVisualStyleBackColor = false;
        this.btnRemove.TabIndex = 16;
        this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);

        // lblSubtotal
        this.lblSubtotal.Name = "lblSubtotal";
        this.lblSubtotal.Location = new Point(570, 566);
        this.lblSubtotal.Text = "Subtotal: $0.00";
        this.lblSubtotal.Font = new Font("Georgia", 16F, FontStyle.Bold);
        this.lblSubtotal.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblSubtotal.AutoSize = true;
        this.lblSubtotal.TabIndex = 17;

        // lblCartCount
        this.lblCartCount.Name = "lblCartCount";
        this.lblCartCount.Location = new Point(570, 602);
        this.lblCartCount.Text = "Items in cart: 0";
        this.lblCartCount.Font = new Font("Segoe UI", 12F);
        this.lblCartCount.ForeColor = Color.FromArgb(94, 64, 43);
        this.lblCartCount.AutoSize = true;
        this.lblCartCount.TabIndex = 18;

        // pnlButtonBar
        this.pnlButtonBar.Name = "pnlButtonBar";
        this.pnlButtonBar.BackColor = Color.FromArgb(238, 228, 205);
        this.pnlButtonBar.Dock = DockStyle.Bottom;
        this.pnlButtonBar.Size = new Size(1000, 84);
        this.pnlButtonBar.TabIndex = 19;
        this.pnlButtonBar.Controls.Add(this.btnBack);
        this.pnlButtonBar.Controls.Add(this.btnAccount);
        this.pnlButtonBar.Controls.Add(this.btnReview);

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

        // btnAccount
        this.btnAccount.Name = "btnAccount";
        this.btnAccount.BackColor = Color.FromArgb(222, 168, 62);
        this.btnAccount.Cursor = Cursors.Hand;
        this.btnAccount.FlatStyle = FlatStyle.Flat;
        this.btnAccount.FlatAppearance.BorderSize = 0;
        this.btnAccount.Font = new Font("Segoe UI Semibold", 13F);
        this.btnAccount.ForeColor = Color.FromArgb(94, 64, 43);
        this.btnAccount.Location = new Point(578, 14);
        this.btnAccount.Size = new Size(200, 56);
        this.btnAccount.Text = "Log In / Account";
        this.btnAccount.UseVisualStyleBackColor = false;
        this.btnAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnAccount.TabIndex = 1;
        this.btnAccount.Click += new System.EventHandler(this.btnAccount_Click);

        // btnReview
        this.btnReview.Name = "btnReview";
        this.btnReview.BackColor = Color.FromArgb(90, 108, 46);
        this.btnReview.Cursor = Cursors.Hand;
        this.btnReview.FlatStyle = FlatStyle.Flat;
        this.btnReview.FlatAppearance.BorderSize = 0;
        this.btnReview.Font = new Font("Segoe UI Semibold", 13F);
        this.btnReview.ForeColor = Color.FromArgb(250, 245, 233);
        this.btnReview.Location = new Point(792, 14);
        this.btnReview.Size = new Size(190, 56);
        this.btnReview.Text = "Review Order";
        this.btnReview.UseVisualStyleBackColor = false;
        this.btnReview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnReview.TabIndex = 2;
        this.btnReview.Click += new System.EventHandler(this.btnReview_Click);

        // pnlBanner
        this.pnlBanner.Name = "pnlBanner";
        this.pnlBanner.BackColor = Color.FromArgb(90, 108, 46);
        this.pnlBanner.Dock = DockStyle.Top;
        this.pnlBanner.Size = new Size(1000, 100);
        this.pnlBanner.TabIndex = 20;
        this.pnlBanner.Controls.Add(this.lblBannerTitle);
        this.pnlBanner.Controls.Add(this.lblBannerSubtitle);
        this.pnlBanner.Controls.Add(this.pnlBannerStripe);

        // lblBannerTitle
        this.lblBannerTitle.Name = "lblBannerTitle";
        this.lblBannerTitle.Location = new Point(24, 10);
        this.lblBannerTitle.Text = "Place an Order";
        this.lblBannerTitle.Font = new Font("Georgia", 26F, FontStyle.Bold);
        this.lblBannerTitle.ForeColor = Color.FromArgb(250, 245, 233);
        this.lblBannerTitle.AutoSize = true;
        this.lblBannerTitle.TabIndex = 0;

        // lblBannerSubtitle
        this.lblBannerSubtitle.Name = "lblBannerSubtitle";
        this.lblBannerSubtitle.Location = new Point(28, 58);
        this.lblBannerSubtitle.Text = "Browse the menu, build your cart, and choose your pickup date.";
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

        // colCartItem
        this.colCartItem.Text = "Item";
        this.colCartItem.Width = 200;

        // colCartQty
        this.colCartQty.Text = "Qty";
        this.colCartQty.Width = 60;

        // colCartTotal
        this.colCartTotal.Text = "Line total";
        this.colCartTotal.Width = 110;

        // CustomerOrderForm
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.FromArgb(250, 245, 233);
        this.ClientSize = new Size(1000, 720);
        this.Controls.Add(this.lblPickupCaption);
        this.Controls.Add(this.dtpPickup);
        this.Controls.Add(this.lblCategories);
        this.Controls.Add(this.lstCategories);
        this.Controls.Add(this.lblMenu);
        this.Controls.Add(this.lstProducts);
        this.Controls.Add(this.lblDescription);
        this.Controls.Add(this.lblQty);
        this.Controls.Add(this.nudQty);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.lblMessage);
        this.Controls.Add(this.lblCartTitle);
        this.Controls.Add(this.lvCart);
        this.Controls.Add(this.lblChange);
        this.Controls.Add(this.nudCartQty);
        this.Controls.Add(this.btnUpdate);
        this.Controls.Add(this.btnRemove);
        this.Controls.Add(this.lblSubtotal);
        this.Controls.Add(this.lblCartCount);
        this.Controls.Add(this.pnlButtonBar);
        this.Controls.Add(this.pnlBanner);
        this.Font = new Font("Segoe UI", 12F);
        this.ForeColor = Color.FromArgb(94, 64, 43);
        this.MinimumSize = new Size(900, 640);
        this.Name = "CustomerOrderForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Olive Branch Bakes - Place an Order";
        this.pnlButtonBar.ResumeLayout(false);
        this.pnlBanner.ResumeLayout(false);
        this.pnlBannerStripe.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudCartQty)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private Label lblPickupCaption;
    private DateTimePicker dtpPickup;
    private Label lblCategories;
    private ListBox lstCategories;
    private Label lblMenu;
    private ListBox lstProducts;
    private Label lblDescription;
    private Label lblQty;
    private NumericUpDown nudQty;
    private Button btnAdd;
    private Label lblMessage;
    private Label lblCartTitle;
    private ListView lvCart;
    private ColumnHeader colCartItem;
    private ColumnHeader colCartQty;
    private ColumnHeader colCartTotal;
    private Label lblChange;
    private NumericUpDown nudCartQty;
    private Button btnUpdate;
    private Button btnRemove;
    private Label lblSubtotal;
    private Label lblCartCount;
    private Panel pnlButtonBar;
    private Button btnBack;
    private Button btnAccount;
    private Button btnReview;
    private Panel pnlBanner;
    private Label lblBannerTitle;
    private Label lblBannerSubtitle;
    private Panel pnlBannerStripe;
}
}
