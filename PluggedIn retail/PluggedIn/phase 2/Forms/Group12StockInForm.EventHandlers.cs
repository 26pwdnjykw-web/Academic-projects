using System;
using System.Linq;
using System.Windows.Forms;

namespace phase_2
{
    public partial class Group12StockInForm : Form
    {
        private void TxtQuantityReceived_TextChanged(object sender, EventArgs e)
        {
            // Basic numeric validation: remove non-digit characters while preserving caret position
            if (!string.IsNullOrEmpty(TxtQuantityReceived.Text))
            {
                int selStart = TxtQuantityReceived.SelectionStart;
                string digitsOnly = new string(TxtQuantityReceived.Text.Where(char.IsDigit).ToArray());
                if (digitsOnly != TxtQuantityReceived.Text)
                {
                    TxtQuantityReceived.Text = digitsOnly;
                    TxtQuantityReceived.SelectionStart = Math.Min(selStart, TxtQuantityReceived.Text.Length);
                }
            }
        }

        
        private void TXtQuantityReceived_TextChanged(object sender, EventArgs e)
        {
            TxtQuantityReceived_TextChanged(sender, e);
        }
    }
}
