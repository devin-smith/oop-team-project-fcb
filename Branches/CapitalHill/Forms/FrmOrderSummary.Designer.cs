namespace FountainCityBakery.Branches.CapitalHill.Forms
{
    partial class FrmOrderSummary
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
            LblOrderSummary = new Label();
            BtnConfirmOrder = new Button();
            BtnEditOrder = new Button();
            BtnReturnToHome = new Button();
            LblSubtotal = new Label();
            TxtSubtotal = new TextBox();
            TxtDiscount = new TextBox();
            LblDiscount = new Label();
            LblFinaltotal = new Label();
            TxtFinalTotal = new TextBox();
            LstOrderSummary = new ListView();
            Product = new ColumnHeader();
            Quantity = new ColumnHeader();
            EstimateTotal = new ColumnHeader();
            SuspendLayout();
            // 
            // LblOrderSummary
            // 
            LblOrderSummary.AutoSize = true;
            LblOrderSummary.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblOrderSummary.Location = new Point(240, 27);
            LblOrderSummary.Name = "LblOrderSummary";
            LblOrderSummary.Size = new Size(178, 20);
            LblOrderSummary.TabIndex = 3;
            LblOrderSummary.Text = "Order Summary";
            // 
            // BtnConfirmOrder
            // 
            BtnConfirmOrder.BackColor = Color.LimeGreen;
            BtnConfirmOrder.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnConfirmOrder.Location = new Point(14, 452);
            BtnConfirmOrder.Margin = new Padding(3, 4, 3, 4);
            BtnConfirmOrder.Name = "BtnConfirmOrder";
            BtnConfirmOrder.Size = new Size(640, 55);
            BtnConfirmOrder.TabIndex = 12;
            BtnConfirmOrder.Text = "Confirm Order";
            BtnConfirmOrder.UseVisualStyleBackColor = false;
            BtnConfirmOrder.Click += BtnConfirmOrder_Click;
            // 
            // BtnEditOrder
            // 
            BtnEditOrder.BackColor = Color.Gold;
            BtnEditOrder.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnEditOrder.Location = new Point(14, 515);
            BtnEditOrder.Margin = new Padding(3, 4, 3, 4);
            BtnEditOrder.Name = "BtnEditOrder";
            BtnEditOrder.Size = new Size(640, 55);
            BtnEditOrder.TabIndex = 13;
            BtnEditOrder.Text = "Edit Order";
            BtnEditOrder.UseVisualStyleBackColor = false;
            BtnEditOrder.Click += BtnEditOrder_Click;
            // 
            // BtnReturnToHome
            // 
            BtnReturnToHome.BackColor = Color.Goldenrod;
            BtnReturnToHome.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnReturnToHome.Location = new Point(14, 575);
            BtnReturnToHome.Margin = new Padding(3, 4, 3, 4);
            BtnReturnToHome.Name = "BtnReturnToHome";
            BtnReturnToHome.Size = new Size(640, 55);
            BtnReturnToHome.TabIndex = 14;
            BtnReturnToHome.Text = "Return to Home";
            BtnReturnToHome.UseVisualStyleBackColor = false;
            BtnReturnToHome.Click += BtnReturnToHome_Click;
            // 
            // LblSubtotal
            // 
            LblSubtotal.AutoSize = true;
            LblSubtotal.Font = new Font("Lucida Console", 9.75F);
            LblSubtotal.Location = new Point(14, 271);
            LblSubtotal.Name = "LblSubtotal";
            LblSubtotal.Size = new Size(108, 17);
            LblSubtotal.TabIndex = 15;
            LblSubtotal.Text = "Subtotal -";
            // 
            // TxtSubtotal
            // 
            TxtSubtotal.Location = new Point(311, 257);
            TxtSubtotal.Margin = new Padding(3, 4, 3, 4);
            TxtSubtotal.Name = "TxtSubtotal";
            TxtSubtotal.ReadOnly = true;
            TxtSubtotal.Size = new Size(230, 27);
            TxtSubtotal.TabIndex = 16;
            // 
            // TxtDiscount
            // 
            TxtDiscount.Location = new Point(311, 313);
            TxtDiscount.Margin = new Padding(3, 4, 3, 4);
            TxtDiscount.Name = "TxtDiscount";
            TxtDiscount.ReadOnly = true;
            TxtDiscount.Size = new Size(230, 27);
            TxtDiscount.TabIndex = 17;
            // 
            // LblDiscount
            // 
            LblDiscount.AutoSize = true;
            LblDiscount.Font = new Font("Lucida Console", 9.75F);
            LblDiscount.Location = new Point(14, 327);
            LblDiscount.Name = "LblDiscount";
            LblDiscount.Size = new Size(158, 17);
            LblDiscount.TabIndex = 18;
            LblDiscount.Text = "Discount Type -";
            // 
            // LblFinaltotal
            // 
            LblFinaltotal.AutoSize = true;
            LblFinaltotal.Font = new Font("Lucida Console", 9.75F);
            LblFinaltotal.Location = new Point(14, 403);
            LblFinaltotal.Name = "LblFinaltotal";
            LblFinaltotal.Size = new Size(148, 17);
            LblFinaltotal.TabIndex = 19;
            LblFinaltotal.Text = "Final Total - ";
            // 
            // TxtFinalTotal
            // 
            TxtFinalTotal.Location = new Point(161, 396);
            TxtFinalTotal.Margin = new Padding(3, 4, 3, 4);
            TxtFinalTotal.Name = "TxtFinalTotal";
            TxtFinalTotal.ReadOnly = true;
            TxtFinalTotal.Size = new Size(230, 27);
            TxtFinalTotal.TabIndex = 20;
            // 
            // LstOrderSummary
            // 
            LstOrderSummary.Columns.AddRange(new ColumnHeader[] { Product, Quantity, EstimateTotal });
            LstOrderSummary.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LstOrderSummary.FullRowSelect = true;
            LstOrderSummary.GridLines = true;
            LstOrderSummary.Location = new Point(14, 100);
            LstOrderSummary.Name = "LstOrderSummary";
            LstOrderSummary.Size = new Size(595, 121);
            LstOrderSummary.TabIndex = 21;
            LstOrderSummary.UseCompatibleStateImageBehavior = false;
            LstOrderSummary.View = View.Details;
            // 
            // Product
            // 
            Product.Tag = "Product";
            Product.Text = "Product";
            Product.Width = 240;
            // 
            // Quantity
            // 
            Quantity.Tag = "Quantity";
            Quantity.Text = "Quantity";
            Quantity.Width = 150;
            // 
            // EstimateTotal
            // 
            EstimateTotal.Tag = "Estimate Total";
            EstimateTotal.Text = "Estimate Total";
            EstimateTotal.Width = 180;
            // 
            // FrmOrderSummary
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(673, 641);
            Controls.Add(LstOrderSummary);
            Controls.Add(TxtFinalTotal);
            Controls.Add(LblFinaltotal);
            Controls.Add(LblDiscount);
            Controls.Add(TxtDiscount);
            Controls.Add(TxtSubtotal);
            Controls.Add(LblSubtotal);
            Controls.Add(BtnReturnToHome);
            Controls.Add(BtnEditOrder);
            Controls.Add(BtnConfirmOrder);
            Controls.Add(LblOrderSummary);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmOrderSummary";
            Text = "FrmOrderSummary";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblOrderSummary;
        private Button BtnConfirmOrder;
        private Button BtnEditOrder;
        private Button BtnReturnToHome;
        private Label LblSubtotal;
        private TextBox TxtSubtotal;
        private TextBox TxtDiscount;
        private Label LblDiscount;
        private Label LblFinaltotal;
        private TextBox TxtFinalTotal;
        private ListView LstOrderSummary;
        private ColumnHeader Product;
        private ColumnHeader Quantity;
        private ColumnHeader EstimateTotal;
    }
}