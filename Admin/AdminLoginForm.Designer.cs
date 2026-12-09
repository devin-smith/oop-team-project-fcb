namespace FountainCityBakery.Admin
{
    partial class AdminLoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminLoginForm));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBoxUsername = new TextBox();
            textBoxPassword = new TextBox();
            buttonSignIn = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox2 = new PictureBox();
            buttonExit = new Button();
            labelError = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pratts_bakery_fountain;
            pictureBox1.Location = new Point(40, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 85);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(146, 53);
            label1.Name = "label1";
            label1.Size = new Size(251, 32);
            label1.TabIndex = 1;
            label1.Text = "Fountain City Bakery";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(149, 85);
            label2.Name = "label2";
            label2.Size = new Size(213, 17);
            label2.TabIndex = 2;
            label2.Text = "Prattville's Source for Baked Goods";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(679, 34);
            label3.Name = "label3";
            label3.Size = new Size(81, 17);
            label3.TabIndex = 3;
            label3.Text = "Admin Login";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(454, 146);
            label4.Name = "label4";
            label4.Size = new Size(75, 25);
            label4.TabIndex = 5;
            label4.Text = "Sign In";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(453, 182);
            label5.Name = "label5";
            label5.Size = new Size(67, 17);
            label5.TabIndex = 6;
            label5.Text = "Username";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(452, 239);
            label6.Name = "label6";
            label6.Size = new Size(64, 17);
            label6.TabIndex = 7;
            label6.Text = "Password";
            // 
            // textBoxUsername
            // 
            textBoxUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxUsername.Location = new Point(453, 202);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(300, 29);
            textBoxUsername.TabIndex = 8;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPassword.Location = new Point(453, 259);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(300, 29);
            textBoxPassword.TabIndex = 9;
            textBoxPassword.UseSystemPasswordChar = true;
            // 
            // buttonSignIn
            // 
            buttonSignIn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSignIn.Location = new Point(454, 305);
            buttonSignIn.Name = "buttonSignIn";
            buttonSignIn.Size = new Size(301, 45);
            buttonSignIn.TabIndex = 10;
            buttonSignIn.Text = "SIGN IN";
            buttonSignIn.UseVisualStyleBackColor = true;
            buttonSignIn.Click += buttonSignIn_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.OliveDrab;
            flowLayoutPanel1.Location = new Point(45, 133);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(715, 2);
            flowLayoutPanel1.TabIndex = 11;
            // 
            // pictureBox2
            // 
            pictureBox2.ErrorImage = null;
            pictureBox2.Image = Properties.Resources.annika1707_cookies_5809181;
            pictureBox2.InitialImage = (Image)resources.GetObject("pictureBox2.InitialImage");
            pictureBox2.Location = new Point(39, 144);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(396, 262);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 22;
            pictureBox2.TabStop = false;
            // 
            // buttonExit
            // 
            buttonExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonExit.Location = new Point(39, 423);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(714, 45);
            buttonExit.TabIndex = 23;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // labelError
            // 
            labelError.AutoSize = true;
            labelError.ForeColor = Color.FromArgb(192, 0, 0);
            labelError.Location = new Point(454, 389);
            labelError.Name = "labelError";
            labelError.Size = new Size(184, 17);
            labelError.TabIndex = 24;
            labelError.Text = "Invalid username or password";
            labelError.Visible = false;
            // 
            // AdminLoginForm
            // 
            AcceptButton = buttonSignIn;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AntiqueWhite;
            ClientSize = new Size(800, 499);
            Controls.Add(labelError);
            Controls.Add(buttonExit);
            Controls.Add(pictureBox2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(buttonSignIn);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxUsername);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(128, 64, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "AdminLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fountain City Bakery - Admin Login";
            Load += AdminLoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBoxUsername;
        private TextBox textBoxPassword;
        private Button buttonSignIn;
        private FlowLayoutPanel flowLayoutPanel1;
        private PictureBox pictureBox2;
        private Button buttonExit;
        private Label labelError;
    }
}