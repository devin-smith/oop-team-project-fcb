namespace FountainCityBakery.Branches.SweetLake.Forms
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            Btnviewdetails = new Button();
            BtnLogout = new Button();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            dgvOrderItems = new DataGridView();
            Order = new DataGridViewTextBoxColumn();
            Customer = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(107, 79, 58);
            label1.Location = new Point(136, 73);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(224, 24);
            label1.TabIndex = 0;
            label1.Text = "   Administrator Console   ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(107, 79, 58);
            label2.Location = new Point(89, 156);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(48, 16);
            label2.TabIndex = 1;
            label2.Text = "Orders";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(107, 79, 58);
            label3.Location = new Point(66, 404);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(135, 16);
            label3.TabIndex = 2;
            label3.Text = "Customer  Information";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(107, 79, 58);
            label4.Location = new Point(66, 473);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(117, 16);
            label4.TabIndex = 3;
            label4.Text = "Allergy Information";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(143, 188, 143);
            button1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(107, 79, 58);
            button1.Location = new Point(70, 426);
            button1.Margin = new Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new Size(133, 44);
            button1.TabIndex = 4;
            button1.Text = "View Customer";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Btnviewdetails
            // 
            Btnviewdetails.BackColor = Color.FromArgb(143, 188, 143);
            Btnviewdetails.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btnviewdetails.ForeColor = Color.FromArgb(107, 79, 58);
            Btnviewdetails.Location = new Point(70, 495);
            Btnviewdetails.Margin = new Padding(4, 3, 4, 3);
            Btnviewdetails.Name = "Btnviewdetails";
            Btnviewdetails.Size = new Size(133, 46);
            Btnviewdetails.TabIndex = 5;
            Btnviewdetails.Text = "View Allergy Details";
            Btnviewdetails.UseVisualStyleBackColor = false;
            // 
            // BtnLogout
            // 
            BtnLogout.BackColor = Color.FromArgb(143, 188, 143);
            BtnLogout.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnLogout.ForeColor = Color.FromArgb(107, 79, 58);
            BtnLogout.Location = new Point(70, 545);
            BtnLogout.Margin = new Padding(4, 3, 4, 3);
            BtnLogout.Name = "BtnLogout";
            BtnLogout.Size = new Size(133, 45);
            BtnLogout.TabIndex = 6;
            BtnLogout.Text = "Logout";
            BtnLogout.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(107, 79, 58);
            label5.Location = new Point(138, 202);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(34, 16);
            label5.TabIndex = 7;
            label5.Text = "New";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(107, 79, 58);
            label6.Location = new Point(201, 202);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(75, 16);
            label6.TabIndex = 8;
            label6.Text = "In Progress";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(107, 79, 58);
            label7.Location = new Point(307, 202);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(48, 16);
            label7.TabIndex = 9;
            label7.Text = "Ready";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(107, 79, 58);
            label8.Location = new Point(380, 202);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(73, 16);
            label8.TabIndex = 10;
            label8.Text = "Completed";
            // 
            // dgvOrderItems
            // 
            dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderItems.Columns.AddRange(new DataGridViewColumn[] { Order, Customer, Status });
            dgvOrderItems.Location = new Point(92, 257);
            dgvOrderItems.Margin = new Padding(4, 3, 4, 3);
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.Size = new Size(373, 72);
            dgvOrderItems.TabIndex = 23;
            // 
            // Order
            // 
            Order.HeaderText = "Order#";
            Order.Name = "Order";
            // 
            // Customer
            // 
            Customer.HeaderText = "Customer";
            Customer.Name = "Customer";
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.Name = "Status";
            // 
            // AdminConsoleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 231);
            ClientSize = new Size(551, 675);
            Controls.Add(dgvOrderItems);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(BtnLogout);
            Controls.Add(Btnviewdetails);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "AdminConsoleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminConsoleForm";
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button Btnviewdetails;
        private System.Windows.Forms.Button BtnLogout;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgvOrderItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn Order;
        private System.Windows.Forms.DataGridViewTextBoxColumn Customer;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
    }
}