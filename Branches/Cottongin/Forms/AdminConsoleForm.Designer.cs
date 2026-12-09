#nullable disable

namespace FountainCityBakery.Branches.Cottongin.Forms
{

partial class AdminConsoleForm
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
            pnlHolder = new Panel();
            tabs = new TabControl();
            tabOrders = new TabPage();
            lvOrders = new ListView();
            colOOrder = new ColumnHeader();
            colOCustomer = new ColumnHeader();
            colOPickup = new ColumnHeader();
            colOStatus = new ColumnHeader();
            colOAllergy = new ColumnHeader();
            pnlFilter = new Panel();
            lblShowStatus = new Label();
            cboStatus = new ComboBox();
            tabProducts = new TabPage();
            lvProducts = new ListView();
            colPName = new ColumnHeader();
            colPPrice = new ColumnHeader();
            colPAvailable = new ColumnHeader();
            btnToggle = new Button();
            tabCustomers = new TabPage();
            lvCustomers = new ListView();
            colCName = new ColumnHeader();
            colCType = new ColumnHeader();
            colCPhone = new ColumnHeader();
            colCAllergies = new ColumnHeader();
            pnlButtonBar = new Panel();
            btnLogOut = new Button();
            pnlBanner = new Panel();
            lblBannerTitle = new Label();
            lblBannerSubtitle = new Label();
            pnlBannerStripe = new Panel();
            pnlHolder.SuspendLayout();
            tabs.SuspendLayout();
            tabOrders.SuspendLayout();
            pnlFilter.SuspendLayout();
            tabProducts.SuspendLayout();
            tabCustomers.SuspendLayout();
            pnlButtonBar.SuspendLayout();
            pnlBanner.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHolder
            // 
            pnlHolder.Controls.Add(tabs);
            pnlHolder.Dock = DockStyle.Fill;
            pnlHolder.Location = new Point(0, 100);
            pnlHolder.Name = "pnlHolder";
            pnlHolder.Padding = new Padding(24, 14, 24, 6);
            pnlHolder.Size = new Size(1107, 614);
            pnlHolder.TabIndex = 0;
            // 
            // tabs
            // 
            tabs.Controls.Add(tabOrders);
            tabs.Controls.Add(tabProducts);
            tabs.Controls.Add(tabCustomers);
            tabs.Dock = DockStyle.Fill;
            tabs.Font = new Font("Segoe UI Semibold", 13F);
            tabs.ForeColor = Color.FromArgb(94, 64, 43);
            tabs.ItemSize = new Size(190, 46);
            tabs.Location = new Point(24, 14);
            tabs.Name = "tabs";
            tabs.Padding = new Point(12, 6);
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(1059, 594);
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.TabIndex = 0;
            // 
            // tabOrders
            // 
            tabOrders.BackColor = Color.FromArgb(250, 245, 233);
            tabOrders.Controls.Add(lvOrders);
            tabOrders.Controls.Add(pnlFilter);
            tabOrders.Location = new Point(8, 54);
            tabOrders.Name = "tabOrders";
            tabOrders.Padding = new Padding(12);
            tabOrders.Size = new Size(1043, 532);
            tabOrders.TabIndex = 0;
            tabOrders.Text = "Orders";
            // 
            // lvOrders
            // 
            lvOrders.BackColor = Color.White;
            lvOrders.BorderStyle = BorderStyle.FixedSingle;
            lvOrders.Columns.AddRange(new ColumnHeader[] { colOOrder, colOCustomer, colOPickup, colOStatus, colOAllergy });
            lvOrders.Dock = DockStyle.Fill;
            lvOrders.Font = new Font("Segoe UI", 12F);
            lvOrders.ForeColor = Color.FromArgb(94, 64, 43);
            lvOrders.FullRowSelect = true;
            lvOrders.GridLines = true;
            lvOrders.Location = new Point(12, 68);
            lvOrders.MultiSelect = false;
            lvOrders.Name = "lvOrders";
            lvOrders.Size = new Size(1019, 452);
            lvOrders.TabIndex = 0;
            lvOrders.UseCompatibleStateImageBehavior = false;
            lvOrders.View = View.Details;
            // 
            // colOOrder
            // 
            colOOrder.Text = "Order #";
            colOOrder.Width = 90;
            // 
            // colOCustomer
            // 
            colOCustomer.Text = "Customer";
            colOCustomer.Width = 180;
            // 
            // colOPickup
            // 
            colOPickup.Text = "Pickup";
            colOPickup.Width = 130;
            // 
            // colOStatus
            // 
            colOStatus.Text = "Status";
            colOStatus.Width = 120;
            // 
            // colOAllergy
            // 
            colOAllergy.Text = "Allergy";
            colOAllergy.Width = 160;
            // 
            // pnlFilter
            // 
            pnlFilter.Controls.Add(lblShowStatus);
            pnlFilter.Controls.Add(cboStatus);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(12, 12);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(1019, 56);
            pnlFilter.TabIndex = 1;
            // 
            // lblShowStatus
            // 
            lblShowStatus.AutoSize = true;
            lblShowStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblShowStatus.ForeColor = Color.FromArgb(94, 64, 43);
            lblShowStatus.Location = new Point(0, 14);
            lblShowStatus.Name = "lblShowStatus";
            lblShowStatus.Size = new Size(209, 45);
            lblShowStatus.TabIndex = 0;
            lblShowStatus.Text = "Show status:";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 14F);
            cboStatus.ForeColor = Color.FromArgb(94, 64, 43);
            cboStatus.Location = new Point(130, 8);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(220, 58);
            cboStatus.TabIndex = 1;
            // 
            // tabProducts
            // 
            tabProducts.BackColor = Color.FromArgb(250, 245, 233);
            tabProducts.Controls.Add(lvProducts);
            tabProducts.Controls.Add(btnToggle);
            tabProducts.Location = new Point(8, 54);
            tabProducts.Name = "tabProducts";
            tabProducts.Padding = new Padding(12);
            tabProducts.Size = new Size(1043, 532);
            tabProducts.TabIndex = 1;
            tabProducts.Text = "Products";
            // 
            // lvProducts
            // 
            lvProducts.BackColor = Color.White;
            lvProducts.BorderStyle = BorderStyle.FixedSingle;
            lvProducts.Columns.AddRange(new ColumnHeader[] { colPName, colPPrice, colPAvailable });
            lvProducts.Dock = DockStyle.Fill;
            lvProducts.Font = new Font("Segoe UI", 12F);
            lvProducts.ForeColor = Color.FromArgb(94, 64, 43);
            lvProducts.FullRowSelect = true;
            lvProducts.GridLines = true;
            lvProducts.Location = new Point(12, 12);
            lvProducts.MultiSelect = false;
            lvProducts.Name = "lvProducts";
            lvProducts.Size = new Size(1019, 452);
            lvProducts.TabIndex = 0;
            lvProducts.UseCompatibleStateImageBehavior = false;
            lvProducts.View = View.Details;
            // 
            // colPName
            // 
            colPName.Text = "Product";
            colPName.Width = 280;
            // 
            // colPPrice
            // 
            colPPrice.Text = "Price";
            colPPrice.Width = 100;
            // 
            // colPAvailable
            // 
            colPAvailable.Text = "Available";
            colPAvailable.Width = 120;
            // 
            // btnToggle
            // 
            btnToggle.BackColor = Color.FromArgb(222, 168, 62);
            btnToggle.Cursor = Cursors.Hand;
            btnToggle.Dock = DockStyle.Bottom;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.Font = new Font("Segoe UI Semibold", 13F);
            btnToggle.ForeColor = Color.FromArgb(94, 64, 43);
            btnToggle.Location = new Point(12, 464);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(1019, 56);
            btnToggle.TabIndex = 1;
            btnToggle.Text = "Mark Available / Unavailable";
            btnToggle.UseVisualStyleBackColor = false;
            btnToggle.Click += btnToggle_Click;
            // 
            // tabCustomers
            // 
            tabCustomers.BackColor = Color.FromArgb(250, 245, 233);
            tabCustomers.Controls.Add(lvCustomers);
            tabCustomers.Location = new Point(8, 54);
            tabCustomers.Name = "tabCustomers";
            tabCustomers.Padding = new Padding(12);
            tabCustomers.Size = new Size(1043, 532);
            tabCustomers.TabIndex = 2;
            tabCustomers.Text = "Customers";
            // 
            // lvCustomers
            // 
            lvCustomers.BackColor = Color.White;
            lvCustomers.BorderStyle = BorderStyle.FixedSingle;
            lvCustomers.Columns.AddRange(new ColumnHeader[] { colCName, colCType, colCPhone, colCAllergies });
            lvCustomers.Dock = DockStyle.Fill;
            lvCustomers.Font = new Font("Segoe UI", 12F);
            lvCustomers.ForeColor = Color.FromArgb(94, 64, 43);
            lvCustomers.FullRowSelect = true;
            lvCustomers.GridLines = true;
            lvCustomers.Location = new Point(12, 12);
            lvCustomers.MultiSelect = false;
            lvCustomers.Name = "lvCustomers";
            lvCustomers.Size = new Size(1019, 508);
            lvCustomers.TabIndex = 0;
            lvCustomers.UseCompatibleStateImageBehavior = false;
            lvCustomers.View = View.Details;
            // 
            // colCName
            // 
            colCName.Text = "Name";
            colCName.Width = 220;
            // 
            // colCType
            // 
            colCType.Text = "Type";
            colCType.Width = 110;
            // 
            // colCPhone
            // 
            colCPhone.Text = "Phone";
            colCPhone.Width = 150;
            // 
            // colCAllergies
            // 
            colCAllergies.Text = "Saved allergies";
            colCAllergies.Width = 200;
            // 
            // pnlButtonBar
            // 
            pnlButtonBar.BackColor = Color.FromArgb(238, 228, 205);
            pnlButtonBar.Controls.Add(btnLogOut);
            pnlButtonBar.Dock = DockStyle.Bottom;
            pnlButtonBar.Location = new Point(0, 714);
            pnlButtonBar.Name = "pnlButtonBar";
            pnlButtonBar.Size = new Size(1107, 84);
            pnlButtonBar.TabIndex = 1;
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.FromArgb(238, 228, 205);
            btnLogOut.Cursor = Cursors.Hand;
            btnLogOut.FlatAppearance.BorderSize = 0;
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Segoe UI Semibold", 13F);
            btnLogOut.ForeColor = Color.FromArgb(94, 64, 43);
            btnLogOut.Location = new Point(18, 14);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(150, 56);
            btnLogOut.TabIndex = 0;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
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
            pnlBanner.Size = new Size(1107, 100);
            pnlBanner.TabIndex = 2;
            // 
            // lblBannerTitle
            // 
            lblBannerTitle.AutoSize = true;
            lblBannerTitle.Font = new Font("Georgia", 26F, FontStyle.Bold);
            lblBannerTitle.ForeColor = Color.FromArgb(250, 245, 233);
            lblBannerTitle.Location = new Point(24, 10);
            lblBannerTitle.Name = "lblBannerTitle";
            lblBannerTitle.Size = new Size(556, 81);
            lblBannerTitle.TabIndex = 0;
            lblBannerTitle.Text = "Baker Console";
            // 
            // lblBannerSubtitle
            // 
            lblBannerSubtitle.AutoSize = true;
            lblBannerSubtitle.Font = new Font("Segoe UI", 12F);
            lblBannerSubtitle.ForeColor = Color.FromArgb(250, 245, 233);
            lblBannerSubtitle.Location = new Point(32, 52);
            lblBannerSubtitle.Name = "lblBannerSubtitle";
            lblBannerSubtitle.Size = new Size(672, 45);
            lblBannerSubtitle.TabIndex = 1;
            lblBannerSubtitle.Text = "Orders, products, and customers in one place.";
            // 
            // pnlBannerStripe
            // 
            pnlBannerStripe.BackColor = Color.FromArgb(222, 168, 62);
            pnlBannerStripe.Dock = DockStyle.Bottom;
            pnlBannerStripe.Location = new Point(0, 94);
            pnlBannerStripe.Name = "pnlBannerStripe";
            pnlBannerStripe.Size = new Size(1107, 6);
            pnlBannerStripe.TabIndex = 2;
            // 
            // AdminConsoleForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(250, 245, 233);
            ClientSize = new Size(1107, 798);
            Controls.Add(pnlHolder);
            Controls.Add(pnlButtonBar);
            Controls.Add(pnlBanner);
            Font = new Font("Segoe UI", 12F);
            ForeColor = Color.FromArgb(94, 64, 43);
            MinimumSize = new Size(900, 640);
            Name = "AdminConsoleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - Baker Console";
            pnlHolder.ResumeLayout(false);
            tabs.ResumeLayout(false);
            tabOrders.ResumeLayout(false);
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            tabProducts.ResumeLayout(false);
            tabCustomers.ResumeLayout(false);
            pnlButtonBar.ResumeLayout(false);
            pnlBanner.ResumeLayout(false);
            pnlBanner.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHolder;
    private TabControl tabs;
    private TabPage tabOrders;
    private TabPage tabProducts;
    private TabPage tabCustomers;
    private ListView lvOrders;
    private ColumnHeader colOOrder;
    private ColumnHeader colOCustomer;
    private ColumnHeader colOPickup;
    private ColumnHeader colOStatus;
    private ColumnHeader colOAllergy;
    private Panel pnlFilter;
    private Label lblShowStatus;
    private ComboBox cboStatus;
    private ListView lvProducts;
    private ColumnHeader colPName;
    private ColumnHeader colPPrice;
    private ColumnHeader colPAvailable;
    private Button btnToggle;
    private ListView lvCustomers;
    private ColumnHeader colCName;
    private ColumnHeader colCType;
    private ColumnHeader colCPhone;
    private ColumnHeader colCAllergies;
    private Panel pnlButtonBar;
    private Button btnLogOut;
    private Panel pnlBanner;
    private Label lblBannerTitle;
    private Label lblBannerSubtitle;
    private Panel pnlBannerStripe;
}
}
