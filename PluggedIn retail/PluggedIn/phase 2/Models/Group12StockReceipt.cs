using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_2.Models
{
    public class Group12StockReceipt
    {
        public int ReceiptID { get; set; }

        public int ProductID { get; set; }

        public int QuantityReceived { get; set; }

        public DateTime DateReceived { get; set; }

        public int UserID { get; set; }
    }
}
