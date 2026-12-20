using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Movie_Theatre_Price
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblResult.Text = "Enter your age:";
        }

        private const decimal FULL_PRICE = 100m;  // Full price reference
        private const decimal HALF_PRICE = 50m;   // Half price

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string ageText = txtBoxAge.Text.Trim();

            // Input validation: Must be integer
            if (!int.TryParse(ageText, out int age))
            {
                lblResult.Text = "Error: Please enter only an integer age.";
                return;
            }

            // Calculate price based on age
            string priceMessage;
            if (age < 5)
            {
                priceMessage = "Free (under 5)";
            }
            else if (age >= 5 && age <= 12)
            {
                priceMessage = $"Half price: R{HALF_PRICE:F2}";
            }
            else if (age >= 13 && age <= 54)
            {
                priceMessage = $"Full price: R{FULL_PRICE:F2}";
            }
            else // 55 or over
            {
                priceMessage = "Free (55 or over)";
            }

            lblResult.Text = $"Age {age}: {priceMessage}";
        }
    }
}
