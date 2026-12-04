namespace OliveBranchBakes___Fisher.Forms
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
            LblProductNme = new Label();
            TxtboxProductNme = new TextBox();
            LblQuantityNumb = new Label();
            TxtboxQuantityNumb = new TextBox();
            LblPriceTotal = new Label();
            TxtboxPriceTotal = new TextBox();
            BtnConfirmOrder = new Button();
            BtnEditOrder = new Button();
            BtnReturnToHome = new Button();
            SuspendLayout();
            // 
            // LblOrderSummary
            // 
            LblOrderSummary.AutoSize = true;
            LblOrderSummary.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblOrderSummary.Location = new Point(210, 20);
            LblOrderSummary.Name = "LblOrderSummary";
            LblOrderSummary.Size = new Size(150, 16);
            LblOrderSummary.TabIndex = 3;
            LblOrderSummary.Text = "Order Summary";
            // 
            // LblProductNme
            // 
            LblProductNme.AutoSize = true;
            LblProductNme.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblProductNme.Location = new Point(12, 60);
            LblProductNme.Name = "LblProductNme";
            LblProductNme.Size = new Size(71, 13);
            LblProductNme.TabIndex = 4;
            LblProductNme.Text = "Product:";
            // 
            // TxtboxProductNme
            // 
            TxtboxProductNme.Location = new Point(370, 55);
            TxtboxProductNme.Name = "TxtboxProductNme";
            TxtboxProductNme.ReadOnly = true;
            TxtboxProductNme.Size = new Size(202, 23);
            TxtboxProductNme.TabIndex = 5;
            // 
            // LblQuantityNumb
            // 
            LblQuantityNumb.AutoSize = true;
            LblQuantityNumb.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblQuantityNumb.Location = new Point(12, 102);
            LblQuantityNumb.Name = "LblQuantityNumb";
            LblQuantityNumb.Size = new Size(79, 13);
            LblQuantityNumb.TabIndex = 6;
            LblQuantityNumb.Text = "Quantity:";
            // 
            // TxtboxQuantityNumb
            // 
            TxtboxQuantityNumb.Location = new Point(370, 97);
            TxtboxQuantityNumb.Name = "TxtboxQuantityNumb";
            TxtboxQuantityNumb.ReadOnly = true;
            TxtboxQuantityNumb.Size = new Size(202, 23);
            TxtboxQuantityNumb.TabIndex = 7;
            // 
            // LblPriceTotal
            // 
            LblPriceTotal.AutoSize = true;
            LblPriceTotal.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblPriceTotal.Location = new Point(12, 142);
            LblPriceTotal.Name = "LblPriceTotal";
            LblPriceTotal.Size = new Size(135, 13);
            LblPriceTotal.TabIndex = 8;
            LblPriceTotal.Text = "Estimated Total:";
            // 
            // TxtboxPriceTotal
            // 
            TxtboxPriceTotal.Location = new Point(370, 137);
            TxtboxPriceTotal.Name = "TxtboxPriceTotal";
            TxtboxPriceTotal.ReadOnly = true;
            TxtboxPriceTotal.Size = new Size(202, 23);
            TxtboxPriceTotal.TabIndex = 9;
            // 
            // BtnConfirmOrder
            // 
            BtnConfirmOrder.BackColor = Color.LimeGreen;
            BtnConfirmOrder.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnConfirmOrder.Location = new Point(12, 171);
            BtnConfirmOrder.Name = "BtnConfirmOrder";
            BtnConfirmOrder.Size = new Size(560, 41);
            BtnConfirmOrder.TabIndex = 12;
            BtnConfirmOrder.Text = "Confirm Order";
            BtnConfirmOrder.UseVisualStyleBackColor = false;
            // 
            // BtnEditOrder
            // 
            BtnEditOrder.BackColor = Color.Gold;
            BtnEditOrder.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnEditOrder.Location = new Point(12, 218);
            BtnEditOrder.Name = "BtnEditOrder";
            BtnEditOrder.Size = new Size(560, 41);
            BtnEditOrder.TabIndex = 13;
            BtnEditOrder.Text = "Edit Order";
            BtnEditOrder.UseVisualStyleBackColor = false;
            BtnEditOrder.Click += BtnEditOrder_Click;
            // 
            // BtnReturnToHome
            // 
            BtnReturnToHome.BackColor = Color.Goldenrod;
            BtnReturnToHome.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnReturnToHome.Location = new Point(12, 263);
            BtnReturnToHome.Name = "BtnReturnToHome";
            BtnReturnToHome.Size = new Size(560, 41);
            BtnReturnToHome.TabIndex = 14;
            BtnReturnToHome.Text = "Return to Home";
            BtnReturnToHome.UseVisualStyleBackColor = false;
            BtnReturnToHome.Click += BtnReturnToHome_Click;
            // 
            // FrmOrderSummary
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(584, 316);
            Controls.Add(BtnReturnToHome);
            Controls.Add(BtnEditOrder);
            Controls.Add(BtnConfirmOrder);
            Controls.Add(TxtboxPriceTotal);
            Controls.Add(LblPriceTotal);
            Controls.Add(TxtboxQuantityNumb);
            Controls.Add(LblQuantityNumb);
            Controls.Add(TxtboxProductNme);
            Controls.Add(LblProductNme);
            Controls.Add(LblOrderSummary);
            Name = "FrmOrderSummary";
            Text = "FrmOrderSummary";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblOrderSummary;
        private Label LblProductNme;
        private TextBox TxtboxProductNme;
        private Label LblQuantityNumb;
        private TextBox TxtboxQuantityNumb;
        private Label LblPriceTotal;
        private TextBox TxtboxPriceTotal;
        private Button BtnConfirmOrder;
        private Button BtnEditOrder;
        private Button BtnReturnToHome;
    }
}