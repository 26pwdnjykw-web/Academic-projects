using phase_2.Data;
using phase_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_2.Service
{
    public class Group12InventoryService
    {
        // Find a product using its Product ID
        public Group12Product FindProduct(int productID)
        {
            return Group12DatabaseHelper.GetAllProducts()
                                        .FirstOrDefault(p => p.ProductID == productID);
        }

        // Receive stock for a product. Returns true if successful.
        public bool ReceiveStock(int productID, int quantity, int userId, string notes = null)
        {
            if (quantity <= 0)
                return false;

            var product = FindProduct(productID);
            if (product == null)
                return false;

            try
            {
                Group12DatabaseHelper.ReceiveStock(productID, quantity, userId, notes);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Reduce stock is now handled automatically inside Group12DatabaseHelper.CompleteSale.
        // Keep this method only if you still need it for other scenarios.
        public bool ReduceStock(int productID, int quantity)
        {
            // Stock reduction is done inside CompleteSale – do not call this for normal sales.
            throw new NotSupportedException("Stock is reduced automatically by CompleteSale().");
        }

        // Optional helpers that use the database
        public List<Group12Product> GetAllProducts()
        {
            return Group12DatabaseHelper.GetAllProducts();
        }

        public List<Group12Product> GetLowStockProducts()
        {
            return Group12DatabaseHelper.GetLowStockProducts();
        }
    }
}