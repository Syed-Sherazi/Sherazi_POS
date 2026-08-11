using System.Data;
using System.Data.SqlClient;
using SuperStorePOS.Models;

namespace SuperStorePOS.DataAccess
{
    public static class CustomerDAL
    {
        public static List<Customer> GetAll(string? search = null)
        {
            const string sql = @"SELECT CustomerId, CustomerName, ShopName, Address, Contact, Balance
                                  FROM Customers
                                  WHERE (@Search IS NULL OR CustomerName LIKE '%' + @Search + '%' OR ShopName LIKE '%' + @Search + '%')
                                  ORDER BY CustomerName";
            var dt = DBHelper.ExecuteQuery(sql, new SqlParameter("@Search", (object?)search ?? DBNull.Value));
            var list = new List<Customer>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Customer
                {
                    CustomerId = Convert.ToInt32(row["CustomerId"]),
                    CustomerName = row["CustomerName"].ToString() ?? "",
                    ShopName = row["ShopName"]?.ToString() ?? "",
                    Address = row["Address"]?.ToString() ?? "",
                    Contact = row["Contact"]?.ToString() ?? "",
                    Balance = Convert.ToDecimal(row["Balance"])
                });
            }
            return list;
        }

        public static void Insert(Customer c)
        {
            const string sql = @"INSERT INTO Customers (CustomerName, ShopName, Address, Contact, Balance)
                                  VALUES (@Name, @Shop, @Address, @Contact, @Balance)";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Name", c.CustomerName),
                new SqlParameter("@Shop", c.ShopName),
                new SqlParameter("@Address", c.Address),
                new SqlParameter("@Contact", c.Contact),
                new SqlParameter("@Balance", c.Balance));
        }

        public static void Update(Customer c)
        {
            const string sql = @"UPDATE Customers SET CustomerName=@Name, ShopName=@Shop, Address=@Address,
                                  Contact=@Contact, Balance=@Balance WHERE CustomerId=@Id";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Name", c.CustomerName),
                new SqlParameter("@Shop", c.ShopName),
                new SqlParameter("@Address", c.Address),
                new SqlParameter("@Contact", c.Contact),
                new SqlParameter("@Balance", c.Balance),
                new SqlParameter("@Id", c.CustomerId));
        }

        public static void Delete(int customerId) =>
            DBHelper.ExecuteNonQuery("DELETE FROM Customers WHERE CustomerId=@Id", new SqlParameter("@Id", customerId));
    }
}
