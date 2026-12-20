using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_2.Models
{
    public class Group12Sale
    {
        public int SaleID { get; set; }

    public DateTime SaleDateTime { get; set; }

    public int CashierUserID { get; set; }

    public decimal Subtotal { get; set; }

    public decimal VAT { get; set; }

    public decimal Discount { get; set; }

    public decimal Total { get; set; }

    public string PaymentMethod { get; set; }
    }
}
