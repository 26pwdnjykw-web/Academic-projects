using phase_2.Data;
using phase_2.Models;
using phase_2.Service;
using phase_2.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace phase_2
{
    public partial class Group12StockInForm : Form
    {


        private readonly Group12User currentUser;

        private readonly Group12InventoryService inventoryService =
            new Group12InventoryService();
        private int nextReceiptID = 1;

        public Group12StockInForm(Group12User user)
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;

            currentUser = user;
            TxtReceivedBy.Text = currentUser.FullName;
            TxtReceivedBy.ReadOnly = true;

            LoadProducts();
            LoadStockHistory();
        }
        private void LoadStockHistory()
        {
            DgvStockHistory.Rows.Clear();

            var receipts = Group12DatabaseHelper.GetAllStockReceipts();
            var products = Group12DatabaseHelper.GetAllProducts();

            foreach (var receipt in receipts)
            {
                string productName = "Unknown";
                string receivedBy = Group12DatabaseHelper.GetUserFullName(receipt.UserID);

                // Find product name
                foreach (var product in products)
                {
                    if (product.ProductID == receipt.ProductID)
                    {
                        productName = product.ProductName;
                        break;
                    }
                }

                // Find user name (simple way)
                // You can improve this later by adding a GetUserById method
                if (receipt.UserID == currentUser.UserID)
                    receivedBy = currentUser.FullName;
                else
                    receivedBy = "User ID: " + receipt.UserID;

                DgvStockHistory.Rows.Add(
                    receipt.ReceiptID,
                    productName,
                    receipt.QuantityReceived,
                    receipt.DateReceived.ToShortDateString(),
                    receivedBy
                );
            }
        }
        private void LoadProducts()
        {
            CmbProduct.Items.Clear();

            var products = Group12DatabaseHelper.GetAllProducts();

            foreach (var product in products)
            {
                if (product.IsActive)
                {
                    CmbProduct.Items.Add(product.ProductName);
                }
            }
            MessageBox.Show("Products loaded: " + CmbProduct.Items.Count);
        }

        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CmbProduct.SelectedIndex == -1)
            {
                txtCurrentStock.Clear();
                return;
            }

            var products = Group12DatabaseHelper.GetAllProducts();

            foreach (var product in products)
            {
                if (product.ProductName == CmbProduct.Text)
                {
                    txtCurrentStock.Text = product.StockQuantity.ToString();
                    break;
                }
            }
        }

        private void TxtReceivedBy_TextChanged(object sender, EventArgs e)
        {

        }

        private void BtnReceiveStock_Click(object sender, EventArgs e)
        {
            // Validation
            if (CmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product.");
                CmbProduct.Focus();
                return;
            }

            if (!int.TryParse(TxtQuantityReceived.Text, out int quantityReceived) || quantityReceived <= 0)
            {
                MessageBox.Show("Please enter a valid quantity received.");
                TxtQuantityReceived.Focus();
                return;
            }

            // Find the selected product
            var products = Group12DatabaseHelper.GetAllProducts();
            Group12Product selectedProduct = null;

            foreach (var product in products)
            {
                if (product.ProductName == CmbProduct.Text)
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

            try
            {
                // Receive stock in the database (this also updates the product quantity)
                Group12DatabaseHelper.ReceiveStock(
                    selectedProduct.ProductID,
                    quantityReceived,
                    currentUser.UserID,
                    "Stock received via system"
                );

                // Refresh current stock display
                txtCurrentStock.Text = (selectedProduct.StockQuantity + quantityReceived).ToString();

                // Refresh history
                LoadStockHistory();

                MessageBox.Show(
                    "Stock received successfully.\n\n" +
                    "Product: " + selectedProduct.ProductName +
                    "\nQuantity Received: " + quantityReceived,
                    "Stock Received",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Clear input
                TxtQuantityReceived.Clear();
                CmbProduct.SelectedIndex = -1;
                txtCurrentStock.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error receiving stock: " + ex.Message);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            CmbProduct.SelectedIndex = -1;
            txtCurrentStock.Clear();
            TxtQuantityReceived.Clear();
            dtpDateReceived.Value = DateTime.Today;

            CmbProduct.Focus();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            new Group12DashboardForm(currentUser).Show();
            this.Close();
        }
        // Add stock to a product

        public bool ReceiveStock(int productID, int quantity)
        {
            // Find the product using the inventory service
            Group12Product product = inventoryService.FindProduct(productID);

            if (product == null)
            {
                MessageBox.Show("Product not found.");
                return false;
            }

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
                return false;
            }

            // Get the current logged-in user ID
            int userId = currentUser?.UserID ?? 0;
            if (userId == 0)
            {
                MessageBox.Show("No user is currently logged in.");
                return false;
            }

            // This single call now:
            // 1. Inserts a row into StockReceipts
            // 2. Increases Products.StockQuantity
            // All inside a database transaction
            bool stockReceived = inventoryService.ReceiveStock(productID, quantity, userId);

            if (!stockReceived)
            {
                MessageBox.Show("Stock could not be received. Please try again.");
                return false;
            }

            // Optional: refresh the product object so the UI shows the new quantity
            // (the database already has the correct value)
            product.StockQuantity += quantity;

            return true;
        }

        // Check whether a product is low in stock
        public bool IsLowStock(Group12Product product)
        {
            if (product.StockQuantity <= product.LowStockThreshold)
            {
                return true;
            }

            return false;
        }


        // Check if enough stock is available for a sale
        public bool HasEnoughStock(int productID, int quantity)
        {
            Group12Product product = new Service.Group12InventoryService().FindProduct(productID);

            if (product == null)
            {
                return false;
            }

            if (quantity <= 0)
            {
                return false;
            }

            if (product.StockQuantity >= quantity)
            {
                return true;
            }

            return false;
        }


        // Reduce stock after a sale
        public bool ReduceStock(int productID, int quantity)
        {
            Group12Product product = new Service.Group12InventoryService().FindProduct(productID);

            if (product == null)
            {
                return false;
            }

            if (!HasEnoughStock(productID, quantity))
            {
                return false;
            }

            product.StockQuantity -= quantity;

            return true;
        }

        private void DgvStockHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

