using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using phase_2.Data;
using phase_2.Models;

namespace phase_2
{
    public partial class Group12ProductForm : Form
    {
        private readonly Group12User currentUser;
        private readonly int nextProductID = 1;
        public Group12ProductForm(Group12User user)
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;

            currentUser = user;

            LoadProducts();
            int nextProductID = GetNextProductID();
        }

        private int GetNextProductID()
        {
            int maxID = 0;

            foreach (DataGridViewRow row in DgvProducts.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (int.TryParse(
                    row.Cells["colProductID"].Value?.ToString(),
                    out int productID))
                {
                    if (productID > maxID)
                        maxID = productID;
                }
            }

            return maxID + 1;
        }


        private void LoadProducts()
        {
            DgvProducts.Rows.Clear();

            var products = Group12DatabaseHelper.GetAllProducts();

            foreach (var product in products)
            {
                string category;
                switch (product.CategoryID)
                {
                    case 1:
                        category = "Smartphones";
                        break;
                    case 2:
                        category = "Audio";
                        break;
                    case 3:
                        category = "Accessories";
                        break;
                    case 4:
                        category = "Laptops";
                        break;
                    case 5:
                        category = "Wearables";
                        break;
                    default:
                        category = "Unknown";
                        break;
                };  


                string status = product.IsActive ? "Active" : "Inactive";

                DgvProducts.Rows.Add(
                    product.ProductID,
                    product.ProductName,
                    product.Brand,
                    category,
                    product.UnitPrice.ToString("F2"),
                    product.StockQuantity,
                    product.LowStockThreshold,
                    status
                );
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtProductName.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            cmbCategory.SelectedIndex = -1;
            txtSellingPrice.Clear();
            txtReorderLevel.Clear();

            txtProductName.Focus();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // ===== Validation (keep your existing validation) =====
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter the product name.");
                txtProductName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBrand.Text))
            {
                MessageBox.Show("Please enter the product brand.");
                txtBrand.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Please enter the product model.");
                txtModel.Focus();
                return;
            }
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a category.");
                cmbCategory.Focus();
                return;
            }
            if (!decimal.TryParse(txtSellingPrice.Text, out decimal sellingPrice) || sellingPrice <= 0)
            {
                MessageBox.Show("Please enter a valid selling price.");
                txtSellingPrice.Focus();
                return;
            }
            if (!int.TryParse(txtReorderLevel.Text, out int reorderLevel) || reorderLevel < 0)
            {
                MessageBox.Show("Please enter a valid reorder level.");
                txtReorderLevel.Focus();
                return;
            }

            // Category ID
            int categoryID;
            switch (cmbCategory.Text)
            {
                case "Smartphones":
                    categoryID = 1;
                    break;
                case "Audio":
                    categoryID = 2;
                    break;
                case "Accessories":
                    categoryID = 3;
                    break;
                case "Laptops":
                    categoryID = 4;
                    break;
                case "Wearables":
                    categoryID = 5;
                    break;
                default:
                    categoryID = 0;
                    break;
            }

            var newProduct = new Group12Product
            {
                ProductName = txtProductName.Text.Trim(),
                Brand = txtBrand.Text.Trim(),
                Model = txtModel.Text.Trim(),
                CategoryID = categoryID,
                UnitPrice = sellingPrice,
                StockQuantity = 0,
                LowStockThreshold = reorderLevel,
                IsActive = true
            };

            try
            {
                Group12DatabaseHelper.AddProduct(newProduct);
                LoadProducts();

                MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear fields
                BtnClear_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message);
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Group12DashboardForm dashboard = new Group12DashboardForm(currentUser);
            dashboard.Show();

            this.Close();
        }

        private void DgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = DgvProducts.Rows[e.RowIndex];

                txtProductID.Text = row.Cells["colProductID"].Value?.ToString() ?? "";
                txtProductName.Text = row.Cells["colProductName"].Value?.ToString() ?? "";
                txtBrand.Text = row.Cells["colBrand"].Value?.ToString() ?? "";
                txtModel.Text = row.Cells["colModel"].Value?.ToString() ?? "";
                cmbCategory.Text = row.Cells["colCategory"].Value?.ToString() ?? "";
                txtSellingPrice.Text = row.Cells["colPrice"].Value?.ToString() ?? "";
                txtReorderLevel.Text = row.Cells["colReorderLevel"].Value?.ToString() ?? "";
            }

        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductID.Text))
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }

            // Keep your existing validation here...

            if (!decimal.TryParse(txtSellingPrice.Text, out decimal sellingPrice) || sellingPrice <= 0)
            {
                MessageBox.Show("Please enter a valid selling price.");
                return;
            }
            if (!int.TryParse(txtReorderLevel.Text, out int reorderLevel) || reorderLevel < 0)
            {
                MessageBox.Show("Please enter a valid reorder level.");
                return;
            }

            int categoryID;
            switch (cmbCategory.Text)
            {
                case "Smartphones":
                    categoryID = 1;
                    break;
                case "Audio":
                    categoryID = 2;
                    break;
                case "Accessories":
                    categoryID = 3;
                    break;
                case "Laptops":
                    categoryID = 4;
                    break;
                case "Wearables":
                    categoryID = 5;
                    break;
                default:
                    categoryID = 0;
                    break;
            }

            var product = new Group12Product
            {
                ProductID = int.Parse(txtProductID.Text),
                ProductName = txtProductName.Text.Trim(),
                Brand = txtBrand.Text.Trim(),
                Model = txtModel.Text.Trim(),
                CategoryID = categoryID,
                UnitPrice = sellingPrice,
                LowStockThreshold = reorderLevel,
                IsActive = true
            };

            try
            {
                Group12DatabaseHelper.UpdateProduct(product);
                LoadProducts();

                MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnClear_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            // Check if a search option was selected
            if (cmbSearchBy.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a search option.");
                cmbSearchBy.Focus();
                return;
            }

            string searchText = txtSearch.Text.Trim().ToLower();
            bool productFound = false;

            // First show all rows
            foreach (DataGridViewRow row in DgvProducts.Rows)
            {
                row.Visible = true;
            }

            // Search through products
            foreach (DataGridViewRow row in DgvProducts.Rows)
            {
                string cellValue = "";

                if (cmbSearchBy.Text == "Product Name")
                {
                    cellValue = Convert.ToString(
                        row.Cells["colProductName"].Value
                    );
                }
                else if (cmbSearchBy.Text == "Brand")
                {
                    cellValue = Convert.ToString(
                        row.Cells["colBrand"].Value
                    );
                }
                else if (cmbSearchBy.Text == "Category")
                {
                    cellValue = Convert.ToString(
                        row.Cells["colCategory"].Value
                    );
                }
                else if (cmbSearchBy.Text == "Product ID")
                {
                    cellValue = Convert.ToString(
                        row.Cells["colProductID"].Value
                    );
                }

                if (cellValue.ToLower().Contains(searchText))
                {
                    row.Visible = true;
                    productFound = true;
                }
                else
                {
                    row.Visible = false;
                }
            }

            if (!productFound)
            {
                MessageBox.Show(
                    "Product not found.",
                    "Search",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Show all products again
                foreach (DataGridViewRow row in DgvProducts.Rows)
                {
                    row.Visible = true;
                }
            }
        }

        private void BtnShowAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in DgvProducts.Rows)
            {
                row.Visible = true;
            }

            txtSearch.Clear();
            cmbSearchBy.SelectedIndex = -1;
            txtSearch.Focus();
        }

        private void Group12ProductForm_Load(object sender, EventArgs e)
        {

        }

        private void BtnDeactivate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductID.Text))
            {
                MessageBox.Show("Please select a product to deactivate.");
                return;
            }

            int productID = int.Parse(txtProductID.Text);

            // Get the product from the database
            var products = Group12DatabaseHelper.GetAllProducts();
            Group12Product selectedProduct = null;

            foreach (var product in products)
            {
                if (product.ProductID == productID)
                {
                    selectedProduct = product;
                    break;
                }
            }

            if (selectedProduct == null)
            {
                MessageBox.Show("Product could not be found.");
                return;
            }

            if (selectedProduct.IsActive == false)
            {
                MessageBox.Show("This product is already inactive.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to deactivate " + selectedProduct.ProductName + "?",
                "Deactivate Product",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (answer == DialogResult.No)
                return;

            // Deactivate
            selectedProduct.IsActive = false;

            try
            {
                Group12DatabaseHelper.UpdateProduct(selectedProduct);
                LoadProducts();

                MessageBox.Show(
                    "Product deactivated successfully.",
                    "Deactivate Product",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Clear fields
                txtProductID.Clear();
                txtProductName.Clear();
                txtBrand.Clear();
                txtModel.Clear();
                cmbCategory.SelectedIndex = -1;
                txtSellingPrice.Clear();
                txtReorderLevel.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deactivating product: " + ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
