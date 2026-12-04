namespace SweetLakeBakeryChalchi
{
    partial class WelcomeForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.PlaceOrderbtn = new System.Windows.Forms.Button();
            this.btnCustomerAccount = new System.Windows.Forms.Button();
            this.btnAdministrator = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.label1.Location = new System.Drawing.Point(79, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(289, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sweet Lake Bakery";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.label2.Location = new System.Drawing.Point(41, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(363, 37);
            this.label2.TabIndex = 1;
            this.label2.Text = "Freshly baked with care.";
            // 
            // PlaceOrderbtn
            // 
            this.PlaceOrderbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(143)))), ((int)(((byte)(188)))), ((int)(((byte)(143)))));
            this.PlaceOrderbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.PlaceOrderbtn.Location = new System.Drawing.Point(114, 103);
            this.PlaceOrderbtn.Name = "PlaceOrderbtn";
            this.PlaceOrderbtn.Size = new System.Drawing.Size(202, 38);
            this.PlaceOrderbtn.TabIndex = 2;
            this.PlaceOrderbtn.Text = "[   Place an Order   ]";
            this.PlaceOrderbtn.UseVisualStyleBackColor = false;
            this.PlaceOrderbtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnCustomerAccount
            // 
            this.btnCustomerAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(143)))), ((int)(((byte)(188)))), ((int)(((byte)(143)))));
            this.btnCustomerAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btnCustomerAccount.Location = new System.Drawing.Point(114, 147);
            this.btnCustomerAccount.Name = "btnCustomerAccount";
            this.btnCustomerAccount.Size = new System.Drawing.Size(202, 37);
            this.btnCustomerAccount.TabIndex = 3;
            this.btnCustomerAccount.Text = "[   Customer Account   ]";
            this.btnCustomerAccount.UseVisualStyleBackColor = false;
            this.btnCustomerAccount.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnAdministrator
            // 
            this.btnAdministrator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(143)))), ((int)(((byte)(188)))), ((int)(((byte)(143)))));
            this.btnAdministrator.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btnAdministrator.Location = new System.Drawing.Point(114, 190);
            this.btnAdministrator.Name = "btnAdministrator";
            this.btnAdministrator.Size = new System.Drawing.Size(202, 33);
            this.btnAdministrator.TabIndex = 4;
            this.btnAdministrator.Text = "[   Administrator   ]";
            this.btnAdministrator.UseVisualStyleBackColor = false;
            this.btnAdministrator.Click += new System.EventHandler(this.btnAdministrator_Click);
            // 
            // WelcomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(1F, 2F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(231)))));
            this.ClientSize = new System.Drawing.Size(442, 300);
            this.Controls.Add(this.btnAdministrator);
            this.Controls.Add(this.btnCustomerAccount);
            this.Controls.Add(this.PlaceOrderbtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 1F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(79)))), ((int)(((byte)(58)))));
            this.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.Name = "WelcomeForm";
            this.Text = "WelcomeForm";
            this.Load += new System.EventHandler(this.WelcomeForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button PlaceOrderbtn;
        private System.Windows.Forms.Button btnCustomerAccount;
        private System.Windows.Forms.Button btnAdministrator;
    }
}

