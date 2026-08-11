using System.Data;
using System.Data.SqlClient;
using SuperStorePOS.Helpers;
using SuperStorePOS.Models;

namespace SuperStorePOS.DataAccess
{
    public static class UserDAL
    {
        public static bool UsernameExists(string username)
        {
            const string sql = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
            var count = Convert.ToInt32(DBHelper.ExecuteScalar(sql, new SqlParameter("@Username", username)) ?? 0);
            return count > 0;
        }

        public static User? ValidateLogin(string username, string password)
        {
            // Fetch by username only - password is verified in C# since it's hashed with a per-user salt.
            const string sql = @"SELECT UserId, FullName, Username, Password, Role, IsActive
                                  FROM Users
                                  WHERE Username = @Username AND IsActive = 1";

            var dt = DBHelper.ExecuteQuery(sql, new SqlParameter("@Username", username));
            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            string storedPassword = row["Password"].ToString() ?? "";
            if (!PasswordHelper.Verify(password, storedPassword)) return null;

            return new User
            {
                UserId = Convert.ToInt32(row["UserId"]),
                FullName = row["FullName"].ToString() ?? "",
                Username = row["Username"].ToString() ?? "",
                Role = row["Role"].ToString() ?? "Cashier",
                IsActive = Convert.ToBoolean(row["IsActive"])
            };
        }

        public static List<User> GetAll()
        {
            const string sql = "SELECT UserId, FullName, Username, Role, IsActive FROM Users ORDER BY FullName";
            var dt = DBHelper.ExecuteQuery(sql);
            var list = new List<User>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new User
                {
                    UserId = Convert.ToInt32(row["UserId"]),
                    FullName = row["FullName"].ToString() ?? "",
                    Username = row["Username"].ToString() ?? "",
                    Role = row["Role"].ToString() ?? "",
                    IsActive = Convert.ToBoolean(row["IsActive"])
                });
            }
            return list;
        }

        public static void Insert(User u)
        {
            const string sql = @"INSERT INTO Users (FullName, Username, Password, Role, IsActive)
                                  VALUES (@FullName, @Username, @Password, @Role, @IsActive)";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@FullName", u.FullName),
                new SqlParameter("@Username", u.Username),
                new SqlParameter("@Password", PasswordHelper.Hash(u.Password)),
                new SqlParameter("@Role", u.Role),
                new SqlParameter("@IsActive", u.IsActive));
        }

        public static void Update(User u)
        {
            const string sql = @"UPDATE Users SET FullName=@FullName, Username=@Username,
                                  Role=@Role, IsActive=@IsActive WHERE UserId=@UserId";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@FullName", u.FullName),
                new SqlParameter("@Username", u.Username),
                new SqlParameter("@Role", u.Role),
                new SqlParameter("@IsActive", u.IsActive),
                new SqlParameter("@UserId", u.UserId));
        }

        public static void ResetPassword(int userId, string newPassword)
        {
            const string sql = "UPDATE Users SET Password=@Password WHERE UserId=@UserId";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Password", PasswordHelper.Hash(newPassword)),
                new SqlParameter("@UserId", userId));
        }

        public static void Delete(int userId)
        {
            const string sql = "DELETE FROM Users WHERE UserId=@UserId";
            DBHelper.ExecuteNonQuery(sql, new SqlParameter("@UserId", userId));
        }
    }
}
