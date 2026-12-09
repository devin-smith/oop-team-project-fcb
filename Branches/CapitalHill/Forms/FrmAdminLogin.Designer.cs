namespace FountainCityBakery.Branches.CapitalHill.Forms
{
    partial class FrmAdminLogin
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
            LblAdminLogin = new Label();
            LblUsername = new Label();
            TxtboxUsername = new TextBox();
            LblAdminPassword = new Label();
            TxtboxPassword = new TextBox();
            BtnLogin = new Button();
            BtnCancelLoginIn = new Button();
            SuspendLayout();
            // 
            // LblAdminLogin
            // 
            LblAdminLogin.AutoSize = true;
            LblAdminLogin.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblAdminLogin.Location = new Point(180, 20);
            LblAdminLogin.Name = "LblAdminLogin";
            LblAdminLogin.Size = new Size(205, 16);
            LblAdminLogin.TabIndex = 4;
            LblAdminLogin.Text = "Adminstrator Login";
            // 
            // LblUsername
            // 
            LblUsername.AutoSize = true;
            LblUsername.Font = new Font("Lucida Console", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblUsername.Location = new Point(12, 55);
            LblUsername.Name = "LblUsername";
            LblUsername.Size = new Size(97, 16);
            LblUsername.TabIndex = 5;
            LblUsername.Text = "Username:";
            // 
            // TxtboxUsername
            // 
            TxtboxUsername.BackColor = Color.White;
            TxtboxUsername.ForeColor = SystemColors.WindowFrame;
            TxtboxUsername.Location = new Point(12, 74);
            TxtboxUsername.Name = "TxtboxUsername";
            TxtboxUsername.Size = new Size(559, 23);
            TxtboxUsername.TabIndex = 6;
            // 
            // LblAdminPassword
            // 
            LblAdminPassword.AutoSize = true;
            LblAdminPassword.Font = new Font("Lucida Console", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblAdminPassword.Location = new Point(12, 117);
            LblAdminPassword.Name = "LblAdminPassword";
            LblAdminPassword.Size = new Size(97, 16);
            LblAdminPassword.TabIndex = 7;
            LblAdminPassword.Text = "Password:";
            // 
            // TxtboxPassword
            // 
            TxtboxPassword.BackColor = Color.White;
            TxtboxPassword.ForeColor = SystemColors.WindowFrame;
            TxtboxPassword.Location = new Point(13, 136);
            TxtboxPassword.Name = "TxtboxPassword";
            TxtboxPassword.Size = new Size(559, 23);
            TxtboxPassword.TabIndex = 8;
            // 
            // BtnLogin
            // 
            BtnLogin.BackColor = Color.LimeGreen;
            BtnLogin.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnLogin.Location = new Point(11, 194);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.Size = new Size(560, 41);
            BtnLogin.TabIndex = 13;
            BtnLogin.Text = "Login In";
            BtnLogin.UseVisualStyleBackColor = false;
            BtnLogin.Click += BtnLogin_Click;
            // 
            // BtnCancelLoginIn
            // 
            BtnCancelLoginIn.BackColor = Color.Goldenrod;
            BtnCancelLoginIn.Font = new Font("Lucida Console", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCancelLoginIn.Location = new Point(11, 241);
            BtnCancelLoginIn.Name = "BtnCancelLoginIn";
            BtnCancelLoginIn.Size = new Size(560, 41);
            BtnCancelLoginIn.TabIndex = 15;
            BtnCancelLoginIn.Text = "Cancel";
            BtnCancelLoginIn.UseVisualStyleBackColor = false;
            BtnCancelLoginIn.Click += BtnCancelLoginIn_Click;
            // 
            // FrmAdminLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(584, 316);
            Controls.Add(BtnCancelLoginIn);
            Controls.Add(BtnLogin);
            Controls.Add(TxtboxPassword);
            Controls.Add(LblAdminPassword);
            Controls.Add(TxtboxUsername);
            Controls.Add(LblUsername);
            Controls.Add(LblAdminLogin);
            Name = "FrmAdminLogin";
            Text = "FrmAdminLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblAdminLogin;
        private Label LblUsername;
        private TextBox TxtboxUsername;
        private Label LblAdminPassword;
        private TextBox TxtboxPassword;
        private Button BtnLogin;
        private Button BtnCancelLoginIn;
    }
}