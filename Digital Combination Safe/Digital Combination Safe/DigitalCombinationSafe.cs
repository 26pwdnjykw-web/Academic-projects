using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digital_Combination_Safe
{
    public partial class DigitalCombinationSafe : Form
    {
        public DigitalCombinationSafe()
        {
            InitializeComponent();
            
        }

        private string correctCode = "331121";  // Secret combination
        private string currentCode = "";

        private void btn1_Click(object sender, EventArgs e)
        {
            currentCode += "1";  // Add "1" to entered code

            // Display code entered so far
            string display = currentCode.Length > 12 ?
                currentCode.Substring(currentCode.Length - 12) : currentCode;
            lblDisplay.Text = "Enter code: " + display;

            // Check if complete correct sequence entered
            if (currentCode == correctCode)
            {
                lblDisplay.Text = "Congratulations! Safe unlocked!\nCorrect code: " + correctCode;
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            currentCode += "2";  // Add "2" to entered code

            // Display code entered so far
            string display = currentCode.Length > 12 ?
                currentCode.Substring(currentCode.Length - 12) : currentCode;
            lblDisplay.Text = "Enter code: " + display;

            // Check if complete correct sequence entered
            if (currentCode == correctCode)
            {
                lblDisplay.Text = "Congratulations! Safe unlocked!\nCorrect code: " + correctCode;
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            currentCode += "3";  // Add "3" to entered code

            // Display code entered so far
            string display = currentCode.Length > 12 ?
                currentCode.Substring(currentCode.Length - 12) : currentCode;
            lblDisplay.Text = "Enter code: " + display;

            // Check if complete correct sequence entered
            if (currentCode == correctCode)
            {
                lblDisplay.Text = "Congratulations! Safe unlocked!\nCorrect code: " + correctCode;
            }
        }

        private void btnReset4_Click(object sender, EventArgs e)
        {
            currentCode = "";           // Clear entered code
            lblDisplay.Text = "Enter code: ";  // Reset display
        }
    }
}
