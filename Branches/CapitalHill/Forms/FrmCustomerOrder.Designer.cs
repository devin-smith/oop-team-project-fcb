namespace FountainCityBakery.Branches.CapitalHill.Forms
{
    partial class FrmCustomerOrder
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LblPlaceOrder = new Label();
            LblOrderName = new Label();
            TxtboxOrderName = new TextBox();
            LblChooseGood = new Label();
            PBGoods = new PictureBox();
            LblQuantity = new Label();
            LblAllergiesETC = new Label();
            TxtBoxAllergiesEtc = new TextBox();
            BtnReviewOrder = new Button();
            BtnCancel = new Button();
            BtnAddToCart = new Button();
            BtnChangeQuantity = new Button();
            BtnRemove = new Button();
            cmbCategory = new ComboBox();
            LblCategory = new Label();
            LstMenu = new ListBox();
            NudQuantity = new NumericUpDown();
            LblSubtotal = new Label();
            lstCart = new ListBox();
            LblChangeQuantity = new Label();
            ((System.ComponentModel.ISupportInitialize)PBGoods).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NudQuantity).BeginInit();
            SuspendLayout();
            // 
            // LblPlaceOrder
            // 
            LblPlaceOrder.AutoSize = true;
            LblPlaceOrder.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblPlaceOrder.Location = new Point(15, 19);
            LblPlaceOrder.Name = "LblPlaceOrder";
            LblPlaceOrder.Size = new Size(217, 20);
            LblPlaceOrder.TabIndex = 1;
            LblPlaceOrder.Text = "Place Your Order";
            // 
            // LblOrderName
            // 
            LblOrderName.AutoSize = true;
            LblOrderName.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblOrderName.Location = new Point(15, 53);
            LblOrderName.Name = "LblOrderName";
            LblOrderName.Size = new Size(148, 17);
            LblOrderName.TabIndex = 2;
            LblOrderName.Text = "Customer Name:";
            // 
            // TxtboxOrderName
            // 
            TxtboxOrderName.BackColor = Color.White;
            TxtboxOrderName.ForeColor = SystemColors.WindowFrame;
            TxtboxOrderName.Location = new Point(15, 75);
            TxtboxOrderName.Margin = new Padding(3, 4, 3, 4);
            TxtboxOrderName.Name = "TxtboxOrderName";
            TxtboxOrderName.Size = new Size(250, 27);
            TxtboxOrderName.TabIndex = 3;
            // 
            // LblChooseGood
            // 
            LblChooseGood.AutoSize = true;
            LblChooseGood.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblChooseGood.Location = new Point(11, 228);
            LblChooseGood.Name = "LblChooseGood";
            LblChooseGood.Size = new Size(208, 17);
            LblChooseGood.TabIndex = 4;
            LblChooseGood.Text = "Add Your Baked Good:";
            // 
            // PBGoods
            // 
            PBGoods.BorderStyle = BorderStyle.FixedSingle;
            PBGoods.Location = new Point(391, 160);
            PBGoods.Margin = new Padding(3, 4, 3, 4);
            PBGoods.Name = "PBGoods";
            PBGoods.Size = new Size(196, 263);
            PBGoods.SizeMode = PictureBoxSizeMode.Zoom;
            PBGoods.TabIndex = 6;
            PBGoods.TabStop = false;
            // 
            // LblQuantity
            // 
            LblQuantity.AutoSize = true;
            LblQuantity.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblQuantity.Location = new Point(17, 140);
            LblQuantity.Name = "LblQuantity";
            LblQuantity.Size = new Size(98, 17);
            LblQuantity.TabIndex = 7;
            LblQuantity.Text = "Quantity:";
            // 
            // LblAllergiesETC
            // 
            LblAllergiesETC.AutoSize = true;
            LblAllergiesETC.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblAllergiesETC.Location = new Point(16, 467);
            LblAllergiesETC.Name = "LblAllergiesETC";
            LblAllergiesETC.Size = new Size(348, 17);
            LblAllergiesETC.TabIndex = 9;
            LblAllergiesETC.Text = "Allergies Or Special Instructions:";
            // 
            // TxtBoxAllergiesEtc
            // 
            TxtBoxAllergiesEtc.ForeColor = SystemColors.WindowFrame;
            TxtBoxAllergiesEtc.Location = new Point(16, 489);
            TxtBoxAllergiesEtc.Margin = new Padding(3, 4, 3, 4);
            TxtBoxAllergiesEtc.Multiline = true;
            TxtBoxAllergiesEtc.Name = "TxtBoxAllergiesEtc";
            TxtBoxAllergiesEtc.PlaceholderText = "Enter any allergies or special requests";
            TxtBoxAllergiesEtc.Size = new Size(327, 133);
            TxtBoxAllergiesEtc.TabIndex = 10;
            // 
            // BtnReviewOrder
            // 
            BtnReviewOrder.BackColor = Color.LimeGreen;
            BtnReviewOrder.Font = new Font("Lucida Console", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnReviewOrder.Location = new Point(11, 641);
            BtnReviewOrder.Margin = new Padding(3, 4, 3, 4);
            BtnReviewOrder.Name = "BtnReviewOrder";
            BtnReviewOrder.Size = new Size(469, 131);
            BtnReviewOrder.TabIndex = 11;
            BtnReviewOrder.Text = "Review Order";
            BtnReviewOrder.UseVisualStyleBackColor = false;
            BtnReviewOrder.Click += BtnReviewOrder_Click;
            // 
            // BtnCancel
            // 
            BtnCancel.BackColor = Color.Goldenrod;
            BtnCancel.Font = new Font("Lucida Console", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCancel.Location = new Point(543, 641);
            BtnCancel.Margin = new Padding(3, 4, 3, 4);
            BtnCancel.Name = "BtnCancel";
            BtnCancel.Size = new Size(469, 131);
            BtnCancel.TabIndex = 12;
            BtnCancel.Text = "Cancel";
            BtnCancel.UseVisualStyleBackColor = false;
            BtnCancel.Click += BtnCancel_Click;
            // 
            // BtnAddToCart
            // 
            BtnAddToCart.Location = new Point(13, 248);
            BtnAddToCart.Name = "BtnAddToCart";
            BtnAddToCart.Size = new Size(94, 29);
            BtnAddToCart.TabIndex = 14;
            BtnAddToCart.Text = "Add to Cart";
            BtnAddToCart.UseVisualStyleBackColor = true;
            BtnAddToCart.Click += BtnAddToCart_Click;
            // 
            // BtnChangeQuantity
            // 
            BtnChangeQuantity.Location = new Point(605, 216);
            BtnChangeQuantity.Name = "BtnChangeQuantity";
            BtnChangeQuantity.Size = new Size(128, 29);
            BtnChangeQuantity.TabIndex = 15;
            BtnChangeQuantity.Text = "Change Quantity";
            BtnChangeQuantity.UseVisualStyleBackColor = true;
            BtnChangeQuantity.Click += BtnChangeQuantity_Click;
            // 
            // BtnRemove
            // 
            BtnRemove.Location = new Point(455, 553);
            BtnRemove.Name = "BtnRemove";
            BtnRemove.Size = new Size(133, 29);
            BtnRemove.TabIndex = 17;
            BtnRemove.Text = "Remove Item";
            BtnRemove.UseVisualStyleBackColor = true;
            BtnRemove.Click += BtnRemove_Click;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(15, 348);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(151, 28);
            cmbCategory.TabIndex = 18;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged_1;
            // 
            // LblCategory
            // 
            LblCategory.AutoSize = true;
            LblCategory.Font = new Font("Lucida Console", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblCategory.Location = new Point(15, 324);
            LblCategory.Name = "LblCategory";
            LblCategory.Size = new Size(98, 17);
            LblCategory.TabIndex = 19;
            LblCategory.Text = "Category:";
            // 
            // LstMenu
            // 
            LstMenu.FormattingEnabled = true;
            LstMenu.Location = new Point(209, 159);
            LstMenu.Name = "LstMenu";
            LstMenu.Size = new Size(174, 264);
            LstMenu.TabIndex = 20;
            LstMenu.SelectedIndexChanged += LstMenu_SelectedIndexChanged;
            // 
            // NudQuantity
            // 
            NudQuantity.Location = new Point(16, 160);
            NudQuantity.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            NudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NudQuantity.Name = "NudQuantity";
            NudQuantity.Size = new Size(95, 27);
            NudQuantity.TabIndex = 21;
            NudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // LblSubtotal
            // 
            LblSubtotal.AutoSize = true;
            LblSubtotal.Location = new Point(721, 584);
            LblSubtotal.Name = "LblSubtotal";
            LblSubtotal.Size = new Size(68, 20);
            LblSubtotal.TabIndex = 22;
            LblSubtotal.Text = "Subtotal:";
            // 
            // lstCart
            // 
            lstCart.FormattingEnabled = true;
            lstCart.Location = new Point(605, 337);
            lstCart.Name = "lstCart";
            lstCart.Size = new Size(407, 244);
            lstCart.TabIndex = 23;
            // 
            // LblChangeQuantity
            // 
            LblChangeQuantity.AutoSize = true;
            LblChangeQuantity.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblChangeQuantity.Location = new Point(604, 187);
            LblChangeQuantity.Name = "LblChangeQuantity";
            LblChangeQuantity.Size = new Size(408, 17);
            LblChangeQuantity.TabIndex = 25;
            LblChangeQuantity.Text = "Change the Quantity number to change it:";
            // 
            // FrmCustomerOrder
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(1049, 785);
            Controls.Add(LblChangeQuantity);
            Controls.Add(lstCart);
            Controls.Add(LblSubtotal);
            Controls.Add(NudQuantity);
            Controls.Add(LstMenu);
            Controls.Add(LblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(BtnRemove);
            Controls.Add(BtnChangeQuantity);
            Controls.Add(BtnAddToCart);
            Controls.Add(BtnCancel);
            Controls.Add(BtnReviewOrder);
            Controls.Add(TxtBoxAllergiesEtc);
            Controls.Add(LblAllergiesETC);
            Controls.Add(LblQuantity);
            Controls.Add(PBGoods);
            Controls.Add(LblChooseGood);
            Controls.Add(TxtboxOrderName);
            Controls.Add(LblOrderName);
            Controls.Add(LblPlaceOrder);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmCustomerOrder";
            Text = "FrmCustomerOrder";
            Load += FrmCustomerOrder_Load_1;
            ((System.ComponentModel.ISupportInitialize)PBGoods).EndInit();
            ((System.ComponentModel.ISupportInitialize)NudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label LblPlaceOrder;
        private Label LblOrderName;
        private TextBox TxtboxOrderName;
        private Label LblChooseGood;
        private PictureBox PBGoods;
        private Label LblQuantity;
        private Label LblAllergiesETC;
        private TextBox TxtBoxAllergiesEtc;
        private Button BtnReviewOrder;
        private Button BtnCancel;
        private Button BtnAddToCart;
        private Button BtnChangeQuantity;
        private Button BtnRemove;
        private ComboBox cmbCategory;
        private Label LblCategory;
        private ListBox LstMenu;
        private NumericUpDown NudQuantity;
        private Label LblSubtotal;
        private ListBox lstCart;
        private Label LblChangeQuantity;
    }
}