namespace FountainCityBakery.Branches.RiversTrail
{
    partial class Form1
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
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Olive;
            label1.Location = new Point(17, 9);
            label1.Margin = new Padding(8, 0, 8, 0);
            label1.Name = "label1";
            label1.Size = new Size(458, 27);
            label1.TabIndex = 0;
            label1.Text = "Welcome to the Olive Branch Bakery";
            // 
            // button1
            // 
            button1.BackColor = Color.Olive;
            button1.Location = new Point(12, 103);
            button1.Name = "button1";
            button1.Size = new Size(213, 45);
            button1.TabIndex = 1;
            button1.Text = "Customer Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.AutoSize = true;
            button2.BackColor = Color.Olive;
            button2.Location = new Point(12, 154);
            button2.Name = "button2";
            button2.Size = new Size(326, 45);
            button2.TabIndex = 2;
            button2.Text = "Customer Ordering Form";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Olive;
            button3.Location = new Point(12, 205);
            button3.Name = "button3";
            button3.Size = new Size(213, 45);
            button3.TabIndex = 3;
            button3.Text = "Admin Login";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(16F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Wheat;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(488, 369);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Font = new Font("Lucida Calligraphy", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(8, 6, 8, 6);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}

