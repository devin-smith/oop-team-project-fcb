namespace FountainCityBakery.Branches.RiversTrail
{
    partial class AdminTerminalAccess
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
            labelHello = new Label();
            btnCustomerLogin = new Button();
            pictureBox1 = new PictureBox();
            buttonCustomerOrders = new Button();
            buttonUpdateStatus = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labelHello
            // 
            labelHello.AutoSize = true;
            labelHello.Font = new Font("Lucida Fax", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHello.Location = new Point(238, 9);
            labelHello.Margin = new Padding(5, 0, 5, 0);
            labelHello.Name = "labelHello";
            labelHello.Size = new Size(311, 40);
            labelHello.TabIndex = 0;
            labelHello.Text = "Admin Console ";
            // 
            // btnCustomerLogin
            // 
            btnCustomerLogin.BackColor = Color.Wheat;
            btnCustomerLogin.Location = new Point(304, 139);
            btnCustomerLogin.Name = "btnCustomerLogin";
            btnCustomerLogin.Size = new Size(190, 33);
            btnCustomerLogin.TabIndex = 1;
            btnCustomerLogin.Text = "Customer Login";
            btnCustomerLogin.UseVisualStyleBackColor = false;
            btnCustomerLogin.Click += btnCustomerLogin_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = FountainCityBakery.Properties.Resources.pratts_bakery_fountain;
            pictureBox1.Location = new Point(12, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(218, 163);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // buttonCustomerOrders
            // 
            buttonCustomerOrders.BackColor = Color.Wheat;
            buttonCustomerOrders.Location = new Point(304, 178);
            buttonCustomerOrders.Name = "buttonCustomerOrders";
            buttonCustomerOrders.Size = new Size(190, 33);
            buttonCustomerOrders.TabIndex = 3;
            buttonCustomerOrders.Text = "Customer Orders";
            buttonCustomerOrders.UseVisualStyleBackColor = false;
            buttonCustomerOrders.Click += buttonCustomerOrders_Click;
            // 
            // buttonUpdateStatus
            // 
            buttonUpdateStatus.BackColor = Color.Wheat;
            buttonUpdateStatus.Location = new Point(304, 217);
            buttonUpdateStatus.Name = "buttonUpdateStatus";
            buttonUpdateStatus.Size = new Size(190, 54);
            buttonUpdateStatus.TabIndex = 4;
            buttonUpdateStatus.Text = "Update Order Status";
            buttonUpdateStatus.UseVisualStyleBackColor = false;
            buttonUpdateStatus.Click += buttonUpdateStatus_Click;
            // 
            // AdminTerminalAccess
            // 
            AutoScaleDimensions = new SizeF(12F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Wheat;
            ClientSize = new Size(551, 398);
            Controls.Add(buttonUpdateStatus);
            Controls.Add(buttonCustomerOrders);
            Controls.Add(pictureBox1);
            Controls.Add(btnCustomerLogin);
            Controls.Add(labelHello);
            Font = new Font("Lucida Fax", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(5, 4, 5, 4);
            Name = "AdminTerminalAccess";
            Text = "AdminTerminalAccess";
            Load += AdminTerminalAccess_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHello;
        private Button btnCustomerLogin;
        private PictureBox pictureBox1;
        private Button buttonCustomerOrders;
        private Button buttonUpdateStatus;
    }
}