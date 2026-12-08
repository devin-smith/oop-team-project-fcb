namespace FountainCityBakery.Branches.RiversTrail
{
    partial class OrderSummaryForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            OrderSumDataGrid = new DataGridView();
            Item = new DataGridViewTextBoxColumn();
            Amount = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            OrderDate = new DataGridViewTextBoxColumn();
            PickupDate = new DataGridViewTextBoxColumn();
            Allergens = new DataGridViewTextBoxColumn();
            SpecialRequest = new DataGridViewTextBoxColumn();
            buttonPlaceOrder = new Button();
            ((System.ComponentModel.ISupportInitialize)OrderSumDataGrid).BeginInit();
            SuspendLayout();
            // 
            // OrderSumDataGrid
            // 
            OrderSumDataGrid.BackgroundColor = Color.Peru;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Olive;
            dataGridViewCellStyle1.Font = new Font("Lucida Fax", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            OrderSumDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            OrderSumDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            OrderSumDataGrid.Columns.AddRange(new DataGridViewColumn[] { Item, Amount, Price, OrderDate, PickupDate, Allergens, SpecialRequest });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Cornsilk;
            dataGridViewCellStyle2.Font = new Font("Lucida Fax", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            OrderSumDataGrid.DefaultCellStyle = dataGridViewCellStyle2;
            OrderSumDataGrid.GridColor = Color.OliveDrab;
            OrderSumDataGrid.Location = new Point(13, 44);
            OrderSumDataGrid.Margin = new Padding(4, 3, 4, 3);
            OrderSumDataGrid.Name = "OrderSumDataGrid";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.Khaki;
            dataGridViewCellStyle3.Font = new Font("Lucida Fax", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            OrderSumDataGrid.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            OrderSumDataGrid.RowHeadersWidth = 51;
            OrderSumDataGrid.Size = new Size(907, 346);
            OrderSumDataGrid.TabIndex = 0;
            OrderSumDataGrid.CellContentClick += OrderSumDataGrid_CellContentClick;
            // 
            // Item
            // 
            Item.HeaderText = "Food Item";
            Item.MinimumWidth = 6;
            Item.Name = "Item";
            Item.ReadOnly = true;
            Item.Width = 125;
            // 
            // Amount
            // 
            Amount.HeaderText = "Food Amount";
            Amount.MinimumWidth = 6;
            Amount.Name = "Amount";
            Amount.ReadOnly = true;
            Amount.Width = 125;
            // 
            // Price
            // 
            Price.HeaderText = "Total Price";
            Price.MinimumWidth = 6;
            Price.Name = "Price";
            Price.ReadOnly = true;
            Price.Width = 125;
            // 
            // OrderDate
            // 
            OrderDate.HeaderText = "OrderDate";
            OrderDate.MinimumWidth = 6;
            OrderDate.Name = "OrderDate";
            OrderDate.Width = 125;
            // 
            // PickupDate
            // 
            PickupDate.HeaderText = "Pickup Date";
            PickupDate.MinimumWidth = 6;
            PickupDate.Name = "PickupDate";
            PickupDate.Width = 125;
            // 
            // Allergens
            // 
            Allergens.HeaderText = "Allergens";
            Allergens.MinimumWidth = 6;
            Allergens.Name = "Allergens";
            Allergens.Width = 125;
            // 
            // SpecialRequest
            // 
            SpecialRequest.HeaderText = "Special Requests";
            SpecialRequest.MinimumWidth = 6;
            SpecialRequest.Name = "SpecialRequest";
            SpecialRequest.Width = 125;
            // 
            // buttonPlaceOrder
            // 
            buttonPlaceOrder.AllowDrop = true;
            buttonPlaceOrder.BackColor = Color.Wheat;
            buttonPlaceOrder.Font = new Font("Lucida Fax", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            buttonPlaceOrder.Location = new Point(13, 423);
            buttonPlaceOrder.Margin = new Padding(4, 3, 4, 3);
            buttonPlaceOrder.Name = "buttonPlaceOrder";
            buttonPlaceOrder.Size = new Size(178, 39);
            buttonPlaceOrder.TabIndex = 1;
            buttonPlaceOrder.Text = "Confirm Order";
            buttonPlaceOrder.UseVisualStyleBackColor = false;
            buttonPlaceOrder.Click += buttonPlaceOrder_Click;
            // 
            // OrderSummaryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Wheat;
            ClientSize = new Size(933, 519);
            Controls.Add(buttonPlaceOrder);
            Controls.Add(OrderSumDataGrid);
            ForeColor = SystemColors.ControlText;
            Margin = new Padding(4, 3, 4, 3);
            Name = "OrderSummaryForm";
            Text = "OrderSummaryForm";
            Load += OrderSummaryForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)OrderSumDataGrid).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView OrderSumDataGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn Item;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn OrderDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn PickupDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Allergens;
        private System.Windows.Forms.DataGridViewTextBoxColumn SpecialRequest;
        private System.Windows.Forms.Button buttonPlaceOrder;
    }
}