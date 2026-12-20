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
    public partial class Group12ReportsForm : Form
    {
        private readonly Group12User currentUser;

        public Group12ReportsForm(Group12User user)
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;

            currentUser = user;
        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (CmbReportType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a report type.");
                CmbReportType.Focus();
                return;
            }

            if (DtpStartDate.Value.Date > DtpEndDate.Value.Date)
            {
                MessageBox.Show("Start date cannot be after end date.");
                return;
            }

            DgvReports.Rows.Clear();
            DgvReports.Columns.Clear();

            if (CmbReportType.Text == "Sales Report")
            {
                GenerateSalesReport();
            }
            else if (CmbReportType.Text == "Low Stock Report")
            {
                GenerateLowStockReport();
            }
        }
        private void GenerateSalesReport()
        {
            DgvReports.Columns.Clear();
            DgvReports.Rows.Clear();

            DgvReports.Columns.Add("colSaleID", "Sale ID");
            DgvReports.Columns.Add("colSaleDate", "Date");
            DgvReports.Columns.Add("colItems", "Items");
            DgvReports.Columns.Add("colPayment", "Payment Method");
            DgvReports.Columns.Add("colTotal", "Total");

            var sales = Group12DatabaseHelper.GetSalesByDateRange(
                DtpStartDate.Value.Date,
                DtpEndDate.Value.Date
            );

            foreach (var sale in sales)
            {
                int numberOfItems = Group12DatabaseHelper.GetTotalItemsForSale(sale.SaleID);

                DgvReports.Rows.Add(
                    sale.SaleID,
                    sale.SaleDateTime.ToString("dd/MM/yyyy HH:mm"),
                    numberOfItems,
                    sale.PaymentMethod,
                    "R" + sale.Total.ToString("F2")
                );
            }
        }
        private void GenerateLowStockReport()
        {
            DgvReports.Columns.Clear();
            DgvReports.Rows.Clear();

            DgvReports.Columns.Add("colProductID", "Product ID");
            DgvReports.Columns.Add("colProductName", "Product Name");
            DgvReports.Columns.Add("colCurrentStock", "Current Stock");
            DgvReports.Columns.Add("colReorderLevel", "Reorder Level");
            DgvReports.Columns.Add("colStatus", "Status");

            var lowStockProducts = Group12DatabaseHelper.GetLowStockProducts();

            foreach (var product in lowStockProducts)
            {
                DgvReports.Rows.Add(
                    product.ProductID,
                    product.ProductName,
                    product.StockQuantity,
                    product.LowStockThreshold,
                    "Low Stock"
                );
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            DgvReports.Rows.Clear();
            DgvReports.Columns.Clear();

            CmbReportType.SelectedIndex = -1;

            DtpStartDate.Value = DateTime.Today;
            DtpEndDate.Value = DateTime.Today;

            CmbReportType.Focus();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Group12DashboardForm dashboard = new Group12DashboardForm(currentUser);
            dashboard.Show();

            this.Close();
        }

        private void CmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
