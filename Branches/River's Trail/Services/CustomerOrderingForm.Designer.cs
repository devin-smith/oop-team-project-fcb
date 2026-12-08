namespace FountainCityBakery.Branches.RiversTrail
{
    partial class CustomerOrderingForm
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            textBoxSpecialRequests = new TextBox();
            label2 = new Label();
            textBoxAllergens = new TextBox();
            label3 = new Label();
            buttonCustomerOrderingFormConfirm = new Button();
            buttonCustomerOrderingFormExit = new Button();
            comboBoxOrders = new ComboBox();
            customerOrderingFormBindingSource = new BindingSource(components);
            textBoxAmount = new TextBox();
            dateTimePickerPickupDate = new DateTimePicker();
            dateTimePickerOrderDate = new DateTimePicker();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            listView1 = new ListView();
            label7 = new Label();
            label8 = new Label();
            listViewCart = new ListView();
            buttonAddToCart = new Button();
            ((System.ComponentModel.ISupportInitialize)customerOrderingFormBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.BackColor = Color.DarkKhaki;
            label1.Font = new Font("Lucida Fax", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(30, 7);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(247, 18);
            label1.TabIndex = 0;
            label1.Text = "Please enter product details.";
            // 
            // textBoxSpecialRequests
            // 
            textBoxSpecialRequests.BackColor = Color.PeachPuff;
            textBoxSpecialRequests.Location = new Point(18, 194);
            textBoxSpecialRequests.Margin = new Padding(4, 3, 4, 3);
            textBoxSpecialRequests.Multiline = true;
            textBoxSpecialRequests.Name = "textBoxSpecialRequests";
            textBoxSpecialRequests.Size = new Size(344, 63);
            textBoxSpecialRequests.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkKhaki;
            label2.Font = new Font("Lucida Fax", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 163);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(429, 18);
            label2.TabIndex = 2;
            label2.Text = "Please enter any special requests for your product";
            // 
            // textBoxAllergens
            // 
            textBoxAllergens.BackColor = Color.PeachPuff;
            textBoxAllergens.Location = new Point(14, 329);
            textBoxAllergens.Margin = new Padding(4, 3, 4, 3);
            textBoxAllergens.Multiline = true;
            textBoxAllergens.Name = "textBoxAllergens";
            textBoxAllergens.Size = new Size(347, 51);
            textBoxAllergens.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkKhaki;
            label3.Font = new Font("Lucida Fax", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(14, 295);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(373, 18);
            label3.TabIndex = 4;
            label3.Text = "Please enter any allergen that are relevant.";
            // 
            // buttonCustomerOrderingFormConfirm
            // 
            buttonCustomerOrderingFormConfirm.BackColor = Color.Tan;
            buttonCustomerOrderingFormConfirm.DialogResult = DialogResult.OK;
            buttonCustomerOrderingFormConfirm.Font = new Font("Lucida Fax", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCustomerOrderingFormConfirm.Location = new Point(18, 467);
            buttonCustomerOrderingFormConfirm.Margin = new Padding(4, 3, 4, 3);
            buttonCustomerOrderingFormConfirm.Name = "buttonCustomerOrderingFormConfirm";
            buttonCustomerOrderingFormConfirm.Size = new Size(113, 35);
            buttonCustomerOrderingFormConfirm.TabIndex = 6;
            buttonCustomerOrderingFormConfirm.Text = "Confirm";
            buttonCustomerOrderingFormConfirm.UseVisualStyleBackColor = false;
            buttonCustomerOrderingFormConfirm.Click += buttonCustomerOrderingFormConfirm_Click;
            // 
            // buttonCustomerOrderingFormExit
            // 
            buttonCustomerOrderingFormExit.BackColor = Color.Tan;
            buttonCustomerOrderingFormExit.DialogResult = DialogResult.Cancel;
            buttonCustomerOrderingFormExit.Font = new Font("Lucida Fax", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCustomerOrderingFormExit.Location = new Point(138, 467);
            buttonCustomerOrderingFormExit.Margin = new Padding(4, 3, 4, 3);
            buttonCustomerOrderingFormExit.Name = "buttonCustomerOrderingFormExit";
            buttonCustomerOrderingFormExit.Size = new Size(88, 35);
            buttonCustomerOrderingFormExit.TabIndex = 7;
            buttonCustomerOrderingFormExit.Text = "Exit";
            buttonCustomerOrderingFormExit.UseMnemonic = false;
            buttonCustomerOrderingFormExit.UseVisualStyleBackColor = false;
            buttonCustomerOrderingFormExit.Click += buttonCustomerOrderingFormExit_Click;
            // 
            // comboBoxOrders
            // 
            comboBoxOrders.BackColor = Color.AntiqueWhite;
            comboBoxOrders.FormattingEnabled = true;
            comboBoxOrders.Items.AddRange(new object[] { "Cookie", "Cake", "Pie" });
            comboBoxOrders.Location = new Point(772, 108);
            comboBoxOrders.Margin = new Padding(4, 3, 4, 3);
            comboBoxOrders.Name = "comboBoxOrders";
            comboBoxOrders.Size = new Size(140, 23);
            comboBoxOrders.TabIndex = 8;
            comboBoxOrders.SelectedIndexChanged += comboBoxOrders_SelectedIndexChanged;
            comboBoxOrders.Click += comboBoxOrders_addItems;
            // 
            // customerOrderingFormBindingSource
            // 
            customerOrderingFormBindingSource.CurrentChanged += customerOrderingFormBindingSource_CurrentChanged;
            // 
            // textBoxAmount
            // 
            textBoxAmount.BackColor = Color.BurlyWood;
            textBoxAmount.Location = new Point(772, 62);
            textBoxAmount.Margin = new Padding(4, 3, 4, 3);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(140, 23);
            textBoxAmount.TabIndex = 9;
            textBoxAmount.TextChanged += textBoxPrice_TextChanged;
            // 
            // dateTimePickerPickupDate
            // 
            dateTimePickerPickupDate.Location = new Point(186, 117);
            dateTimePickerPickupDate.Margin = new Padding(4, 3, 4, 3);
            dateTimePickerPickupDate.Name = "dateTimePickerPickupDate";
            dateTimePickerPickupDate.Size = new Size(233, 23);
            dateTimePickerPickupDate.TabIndex = 10;
            // 
            // dateTimePickerOrderDate
            // 
            dateTimePickerOrderDate.Location = new Point(186, 66);
            dateTimePickerOrderDate.Margin = new Padding(4, 3, 4, 3);
            dateTimePickerOrderDate.Name = "dateTimePickerOrderDate";
            dateTimePickerOrderDate.Size = new Size(233, 23);
            dateTimePickerOrderDate.TabIndex = 11;
            dateTimePickerOrderDate.ValueChanged += dateTimePickerOrderDate_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Moccasin;
            label4.Font = new Font("Lucida Fax", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(479, 68);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(224, 15);
            label4.TabIndex = 12;
            label4.Text = "How many Items would you like";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Moccasin;
            label5.Location = new Point(30, 117);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 13;
            label5.Text = "Pickup Date";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Moccasin;
            label6.Location = new Point(30, 74);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(64, 15);
            label6.TabIndex = 14;
            label6.Text = "Order Date";
            // 
            // listView1
            // 
            listView1.BackColor = Color.PeachPuff;
            listView1.Font = new Font("Lucida Fax", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            listView1.Location = new Point(1018, 39);
            listView1.Margin = new Padding(4, 3, 4, 3);
            listView1.Name = "listView1";
            listView1.Size = new Size(367, 536);
            listView1.TabIndex = 15;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Moccasin;
            label7.Font = new Font("Lucida Fax", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(479, 115);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(241, 15);
            label7.TabIndex = 16;
            label7.Text = "Pick an Item avalible on the menu.";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Moccasin;
            label8.Font = new Font("Lucida Fax", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(1027, 10);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(308, 15);
            label8.TabIndex = 17;
            label8.Text = "Items avalible according to your order date.";
            // 
            // listViewCart
            // 
            listViewCart.BackColor = Color.PeachPuff;
            listViewCart.Font = new Font("Lucida Fax", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            listViewCart.ForeColor = SystemColors.WindowText;
            listViewCart.Location = new Point(592, 163);
            listViewCart.Margin = new Padding(4, 3, 4, 3);
            listViewCart.Name = "listViewCart";
            listViewCart.Size = new Size(340, 412);
            listViewCart.TabIndex = 18;
            listViewCart.UseCompatibleStateImageBehavior = false;
            listViewCart.View = View.List;
            // 
            // buttonAddToCart
            // 
            buttonAddToCart.BackColor = Color.Tan;
            buttonAddToCart.Font = new Font("Lucida Fax", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAddToCart.Location = new Point(232, 467);
            buttonAddToCart.Margin = new Padding(4, 3, 4, 3);
            buttonAddToCart.Name = "buttonAddToCart";
            buttonAddToCart.Size = new Size(141, 35);
            buttonAddToCart.TabIndex = 19;
            buttonAddToCart.Text = "Add To Cart";
            buttonAddToCart.UseVisualStyleBackColor = false;
            buttonAddToCart.Click += buttonAddToCart_Click;
            // 
            // CustomerOrderingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Wheat;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1514, 740);
            Controls.Add(buttonAddToCart);
            Controls.Add(listViewCart);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(listView1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(dateTimePickerOrderDate);
            Controls.Add(dateTimePickerPickupDate);
            Controls.Add(textBoxAmount);
            Controls.Add(comboBoxOrders);
            Controls.Add(buttonCustomerOrderingFormExit);
            Controls.Add(buttonCustomerOrderingFormConfirm);
            Controls.Add(textBoxAllergens);
            Controls.Add(label3);
            Controls.Add(textBoxSpecialRequests);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "CustomerOrderingForm";
            Text = "CustomerOrderingForm";
            ((System.ComponentModel.ISupportInitialize)customerOrderingFormBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxSpecialRequests;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxAllergens;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonCustomerOrderingFormConfirm;
        private System.Windows.Forms.Button buttonCustomerOrderingFormExit;
        private System.Windows.Forms.ComboBox comboBoxOrders;
        private System.Windows.Forms.BindingSource customerOrderingFormBindingSource;
        private System.Windows.Forms.TextBox textBoxAmount;
        private System.Windows.Forms.DateTimePicker dateTimePickerPickupDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerOrderDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ListView listViewCart;
        private System.Windows.Forms.Button buttonAddToCart;
    }
}