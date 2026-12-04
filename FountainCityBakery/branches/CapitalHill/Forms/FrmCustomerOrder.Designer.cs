namespace OliveBranchBakes___Fisher.Forms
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
            btnTestSchedule = new Button();
            ((System.ComponentModel.ISupportInitialize)PBGoods).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NudQuantity).BeginInit();
            SuspendLayout();
            // 
            // LblPlaceOrder
            // 
            LblPlaceOrder.AutoSize = true;
            LblPlaceOrder.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblPlaceOrder.Location = new Point(13, 14);
            LblPlaceOrder.Name = "LblPlaceOrder";
            LblPlaceOrder.Size = new Size(183, 16);
            LblPlaceOrder.TabIndex = 1;
            LblPlaceOrder.Text = "Place Your Order";
            // 
            // LblOrderName
            // 
            LblOrderName.AutoSize = true;
            LblOrderName.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblOrderName.Location = new Point(13, 40);
            LblOrderName.Name = "LblOrderName";
            LblOrderName.Size = new Size(119, 13);
            LblOrderName.TabIndex = 2;
            LblOrderName.Text = "Customer Name:";
            // 
            // TxtboxOrderName
            // 
            TxtboxOrderName.BackColor = Color.White;
            TxtboxOrderName.ForeColor = SystemColors.WindowFrame;
            TxtboxOrderName.Location = new Point(13, 56);
            TxtboxOrderName.Name = "TxtboxOrderName";
            TxtboxOrderName.Size = new Size(219, 23);
            TxtboxOrderName.TabIndex = 3;
            // 
            // LblChooseGood
            // 
            LblChooseGood.AutoSize = true;
            LblChooseGood.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblChooseGood.Location = new Point(13, 104);
            LblChooseGood.Name = "LblChooseGood";
            LblChooseGood.Size = new Size(167, 13);
            LblChooseGood.TabIndex = 4;
            LblChooseGood.Text = "Add Your Baked Good:";
            // 
            // PBGoods
            // 
            PBGoods.BorderStyle = BorderStyle.FixedSingle;
            PBGoods.Location = new Point(342, 120);
            PBGoods.Name = "PBGoods";
            PBGoods.Size = new Size(172, 198);
            PBGoods.SizeMode = PictureBoxSizeMode.Zoom;
            PBGoods.TabIndex = 6;
            PBGoods.TabStop = false;
            // 
            // LblQuantity
            // 
            LblQuantity.AutoSize = true;
            LblQuantity.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblQuantity.Location = new Point(14, 162);
            LblQuantity.Name = "LblQuantity";
            LblQuantity.Size = new Size(79, 13);
            LblQuantity.TabIndex = 7;
            LblQuantity.Text = "Quantity:";
            // 
            // LblAllergiesETC
            // 
            LblAllergiesETC.AutoSize = true;
            LblAllergiesETC.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblAllergiesETC.Location = new Point(14, 350);
            LblAllergiesETC.Name = "LblAllergiesETC";
            LblAllergiesETC.Size = new Size(279, 13);
            LblAllergiesETC.TabIndex = 9;
            LblAllergiesETC.Text = "Allergies Or Special Instructions:";
            // 
            // TxtBoxAllergiesEtc
            // 
            TxtBoxAllergiesEtc.ForeColor = SystemColors.WindowFrame;
            TxtBoxAllergiesEtc.Location = new Point(14, 367);
            TxtBoxAllergiesEtc.Multiline = true;
            TxtBoxAllergiesEtc.Name = "TxtBoxAllergiesEtc";
            TxtBoxAllergiesEtc.PlaceholderText = "Enter any allergies or special requests";
            TxtBoxAllergiesEtc.Size = new Size(287, 101);
            TxtBoxAllergiesEtc.TabIndex = 10;
            // 
            // BtnReviewOrder
            // 
            BtnReviewOrder.BackColor = Color.LimeGreen;
            BtnReviewOrder.Font = new Font("Lucida Console", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnReviewOrder.Location = new Point(10, 481);
            BtnReviewOrder.Name = "BtnReviewOrder";
            BtnReviewOrder.Size = new Size(410, 98);
            BtnReviewOrder.TabIndex = 11;
            BtnReviewOrder.Text = "Review Order";
            BtnReviewOrder.UseVisualStyleBackColor = false;
            BtnReviewOrder.Click += BtnReviewOrder_Click;
            // 
            // BtnCancel
            // 
            BtnCancel.BackColor = Color.Goldenrod;
            BtnCancel.Font = new Font("Lucida Console", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCancel.Location = new Point(475, 481);
            BtnCancel.Name = "BtnCancel";
            BtnCancel.Size = new Size(410, 98);
            BtnCancel.TabIndex = 12;
            BtnCancel.Text = "Cancel";
            BtnCancel.UseVisualStyleBackColor = false;
            BtnCancel.Click += BtnCancel_Click;
            // 
            // BtnAddToCart
            // 
            BtnAddToCart.Location = new Point(14, 119);
            BtnAddToCart.Margin = new Padding(3, 2, 3, 2);
            BtnAddToCart.Name = "BtnAddToCart";
            BtnAddToCart.Size = new Size(82, 22);
            BtnAddToCart.TabIndex = 14;
            BtnAddToCart.Text = "Add to Cart";
            BtnAddToCart.UseVisualStyleBackColor = true;
            BtnAddToCart.Click += BtnAddToCart_Click;
            // 
            // BtnChangeQuantity
            // 
            BtnChangeQuantity.Location = new Point(13, 202);
            BtnChangeQuantity.Margin = new Padding(3, 2, 3, 2);
            BtnChangeQuantity.Name = "BtnChangeQuantity";
            BtnChangeQuantity.Size = new Size(112, 22);
            BtnChangeQuantity.TabIndex = 15;
            BtnChangeQuantity.Text = "Change Quantity";
            BtnChangeQuantity.UseVisualStyleBackColor = true;
            BtnChangeQuantity.Click += BtnChangeQuantity_Click;
            // 
            // BtnRemove
            // 
            BtnRemove.Location = new Point(398, 415);
            BtnRemove.Margin = new Padding(3, 2, 3, 2);
            BtnRemove.Name = "BtnRemove";
            BtnRemove.Size = new Size(116, 22);
            BtnRemove.TabIndex = 17;
            BtnRemove.Text = "Remove Item";
            BtnRemove.UseVisualStyleBackColor = true;
            BtnRemove.Click += BtnRemove_Click;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(13, 261);
            cmbCategory.Margin = new Padding(3, 2, 3, 2);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(133, 23);
            cmbCategory.TabIndex = 18;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged_1;
            // 
            // LblCategory
            // 
            LblCategory.AutoSize = true;
            LblCategory.Font = new Font("Lucida Console", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblCategory.Location = new Point(13, 243);
            LblCategory.Name = "LblCategory";
            LblCategory.Size = new Size(79, 14);
            LblCategory.TabIndex = 19;
            LblCategory.Text = "Category:";
            // 
            // LstMenu
            // 
            LstMenu.FormattingEnabled = true;
            LstMenu.Location = new Point(166, 119);
            LstMenu.Margin = new Padding(3, 2, 3, 2);
            LstMenu.Name = "LstMenu";
            LstMenu.Size = new Size(153, 199);
            LstMenu.TabIndex = 20;
            LstMenu.SelectedIndexChanged += LstMenu_SelectedIndexChanged;
            // 
            // NudQuantity
            // 
            NudQuantity.Location = new Point(13, 177);
            NudQuantity.Margin = new Padding(3, 2, 3, 2);
            NudQuantity.Name = "NudQuantity";
            NudQuantity.Size = new Size(83, 23);
            NudQuantity.TabIndex = 21;
            // 
            // LblSubtotal
            // 
            LblSubtotal.AutoSize = true;
            LblSubtotal.Location = new Point(631, 438);
            LblSubtotal.Name = "LblSubtotal";
            LblSubtotal.Size = new Size(54, 15);
            LblSubtotal.TabIndex = 22;
            LblSubtotal.Text = "Subtotal:";
            // 
            // lstCart
            // 
            lstCart.FormattingEnabled = true;
            lstCart.Location = new Point(529, 253);
            lstCart.Margin = new Padding(3, 2, 3, 2);
            lstCart.Name = "lstCart";
            lstCart.Size = new Size(357, 184);
            lstCart.TabIndex = 23;
            // 
            // btnTestSchedule
            // 
            btnTestSchedule.Location = new Point(609, 60);
            btnTestSchedule.Name = "btnTestSchedule";
            btnTestSchedule.Size = new Size(97, 23);
            btnTestSchedule.TabIndex = 24;
            btnTestSchedule.Text = "test scheduling";
            btnTestSchedule.UseVisualStyleBackColor = true;
            btnTestSchedule.Click += btnTestSchedule_Click;
            // 
            // FrmCustomerOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(918, 589);
            Controls.Add(btnTestSchedule);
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
        private Button btnTestSchedule;
    }
}