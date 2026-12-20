using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_2.Models
{
    public class Group12SaleItem
    {
        public int SaleItemID { get; set; }

        public int SaleID { get; set; }

        public int ProductID { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPriceAtSale { get; set; }

        public decimal LineTotal { get; set; }
    }
}
