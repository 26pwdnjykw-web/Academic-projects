using phase_2.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace phase_2.Data
{
    public class Group12DatabaseHelper
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["PluggedInDB"].ConnectionString;

        // =========================
        // PRODUCTS
        // =========================

        public static List<Group12Product> GetAllProducts()
        {
            var list = new List<Group12Product>();

            using (var conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Products WHERE IsActive = 1 ORDER BY ProductName";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Group12Product
                            {
                                ProductID = (int)reader["ProductID"],
                                ProductName = reader["ProductName"].ToString(),
                                Brand = reader["Brand"].ToString(),
                                Model = reader["Model"].ToString(),
                                CategoryID = (int)reader["CategoryID"],
                                UnitPrice = (decimal)reader["UnitPrice"],
                                StockQuantity = (int)reader["StockQuantity"],
                                LowStockThreshold = (int)reader["LowStockThreshold"],
                                IsActive = (bool)reader["IsActive"]
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static void AddProduct(Group12Product p)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO Products 
                              (ProductName, Brand, Model, CategoryID, UnitPrice, StockQuantity, LowStockThreshold, IsActive)
                              VALUES (@name, @brand, @model, @cat, @price, @qty, @thresh, 1)";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", p.ProductName);
                    cmd.Parameters.AddWithValue("@brand", p.Brand);
                    cmd.Parameters.AddWithValue("@model", p.Model);
                    cmd.Parameters.AddWithValue("@cat", p.CategoryID);
                    cmd.Parameters.AddWithValue("@price", p.UnitPrice);
                    cmd.Parameters.AddWithValue("@qty", p.StockQuantity);
                    cmd.Parameters.AddWithValue("@thresh", p.LowStockThreshold);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateProduct(Group12Product p)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = @"UPDATE Products SET 
                              ProductName=@name, Brand=@brand, Model=@model, CategoryID=@cat,
                              UnitPrice=@price, StockQuantity=@qty, LowStockThreshold=@thresh,
                              LastUpdated=GETDATE()
                              WHERE ProductID=@id";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", p.ProductID);
                    cmd.Parameters.AddWithValue("@name", p.ProductName);
                    cmd.Parameters.AddWithValue("@brand", p.Brand);
                    cmd.Parameters.AddWithValue("@model", p.Model);
                    cmd.Parameters.AddWithValue("@cat", p.CategoryID);
                    cmd.Parameters.AddWithValue("@price", p.UnitPrice);
                    cmd.Parameters.AddWithValue("@qty", p.StockQuantity);
                    cmd.Parameters.AddWithValue("@thresh", p.LowStockThreshold);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // =========================
        // USERS / LOGIN
        // =========================

        public static Group12User Login(string username, string password)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Users WHERE Username=@u AND PasswordHash=@p AND IsActive=1";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Group12User
                            {
                                UserID = (int)reader["UserID"],
                                Username = reader["Username"].ToString(),
                                PasswordHash = reader["PasswordHash"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                Role = reader["Role"].ToString(),
                                IsActive = (bool)reader["IsActive"]
                            };
                        }
                    }
                }
            }
            return null;
        }

        // =========================
        // STOCK RECEIPTS
        // =========================

        public static void ReceiveStock(int productId, int quantity, int userId, string notes = null)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert into StockReceipts
                        string insertSql = @"INSERT INTO StockReceipts (ProductID, QuantityReceived, ReceivedByUserID, Notes)
                                            VALUES (@pid, @qty, @uid, @notes)";
                        using (var cmd = new SqlCommand(insertSql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@pid", productId);
                            cmd.Parameters.AddWithValue("@qty", quantity);
                            cmd.Parameters.AddWithValue("@uid", userId);
                            cmd.Parameters.AddWithValue("@notes", (object)notes ?? DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Update product stock
                        string updateSql = "UPDATE Products SET StockQuantity = StockQuantity + @qty, LastUpdated = GETDATE() WHERE ProductID = @pid";
                        using (var cmd = new SqlCommand(updateSql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@qty", quantity);
                            cmd.Parameters.AddWithValue("@pid", productId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // =========================
        // LOW STOCK
        // =========================

        public static List<Group12Product> GetLowStockProducts()
        {
            var list = new List<Group12Product>();

            using (var conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Products WHERE StockQuantity <= LowStockThreshold AND IsActive = 1";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Group12Product
                            {
                                ProductID = (int)reader["ProductID"],
                                ProductName = reader["ProductName"].ToString(),
                                Brand = reader["Brand"].ToString(),
                                Model = reader["Model"].ToString(),
                                StockQuantity = (int)reader["StockQuantity"],
                                LowStockThreshold = (int)reader["LowStockThreshold"]
                            });
                        }
                    }
                }
            }
            return list;
        }
        // =========================
        // STOCK RECEIPTS / HISTORY
        // =========================

        public static List<Group12StockReceipt> GetAllStockReceipts()
        {
            var list = new List<Group12StockReceipt>();

            using (var conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT sr.ReceiptID, sr.ProductID, sr.QuantityReceived, 
                              sr.ReceivedDate, sr.ReceivedByUserID, sr.Notes,
                              p.ProductName, u.FullName
                       FROM StockReceipts sr
                       INNER JOIN Products p ON sr.ProductID = p.ProductID
                       INNER JOIN Users u ON sr.ReceivedByUserID = u.UserID
                       ORDER BY sr.ReceivedDate DESC";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Group12StockReceipt
                            {
                                ReceiptID = (int)reader["ReceiptID"],
                                ProductID = (int)reader["ProductID"],
                                QuantityReceived = (int)reader["QuantityReceived"],
                                DateReceived = (DateTime)reader["ReceivedDate"],
                                UserID = (int)reader["ReceivedByUserID"],
                                // Extra fields for display (if your class has them)
                                // ProductName = reader["ProductName"].ToString(),
                                // ReceivedByName = reader["FullName"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }
        public static string GetUserFullName(int userId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT FullName FROM Users WHERE UserID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : "Unknown";
                }
            }
        }
        // =========================
        // COMPLETE SALE (with stock deduction)
        // =========================

        public static int CompleteSale(Group12Sale sale, List<Group12SaleItem> items)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert the Sale
                        string saleSql = @"INSERT INTO Sales 
                    (SaleDate, CashierUserID, SubTotal, TaxAmount, DiscountAmount, TotalAmount, PaymentMethod, Status)
                    VALUES (@date, @cashier, @sub, @tax, @disc, @total, @pay, 'Completed');
                    SELECT SCOPE_IDENTITY();";

                        int newSaleId;
                        using (var cmd = new SqlCommand(saleSql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@date", sale.SaleDateTime);
                            cmd.Parameters.AddWithValue("@cashier", sale.CashierUserID);
                            cmd.Parameters.AddWithValue("@sub", sale.Subtotal);
                            cmd.Parameters.AddWithValue("@tax", sale.VAT);
                            cmd.Parameters.AddWithValue("@disc", sale.Discount);
                            cmd.Parameters.AddWithValue("@total", sale.Total);
                            cmd.Parameters.AddWithValue("@pay", sale.PaymentMethod);

                            newSaleId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Insert SaleItems + reduce stock
                        foreach (var item in items)
                        {
                            // Insert SaleItem
                            string itemSql = @"INSERT INTO SaleItems 
                        (SaleID, ProductID, Quantity, UnitPrice, LineTotal)
                        VALUES (@saleId, @prodId, @qty, @price, @line)";

                            using (var cmd = new SqlCommand(itemSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@saleId", newSaleId);
                                cmd.Parameters.AddWithValue("@prodId", item.ProductID);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@price", item.UnitPriceAtSale);
                                cmd.Parameters.AddWithValue("@line", item.LineTotal);
                                cmd.ExecuteNonQuery();
                            }

                            // Reduce stock
                            string stockSql = @"UPDATE Products 
                        SET StockQuantity = StockQuantity - @qty, LastUpdated = GETDATE()
                        WHERE ProductID = @prodId AND StockQuantity >= @qty";

                            using (var cmd = new SqlCommand(stockSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@prodId", item.ProductID);

                                int rows = cmd.ExecuteNonQuery();
                                if (rows == 0)
                                    throw new Exception("Not enough stock for product ID " + item.ProductID);
                            }
                        }

                        transaction.Commit();
                        return newSaleId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        // =========================
        // REPORTS
        // =========================

        public static List<Group12Sale> GetSalesByDateRange(DateTime startDate, DateTime endDate)
        {
            var list = new List<Group12Sale>();

            using (var conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT * FROM Sales 
                       WHERE CAST(SaleDate AS DATE) >= @start 
                         AND CAST(SaleDate AS DATE) <= @end
                       ORDER BY SaleDate DESC";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@start", startDate.Date);
                    cmd.Parameters.AddWithValue("@end", endDate.Date);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Group12Sale
                            {
                                SaleID = (int)reader["SaleID"],
                                SaleDateTime = (DateTime)reader["SaleDate"],
                                CashierUserID = (int)reader["CashierUserID"],
                                Subtotal = (decimal)reader["SubTotal"],
                                VAT = (decimal)reader["TaxAmount"],
                                Discount = (decimal)reader["DiscountAmount"],
                                Total = (decimal)reader["TotalAmount"],
                                PaymentMethod = reader["PaymentMethod"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static int GetTotalItemsForSale(int saleId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT ISNULL(SUM(Quantity), 0) FROM SaleItems WHERE SaleID = @saleId";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@saleId", saleId);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}