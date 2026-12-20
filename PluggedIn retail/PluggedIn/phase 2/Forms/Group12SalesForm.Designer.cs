namespace phase_2
{
    partial class Group12SalesForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.grpProduct = new System.Windows.Forms.GroupBox();
            this.BtnAddToCart = new System.Windows.Forms.Button();
            this.TxtQuantity = new System.Windows.Forms.TextBox();
            this.TxtUnitPrice = new System.Windows.Forms.TextBox();
            this.TxtAvailableStock = new System.Windows.Forms.TextBox();
            this.CmbProduct = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblProduct = new System.Windows.Forms.Label();
            this.grpCart = new System.Windows.Forms.GroupBox();
            this.BtnClearCart = new System.Windows.Forms.Button();
            this.BtnRemoveItem = new System.Windows.Forms.Button();
            this.DgvCart = new System.Windows.Forms.DataGridView();
            this.ColProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColLineTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColAvailableStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpPayment = new System.Windows.Forms.GroupBox();
            this.BtnCompleteSale = new System.Windows.Forms.Button();
            this.CmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.TxtTotal = new System.Windows.Forms.TextBox();
            this.TxtDiscount = new System.Windows.Forms.TextBox();
            this.TxtVAT = new System.Windows.Forms.TextBox();
            this.TxtSubtotal = new System.Windows.Forms.TextBox();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblVAT = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.grpProduct.SuspendLayout();
            this.grpCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvCart)).BeginInit();
            this.grpPayment.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Black", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(207, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "SALES / POINT OF SALE";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDescription.ForeColor = System.Drawing.Color.Black;
            this.lblDescription.Location = new System.Drawing.Point(13, 32);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(152, 17);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Process customer sales";
            // 
            // grpProduct
            // 
            this.grpProduct.Controls.Add(this.BtnAddToCart);
            this.grpProduct.Controls.Add(this.TxtQuantity);
            this.grpProduct.Controls.Add(this.TxtUnitPrice);
            this.grpProduct.Controls.Add(this.TxtAvailableStock);
            this.grpProduct.Controls.Add(this.CmbProduct);
            this.grpProduct.Controls.Add(this.lblQuantity);
            this.grpProduct.Controls.Add(this.lblAvailable);
            this.grpProduct.Controls.Add(this.lblUnit);
            this.grpProduct.Controls.Add(this.lblProduct);
            this.grpProduct.Location = new System.Drawing.Point(3, 3);
            this.grpProduct.Name = "grpProduct";
            this.grpProduct.Size = new System.Drawing.Size(283, 266);
            this.grpProduct.TabIndex = 2;
            this.grpProduct.TabStop = false;
            this.grpProduct.Text = "Product Selection";
            // 
            // BtnAddToCart
            // 
            this.BtnAddToCart.BackColor = System.Drawing.Color.Transparent;
            this.BtnAddToCart.FlatAppearance.BorderSize = 0;
            this.BtnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAddToCart.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold);
            this.BtnAddToCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(44)))), ((int)(((byte)(79)))));
            this.BtnAddToCart.Location = new System.Drawing.Point(81, 204);
            this.BtnAddToCart.Name = "BtnAddToCart";
            this.BtnAddToCart.Size = new System.Drawing.Size(109, 42);
            this.BtnAddToCart.TabIndex = 3;
            this.BtnAddToCart.Text = "Add to Cart";
            this.BtnAddToCart.UseVisualStyleBackColor = false;
            this.BtnAddToCart.Click += new System.EventHandler(this.BtnAddToCart_Click);
            // 
            // TxtQuantity
            // 
            this.TxtQuantity.BackColor = System.Drawing.Color.White;
            this.TxtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtQuantity.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.TxtQuantity.Location = new System.Drawing.Point(130, 124);
            this.TxtQuantity.Name = "TxtQuantity";
            this.TxtQuantity.Size = new System.Drawing.Size(121, 25);
            this.TxtQuantity.TabIndex = 7;
            // 
            // TxtUnitPrice
            // 
            this.TxtUnitPrice.BackColor = System.Drawing.Color.White;
            this.TxtUnitPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtUnitPrice.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.TxtUnitPrice.Location = new System.Drawing.Point(130, 93);
            this.TxtUnitPrice.Name = "TxtUnitPrice";
            this.TxtUnitPrice.ReadOnly = true;
            this.TxtUnitPrice.Size = new System.Drawing.Size(121, 25);
            this.TxtUnitPrice.TabIndex = 6;
            // 
            // TxtAvailableStock
            // 
            this.TxtAvailableStock.BackColor = System.Drawing.Color.White;
            this.TxtAvailableStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtAvailableStock.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.TxtAvailableStock.Location = new System.Drawing.Point(130, 62);
            this.TxtAvailableStock.Name = "TxtAvailableStock";
            this.TxtAvailableStock.ReadOnly = true;
            this.TxtAvailableStock.Size = new System.Drawing.Size(121, 25);
            this.TxtAvailableStock.TabIndex = 5;
            // 
            // CmbProduct
            // 
            this.CmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbProduct.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.CmbProduct.FormattingEnabled = true;
            this.CmbProduct.Items.AddRange(new object[] {
            "Samsung Galaxy S26",
            "Apple iPhone 17",
            "JBL Flip 7",
            "Sony WH-1000XM6"});
            this.CmbProduct.Location = new System.Drawing.Point(130, 31);
            this.CmbProduct.Name = "CmbProduct";
            this.CmbProduct.Size = new System.Drawing.Size(121, 25);
            this.CmbProduct.TabIndex = 4;
            this.CmbProduct.SelectedIndexChanged += new System.EventHandler(this.CmbProduct_SelectedIndexChanged);
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(58, 130);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(66, 17);
            this.lblQuantity.TabIndex = 3;
            this.lblQuantity.Text = "Quantity:";
            // 
            // lblAvailable
            // 
            this.lblAvailable.AutoSize = true;
            this.lblAvailable.Location = new System.Drawing.Point(15, 64);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new System.Drawing.Size(109, 17);
            this.lblAvailable.TabIndex = 2;
            this.lblAvailable.Text = "Available Stock:";
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(49, 95);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(75, 17);
            this.lblUnit.TabIndex = 1;
            this.lblUnit.Text = "Unit Price:";
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(62, 34);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(62, 17);
            this.lblProduct.TabIndex = 0;
            this.lblProduct.Text = "Product:";
            // 
            // grpCart
            // 
            this.grpCart.Controls.Add(this.BtnClearCart);
            this.grpCart.Controls.Add(this.BtnRemoveItem);
            this.grpCart.Controls.Add(this.DgvCart);
            this.grpCart.Location = new System.Drawing.Point(3, 3);
            this.grpCart.Name = "grpCart";
            this.grpCart.Size = new System.Drawing.Size(585, 266);
            this.grpCart.TabIndex = 3;
            this.grpCart.TabStop = false;
            this.grpCart.Text = "Shopping Cart";
            // 
            // BtnClearCart
            // 
            this.BtnClearCart.BackColor = System.Drawing.Color.Transparent;
            this.BtnClearCart.FlatAppearance.BorderSize = 0;
            this.BtnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClearCart.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold);
            this.BtnClearCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(44)))), ((int)(((byte)(79)))));
            this.BtnClearCart.Location = new System.Drawing.Point(314, 204);
            this.BtnClearCart.Name = "BtnClearCart";
            this.BtnClearCart.Size = new System.Drawing.Size(95, 42);
            this.BtnClearCart.TabIndex = 2;
            this.BtnClearCart.Text = "Clear Cart";
            this.BtnClearCart.UseVisualStyleBackColor = false;
            this.BtnClearCart.Click += new System.EventHandler(this.BtnClearCart_Click);
            // 
            // BtnRemoveItem
            // 
            this.BtnRemoveItem.BackColor = System.Drawing.Color.Transparent;
            this.BtnRemoveItem.FlatAppearance.BorderSize = 0;
            this.BtnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRemoveItem.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold);
            this.BtnRemoveItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(44)))), ((int)(((byte)(79)))));
            this.BtnRemoveItem.Location = new System.Drawing.Point(183, 204);
            this.BtnRemoveItem.Name = "BtnRemoveItem";
            this.BtnRemoveItem.Size = new System.Drawing.Size(125, 42);
            this.BtnRemoveItem.TabIndex = 1;
            this.BtnRemoveItem.Text = "Remove Item";
            this.BtnRemoveItem.UseVisualStyleBackColor = false;
            this.BtnRemoveItem.Click += new System.EventHandler(this.BtnRemoveItem_Click);
            // 
            // DgvCart
            // 
            this.DgvCart.AllowUserToAddRows = false;
            this.DgvCart.AllowUserToDeleteRows = false;
            this.DgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvCart.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.DgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColProduct,
            this.ColUnitPrice,
            this.ColQuantity,
            this.ColLineTotal,
            this.ColAvailableStock});
            this.DgvCart.Location = new System.Drawing.Point(6, 31);
            this.DgvCart.MultiSelect = false;
            this.DgvCart.Name = "DgvCart";
            this.DgvCart.ReadOnly = true;
            this.DgvCart.RowHeadersWidth = 51;
            this.DgvCart.RowTemplate.Height = 24;
            this.DgvCart.Size = new System.Drawing.Size(573, 167);
            this.DgvCart.TabIndex = 0;
            // 
            // ColProduct
            // 
            this.ColProduct.HeaderText = "Product";
            this.ColProduct.MinimumWidth = 6;
            this.ColProduct.Name = "ColProduct";
            this.ColProduct.ReadOnly = true;
            // 
            // ColUnitPrice
            // 
            this.ColUnitPrice.HeaderText = "Unit Price";
            this.ColUnitPrice.MinimumWidth = 6;
            this.ColUnitPrice.Name = "ColUnitPrice";
            this.ColUnitPrice.ReadOnly = true;
            // 
            // ColQuantity
            // 
            this.ColQuantity.HeaderText = "Quantity";
            this.ColQuantity.MinimumWidth = 6;
            this.ColQuantity.Name = "ColQuantity";
            this.ColQuantity.ReadOnly = true;
            // 
            // ColLineTotal
            // 
            this.ColLineTotal.HeaderText = "Line Total";
            this.ColLineTotal.MinimumWidth = 6;
            this.ColLineTotal.Name = "ColLineTotal";
            this.ColLineTotal.ReadOnly = true;
            // 
            // ColAvailableStock
            // 
            this.ColAvailableStock.HeaderText = "Available Stock";
            this.ColAvailableStock.MinimumWidth = 6;
            this.ColAvailableStock.Name = "ColAvailableStock";
            this.ColAvailableStock.ReadOnly = true;
            // 
            // grpPayment
            // 
            this.grpPayment.Controls.Add(this.BtnCompleteSale);
            this.grpPayment.Controls.Add(this.CmbPaymentMethod);
            this.grpPayment.Controls.Add(this.TxtTotal);
            this.grpPayment.Controls.Add(this.TxtDiscount);
            this.grpPayment.Controls.Add(this.TxtVAT);
            this.grpPayment.Controls.Add(this.TxtSubtotal);
            this.grpPayment.Controls.Add(this.lblPaymentMethod);
            this.grpPayment.Controls.Add(this.lblTotal);
            this.grpPayment.Controls.Add(this.lblDiscount);
            this.grpPayment.Controls.Add(this.lblVAT);
            this.grpPayment.Controls.Add(this.lblSubtotal);
            this.grpPayment.Location = new System.Drawing.Point(3, 3);
            this.grpPayment.Name = "grpPayment";
            this.grpPayment.Size = new System.Drawing.Size(298, 266);
            this.grpPayment.TabIndex = 4;
            this.grpPayment.TabStop = false;
            this.grpPayment.Text = "Payment Details";
            // 
            // BtnCompleteSale
            // 
            this.BtnCompleteSale.BackColor = System.Drawing.Color.Transparent;
            this.BtnCompleteSale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCompleteSale.FlatAppearance.BorderSize = 0;
            this.BtnCompleteSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCompleteSale.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold);
            this.BtnCompleteSale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(44)))), ((int)(((byte)(79)))));
            this.BtnCompleteSale.Location = new System.Drawing.Point(89, 204);
            this.BtnCompleteSale.Name = "BtnCompleteSale";
            this.BtnCompleteSale.Size = new System.Drawing.Size(134, 42);
            this.BtnCompleteSale.TabIndex = 9;
            this.BtnCompleteSale.Text = "Complete Sale";
            this.BtnCompleteSale.UseVisualStyleBackColor = false;
            this.BtnCompleteSale.Click += new System.EventHandler(this.BtnCompleteSale_Click);
            // 
            // CmbPaymentMethod
            // 
            this.CmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.CmbPaymentMethod.ForeColor = System.Drawing.Color.Black;
            this.CmbPaymentMethod.FormattingEnabled = true;
            this.CmbPaymentMethod.Items.AddRange(new object[] {
            "Cash",
            "Card"});
            this.CmbPaymentMethod.Location = new System.Drawing.Point(136, 153);
            this.CmbPaymentMethod.Name = "CmbPaymentMethod";
            this.CmbPaymentMethod.Size = new System.Drawing.Size(121, 25);
            this.CmbPaymentMethod.TabIndex = 5;
            this.CmbPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.CmbPaymentMethod_SelectedIndexChanged);
            // 
            // TxtTotal
            // 
            this.TxtTotal.BackColor = System.Drawing.Color.White;
            this.TxtTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtTotal.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.TxtTotal.ForeColor = System.Drawing.Color.Black;
            this.TxtTotal.Location = new System.Drawing.Point(136, 122);
            this.TxtTotal.Name = "TxtTotal";
            this.TxtTotal.ReadOnly = true;
            this.TxtTotal.Size = new System.Drawing.Size(121, 25);
            this.TxtTotal.TabIndex = 8;
            // 
            // TxtDiscount
            // 
            this.TxtDiscount.BackColor = System.Drawing.Color.White;
            this.TxtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtDiscount.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.TxtDiscount.ForeColor = System.Drawing.Color.Black;
            this.TxtDiscount.Location = new System.Drawing.Point(136, 91);
            this.TxtDiscount.Name = "TxtDiscount";
            this.TxtDiscount.Size = new System.Drawing.Size(121, 25);
            this.TxtDiscount.TabIndex = 7;
            this.TxtDiscount.TextChanged += new System.EventHandler(this.TxtDiscount_TextChanged);
            // 
            // TxtVAT
            // 
            this.TxtVAT.BackColor = System.Drawing.Color.White;
            this.TxtVAT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtVAT.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.TxtVAT.ForeColor = System.Drawing.Color.Black;
            this.TxtVAT.Location = new System.Drawing.Point(136, 60);
            this.TxtVAT.Name = "TxtVAT";
            this.TxtVAT.ReadOnly = true;
            this.TxtVAT.Size = new System.Drawing.Size(121, 25);
            this.TxtVAT.TabIndex = 6;
            // 
            // TxtSubtotal
            // 
            this.TxtSubtotal.BackColor = System.Drawing.Color.White;
            this.TxtSubtotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtSubtotal.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold);
            this.TxtSubtotal.ForeColor = System.Drawing.Color.Black;
            this.TxtSubtotal.Location = new System.Drawing.Point(136, 31);
            this.TxtSubtotal.Name = "TxtSubtotal";
            this.TxtSubtotal.ReadOnly = true;
            this.TxtSubtotal.Size = new System.Drawing.Size(121, 25);
            this.TxtSubtotal.TabIndex = 5;
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Location = new System.Drawing.Point(10, 156);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(120, 17);
            this.lblPaymentMethod.TabIndex = 4;
            this.lblPaymentMethod.Text = "Payment Method:";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(86, 124);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(44, 17);
            this.lblTotal.TabIndex = 3;
            this.lblTotal.Text = "Total:";
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Location = new System.Drawing.Point(63, 93);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(67, 17);
            this.lblDiscount.TabIndex = 2;
            this.lblDiscount.Text = "Discount:";
            // 
            // lblVAT
            // 
            this.lblVAT.AutoSize = true;
            this.lblVAT.Location = new System.Drawing.Point(91, 62);
            this.lblVAT.Name = "lblVAT";
            this.lblVAT.Size = new System.Drawing.Size(39, 17);
            this.lblVAT.TabIndex = 1;
            this.lblVAT.Text = "VAT:";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(66, 33);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(64, 17);
            this.lblSubtotal.TabIndex = 0;
            this.lblSubtotal.Text = "Subtotal:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Controls.Add(this.lblDescription);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1202, 63);
            this.panel1.TabIndex = 5;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.54243F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 49.66722F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.79035F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel4, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 63);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1202, 553);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.grpPayment);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(895, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(304, 547);
            this.panel2.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.grpCart);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(298, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(591, 547);
            this.panel3.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.grpProduct);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(289, 547);
            this.panel4.TabIndex = 2;
            // 
            // Group12SalesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1202, 617);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI Black", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Group12SalesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Plugged In - Sales/POS";
            this.grpProduct.ResumeLayout(false);
            this.grpProduct.PerformLayout();
            this.grpCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvCart)).EndInit();
            this.grpPayment.ResumeLayout(false);
            this.grpPayment.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.GroupBox grpProduct;
        private System.Windows.Forms.ComboBox CmbProduct;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Button BtnAddToCart;
        private System.Windows.Forms.TextBox TxtQuantity;
        private System.Windows.Forms.TextBox TxtUnitPrice;
        private System.Windows.Forms.TextBox TxtAvailableStock;
        private System.Windows.Forms.GroupBox grpCart;
        private System.Windows.Forms.DataGridView DgvCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColLineTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColAvailableStock;
        private System.Windows.Forms.Button BtnClearCart;
        private System.Windows.Forms.Button BtnRemoveItem;
        private System.Windows.Forms.GroupBox grpPayment;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblVAT;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.ComboBox CmbPaymentMethod;
        private System.Windows.Forms.TextBox TxtTotal;
        private System.Windows.Forms.TextBox TxtDiscount;
        private System.Windows.Forms.TextBox TxtVAT;
        private System.Windows.Forms.TextBox TxtSubtotal;
        private System.Windows.Forms.Button BtnCompleteSale;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
    }
}