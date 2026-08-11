using System.Data;
using System.Data.SqlClient;
using SuperStorePOS.Models;

namespace SuperStorePOS.DataAccess
{
    public static class BankDAL
    {
        public static List<BankAccount> GetAllAccounts()
        {
            const string sql = "SELECT AccountId, BankName, AccountNo, AccountType, Balance FROM BankAccounts ORDER BY BankName";
            var dt = DBHelper.ExecuteQuery(sql);
            var list = new List<BankAccount>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BankAccount
                {
                    AccountId = Convert.ToInt32(row["AccountId"]),
                    BankName = row["BankName"].ToString() ?? "",
                    AccountNo = row["AccountNo"]?.ToString() ?? "",
                    AccountType = row["AccountType"]?.ToString() ?? "",
                    Balance = Convert.ToDecimal(row["Balance"])
                });
            }
            return list;
        }

        public static void InsertAccount(BankAccount a)
        {
            const string sql = @"INSERT INTO BankAccounts (BankName, AccountNo, AccountType, Balance)
                                  VALUES (@Bank, @AccNo, @Type, @Balance)";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Bank", a.BankName),
                new SqlParameter("@AccNo", a.AccountNo),
                new SqlParameter("@Type", a.AccountType),
                new SqlParameter("@Balance", a.Balance));
        }

        public static void DeleteAccount(int accountId) =>
            DBHelper.ExecuteNonQuery("DELETE FROM BankAccounts WHERE AccountId=@Id", new SqlParameter("@Id", accountId));

        public static List<BankTransaction> GetTransactions(int accountId)
        {
            const string sql = @"SELECT TransactionId, AccountId, TransactionDate, TransactionType, Amount, Description
                                  FROM BankTransactions WHERE AccountId=@AccountId ORDER BY TransactionDate DESC";
            var dt = DBHelper.ExecuteQuery(sql, new SqlParameter("@AccountId", accountId));
            var list = new List<BankTransaction>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BankTransaction
                {
                    TransactionId = Convert.ToInt32(row["TransactionId"]),
                    AccountId = Convert.ToInt32(row["AccountId"]),
                    TransactionDate = Convert.ToDateTime(row["TransactionDate"]),
                    TransactionType = row["TransactionType"].ToString() ?? "",
                    Amount = Convert.ToDecimal(row["Amount"]),
                    Description = row["Description"]?.ToString() ?? ""
                });
            }
            return list;
        }

        /// <summary>Records a deposit/withdrawal and updates the account balance in one transaction.</summary>
        public static void AddTransaction(BankTransaction t)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                using var cmd = new SqlCommand(@"INSERT INTO BankTransactions (AccountId, TransactionDate, TransactionType, Amount, Description)
                                                  VALUES (@AccountId, @Date, @Type, @Amount, @Desc)", conn, tx);
                cmd.Parameters.AddWithValue("@AccountId", t.AccountId);
                cmd.Parameters.AddWithValue("@Date", t.TransactionDate);
                cmd.Parameters.AddWithValue("@Type", t.TransactionType);
                cmd.Parameters.AddWithValue("@Amount", t.Amount);
                cmd.Parameters.AddWithValue("@Desc", t.Description);
                cmd.ExecuteNonQuery();

                decimal delta = t.TransactionType == "Deposit" ? t.Amount : -t.Amount;
                using var balCmd = new SqlCommand("UPDATE BankAccounts SET Balance = Balance + @Delta WHERE AccountId=@Id", conn, tx);
                balCmd.Parameters.AddWithValue("@Delta", delta);
                balCmd.Parameters.AddWithValue("@Id", t.AccountId);
                balCmd.ExecuteNonQuery();

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
