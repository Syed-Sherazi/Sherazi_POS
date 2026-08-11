using System.Data;
using System.Data.SqlClient;
using SuperStorePOS.Models;

namespace SuperStorePOS.DataAccess
{
    public static class SalesDAL
    {
        /// <summary>
        /// Saves a completed sale + its line items inside one transaction,
        /// and decrements stock for each product sold.
        /// Returns the new SaleId.
        /// </summary>
        public static int SaveSale(SaleTransaction sale, List<SaleItem> items)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                const string insertSale = @"INSERT INTO Sales
                        (InvoiceNo, SaleDate, CashierId, CustomerId, SubTotal, DiscountTotal, GrandTotal, AmountPaid, ChangeReturned, PaymentMethod)
                        OUTPUT INSERTED.SaleId
                        VALUES (@InvoiceNo, @SaleDate, @CashierId, @CustomerId, @SubTotal, @DiscountTotal, @GrandTotal, @AmountPaid, @ChangeReturned, @PaymentMethod)";

                using var cmd = new SqlCommand(insertSale, conn, tx);
                cmd.Parameters.AddWithValue("@InvoiceNo", sale.InvoiceNo);
                cmd.Parameters.AddWithValue("@SaleDate", sale.SaleDate);
                cmd.Parameters.AddWithValue("@CashierId", sale.CashierId);
                cmd.Parameters.AddWithValue("@CustomerId", (object?)sale.CustomerId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SubTotal", sale.SubTotal);
                cmd.Parameters.AddWithValue("@DiscountTotal", sale.DiscountTotal);
                cmd.Parameters.AddWithValue("@GrandTotal", sale.GrandTotal);
                cmd.Parameters.AddWithValue("@AmountPaid", sale.AmountPaid);
                cmd.Parameters.AddWithValue("@ChangeReturned", sale.ChangeReturned);
                cmd.Parameters.AddWithValue("@PaymentMethod", sale.PaymentMethod);

                int saleId = (int)cmd.ExecuteScalar();

                const string insertItem = @"INSERT INTO SaleItems (SaleId, ProductId, UnitPrice, Quantity, Discount)
                                             VALUES (@SaleId, @ProductId, @UnitPrice, @Quantity, @Discount)";
                const string decrementStock = @"UPDATE Products SET QuantityInStock = QuantityInStock - @Qty WHERE ProductId=@ProductId";

                foreach (var item in items)
                {
                    using var itemCmd = new SqlCommand(insertItem, conn, tx);
                    itemCmd.Parameters.AddWithValue("@SaleId", saleId);
                    itemCmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                    itemCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                    itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    itemCmd.Parameters.AddWithValue("@Discount", item.Discount);
                    itemCmd.ExecuteNonQuery();

                    using var stockCmd = new SqlCommand(decrementStock, conn, tx);
                    stockCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                    stockCmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                    stockCmd.ExecuteNonQuery();
                }

                tx.Commit();
                return saleId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static string GenerateInvoiceNo()
        {
            // Simple date-based invoice numbering; adjust to your own numbering scheme as needed.
            const string sql = "SELECT COUNT(*) FROM Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)";
            var count = Convert.ToInt32(DBHelper.ExecuteScalar(sql) ?? 0);
            return $"INV-{DateTime.Now:yyyyMMdd}-{(count + 1):D4}";
        }

        public static List<SalesReportRow> GetSalesReport(DateTime from, DateTime to)
        {
            const string sql = @"SELECT s.InvoiceNo, s.SaleDate, u.FullName AS CashierName, c.CustomerName, s.GrandTotal, s.PaymentMethod
                                  FROM Sales s
                                  LEFT JOIN Users u ON s.CashierId = u.UserId
                                  LEFT JOIN Customers c ON s.CustomerId = c.CustomerId
                                  WHERE s.SaleDate BETWEEN @From AND @To
                                  ORDER BY s.SaleDate DESC";

            var dt = DBHelper.ExecuteQuery(sql,
                new SqlParameter("@From", from),
                new SqlParameter("@To", to));

            var list = new List<SalesReportRow>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SalesReportRow
                {
                    InvoiceNo = row["InvoiceNo"].ToString() ?? "",
                    SaleDate = Convert.ToDateTime(row["SaleDate"]),
                    CashierName = row["CashierName"]?.ToString() ?? "",
                    CustomerName = row["CustomerName"]?.ToString() ?? "Walk-in",
                    GrandTotal = Convert.ToDecimal(row["GrandTotal"]),
                    PaymentMethod = row["PaymentMethod"].ToString() ?? ""
                });
            }
            return list;
        }

        public static List<StockLevelReportRow> GetStockReport()
        {
            const string sql = @"SELECT p.ProductName, c.CategoryName, p.QuantityInStock, p.ReorderLevel,
                                         (p.QuantityInStock * p.PurchasePrice) AS StockValue
                                  FROM Products p
                                  LEFT JOIN Categories c ON p.CategoryId = c.CategoryId
                                  WHERE p.IsActive = 1
                                  ORDER BY p.QuantityInStock ASC";

            var dt = DBHelper.ExecuteQuery(sql);
            var list = new List<StockLevelReportRow>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new StockLevelReportRow
                {
                    ProductName = row["ProductName"].ToString() ?? "",
                    CategoryName = row["CategoryName"]?.ToString() ?? "",
                    QuantityInStock = Convert.ToInt32(row["QuantityInStock"]),
                    ReorderLevel = Convert.ToInt32(row["ReorderLevel"]),
                    StockValue = Convert.ToDecimal(row["StockValue"])
                });
            }
            return list;
        }
    }
}
