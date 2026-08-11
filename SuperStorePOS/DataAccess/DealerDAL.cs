using System.Data;
using System.Data.SqlClient;
using SuperStorePOS.Models;

namespace SuperStorePOS.DataAccess
{
    public static class DealerDAL
    {
        public static List<Dealer> GetAll(string? search = null)
        {
            const string sql = @"SELECT DealerId, DealerName, Address, Contact, Balance
                                  FROM Dealers
                                  WHERE (@Search IS NULL OR DealerName LIKE '%' + @Search + '%')
                                  ORDER BY DealerName";
            var dt = DBHelper.ExecuteQuery(sql, new SqlParameter("@Search", (object?)search ?? DBNull.Value));
            var list = new List<Dealer>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Dealer
                {
                    DealerId = Convert.ToInt32(row["DealerId"]),
                    DealerName = row["DealerName"].ToString() ?? "",
                    Address = row["Address"]?.ToString() ?? "",
                    Contact = row["Contact"]?.ToString() ?? "",
                    Balance = Convert.ToDecimal(row["Balance"])
                });
            }
            return list;
        }

        public static void Insert(Dealer d)
        {
            const string sql = @"INSERT INTO Dealers (DealerName, Address, Contact, Balance)
                                  VALUES (@Name, @Address, @Contact, @Balance)";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Name", d.DealerName),
                new SqlParameter("@Address", d.Address),
                new SqlParameter("@Contact", d.Contact),
                new SqlParameter("@Balance", d.Balance));
        }

        public static void Update(Dealer d)
        {
            const string sql = @"UPDATE Dealers SET DealerName=@Name, Address=@Address, Contact=@Contact,
                                  Balance=@Balance WHERE DealerId=@Id";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Name", d.DealerName),
                new SqlParameter("@Address", d.Address),
                new SqlParameter("@Contact", d.Contact),
                new SqlParameter("@Balance", d.Balance),
                new SqlParameter("@Id", d.DealerId));
        }

        public static void Delete(int dealerId) =>
            DBHelper.ExecuteNonQuery("DELETE FROM Dealers WHERE DealerId=@Id", new SqlParameter("@Id", dealerId));

        public static List<DealerLedgerEntry> GetLedger(int dealerId)
        {
            const string sql = @"SELECT LedgerId, DealerId, EntryDate, Description, Debit, Credit
                                  FROM DealerLedger WHERE DealerId=@DealerId ORDER BY EntryDate DESC";
            var dt = DBHelper.ExecuteQuery(sql, new SqlParameter("@DealerId", dealerId));
            var list = new List<DealerLedgerEntry>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DealerLedgerEntry
                {
                    LedgerId = Convert.ToInt32(row["LedgerId"]),
                    DealerId = Convert.ToInt32(row["DealerId"]),
                    EntryDate = Convert.ToDateTime(row["EntryDate"]),
                    Description = row["Description"].ToString() ?? "",
                    Debit = Convert.ToDecimal(row["Debit"]),
                    Credit = Convert.ToDecimal(row["Credit"])
                });
            }
            return list;
        }

        /// <summary>Adds a ledger entry and updates the dealer's running balance in one transaction.</summary>
        public static void AddLedgerEntry(DealerLedgerEntry entry)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                using var cmd = new SqlCommand(@"INSERT INTO DealerLedger (DealerId, EntryDate, Description, Debit, Credit)
                                                  VALUES (@DealerId, @Date, @Desc, @Debit, @Credit)", conn, tx);
                cmd.Parameters.AddWithValue("@DealerId", entry.DealerId);
                cmd.Parameters.AddWithValue("@Date", entry.EntryDate);
                cmd.Parameters.AddWithValue("@Desc", entry.Description);
                cmd.Parameters.AddWithValue("@Debit", entry.Debit);
                cmd.Parameters.AddWithValue("@Credit", entry.Credit);
                cmd.ExecuteNonQuery();

                using var balCmd = new SqlCommand("UPDATE Dealers SET Balance = Balance + @Delta WHERE DealerId=@Id", conn, tx);
                balCmd.Parameters.AddWithValue("@Delta", entry.Debit - entry.Credit);
                balCmd.Parameters.AddWithValue("@Id", entry.DealerId);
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
