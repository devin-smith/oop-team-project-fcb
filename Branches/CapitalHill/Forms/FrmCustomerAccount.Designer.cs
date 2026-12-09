namespace FountainCityBakery.Branches.CapitalHill.Forms
{
    partial class FrmCustomerAccount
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
            LblCustomerAcc = new Label();
            LblEmailaddress = new Label();
            TxtboxCustomerEmail = new TextBox();
            LblCustomerName = new Label();
            TxtboxCustomerName = new TextBox();
            BtnContinueToOrder = new Button();
            BtnBackToMenu = new Button();
            SuspendLayout();
            // 
            // LblCustomerAcc
            // 
            LblCustomerAcc.AutoSize = true;
            LblCustomerAcc.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblCustomerAcc.Location = new Point(227, 31);
            LblCustomerAcc.Name = "LblCustomerAcc";
            LblCustomerAcc.Size = new Size(217, 20);
            LblCustomerAcc.TabIndex = 2;
            LblCustomerAcc.Text = "Customer Account";
            // 
            // LblEmailaddress
            // 
            LblEmailaddress.AutoSize = true;
            LblEmailaddress.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblEmailaddress.Location = new Point(14, 80);
            LblEmailaddress.Name = "LblEmailaddress";
            LblEmailaddress.Size = new Size(148, 17);
            LblEmailaddress.TabIndex = 3;
            LblEmailaddress.Text = "Email Address:";
            // 
            // TxtboxCustomerEmail
            // 
            TxtboxCustomerEmail.BackColor = Color.White;
            TxtboxCustomerEmail.ForeColor = SystemColors.WindowFrame;
            TxtboxCustomerEmail.Location = new Point(14, 101);
            TxtboxCustomerEmail.Margin = new Padding(3, 4, 3, 4);
            TxtboxCustomerEmail.Name = "TxtboxCustomerEmail";
            TxtboxCustomerEmail.Size = new Size(638, 27);
            TxtboxCustomerEmail.TabIndex = 4;
            // 
            // LblCustomerName
            // 
            LblCustomerName.AutoSize = true;
            LblCustomerName.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblCustomerName.Location = new Point(14, 163);
            LblCustomerName.Name = "LblCustomerName";
            LblCustomerName.Size = new Size(148, 17);
            LblCustomerName.TabIndex = 5;
            LblCustomerName.Text = "Customer Name:";
            // 
            // TxtboxCustomerName
            // 
            TxtboxCustomerName.BackColor = Color.White;
            TxtboxCustomerName.ForeColor = SystemColors.WindowFrame;
            TxtboxCustomerName.Location = new Point(14, 184);
            TxtboxCustomerName.Margin = new Padding(3, 4, 3, 4);
            TxtboxCustomerName.Name = "TxtboxCustomerName";
            TxtboxCustomerName.Size = new Size(638, 27);
            TxtboxCustomerName.TabIndex = 6;
            // 
            // BtnContinueToOrder
            // 
            BtnContinueToOrder.BackColor = Color.LimeGreen;
            BtnContinueToOrder.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnContinueToOrder.Location = new Point(14, 223);
            BtnContinueToOrder.Margin = new Padding(3, 4, 3, 4);
            BtnContinueToOrder.Name = "BtnContinueToOrder";
            BtnContinueToOrder.Size = new Size(639, 71);
            BtnContinueToOrder.TabIndex = 12;
            BtnContinueToOrder.Text = "Continue to Order";
            BtnContinueToOrder.UseVisualStyleBackColor = false;
            BtnContinueToOrder.Click += BtnContinueToOrder_Click;
            // 
            // BtnBackToMenu
            // 
            BtnBackToMenu.BackColor = Color.Goldenrod;
            BtnBackToMenu.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnBackToMenu.Location = new Point(14, 301);
            BtnBackToMenu.Margin = new Padding(3, 4, 3, 4);
            BtnBackToMenu.Name = "BtnBackToMenu";
            BtnBackToMenu.Size = new Size(639, 71);
            BtnBackToMenu.TabIndex = 13;
            BtnBackToMenu.Text = "Back to Main Menu";
            BtnBackToMenu.UseVisualStyleBackColor = false;
            BtnBackToMenu.Click += BtnBackToMenu_Click;
            // 
            // FrmCustomerAccount
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(667, 395);
            Controls.Add(BtnBackToMenu);
            Controls.Add(BtnContinueToOrder);
            Controls.Add(TxtboxCustomerName);
            Controls.Add(LblCustomerName);
            Controls.Add(TxtboxCustomerEmail);
            Controls.Add(LblEmailaddress);
            Controls.Add(LblCustomerAcc);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmCustomerAccount";
            Text = "FrmCustomerAccount";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblCustomerAcc;
        private Label LblEmailaddress;
        private TextBox TxtboxCustomerEmail;
        private Label LblCustomerName;
        private TextBox TxtboxCustomerName;
        private Button BtnContinueToOrder;
        private Button BtnBackToMenu;
    }
}