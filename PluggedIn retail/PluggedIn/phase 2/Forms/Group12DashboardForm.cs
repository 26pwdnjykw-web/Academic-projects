using phase_2.Data;
using phase_2.Models;
using System;
using System.Windows.Forms;

namespace phase_2
{
    public class Group12DashboardForm : Form
    {
        private Label lblTitle;
        private Label lblDescription;
        private Panel pnlName;
        private Button BtnReports;
        private Button BtnSales;
        private Button BtnProducts;
        private Button BtnLogout;
        private Button BtnStockIn;
        private Button BtnExit;
        private Button BtnDashBoard;
        private GroupBox grpTotalProducts;
        private GroupBox grpTodaySales;
        private GroupBox grpLowStock;
        private Label LblTotalProducts;
        private Label LblTodaySales;
        private Label LblLowStock;
        private Label label2;
        private DataGridView DgvStockInformation;
        private DataGridViewTextBoxColumn ColProductID;
        private DataGridViewTextBoxColumn ColProduct;
        private DataGridViewTextBoxColumn ColBrand;
        private DataGridViewTextBoxColumn ColStock;
        private DataGridViewTextBoxColumn ColReorderLevel;
        private DataGridViewTextBoxColumn ColStatus;
        private Label lblWelcome;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Panel pnlDashboard;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private readonly Group12User currentUser;
        private Group12ProductForm productForm;
        private Group12StockInForm stockInForm;
        private Group12SalesForm salesForm;
        private Panel panel1;
        private Panel pnlDisplay;
        private Group12ReportsForm reportsForm;

        public Group12DashboardForm(Group12User user)
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;

            currentUser = user;

            LoadStockInformation();
            LoadDashboardSummary();
            ApplyRolePermissions();
            ShowDashboard();
        }
        private void ApplyRolePermissions()
        {
            if (currentUser.Role == "Admin")
            {
                BtnProducts.Enabled = true;
                BtnSales.Enabled = true;
                BtnStockIn.Enabled = true;
                BtnReports.Enabled = true;
            }
            else if (currentUser.Role == "Cashier")
            {
                BtnProducts.Enabled = false;
                BtnSales.Enabled = true;
                BtnStockIn.Enabled = false;
                BtnReports.Enabled = false;
            }
            else if (currentUser.Role == "Inventory Manager")
            {
                BtnProducts.Enabled = true;
                BtnSales.Enabled = false;
                BtnStockIn.Enabled = true;
                BtnReports.Enabled = true;
            }
        }
        private void LoadStockInformation()
        {
            DgvStockInformation.Rows.Clear();

            var products = Group12DatabaseHelper.GetAllProducts();

            foreach (var product in products)
            {
                string category;

                if (product.CategoryID == 1)
                    category = "Smartphones";
                else if (product.CategoryID == 2)
                    category = "Audio";
                else if (product.CategoryID == 3)
                    category = "Accessories";
                else if (product.CategoryID == 4)
                    category = "Laptops";
                else if (product.CategoryID == 5)
                    category = "Wearables";
                else
                    category = "Unknown";

                string stockStatus;

                if (product.IsActive == false)
                {
                    stockStatus = "Inactive";
                }
                else if (product.StockQuantity <= product.LowStockThreshold)
                {
                    stockStatus = "Low Stock";
                }
                else
                {
                    stockStatus = "In Stock";
                }

                DgvStockInformation.Rows.Add(
                    product.ProductID,
                    product.ProductName,
                    category,
                    product.StockQuantity,
                    stockStatus
                );
            }
        }

