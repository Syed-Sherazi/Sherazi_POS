using System.Data;
using System.Data.SqlClient;
using SuperStorePOS.Models;

namespace SuperStorePOS.DataAccess
{
    public static class ProductDAL
    {
        public static List<Product> GetAll(string? search = null)
        {
            string sql = @"SELECT p.ProductId, p.Barcode, p.ProductName, p.ProductNameUrdu, p.PackSize, p.CategoryId, c.CategoryName,
                                   p.PurchasePrice, p.SalePrice, p.QuantityInStock, p.ReorderLevel, p.IsActive
                            FROM Products p
                            LEFT JOIN Categories c ON p.CategoryId = c.CategoryId
                            WHERE (@Search IS NULL OR p.ProductName LIKE '%' + @Search + '%' OR p.Barcode LIKE '%' + @Search + '%' OR p.ProductNameUrdu LIKE '%' + @Search + '%')
                            ORDER BY p.ProductName";

            var dt = DBHelper.ExecuteQuery(sql, new SqlParameter("@Search", (object?)search ?? DBNull.Value));
            var list = new List<Product>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapProduct(row));
            return list;
        }

        public static Product? GetByBarcode(string barcode)
        {
            const string sql = @"SELECT p.ProductId, p.Barcode, p.ProductName, p.ProductNameUrdu, p.PackSize, p.CategoryId, c.CategoryName,
                                         p.PurchasePrice, p.SalePrice, p.QuantityInStock, p.ReorderLevel, p.IsActive
                                  FROM Products p
                                  LEFT JOIN Categories c ON p.CategoryId = c.CategoryId
                                  WHERE p.Barcode = @Barcode AND p.IsActive = 1";
            var dt = DBHelper.ExecuteQuery(sql, new SqlParameter("@Barcode", barcode));
            return dt.Rows.Count == 0 ? null : MapProduct(dt.Rows[0]);
        }

        private static Product MapProduct(DataRow row) => new Product
        {
            ProductId = Convert.ToInt32(row["ProductId"]),
            Barcode = row["Barcode"].ToString() ?? "",
            ProductName = row["ProductName"].ToString() ?? "",
            ProductNameUrdu = row["ProductNameUrdu"]?.ToString() ?? "",
            PackSize = row["PackSize"]?.ToString() ?? "",
            CategoryId = row["CategoryId"] == DBNull.Value ? 0 : Convert.ToInt32(row["CategoryId"]),
            CategoryName = row["CategoryName"]?.ToString() ?? "",
            PurchasePrice = Convert.ToDecimal(row["PurchasePrice"]),
            SalePrice = Convert.ToDecimal(row["SalePrice"]),
            QuantityInStock = Convert.ToInt32(row["QuantityInStock"]),
            ReorderLevel = Convert.ToInt32(row["ReorderLevel"]),
            IsActive = Convert.ToBoolean(row["IsActive"])
        };

        public static void Insert(Product p)
        {
            const string sql = @"INSERT INTO Products (Barcode, ProductName, ProductNameUrdu, PackSize, CategoryId, PurchasePrice, SalePrice, QuantityInStock, ReorderLevel, IsActive)
                                  VALUES (@Barcode, @ProductName, @ProductNameUrdu, @PackSize, @CategoryId, @PurchasePrice, @SalePrice, @QuantityInStock, @ReorderLevel, @IsActive)";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Barcode", p.Barcode),
                new SqlParameter("@ProductName", p.ProductName),
                new SqlParameter("@ProductNameUrdu", p.ProductNameUrdu),
                new SqlParameter("@PackSize", p.PackSize),
                new SqlParameter("@CategoryId", p.CategoryId),
                new SqlParameter("@PurchasePrice", p.PurchasePrice),
                new SqlParameter("@SalePrice", p.SalePrice),
                new SqlParameter("@QuantityInStock", p.QuantityInStock),
                new SqlParameter("@ReorderLevel", p.ReorderLevel),
                new SqlParameter("@IsActive", p.IsActive));
        }

        public static void Update(Product p)
        {
            const string sql = @"UPDATE Products SET Barcode=@Barcode, ProductName=@ProductName, ProductNameUrdu=@ProductNameUrdu,
                                  PackSize=@PackSize, CategoryId=@CategoryId,
                                  PurchasePrice=@PurchasePrice, SalePrice=@SalePrice, QuantityInStock=@QuantityInStock,
                                  ReorderLevel=@ReorderLevel, IsActive=@IsActive WHERE ProductId=@ProductId";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Barcode", p.Barcode),
                new SqlParameter("@ProductName", p.ProductName),
                new SqlParameter("@ProductNameUrdu", p.ProductNameUrdu),
                new SqlParameter("@PackSize", p.PackSize),
                new SqlParameter("@CategoryId", p.CategoryId),
                new SqlParameter("@PurchasePrice", p.PurchasePrice),
                new SqlParameter("@SalePrice", p.SalePrice),
                new SqlParameter("@QuantityInStock", p.QuantityInStock),
                new SqlParameter("@ReorderLevel", p.ReorderLevel),
                new SqlParameter("@IsActive", p.IsActive),
                new SqlParameter("@ProductId", p.ProductId));
        }

        public static void Delete(int productId)
        {
            const string sql = "DELETE FROM Products WHERE ProductId=@ProductId";
            DBHelper.ExecuteNonQuery(sql, new SqlParameter("@ProductId", productId));
        }

        public static List<Category> GetAllCategories()
        {
            const string sql = "SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName";
            var dt = DBHelper.ExecuteQuery(sql);
            var list = new List<Category>();
            foreach (DataRow row in dt.Rows)
                list.Add(new Category { CategoryId = Convert.ToInt32(row["CategoryId"]), CategoryName = row["CategoryName"].ToString() ?? "" });
            return list;
        }

        public static void InsertCategory(string name) =>
            DBHelper.ExecuteNonQuery("INSERT INTO Categories (CategoryName) VALUES (@Name)", new SqlParameter("@Name", name));

        public static void DeleteCategory(int categoryId) =>
            DBHelper.ExecuteNonQuery("DELETE FROM Categories WHERE CategoryId=@Id", new SqlParameter("@Id", categoryId));
    }
}
