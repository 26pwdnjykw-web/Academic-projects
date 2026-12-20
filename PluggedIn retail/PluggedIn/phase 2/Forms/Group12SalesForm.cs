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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;


namespace phase_2
{
    public partial class Group12SalesForm : Form
    {
        private readonly Group12User currentUser;

        private readonly Group12InventoryService inventoryService =
            new Group12InventoryService();

        private readonly Group12SalesService salesService =
            new Group12SalesService();
        public Group12SalesForm(Group12User user)
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;

            currentUser = user;

            LoadProducts();
        }
        private void LoadProducts()
        {
            CmbProduct.Items.Clear();

            var products = Group12DatabaseHelper.GetAllProducts();

            foreach (var product in products)
            {
                if (product.IsActive && product.StockQuantity > 0)
                {
                    CmbProduct.Items.Add(product.ProductName);
                }
            }
        }

        private void CmbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CmbProduct.SelectedIndex == -1)
            {
                TxtAvailableStock.Clear();
                TxtUnitPrice.Clear();
                return;
            }

            var products = Group12DatabaseHelper.GetAllProducts();

            foreach (var product in products)
            {
                if (product.ProductName == CmbProduct.Text)
                {
                    TxtAvailableStock.Text = product.StockQuantity.ToString();
                    TxtUnitPrice.Text = product.UnitPrice.ToString("F2");
                    break;
                }
            }
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            // Ensure a product is selected
            if (CmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product.");
                CmbProduct.Focus();
                return;
            }

            // Parse available stock
            if (!int.TryParse(TxtAvailableStock.Text, out int availableStock))
            {
                MessageBox.Show("Available stock is invalid.");
                return;
            }

            // Parse quantity input
            if (!int.TryParse(TxtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                TxtQuantity.Focus();
                return;
            }

            int quantityAlreadyInCart = 0;

            foreach (DataGridViewRow row in DgvCart.Rows)
            {
                if (Convert.ToString(row.Cells["colProduct"].Value)
                    == CmbProduct.Text)
                {
                    quantityAlreadyInCart +=
                        Convert.ToInt32(row.Cells["colQuantity"].Value);
                }
            }

            if (quantityAlreadyInCart + quantity > availableStock)
            {
                MessageBox.Show(
                    "Not enough stock available.\n\n" +
                    "Available Stock: " + availableStock +
                    "\nAlready in Cart: " + quantityAlreadyInCart,
                    "Insufficient Stock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                TxtQuantity.Focus();
                return;
            }

            decimal unitPrice = decimal.Parse(TxtUnitPrice.Text);

            decimal lineTotal = unitPrice * quantity;

            DgvCart.Rows.Add(
                CmbProduct.Text,
                unitPrice.ToString("F2"),
                quantity,
                lineTotal.ToString("F2"),
                availableStock
            );

            CalculateTotals();

            TxtQuantity.Clear();
            TxtQuantity.Focus();
        }

        private void CalculateTotals()
        {
            decimal subtotal = 0;

            foreach (DataGridViewRow row in DgvCart.Rows)
            {
                if (row.Cells["colLineTotal"].Value != null)
                {
                    subtotal += Convert.ToDecimal(
                        row.Cells["colLineTotal"].Value
                    );
                }
            }

            decimal.TryParse(TxtDiscount.Text, out decimal discount);

            decimal vat =
                salesService.CalculateVAT(subtotal);

            decimal total =
                salesService.CalculateTotal(
                    subtotal,
                    vat,
                    discount
                );

            TxtSubtotal.Text = subtotal.ToString("F2");
            TxtVAT.Text = vat.ToString("F2");
            TxtTotal.Text = total.ToString("F2");
        }

        private void TxtDiscount_TextChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void BtnRemoveItem_Click(object sender, EventArgs e)
        {
            if (DgvCart.CurrentRow == null)
            {
                MessageBox.Show("Please select an item to remove.");
                return;
            }

            DgvCart.Rows.Remove(DgvCart.CurrentRow);

            CalculateTotals();
        }

        private void BtnClearCart_Click(object sender, EventArgs e)
        {
            if (DgvCart.Rows.Count == 0)
            {
                MessageBox.Show("The cart is already empty.");
                return;
            }

            if (MessageBox.Show(
                "Are you sure you want to clear the cart?",
                "Clear Cart",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes)
            {
                DgvCart.Rows.Clear();

                TxtDiscount.Clear();

                CalculateTotals();
            }

        }

        private void BtnCompleteSale_Click(object sender, EventArgs e)
        {
            if (DgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one product to the cart.");
                return;
            }

            if (CmbPaymentMethod.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a payment method.");
                CmbPaymentMethod.Focus();
                return;
            }

            decimal.TryParse(TxtDiscount.Text, out decimal discount);
            if (discount < 0)
            {
                MessageBox.Show("Please enter a valid discount.");
                return;
            }

            decimal subtotal = decimal.Parse(TxtSubtotal.Text);
            decimal vat = decimal.Parse(TxtVAT.Text);
            decimal total = decimal.Parse(TxtTotal.Text);

            if (MessageBox.Show(
                "Total: R" + total.ToString("F2") +
                "\nPayment Method: " + CmbPaymentMethod.Text +
                "\n\nComplete this sale?",
                "Confirm Sale",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            // Create the sale object
            var newSale = new Group12Sale
            {
                SaleDateTime = DateTime.Now,
                CashierUserID = currentUser.UserID,
                Subtotal = subtotal,
                VAT = vat,
                Discount = discount,
                Total = total,
                PaymentMethod = CmbPaymentMethod.Text
            };

            // Create list of sale items
            var saleItems = new List<Group12SaleItem>();
            var products = Group12DatabaseHelper.GetAllProducts();

            foreach (DataGridViewRow row in DgvCart.Rows)
            {
                string productName = Convert.ToString(row.Cells["colProduct"].Value);
                int quantity = Convert.ToInt32(row.Cells["colQuantity"].Value);
                decimal unitPrice = Convert.ToDecimal(row.Cells["colUnitPrice"].Value);
                decimal lineTotal = Convert.ToDecimal(row.Cells["colLineTotal"].Value);

                Group12Product selectedProduct = null;
                foreach (var p in products)
                {
                    if (p.ProductName == productName)
                    {
                        selectedProduct = p;
                        break;
                    }
                }

                if (selectedProduct == null) continue;

                saleItems.Add(new Group12SaleItem
                {
                    ProductID = selectedProduct.ProductID,
                    Quantity = quantity,
                    UnitPriceAtSale = unitPrice,
                    LineTotal = lineTotal
                });
            }

            try
            {
                int newSaleId = Group12DatabaseHelper.CompleteSale(newSale, saleItems);

                MessageBox.Show(
                    "Sale completed successfully!\n\nSale ID: " + newSaleId +
                    "\nTotal: R" + total.ToString("F2"),
                    "Sale Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Clear everything
                DgvCart.Rows.Clear();
                TxtDiscount.Clear();
                CmbPaymentMethod.SelectedIndex = -1;
                CalculateTotals();
                CmbProduct.SelectedIndex = -1;
                TxtAvailableStock.Clear();
                TxtUnitPrice.Clear();
                TxtQuantity.Clear();

                LoadProducts(); // refresh available products
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error completing sale: " + ex.Message);
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            new Group12DashboardForm(currentUser).Show();
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
