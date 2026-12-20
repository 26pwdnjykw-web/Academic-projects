using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Roman_Numeral_Converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblResult.Text = "Enter integer 1-10:";
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            string input = textBoxNumber.Text.Trim();

            // FIRST if: Check if input is a number
            if (!int.TryParse(input, out int number))
            {
                lblResult.Text = "Error: Not a number!";
                return;
            }

            // SECOND if: Check range 1-10
            if (number < 1 || number > 10)
            {
                lblResult.Text = "Error: Must be 1-10!";
                return;
            }

            // Switch statement for Roman numeral conversion
            string romanNumeral;
            switch (number)
            {
                case 1:
                    romanNumeral = "I";
                    break;
                case 2:
                    romanNumeral = "II";
                    break;
                case 3:
                    romanNumeral = "III";
                    break;
                case 4:
                    romanNumeral = "IV";
                    break;
                case 5:
                    romanNumeral = "V";
                    break;
                case 6:
                    romanNumeral = "VI";
                    break;
                case 7:
                    romanNumeral = "VII";
                    break;
                case 8:
                    romanNumeral = "VIII";
                    break;
                case 9:
                    romanNumeral = "IX";
                    break;
                case 10:
                    romanNumeral = "X";
                    break;
                default:
                    romanNumeral = "Error";
                    break;
            };

            lblResult.Text = $"{number} = {romanNumeral}";
        }
    }
}
