using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CampusBrew
{
    public partial class FrmOrder : Form
    {
        // Stores the order currently being processed
        private CoffeeOrder currentOrder;
        public FrmOrder()
        {
            InitializeComponent();
        }

        private void BtnCreateOrder_Click(object sender, EventArgs e)
        {
            // Validate customer name
            if (string.IsNullOrWhiteSpace(TxtCustomerName.Text))
            {
                MessageBox.Show("Please enter the customer's name.",
                                "Missing Customer Name",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                TxtCustomerName.Focus();
                return;
            }

            // Validate drink selection
            if (CmbDrink.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a drink.",
                                "Drink Required",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                CmbDrink.Focus();
                return;
            }

            // Validate quantity
            if (!int.TryParse(TxtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Please enter a valid numeric quantity.",
                                "Invalid Quantity",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                TxtQuantity.Focus();
                return;
            }

            // Quantity must be at least one
            if (quantity < 1)
            {
                MessageBox.Show("Quantity must be at least 1.",
                                "Invalid Quantity",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                TxtQuantity.Focus();
                return;
            }

            // Create the CoffeeOrder object
            currentOrder = new CoffeeOrder(
                TxtCustomerName.Text.Trim(),
               CmbDrink.SelectedItem.ToString(),
                quantity
            );

            MessageBox.Show("Order created successfully!\n\n" +
                currentOrder.GetOrderSummary(),
                "Campus Brew - Order Created",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void FrmOrder_Load(object sender, EventArgs e)
        {

        }

        private void BtnViewReceipt_Click(object sender, EventArgs e)
        {
            // Make sure an order has been created first
            if (currentOrder == null)
            {
                MessageBox.Show("Please create an order before viewing the receipt.",
                                "No Order Available",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                return;
            }

            // Create an instance of the receipt form
            FrmReceipt receiptForm = new FrmReceipt();

            // Send the current order details to the receipt form
            receiptForm.LblCustomerName.Text = currentOrder.CustomerName;
            receiptForm.LblDrink.Text = currentOrder.Drink;
            receiptForm.LblQuantity.Text = currentOrder.Quantity.ToString();

            if (currentOrder.IsPaid)
            {
                receiptForm.LblPaidStatus.Text = "PAID";
            }
            else
            {
                receiptForm.LblPaidStatus.Text = "NOT PAID";
            }

            // Display the receipt form
            receiptForm.ShowDialog();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            TxtCustomerName.Clear();
            CmbDrink.SelectedIndex = -1;
            TxtQuantity.Clear();

            currentOrder = null;

            TxtCustomerName.Focus();
        }

        private void BtnClear_Click_1(object sender, EventArgs e)
        {

        }
    }
}
