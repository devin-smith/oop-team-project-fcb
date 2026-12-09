namespace FountainCityBakery.Branches.HeritagePark.Forms
{
    partial class AdminConsoleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminConsoleForm));
            pictureBox2 = new PictureBox();
            buttonUpdateOrderStatus = new Button();
            buttonCustomerOders = new Button();
            buttonBakeryProducts = new Button();
            buttonExit = new Button();
            label6 = new Label();
            labelSignOut = new Label();
            labelWelcome = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.ErrorImage = null;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.InitialImage = (Image)resources.GetObject("pictureBox2.InitialImage");
            pictureBox2.Location = new Point(31, 150);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(346, 223);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 37;
            pictureBox2.TabStop = false;
            // 
            // buttonUpdateOrderStatus
            // 
            buttonUpdateOrderStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonUpdateOrderStatus.Location = new Point(395, 257);
            buttonUpdateOrderStatus.Name = "buttonUpdateOrderStatus";
            buttonUpdateOrderStatus.Size = new Size(262, 29);
            buttonUpdateOrderStatus.TabIndex = 32;
            buttonUpdateOrderStatus.Text = "Update Order Status";
            buttonUpdateOrderStatus.UseVisualStyleBackColor = true;
            // 
            // buttonCustomerOders
            // 
            buttonCustomerOders.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonCustomerOders.Location = new Point(395, 223);
            buttonCustomerOders.Name = "buttonCustomerOders";
            buttonCustomerOders.Size = new Size(262, 29);
            buttonCustomerOders.TabIndex = 31;
            buttonCustomerOders.Text = "View Customer Orders";
            buttonCustomerOders.UseVisualStyleBackColor = true;
            // 
            // buttonBakeryProducts
            // 
            buttonBakeryProducts.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonBakeryProducts.Location = new Point(395, 189);
            buttonBakeryProducts.Name = "buttonBakeryProducts";
            buttonBakeryProducts.Size = new Size(262, 29);
            buttonBakeryProducts.TabIndex = 30;
            buttonBakeryProducts.Text = "Manage Bakery Products";
            buttonBakeryProducts.UseVisualStyleBackColor = true;
            // 
            // buttonExit
            // 
            buttonExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonExit.Location = new Point(32, 385);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(624, 38);
            buttonExit.TabIndex = 36;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(393, 150);
            label6.Name = "label6";
            label6.Size = new Size(197, 25);
            label6.TabIndex = 29;
            label6.Text = "Branch Management";
            label6.Click += label6_Click;
            // 
            // labelSignOut
            // 
            labelSignOut.AutoSize = true;
            labelSignOut.ForeColor = Color.OliveDrab;
            labelSignOut.Location = new Point(556, 95);
            labelSignOut.Name = "labelSignOut";
            labelSignOut.Size = new Size(123, 19);
            labelSignOut.TabIndex = 28;
            labelSignOut.Text = "Not you? Sign Out";
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWelcome.Location = new Point(536, 81);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(151, 17);
            labelWelcome.TabIndex = 27;
            labelWelcome.Text = "Welcome Back, Admin!";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.OliveDrab;
            flowLayoutPanel1.Location = new Point(31, 135);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(626, 2);
            flowLayoutPanel1.TabIndex = 22;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(491, 54);
            label3.Name = "label3";
            label3.Size = new Size(190, 19);
            label3.TabIndex = 26;
            label3.Text = "Branch Management Console";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(126, 95);
            label2.Name = "label2";
            label2.Size = new Size(241, 19);
            label2.TabIndex = 25;
            label2.Text = "Serving the Heritage Park Community";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(123, 68);
            label1.Name = "label1";
            label1.Size = new Size(254, 32);
            label1.TabIndex = 24;
            label1.Text = "Heritage Park Bakery";
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = Properties.Resources.pratts_bakery_fountain;
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(31, 54);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(88, 72);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 23;
            pictureBox1.TabStop = false;
            // 
            // AdminConsoleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 477);
            Controls.Add(pictureBox2);
            Controls.Add(buttonUpdateOrderStatus);
            Controls.Add(buttonCustomerOders);
            Controls.Add(buttonBakeryProducts);
            Controls.Add(buttonExit);
            Controls.Add(label6);
            Controls.Add(labelSignOut);
            Controls.Add(labelWelcome);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(702, 516);
            Name = "AdminConsoleForm";
            Text = "Olive Branch Bakes - Administrator Console";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox2;
        private Button buttonUpdateOrderStatus;
        private Button buttonCustomerOders;
        private Button buttonBakeryProducts;
        private Button buttonExit;
        private Label label6;
        private Label labelSignOut;
        private Label labelWelcome;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label3;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;


    }
}