        private void LoadDashboardSummary()
        {
            int totalProducts = 0;
            int lowStockProducts = 0;
            decimal todaySales = 0;

            // Get products from database
            var products = Group12DatabaseHelper.GetAllProducts();

            foreach (var product in products)
            {
                if (product.IsActive)
                {
                    totalProducts++;

                    if (product.StockQuantity <= product.LowStockThreshold)
                    {
                        lowStockProducts++;
                    }
                }
            }

            // Get today's sales from database
            var todaySalesList = Group12DatabaseHelper.GetSalesByDateRange(DateTime.Today, DateTime.Today);

            foreach (var sale in todaySalesList)
            {
                todaySales += sale.Total;
            }

            // Display dashboard information
            LblTotalProducts.Text = totalProducts.ToString();
            LblLowStock.Text = lowStockProducts.ToString();
            LblTodaySales.Text = "R" + todaySales.ToString("F2");
        }
        private void ShowDashboard()
        {
            pnlDashboard.Visible = true;
            pnlDisplay.Visible = false;
            pnlDisplay.Controls.Clear();   // Optional: clear previous form
        }
        private void ShowDisplayPanel()
        {
            pnlDashboard.Visible = false;
            pnlDisplay.Visible = true;
        }
        private void LoadForm(Form childForm)
        {
            // Clear previous form
            pnlDisplay.Controls.Clear();

            // Prepare form to sit inside the panel
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Add and show
            pnlDisplay.Controls.Add(childForm);
            childForm.Show();
        }
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Group12DashboardForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.BtnReports = new System.Windows.Forms.Button();
            this.BtnSales = new System.Windows.Forms.Button();
            this.BtnProducts = new System.Windows.Forms.Button();
            this.BtnLogout = new System.Windows.Forms.Button();
            this.BtnStockIn = new System.Windows.Forms.Button();
            this.BtnExit = new System.Windows.Forms.Button();
            this.BtnDashBoard = new System.Windows.Forms.Button();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pnlName = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.grpTotalProducts = new System.Windows.Forms.GroupBox();
            this.LblTotalProducts = new System.Windows.Forms.Label();
            this.grpTodaySales = new System.Windows.Forms.GroupBox();
            this.LblTodaySales = new System.Windows.Forms.Label();
            this.grpLowStock = new System.Windows.Forms.GroupBox();
            this.LblLowStock = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.DgvStockInformation = new System.Windows.Forms.DataGridView();
            this.ColProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColReorderLevel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pnlDisplay = new System.Windows.Forms.Panel();
            this.pnlName.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grpTotalProducts.SuspendLayout();
            this.grpTodaySales.SuspendLayout();
            this.grpLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvStockInformation)).BeginInit();
            this.pnlDashboard.SuspendLayout();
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
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(114, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "PLUGGED IN";
            // 
            // BtnReports
            // 
            this.BtnReports.BackColor = System.Drawing.Color.Transparent;
            this.BtnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnReports.FlatAppearance.BorderSize = 0;
            this.BtnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnReports.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.BtnReports.ForeColor = System.Drawing.Color.White;
            this.BtnReports.Location = new System.Drawing.Point(669, 18);
            this.BtnReports.Name = "BtnReports";
            this.BtnReports.Size = new System.Drawing.Size(113, 42);
            this.BtnReports.TabIndex = 6;
            this.BtnReports.Text = "Reports";
            this.BtnReports.UseVisualStyleBackColor = false;
            this.BtnReports.Click += new System.EventHandler(this.BtnReports_Click);
            // 
            // BtnSales
            // 
            this.BtnSales.BackColor = System.Drawing.Color.Transparent;
            this.BtnSales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSales.FlatAppearance.BorderSize = 0;
            this.BtnSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSales.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.BtnSales.ForeColor = System.Drawing.Color.White;
            this.BtnSales.Location = new System.Drawing.Point(431, 18);
            this.BtnSales.Name = "BtnSales";
            this.BtnSales.Size = new System.Drawing.Size(113, 42);
            this.BtnSales.TabIndex = 5;
            this.BtnSales.Text = "Sales";
            this.BtnSales.UseVisualStyleBackColor = false;
            this.BtnSales.Click += new System.EventHandler(this.BtnSales_Click);
            // 
            // BtnProducts
            // 
            this.BtnProducts.BackColor = System.Drawing.Color.Transparent;
            this.BtnProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnProducts.FlatAppearance.BorderSize = 0;
            this.BtnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnProducts.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.BtnProducts.ForeColor = System.Drawing.Color.White;
            this.BtnProducts.Location = new System.Drawing.Point(312, 18);
            this.BtnProducts.Name = "BtnProducts";
            this.BtnProducts.Size = new System.Drawing.Size(113, 42);
            this.BtnProducts.TabIndex = 2;
            this.BtnProducts.Text = "Products";
            this.BtnProducts.UseVisualStyleBackColor = false;
            this.BtnProducts.Click += new System.EventHandler(this.BtnProducts_Click);
            // 
            // BtnLogout
            // 
            this.BtnLogout.BackColor = System.Drawing.Color.Transparent;
            this.BtnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnLogout.FlatAppearance.BorderSize = 0;
            this.BtnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLogout.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.BtnLogout.ForeColor = System.Drawing.Color.White;
            this.BtnLogout.Location = new System.Drawing.Point(788, 18);
            this.BtnLogout.Name = "BtnLogout";
            this.BtnLogout.Size = new System.Drawing.Size(113, 42);
            this.BtnLogout.TabIndex = 4;
            this.BtnLogout.Text = "Logout";
            this.BtnLogout.UseVisualStyleBackColor = false;
            this.BtnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            // 
            // BtnStockIn
            // 
            this.BtnStockIn.BackColor = System.Drawing.Color.Transparent;
            this.BtnStockIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnStockIn.FlatAppearance.BorderSize = 0;
            this.BtnStockIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnStockIn.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.BtnStockIn.ForeColor = System.Drawing.Color.White;
            this.BtnStockIn.Location = new System.Drawing.Point(550, 18);
            this.BtnStockIn.Name = "BtnStockIn";
            this.BtnStockIn.Size = new System.Drawing.Size(113, 42);
            this.BtnStockIn.TabIndex = 3;
            this.BtnStockIn.Text = "Stock In";
            this.BtnStockIn.UseVisualStyleBackColor = false;
            this.BtnStockIn.Click += new System.EventHandler(this.BtnStockIn_Click);
            // 
            // BtnExit
            // 
            this.BtnExit.BackColor = System.Drawing.Color.Transparent;
            this.BtnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnExit.FlatAppearance.BorderSize = 0;
            this.BtnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnExit.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.BtnExit.ForeColor = System.Drawing.Color.IndianRed;
            this.BtnExit.Location = new System.Drawing.Point(907, 18);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(113, 42);
            this.BtnExit.TabIndex = 3;
            this.BtnExit.Text = "Exit";
            this.BtnExit.UseVisualStyleBackColor = false;
            this.BtnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // BtnDashBoard
            // 
            this.BtnDashBoard.BackColor = System.Drawing.Color.Transparent;
            this.BtnDashBoard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnDashBoard.FlatAppearance.BorderSize = 0;
            this.BtnDashBoard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDashBoard.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.BtnDashBoard.ForeColor = System.Drawing.Color.White;
            this.BtnDashBoard.Location = new System.Drawing.Point(193, 18);
            this.BtnDashBoard.Name = "BtnDashBoard";
            this.BtnDashBoard.Size = new System.Drawing.Size(113, 42);
            this.BtnDashBoard.TabIndex = 1;
            this.BtnDashBoard.Text = "DashBoard";
            this.BtnDashBoard.UseVisualStyleBackColor = false;
            this.BtnDashBoard.Click += new System.EventHandler(this.BtnDashBoard_Click);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI Black", 5F, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.Color.White;
            this.lblDescription.Location = new System.Drawing.Point(22, 60);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(128, 12);
            this.lblDescription.TabIndex = 3;
            this.lblDescription.Text = "Powering your tech world.";
            // 
            // pnlName
            // 
            this.pnlName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(44)))), ((int)(((byte)(79)))));
            this.pnlName.Controls.Add(this.panel1);
            this.pnlName.Controls.Add(this.pictureBox1);
            this.pnlName.Controls.Add(this.BtnExit);
            this.pnlName.Controls.Add(this.BtnLogout);
            this.pnlName.Controls.Add(this.BtnReports);
            this.pnlName.Controls.Add(this.lblWelcome);
            this.pnlName.Controls.Add(this.BtnSales);
            this.pnlName.Controls.Add(this.BtnStockIn);
            this.pnlName.Controls.Add(this.BtnDashBoard);
            this.pnlName.Controls.Add(this.BtnProducts);
            this.pnlName.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlName.Location = new System.Drawing.Point(0, 0);
            this.pnlName.Name = "pnlName";
            this.pnlName.Size = new System.Drawing.Size(1202, 80);
            this.pnlName.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblDescription);
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(165, 73);
            this.panel1.TabIndex = 8;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(3, 1);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(124, 55);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1147, 18);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(43, 42);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(1038, 31);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(103, 17);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, User";
            // 
            // grpTotalProducts
            // 
            this.grpTotalProducts.BackColor = System.Drawing.Color.Transparent;
            this.grpTotalProducts.Controls.Add(this.LblTotalProducts);
            this.grpTotalProducts.Location = new System.Drawing.Point(3, 3);
            this.grpTotalProducts.Name = "grpTotalProducts";
            this.grpTotalProducts.Size = new System.Drawing.Size(388, 236);
            this.grpTotalProducts.TabIndex = 3;
            this.grpTotalProducts.TabStop = false;
            this.grpTotalProducts.Text = "Total Products";
            // 
            // LblTotalProducts
            // 
            this.LblTotalProducts.AutoSize = true;
            this.LblTotalProducts.Font = new System.Drawing.Font("Segoe UI Black", 25F, System.Drawing.FontStyle.Bold);
            this.LblTotalProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(42)))), ((int)(((byte)(68)))));
            this.LblTotalProducts.Location = new System.Drawing.Point(75, 84);
            this.LblTotalProducts.Name = "LblTotalProducts";
            this.LblTotalProducts.Size = new System.Drawing.Size(50, 57);
            this.LblTotalProducts.TabIndex = 1;
            this.LblTotalProducts.Text = "0";
            this.LblTotalProducts.Click += new System.EventHandler(this.LblTotalProducts_Click);
            // 
            // grpTodaySales
            // 
            this.grpTodaySales.BackColor = System.Drawing.Color.Transparent;
            this.grpTodaySales.Controls.Add(this.LblTodaySales);
            this.grpTodaySales.Location = new System.Drawing.Point(3, 3);
            this.grpTodaySales.Name = "grpTodaySales";
            this.grpTodaySales.Size = new System.Drawing.Size(390, 236);
            this.grpTodaySales.TabIndex = 0;
            this.grpTodaySales.TabStop = false;
            this.grpTodaySales.Text = "Today\'s Sales";
            // 
            // LblTodaySales
            // 
            this.LblTodaySales.AutoSize = true;
            this.LblTodaySales.Font = new System.Drawing.Font("Segoe UI Black", 25F, System.Drawing.FontStyle.Bold);
            this.LblTodaySales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.LblTodaySales.Location = new System.Drawing.Point(60, 84);
            this.LblTodaySales.Name = "LblTodaySales";
            this.LblTodaySales.Size = new System.Drawing.Size(154, 57);
            this.LblTodaySales.TabIndex = 0;
            this.LblTodaySales.Text = "R 0.00";
            this.LblTodaySales.Click += new System.EventHandler(this.LblTodayProducts_Click);
            // 
            // grpLowStock
            // 
            this.grpLowStock.BackColor = System.Drawing.Color.Transparent;
            this.grpLowStock.Controls.Add(this.LblLowStock);
            this.grpLowStock.Location = new System.Drawing.Point(3, 3);
            this.grpLowStock.Name = "grpLowStock";
            this.grpLowStock.Size = new System.Drawing.Size(388, 236);
            this.grpLowStock.TabIndex = 4;
            this.grpLowStock.TabStop = false;
            this.grpLowStock.Text = "Low Stock";
            // 
            // LblLowStock
            // 
            this.LblLowStock.AutoSize = true;
            this.LblLowStock.Font = new System.Drawing.Font("Segoe UI Black", 25F, System.Drawing.FontStyle.Bold);
            this.LblLowStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.LblLowStock.Location = new System.Drawing.Point(88, 84);
            this.LblLowStock.Name = "LblLowStock";
            this.LblLowStock.Size = new System.Drawing.Size(50, 57);
            this.LblLowStock.TabIndex = 2;
            this.LblLowStock.Text = "0";
            this.LblLowStock.Click += new System.EventHandler(this.LblLowStock_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(8, 251);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(266, 23);
            this.label2.TabIndex = 5;
            this.label2.Text = "Low Stock / Stock Information";
            // 
            // DgvStockInformation
            // 
            this.DgvStockInformation.AllowUserToAddRows = false;
            this.DgvStockInformation.AllowUserToDeleteRows = false;
            this.DgvStockInformation.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvStockInformation.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.DgvStockInformation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvStockInformation.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColProductID,
            this.ColProduct,
            this.ColBrand,
            this.ColStock,
            this.ColReorderLevel,
            this.ColStatus});
            this.DgvStockInformation.Location = new System.Drawing.Point(6, 277);
            this.DgvStockInformation.MultiSelect = false;
            this.DgvStockInformation.Name = "DgvStockInformation";
            this.DgvStockInformation.ReadOnly = true;
            this.DgvStockInformation.RowHeadersWidth = 51;
            this.DgvStockInformation.RowTemplate.Height = 24;
            this.DgvStockInformation.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvStockInformation.Size = new System.Drawing.Size(1190, 328);
            this.DgvStockInformation.TabIndex = 6;
            // 
            // ColProductID
            // 
            this.ColProductID.HeaderText = "Product ID";
            this.ColProductID.MinimumWidth = 6;
            this.ColProductID.Name = "ColProductID";
            this.ColProductID.ReadOnly = true;
            // 
            // ColProduct
            // 
            this.ColProduct.HeaderText = "Product";
            this.ColProduct.MinimumWidth = 6;
            this.ColProduct.Name = "ColProduct";
            this.ColProduct.ReadOnly = true;
            // 
            // ColBrand
            // 
            this.ColBrand.HeaderText = "Brand";
            this.ColBrand.MinimumWidth = 6;
            this.ColBrand.Name = "ColBrand";
            this.ColBrand.ReadOnly = true;
            // 
            // ColStock
            // 
            this.ColStock.HeaderText = "Stock";
            this.ColStock.MinimumWidth = 6;
            this.ColStock.Name = "ColStock";
            this.ColStock.ReadOnly = true;
            // 
            // ColReorderLevel
            // 
            this.ColReorderLevel.HeaderText = "Reorder Level";
            this.ColReorderLevel.MinimumWidth = 6;
            this.ColReorderLevel.Name = "ColReorderLevel";
            this.ColReorderLevel.ReadOnly = true;
            // 
            // ColStatus
            // 
            this.ColStatus.HeaderText = "Status";
            this.ColStatus.MinimumWidth = 6;
            this.ColStatus.Name = "ColStatus";
            this.ColStatus.ReadOnly = true;
            // 
            // pnlDashboard
            // 
            this.pnlDashboard.Controls.Add(this.DgvStockInformation);
            this.pnlDashboard.Controls.Add(this.label2);
            this.pnlDashboard.Controls.Add(this.tableLayoutPanel1);
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDashboard.Location = new System.Drawing.Point(0, 86);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(1202, 617);
            this.pnlDashboard.TabIndex = 7;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel4, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1202, 248);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.grpTotalProducts);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(394, 242);
            this.panel2.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.grpLowStock);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(403, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(394, 242);
            this.panel3.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.grpTodaySales);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(803, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(396, 242);
            this.panel4.TabIndex = 2;
            // 
            // pnlDisplay
            // 
            this.pnlDisplay.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlDisplay.Location = new System.Drawing.Point(0, 86);
            this.pnlDisplay.Name = "pnlDisplay";
            this.pnlDisplay.Size = new System.Drawing.Size(1202, 617);
            this.pnlDisplay.TabIndex = 2;
            // 
            // Group12DashboardForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1202, 703);
            this.Controls.Add(this.pnlDisplay);
            this.Controls.Add(this.pnlName);
            this.Controls.Add(this.pnlDashboard);
            this.Font = new System.Drawing.Font("Segoe UI Black", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Group12DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Plugged In - DashBoard";
            this.Load += new System.EventHandler(this.Group12DashboardForm_Load);
            this.pnlName.ResumeLayout(false);
            this.pnlName.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grpTotalProducts.ResumeLayout(false);
            this.grpTotalProducts.PerformLayout();
            this.grpTodaySales.ResumeLayout(false);
            this.grpTodaySales.PerformLayout();
            this.grpLowStock.ResumeLayout(false);
            this.grpLowStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvStockInformation)).EndInit();
            this.pnlDashboard.ResumeLayout(false);
            this.pnlDashboard.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private void LblTodayProducts_Click(object sender, EventArgs e)
        {

        }

        private void LblLowStock_Click(object sender, EventArgs e)
        {

        }

        private void BtnProducts_Click(object sender, EventArgs e)
        {
            ShowDisplayPanel();

        if (productForm == null || productForm.IsDisposed)
            productForm = new Group12ProductForm(currentUser);

             LoadForm(productForm);
        }

        private void BtnSales_Click(object sender, EventArgs e)
        {
            ShowDisplayPanel();

            if (salesForm == null || salesForm.IsDisposed)
                salesForm = new Group12SalesForm(currentUser);

            LoadForm(salesForm);
        }

        private void BtnStockIn_Click(object sender, EventArgs e)
        {
            ShowDisplayPanel();

            if (stockInForm == null || stockInForm.IsDisposed)
                stockInForm = new Group12StockInForm(currentUser);

            LoadForm(stockInForm);
        }

        private void BtnReports_Click(object sender, EventArgs e)
        {
            ShowDisplayPanel();

            if (reportsForm == null || reportsForm.IsDisposed)
                reportsForm = new Group12ReportsForm(currentUser);

            LoadForm(reportsForm);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
         "Are you sure you want to log out?",
         "Logout",
         MessageBoxButtons.YesNo,
         MessageBoxIcon.Question
     );

            if (answer == DialogResult.Yes)
            {
                Group12LoginForm loginForm =
                    new Group12LoginForm();

                loginForm.Show();

                this.Close();
            }
        }
        

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
        "Are you sure you want to exit the system?",
        "Exit",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (answer == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void LblTotalProducts_Click(object sender, EventArgs e)
        {

        }

        private void Group12DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void BtnDashBoard_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }
    }
    }
