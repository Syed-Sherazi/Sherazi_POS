using System.Data;
using System.Data.SqlClient;
using SuperStorePOS.Models;

namespace SuperStorePOS.DataAccess
{
    public static class ExpenseDAL
    {
        public static List<Expense> GetByDateRange(DateTime from, DateTime to)
        {
            const string sql = @"SELECT ExpenseId, ExpenseDate, Category, Description, Amount
                                  FROM Expenses WHERE ExpenseDate BETWEEN @From AND @To ORDER BY ExpenseDate DESC";
            var dt = DBHelper.ExecuteQuery(sql, new SqlParameter("@From", from), new SqlParameter("@To", to));
            var list = new List<Expense>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Expense
                {
                    ExpenseId = Convert.ToInt32(row["ExpenseId"]),
                    ExpenseDate = Convert.ToDateTime(row["ExpenseDate"]),
                    Category = row["Category"].ToString() ?? "",
                    Description = row["Description"]?.ToString() ?? "",
                    Amount = Convert.ToDecimal(row["Amount"])
                });
            }
            return list;
        }

        public static void Insert(Expense e)
        {
            const string sql = @"INSERT INTO Expenses (ExpenseDate, Category, Description, Amount)
                                  VALUES (@Date, @Category, @Description, @Amount)";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Date", e.ExpenseDate),
                new SqlParameter("@Category", e.Category),
                new SqlParameter("@Description", e.Description),
                new SqlParameter("@Amount", e.Amount));
        }

        public static void Delete(int expenseId) =>
            DBHelper.ExecuteNonQuery("DELETE FROM Expenses WHERE ExpenseId=@Id", new SqlParameter("@Id", expenseId));
    }
}
