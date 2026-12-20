using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_2.Models
{
    public class Group12Product
    {
            public int ProductID { get; set; }

            public string ProductName { get; set; }

            public string Brand { get; set; }

            public string Model { get; set; }

            public int CategoryID { get; set; }

            public decimal UnitPrice { get; set; }

            public int StockQuantity { get; set; }

            public int LowStockThreshold { get; set; }

            public bool IsActive { get; set; }
        
    }
}
