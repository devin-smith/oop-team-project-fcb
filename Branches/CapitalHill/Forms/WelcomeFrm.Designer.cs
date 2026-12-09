namespace FountainCityBakery.Branches.CapitalHill
{
    partial class frmWelcome
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LblTitle = new Label();
            LblWelcome = new Label();
            BtnStartOrder = new Button();
            BtnMyAccount = new Button();
            BtnAdminLogin = new Button();
            SuspendLayout();
            // 
            // LblTitle
            // 
            LblTitle.AutoSize = true;
            LblTitle.Font = new Font("Lucida Console", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitle.Location = new Point(151, 18);
            LblTitle.Name = "LblTitle";
            LblTitle.Size = new Size(280, 24);
            LblTitle.TabIndex = 2;
            LblTitle.Text = "Olive Branch Bakes";
            // 
            // LblWelcome
            // 
            LblWelcome.AutoSize = true;
            LblWelcome.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblWelcome.Location = new Point(165, 59);
            LblWelcome.Name = "LblWelcome";
            LblWelcome.Size = new Size(247, 13);
            LblWelcome.TabIndex = 3;
            LblWelcome.Text = "Welcome to our cottage bakery!";
            // 
            // BtnStartOrder
            // 
            BtnStartOrder.BackColor = Color.LimeGreen;
            BtnStartOrder.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnStartOrder.Location = new Point(12, 99);
            BtnStartOrder.Name = "BtnStartOrder";
            BtnStartOrder.Size = new Size(560, 41);
            BtnStartOrder.TabIndex = 13;
            BtnStartOrder.Text = "Start an Order";
            BtnStartOrder.UseVisualStyleBackColor = false;
            BtnStartOrder.Click += BtnStartOrder_Click;
            // 
            // BtnMyAccount
            // 
            BtnMyAccount.BackColor = Color.Goldenrod;
            BtnMyAccount.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnMyAccount.Location = new Point(12, 146);
            BtnMyAccount.Name = "BtnMyAccount";
            BtnMyAccount.Size = new Size(560, 41);
            BtnMyAccount.TabIndex = 14;
            BtnMyAccount.Text = "My Account";
            BtnMyAccount.UseVisualStyleBackColor = false;
            BtnMyAccount.Click += BtnMyAccount_Click;
            // 
            // BtnAdminLogin
            // 
            BtnAdminLogin.BackColor = Color.Olive;
            BtnAdminLogin.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAdminLogin.Location = new Point(12, 193);
            BtnAdminLogin.Name = "BtnAdminLogin";
            BtnAdminLogin.Size = new Size(560, 41);
            BtnAdminLogin.TabIndex = 15;
            BtnAdminLogin.Text = "Adminstriator Login";
            BtnAdminLogin.UseVisualStyleBackColor = false;
            BtnAdminLogin.Click += BtnAdminLogin_Click;
            // 
            // frmWelcome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(584, 245);
            Controls.Add(BtnAdminLogin);
            Controls.Add(BtnMyAccount);
            Controls.Add(BtnStartOrder);
            Controls.Add(LblWelcome);
            Controls.Add(LblTitle);
            Name = "frmWelcome";
            Text = "Olive Branch Bakes!";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTitle;
        private Label LblWelcome;
        private Button BtnStartOrder;
        private Button BtnMyAccount;
        private Button BtnAdminLogin;
    }
}
