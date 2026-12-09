using FountainCityBakery.Branches.Cottongin.Forms;

namespace FountainCityBakery.Admin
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            labelWelcome = new Label();
            labelSignOut = new Label();
            label6 = new Label();
            buttonExit = new Button();
            buttonCottonGin = new Button();
            buttonHeritagePark = new Button();
            buttonRiversTrail = new Button();
            buttonSwetLake = new Button();
            buttonCaptialHill = new Button();
            buttonCootersPond = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.OliveDrab;
            flowLayoutPanel1.Location = new Point(39, 129);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(715, 2);
            flowLayoutPanel1.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(658, 33);
            label3.Name = "label3";
            label3.Size = new Size(96, 17);
            label3.TabIndex = 8;
            label3.Text = "Admin Console";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(148, 82);
            label2.Name = "label2";
            label2.Size = new Size(213, 17);
            label2.TabIndex = 7;
            label2.Text = "Prattville's Source for Baked Goods";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(145, 50);
            label1.Name = "label1";
            label1.Size = new Size(251, 32);
            label1.TabIndex = 6;
            label1.Text = "Fountain City Bakery";
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = Properties.Resources.pratts_bakery_fountain;
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(39, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 85);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWelcome.Location = new Point(603, 65);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(151, 17);
            labelWelcome.TabIndex = 9;
            labelWelcome.Text = "Welcome Back, Admin!";
            // 
            // labelSignOut
            // 
            labelSignOut.AutoSize = true;
            labelSignOut.ForeColor = Color.OliveDrab;
            labelSignOut.Location = new Point(639, 82);
            labelSignOut.Name = "labelSignOut";
            labelSignOut.Size = new Size(115, 17);
            labelSignOut.TabIndex = 10;
            labelSignOut.Text = "Not you? Sign Out";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(453, 146);
            label6.Name = "label6";
            label6.Size = new Size(159, 25);
            label6.TabIndex = 12;
            label6.Text = "Choose a Branch";
            // 
            // buttonExit
            // 
            buttonExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonExit.Location = new Point(40, 423);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(714, 45);
            buttonExit.TabIndex = 20;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = true;
            // 
            // buttonCottonGin
            // 
            buttonCottonGin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonCottonGin.Location = new Point(453, 174);
            buttonCottonGin.Name = "buttonCottonGin";
            buttonCottonGin.Size = new Size(300, 34);
            buttonCottonGin.TabIndex = 14;
            buttonCottonGin.Text = "Cotton Gin";
            buttonCottonGin.UseVisualStyleBackColor = true;
            buttonCottonGin.Click += ButtonCottonGin_Click;
            // 
            // buttonHeritagePark
            // 
            buttonHeritagePark.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonHeritagePark.Location = new Point(453, 214);
            buttonHeritagePark.Name = "buttonHeritagePark";
            buttonHeritagePark.Size = new Size(300, 34);
            buttonHeritagePark.TabIndex = 15;
            buttonHeritagePark.Text = "Heritage Park";
            buttonHeritagePark.UseVisualStyleBackColor = true;
            buttonHeritagePark.Click += buttonHeritagePark_Click;
            // 
            // buttonRiversTrail
            // 
            buttonRiversTrail.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonRiversTrail.Location = new Point(453, 254);
            buttonRiversTrail.Name = "buttonRiversTrail";
            buttonRiversTrail.Size = new Size(300, 34);
            buttonRiversTrail.TabIndex = 16;
            buttonRiversTrail.Text = "Rivers Trail";
            buttonRiversTrail.UseVisualStyleBackColor = true;
            buttonRiversTrail.Click += buttonRiversTrail_Click;
            // 
            // buttonSwetLake
            // 
            buttonSwetLake.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSwetLake.Location = new Point(453, 294);
            buttonSwetLake.Name = "buttonSwetLake";
            buttonSwetLake.Size = new Size(300, 34);
            buttonSwetLake.TabIndex = 17;
            buttonSwetLake.Text = "Sweet Lake";
            buttonSwetLake.UseVisualStyleBackColor = true;
            // 
            // buttonCaptialHill
            // 
            buttonCaptialHill.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonCaptialHill.Location = new Point(453, 334);
            buttonCaptialHill.Name = "buttonCaptialHill";
            buttonCaptialHill.Size = new Size(300, 34);
            buttonCaptialHill.TabIndex = 18;
            buttonCaptialHill.Text = "Capital Hill";
            buttonCaptialHill.UseVisualStyleBackColor = true;
            buttonCaptialHill.Click += buttonCaptialHill_Click;
            // 
            // buttonCootersPond
            // 
            buttonCootersPond.Enabled = false;
            buttonCootersPond.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonCootersPond.Location = new Point(453, 374);
            buttonCootersPond.Name = "buttonCootersPond";
            buttonCootersPond.Size = new Size(300, 34);
            buttonCootersPond.TabIndex = 19;
            buttonCootersPond.Text = "Cooters Pond";
            buttonCootersPond.UseVisualStyleBackColor = true;
            buttonCootersPond.Click += button1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.ErrorImage = null;
            pictureBox2.Image = Properties.Resources.annika1707_cookies_5809181;
            pictureBox2.InitialImage = (Image)resources.GetObject("pictureBox2.InitialImage");
            pictureBox2.Location = new Point(39, 146);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(396, 262);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 21;
            pictureBox2.TabStop = false;
            // 
            // AdminConsoleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AntiqueWhite;
            ClientSize = new Size(800, 510);
            Controls.Add(pictureBox2);
            Controls.Add(buttonCootersPond);
            Controls.Add(buttonCaptialHill);
            Controls.Add(buttonSwetLake);
            Controls.Add(buttonRiversTrail);
            Controls.Add(buttonHeritagePark);
            Controls.Add(buttonCottonGin);
            Controls.Add(buttonExit);
            Controls.Add(label6);
            Controls.Add(labelSignOut);
            Controls.Add(labelWelcome);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(128, 64, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminConsoleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fountain City Bakery - Admin Console";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void ButtonCottonGin_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Label label3;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;
        private Label labelWelcome;
        private Label labelSignOut;
        private Label label6;
        private Button buttonExit;
        private Button buttonCottonGin;
        private Button buttonHeritagePark;
        private Button buttonRiversTrail;
        private Button buttonSwetLake;
        private Button buttonCaptialHill;
        private Button buttonCootersPond;
        private PictureBox pictureBox2;
    }
}