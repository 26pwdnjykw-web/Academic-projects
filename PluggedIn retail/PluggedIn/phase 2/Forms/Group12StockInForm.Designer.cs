namespace phase_2
{
    partial class Group12StockInForm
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
            this.lBlTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.GrpStockReceiving = new System.Windows.Forms.GroupBox();
            this.BtnClear = new System.Windows.Forms.Button();
            this.BtnReceiveStock = new System.Windows.Forms.Button();
            this.TxtReceivedBy = new System.Windows.Forms.TextBox();
            this.dtpDateReceived = new System.Windows.Forms.DateTimePicker();
            this.TxtQuantityReceived = new System.Windows.Forms.TextBox();
            this.txtCurrentStock = new System.Windows.Forms.TextBox();
            this.CmbProduct = new System.Windows.Forms.ComboBox();
            this.lblReceived = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblProduct = new System.Windows.Forms.Label();
            this.DgvStockHistory = new System.Windows.Forms.DataGridView();
            this.ColReceiptID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColReceivedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.GrpStockReceiving.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvStockHistory)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lBlTitle
            // 
            this.lBlTitle.AutoSize = true;
            this.lBlTitle.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.lBlTitle.Location = new System.Drawing.Point(12, 9);
            this.lBlTitle.Name = "lBlTitle";
            this.lBlTitle.Size = new System.Drawing.Size(163, 23);
            this.lBlTitle.TabIndex = 0;
            this.lBlTitle.Text = "STOCK RECEIVING";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(13, 32);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(202, 17);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Receive and Record New Stock";
            // 
            // GrpStockReceiving
            // 
            this.GrpStockReceiving.Controls.Add(this.BtnClear);
            this.GrpStockReceiving.Controls.Add(this.BtnReceiveStock);
            this.GrpStockReceiving.Controls.Add(this.TxtReceivedBy);
            this.GrpStockReceiving.Controls.Add(this.dtpDateReceived);
            this.GrpStockReceiving.Controls.Add(this.TxtQuantityReceived);
            this.GrpStockReceiving.Controls.Add(this.txtCurrentStock);
            this.GrpStockReceiving.Controls.Add(this.CmbProduct);
            this.GrpStockReceiving.Controls.Add(this.lblReceived);
            this.GrpStockReceiving.Controls.Add(this.lblDate);
            this.GrpStockReceiving.Controls.Add(this.lblQuantity);
            this.GrpStockReceiving.Controls.Add(this.lblStock);
            this.GrpStockReceiving.Controls.Add(this.lblProduct);
            this.GrpStockReceiving.Location = new System.Drawing.Point(3, 69);
            this.GrpStockReceiving.Name = "GrpStockReceiving";
            this.GrpStockReceiving.Size = new System.Drawing.Size(408, 241);
            this.GrpStockReceiving.TabIndex = 2;
            this.GrpStockReceiving.TabStop = false;
            this.GrpStockReceiving.Text = "Stock Details";
            // 
            // BtnClear
            // 
            this.BtnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnClear.FlatAppearance.BorderSize = 0;
            this.BtnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClear.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold);
            this.BtnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(44)))), ((int)(((byte)(79)))));
            this.BtnClear.Location = new System.Drawing.Point(229, 178);
            this.BtnClear.Name = "BtnClear";
            this.BtnClear.Size = new System.Drawing.Size(75, 42);
            this.BtnClear.TabIndex = 10;
            this.BtnClear.Text = "Clear";
            this.BtnClear.UseVisualStyleBackColor = true;
            this.BtnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // BtnReceiveStock
            // 
            this.BtnReceiveStock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnReceiveStock.FlatAppearance.BorderSize = 0;
            this.BtnReceiveStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnReceiveStock.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold);
            this.BtnReceiveStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(44)))), ((int)(((byte)(79)))));
            this.BtnReceiveStock.Location = new System.Drawing.Point(103, 178);
            this.BtnReceiveStock.Name = "BtnReceiveStock";
            this.BtnReceiveStock.Size = new System.Drawing.Size(120, 42);
            this.BtnReceiveStock.TabIndex = 9;
            this.BtnReceiveStock.Text = "Receive Stock";
            this.BtnReceiveStock.UseVisualStyleBackColor = true;
            this.BtnReceiveStock.Click += new System.EventHandler(this.BtnReceiveStock_Click);
            // 
            // TxtReceivedBy
            // 
            this.TxtReceivedBy.BackColor = System.Drawing.Color.White;
            this.TxtReceivedBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtReceivedBy.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.TxtReceivedBy.Location = new System.Drawing.Point(189, 137);
            this.TxtReceivedBy.Name = "TxtReceivedBy";
            this.TxtReceivedBy.Size = new System.Drawing.Size(200, 25);
            this.TxtReceivedBy.TabIndex = 7;
            this.TxtReceivedBy.TextChanged += new System.EventHandler(this.TxtReceivedBy_TextChanged);
            // 
            // dtpDateReceived
            // 
            this.dtpDateReceived.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.dtpDateReceived.Location = new System.Drawing.Point(189, 110);
            this.dtpDateReceived.Name = "dtpDateReceived";
            this.dtpDateReceived.Size = new System.Drawing.Size(200, 25);
            this.dtpDateReceived.TabIndex = 3;
            // 
            // TxtQuantityReceived
            // 
            this.TxtQuantityReceived.BackColor = System.Drawing.Color.White;
            this.TxtQuantityReceived.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtQuantityReceived.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.TxtQuantityReceived.Location = new System.Drawing.Point(189, 81);
            this.TxtQuantityReceived.Name = "TxtQuantityReceived";
            this.TxtQuantityReceived.Size = new System.Drawing.Size(200, 25);
            this.TxtQuantityReceived.TabIndex = 6;
            this.TxtQuantityReceived.TextChanged += new System.EventHandler(this.TxtQuantityReceived_TextChanged);
            // 
            // txtCurrentStock
            // 
            this.txtCurrentStock.BackColor = System.Drawing.Color.White;
            this.txtCurrentStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCurrentStock.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.txtCurrentStock.Location = new System.Drawing.Point(189, 51);
            this.txtCurrentStock.Name = "txtCurrentStock";
            this.txtCurrentStock.ReadOnly = true;
            this.txtCurrentStock.Size = new System.Drawing.Size(200, 25);
            this.txtCurrentStock.TabIndex = 5;
            // 
            // CmbProduct
            // 
            this.CmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbProduct.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.CmbProduct.FormattingEnabled = true;
            this.CmbProduct.Location = new System.Drawing.Point(189, 17);
            this.CmbProduct.Name = "CmbProduct";
            this.CmbProduct.Size = new System.Drawing.Size(200, 25);
            this.CmbProduct.TabIndex = 3;
            this.CmbProduct.SelectedIndexChanged += new System.EventHandler(this.CmbProduct_SelectedIndexChanged);
            // 
            // lblReceived
            // 
            this.lblReceived.AutoSize = true;
            this.lblReceived.Location = new System.Drawing.Point(6, 137);
            this.lblReceived.Name = "lblReceived";
            this.lblReceived.Size = new System.Drawing.Size(88, 17);
            this.lblReceived.TabIndex = 4;
            this.lblReceived.Text = "Received By:";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(6, 107);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(101, 17);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Date Received:";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(6, 74);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(126, 17);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Quantity Received:";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(6, 47);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(98, 17);
            this.lblStock.TabIndex = 1;
            this.lblStock.Text = "Current Stock:";
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(3, 19);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(62, 17);
            this.lblProduct.TabIndex = 0;
            this.lblProduct.Text = "Product:";
            // 
            // DgvStockHistory
            // 
            this.DgvStockHistory.AllowUserToAddRows = false;
            this.DgvStockHistory.AllowUserToDeleteRows = false;
            this.DgvStockHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvStockHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvStockHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColReceiptID,
            this.ColProduct,
            this.ColQuantity,
            this.ColDate,
            this.ColReceivedBy});
            this.DgvStockHistory.Location = new System.Drawing.Point(417, 78);
            this.DgvStockHistory.MultiSelect = false;
            this.DgvStockHistory.Name = "DgvStockHistory";
            this.DgvStockHistory.ReadOnly = true;
            this.DgvStockHistory.RowHeadersWidth = 51;
            this.DgvStockHistory.RowTemplate.Height = 24;
            this.DgvStockHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvStockHistory.Size = new System.Drawing.Size(782, 232);
            this.DgvStockHistory.TabIndex = 3;
            this.DgvStockHistory.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvStockHistory_CellContentClick);
            // 
            // ColReceiptID
            // 
            this.ColReceiptID.HeaderText = "Receipt ID";
            this.ColReceiptID.MinimumWidth = 6;
            this.ColReceiptID.Name = "ColReceiptID";
            this.ColReceiptID.ReadOnly = true;
            // 
            // ColProduct
            // 
            this.ColProduct.HeaderText = "Product";
            this.ColProduct.MinimumWidth = 6;
            this.ColProduct.Name = "ColProduct";
            this.ColProduct.ReadOnly = true;
            // 
            // ColQuantity
            // 
            this.ColQuantity.HeaderText = "Quantity Received";
            this.ColQuantity.MinimumWidth = 6;
            this.ColQuantity.Name = "ColQuantity";
            this.ColQuantity.ReadOnly = true;
            // 
            // ColDate
            // 
            this.ColDate.HeaderText = "Date Received";
            this.ColDate.MinimumWidth = 6;
            this.ColDate.Name = "ColDate";
            this.ColDate.ReadOnly = true;
            // 
            // ColReceivedBy
            // 
            this.ColReceivedBy.HeaderText = "Received By";
            this.ColReceivedBy.MinimumWidth = 6;
            this.ColReceivedBy.Name = "ColReceivedBy";
            this.ColReceivedBy.ReadOnly = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.DgvStockHistory);
            this.panel1.Controls.Add(this.lblDescription);
            this.panel1.Controls.Add(this.GrpStockReceiving);
            this.panel1.Controls.Add(this.lBlTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1202, 325);
            this.panel1.TabIndex = 4;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // Group12StockInForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1202, 617);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI Black", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Group12StockInForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Plugged In - Stock Receiving";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.GrpStockReceiving.ResumeLayout(false);
            this.GrpStockReceiving.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvStockHistory)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lBlTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.GroupBox GrpStockReceiving;
        private System.Windows.Forms.ComboBox CmbProduct;
        private System.Windows.Forms.Label lblReceived;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.TextBox TxtReceivedBy;
        private System.Windows.Forms.DateTimePicker dtpDateReceived;
        private System.Windows.Forms.TextBox TxtQuantityReceived;
        private System.Windows.Forms.TextBox txtCurrentStock;
        private System.Windows.Forms.Button BtnClear;
        private System.Windows.Forms.Button BtnReceiveStock;
        private System.Windows.Forms.DataGridView DgvStockHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColReceiptID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColReceivedBy;
        private System.Windows.Forms.Panel panel1;
    }
}