using System;
using System.Data.SqlClient;
using Yatrikapp;

namespace YourWebFormsProject
{
    public class UserAccount
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Password { get; set; }
        public string Location { get; set; } = "India";
        public string Status { get; set; } = "Active";
    }

    public static class UserStore
    {
        public static bool Register(UserAccount user)
        {
            string normalizedEmail = (user.Email ?? "").Trim().ToLower();
            using (var con = DbHelper.GetOpenConnection())
            {
                string checkSql = "SELECT COUNT(*) FROM Users WHERE LOWER(Email) = @Email";
                using (var checkCmd = new SqlCommand(checkSql, con))
                {
                    checkCmd.Parameters.AddWithValue("@Email", normalizedEmail);
                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (exists > 0) return false;
                }

                string insertSql = @"INSERT INTO Users (FullName, Email, Password, Mobile, Location, Status, CreatedAt)
                                     VALUES (@FullName, @Email, @Password, @Mobile, @Location, 'Active', GETDATE());
                                     SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(insertSql, con))
                {
                    cmd.Parameters.AddWithValue("@FullName", (user.FullName ?? "").Trim());
                    cmd.Parameters.AddWithValue("@Email", normalizedEmail);
                    cmd.Parameters.AddWithValue("@Password", user.Password ?? "");
                    cmd.Parameters.AddWithValue("@Mobile", string.IsNullOrWhiteSpace(user.Mobile) ? (object)DBNull.Value : user.Mobile.Trim());
                    cmd.Parameters.AddWithValue("@Location", string.IsNullOrWhiteSpace(user.Location) ? "India" : user.Location.Trim());
                    object newId = cmd.ExecuteScalar();
                    if (newId != null && newId != DBNull.Value)
                    {
                        user.UserId = Convert.ToInt32(newId);
                    }
                    user.Email = normalizedEmail;
                    return true;
                }
            }
        }

        public static UserAccount Validate(string email, string password)
        {
            string normalizedEmail = (email ?? "").Trim().ToLower();
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT UserId, FullName, Email, Mobile, Password, Location, Status
                               FROM Users
                               WHERE LOWER(Email) = @Email AND Password = @Password AND Status = 'Active'";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", normalizedEmail);
                    cmd.Parameters.AddWithValue("@Password", password ?? "");
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapUser(reader);
                        }
                    }
                }
            }
            return null;
        }

        public static UserAccount GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            string normalizedEmail = email.Trim().ToLower();
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT UserId, FullName, Email, Mobile, Password, Location, Status
                               FROM Users
                               WHERE LOWER(Email) = @Email";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", normalizedEmail);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapUser(reader);
                        }
                    }
                }
            }
            return null;
        }

        public static void SaveOrUpdate(UserAccount user)
        {
            if (user == null) return;
            string normalizedEmail = (user.Email ?? "").Trim().ToLower();

            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = user.UserId > 0
                    ? @"UPDATE Users
                        SET FullName = @FullName, Email = @Email, Mobile = @Mobile, Location = @Location
                        WHERE UserId = @UserId"
                    : @"UPDATE Users
                        SET FullName = @FullName, Mobile = @Mobile, Location = @Location
                        WHERE LOWER(Email) = @Email";

                using (var cmd = new SqlCommand(sql, con))
                {
                    if (user.UserId > 0)
                    {
                        cmd.Parameters.AddWithValue("@UserId", user.UserId);
                    }
                    cmd.Parameters.AddWithValue("@FullName", (user.FullName ?? "").Trim());
                    cmd.Parameters.AddWithValue("@Email", normalizedEmail);
                    cmd.Parameters.AddWithValue("@Mobile", string.IsNullOrWhiteSpace(user.Mobile) ? (object)DBNull.Value : user.Mobile.Trim());
                    cmd.Parameters.AddWithValue("@Location", string.IsNullOrWhiteSpace(user.Location) ? "India" : user.Location.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static UserAccount MapUser(SqlDataReader reader)
        {
            return new UserAccount
            {
                UserId = Convert.ToInt32(reader["UserId"]),
                FullName = DbHelper.SafeString(reader["FullName"]),
                Email = DbHelper.SafeString(reader["Email"]),
                Mobile = DbHelper.SafeString(reader["Mobile"]),
                Password = DbHelper.SafeString(reader["Password"]),
                Location = DbHelper.SafeString(reader["Location"], "India"),
                Status = DbHelper.SafeString(reader["Status"], "Active")
            };
        }
    }
}
