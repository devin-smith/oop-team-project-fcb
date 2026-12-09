namespace FountainCityBakery.Branches.CapitalHill.Forms
{
    partial class FrmAdminConsole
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
            LblBakeyAdmin = new Label();
            BtnViewOrders = new Button();
            BtnCustomers = new Button();
            LblWelcomeAdmin = new Label();
            BtnSettings = new Button();
            BtnManageProd = new Button();
            BtnLogOut = new Button();
            SuspendLayout();
            // 
            // LblBakeyAdmin
            // 
            LblBakeyAdmin.AutoSize = true;
            LblBakeyAdmin.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblBakeyAdmin.Location = new Point(180, 20);
            LblBakeyAdmin.Name = "LblBakeyAdmin";
            LblBakeyAdmin.Size = new Size(227, 16);
            LblBakeyAdmin.TabIndex = 4;
            LblBakeyAdmin.Text = "Bakery Adminstration";
            // 
            // BtnViewOrders
            // 
            BtnViewOrders.BackColor = Color.LimeGreen;
            BtnViewOrders.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnViewOrders.Location = new Point(12, 98);
            BtnViewOrders.Name = "BtnViewOrders";
            BtnViewOrders.Size = new Size(287, 53);
            BtnViewOrders.TabIndex = 13;
            BtnViewOrders.Text = "View Orders";
            BtnViewOrders.UseVisualStyleBackColor = false;
            // 
            // BtnCustomers
            // 
            BtnCustomers.BackColor = Color.Goldenrod;
            BtnCustomers.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCustomers.Location = new Point(305, 98);
            BtnCustomers.Name = "BtnCustomers";
            BtnCustomers.Size = new Size(287, 53);
            BtnCustomers.TabIndex = 14;
            BtnCustomers.Text = "Customers";
            BtnCustomers.UseVisualStyleBackColor = false;
            // 
            // LblWelcomeAdmin
            // 
            LblWelcomeAdmin.AutoSize = true;
            LblWelcomeAdmin.Font = new Font("Lucida Console", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblWelcomeAdmin.Location = new Point(210, 60);
            LblWelcomeAdmin.Name = "LblWelcomeAdmin";
            LblWelcomeAdmin.Size = new Size(175, 13);
            LblWelcomeAdmin.TabIndex = 15;
            LblWelcomeAdmin.Text = "Welcome, Adminstrator";
            // 
            // BtnSettings
            // 
            BtnSettings.BackColor = Color.LimeGreen;
            BtnSettings.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnSettings.Location = new Point(305, 174);
            BtnSettings.Name = "BtnSettings";
            BtnSettings.Size = new Size(287, 53);
            BtnSettings.TabIndex = 16;
            BtnSettings.Text = "Settings";
            BtnSettings.UseVisualStyleBackColor = false;
            // 
            // BtnManageProd
            // 
            BtnManageProd.BackColor = Color.Goldenrod;
            BtnManageProd.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnManageProd.Location = new Point(12, 174);
            BtnManageProd.Name = "BtnManageProd";
            BtnManageProd.Size = new Size(287, 53);
            BtnManageProd.TabIndex = 17;
            BtnManageProd.Text = "Manage Products";
            BtnManageProd.UseVisualStyleBackColor = false;
            // 
            // BtnLogOut
            // 
            BtnLogOut.BackColor = Color.Olive;
            BtnLogOut.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnLogOut.Location = new Point(12, 251);
            BtnLogOut.Name = "BtnLogOut";
            BtnLogOut.Size = new Size(580, 53);
            BtnLogOut.TabIndex = 18;
            BtnLogOut.Text = "Log Out";
            BtnLogOut.UseVisualStyleBackColor = false;
            BtnLogOut.Click += BtnLogOut_Click;
            // 
            // FrmAdminConsole
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(604, 316);
            Controls.Add(BtnLogOut);
            Controls.Add(BtnManageProd);
            Controls.Add(BtnSettings);
            Controls.Add(LblWelcomeAdmin);
            Controls.Add(BtnCustomers);
            Controls.Add(BtnViewOrders);
            Controls.Add(LblBakeyAdmin);
            Name = "FrmAdminConsole";
            Text = "FrmAdminConsole";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblBakeyAdmin;
        private Button BtnViewOrders;
        private Button BtnCustomers;
        private Label LblWelcomeAdmin;
        private Button BtnSettings;
        private Button BtnManageProd;
        private Button BtnLogOut;
    }
}