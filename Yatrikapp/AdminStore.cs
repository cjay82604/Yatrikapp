using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Yatrikapp
{
    [Serializable]
    public class AdminAccount
    {
        public int AdminId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Location { get; set; }
    }

    [Serializable]
    public class AdminBookingItem
    {
        public string Id { get; set; }
        public string GuestName { get; set; }
        public string Email { get; set; }
        public string HotelName { get; set; }
        public string Dates { get; set; }
        public string DateText => Dates;
        public int Guests { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }

        public string StatusClass
        {
            get
            {
                if (string.IsNullOrEmpty(Status)) return "confirmed";
                string s = Status.ToLower();
                if (s.Contains("confirm")) return "confirmed";
                if (s.Contains("pending")) return "pending";
                if (s.Contains("cancel")) return "cancelled";
                return "completed";
            }
        }
    }

    [Serializable]
    public class AdminMessageItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public string SubmittedAt { get; set; }

        public string Initials
        {
            get
            {
                if (string.IsNullOrEmpty(Name)) return "U";
                var parts = Name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            }
        }
    }

    public static class AdminStore
    {
        public static AdminAccount ValidateAdmin(string email, string password)
        {
            string normalizedEmail = (email ?? "").Trim().ToLower();
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT AdminId, FullName, Email, Phone, Location
                               FROM Admins
                               WHERE LOWER(Email) = @Email AND Password = @Password";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", normalizedEmail);
                    cmd.Parameters.AddWithValue("@Password", password ?? "");
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new AdminAccount
                            {
                                AdminId = Convert.ToInt32(reader["AdminId"]),
                                FullName = DbHelper.SafeString(reader["FullName"]),
                                Email = DbHelper.SafeString(reader["Email"]),
                                Phone = DbHelper.SafeString(reader["Phone"]),
                                Location = DbHelper.SafeString(reader["Location"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static AdminAccount GetAdminByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "SELECT AdminId, FullName, Email, Phone, Location FROM Admins WHERE LOWER(Email) = @Email";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email.Trim().ToLower());
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new AdminAccount
                            {
                                AdminId = Convert.ToInt32(reader["AdminId"]),
                                FullName = DbHelper.SafeString(reader["FullName"]),
                                Email = DbHelper.SafeString(reader["Email"]),
                                Phone = DbHelper.SafeString(reader["Phone"]),
                                Location = DbHelper.SafeString(reader["Location"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static void UpdateAdminProfile(int adminId, string fullName, string email, string phone, string location)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"UPDATE Admins
                               SET FullName = @FullName, Email = @Email, Phone = @Phone, Location = @Location
                               WHERE AdminId = @AdminId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@AdminId", adminId);
                    cmd.Parameters.AddWithValue("@FullName", (fullName ?? "").Trim());
                    cmd.Parameters.AddWithValue("@Email", (email ?? "").Trim().ToLower());
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone.Trim());
                    cmd.Parameters.AddWithValue("@Location", string.IsNullOrWhiteSpace(location) ? (object)DBNull.Value : location.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static bool UpdateAdminPassword(string email, string currentPassword, string newPassword)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"UPDATE Admins
                               SET Password = @NewPassword
                               WHERE LOWER(Email) = @Email AND Password = @CurrentPassword";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", (email ?? "").Trim().ToLower());
                    cmd.Parameters.AddWithValue("@CurrentPassword", currentPassword ?? "");
                    cmd.Parameters.AddWithValue("@NewPassword", newPassword ?? "");
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static List<AdminBookingItem> GetBookings()
        {
            var list = new List<AdminBookingItem>();
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT b.BookingId, b.GuestName, b.GuestEmail, h.Name AS HotelName,
                                      b.CheckInDate, b.CheckOutDate, b.Guests, b.TotalAmount, b.Status
                               FROM Bookings b
                               INNER JOIN Hotels h ON b.HotelId = h.HotelId
                               ORDER BY b.BookingDate DESC";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime checkIn = Convert.ToDateTime(reader["CheckInDate"]);
                        DateTime checkOut = Convert.ToDateTime(reader["CheckOutDate"]);
                        list.Add(new AdminBookingItem
                        {
                            Id = DbHelper.SafeString(reader["BookingId"]),
                            GuestName = DbHelper.SafeString(reader["GuestName"]),
                            Email = DbHelper.SafeString(reader["GuestEmail"]),
                            HotelName = DbHelper.SafeString(reader["HotelName"]),
                            Dates = $"{checkIn:yyyy-MM-dd}\n→ {checkOut:yyyy-MM-dd}",
                            Guests = reader["Guests"] == DBNull.Value ? 2 : Convert.ToInt32(reader["Guests"]),
                            Amount = Convert.ToDecimal(reader["TotalAmount"]),
                            Status = DbHelper.SafeString(reader["Status"], "Confirmed")
                        });
                    }
                }
            }
            return list;
        }

        public static void ConfirmBooking(string id)
        {
            UpdateBookingStatus(id, "Confirmed");
        }

        public static void CancelBooking(string id)
        {
            UpdateBookingStatus(id, "Cancelled");
        }

        private static void UpdateBookingStatus(string id, string status)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "UPDATE Bookings SET Status = @Status WHERE BookingId = @BookingId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@BookingId", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static decimal GetTotalRevenue()
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "SELECT ISNULL(SUM(TotalAmount), 0) FROM Bookings WHERE Status <> 'Cancelled'";
                using (var cmd = new SqlCommand(sql, con))
                {
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        public static int GetTotalBookingsCount()
        {
            return ExecuteBookingCount("SELECT COUNT(*) FROM Bookings");
        }

        public static int GetConfirmedCount()
        {
            return ExecuteBookingCount("SELECT COUNT(*) FROM Bookings WHERE Status = 'Confirmed'");
        }

        public static int GetPendingCount()
        {
            return ExecuteBookingCount("SELECT COUNT(*) FROM Bookings WHERE Status = 'Pending'");
        }

        public static int GetCancelledCount()
        {
            return ExecuteBookingCount("SELECT COUNT(*) FROM Bookings WHERE Status = 'Cancelled'");
        }

        private static int ExecuteBookingCount(string sql)
        {
            using (var con = DbHelper.GetOpenConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static List<AdminUserItem> GetAdminUsers()
        {
            var list = new List<AdminUserItem>();
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT u.FullName, u.Email, u.Mobile, u.Location, u.CreatedAt, u.Status,
                                      (SELECT COUNT(*) FROM Bookings b
                                       WHERE b.UserId = u.UserId OR LOWER(b.GuestEmail) = LOWER(u.Email)) AS BookingsCount
                               FROM Users u
                               ORDER BY u.CreatedAt DESC";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime joined = reader["CreatedAt"] == DBNull.Value
                            ? DateTime.Today
                            : Convert.ToDateTime(reader["CreatedAt"]);

                        list.Add(new AdminUserItem
                        {
                            FullName = DbHelper.SafeString(reader["FullName"]),
                            Email = DbHelper.SafeString(reader["Email"]),
                            Phone = DbHelper.SafeString(reader["Mobile"], "—"),
                            City = DbHelper.SafeString(reader["Location"], "India"),
                            JoinedDate = joined.ToString("yyyy-MM-dd"),
                            BookingsCount = Convert.ToInt32(reader["BookingsCount"]),
                            Status = DbHelper.SafeString(reader["Status"], "Active")
                        });
                    }
                }
            }
            return list;
        }

        public static void ToggleUserStatus(string email)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"UPDATE Users
                               SET Status = CASE WHEN Status = 'Active' THEN 'Inactive' ELSE 'Active' END
                               WHERE LOWER(Email) = @Email";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", (email ?? "").Trim().ToLower());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteUser(string email)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "DELETE FROM Users WHERE LOWER(Email) = @Email";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", (email ?? "").Trim().ToLower());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<AdminReviewItem> GetAdminReviews()
        {
            var list = new List<AdminReviewItem>();
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT r.ReviewId, r.GuestName, r.GuestEmail, r.ReviewDate, h.Name AS HotelName,
                                      r.Rating, r.Comment, r.Status
                               FROM Reviews r
                               INNER JOIN Hotels h ON r.HotelId = h.HotelId
                               ORDER BY r.ReviewDate DESC, r.ReviewId DESC";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime reviewDate = reader["ReviewDate"] == DBNull.Value
                            ? DateTime.Today
                            : Convert.ToDateTime(reader["ReviewDate"]);

                        list.Add(new AdminReviewItem
                        {
                            Id = Convert.ToInt32(reader["ReviewId"]),
                            GuestName = DbHelper.SafeString(reader["GuestName"]),
                            Email = DbHelper.SafeString(reader["GuestEmail"]),
                            ReviewDate = reviewDate.ToString("yyyy-MM-dd"),
                            HotelName = DbHelper.SafeString(reader["HotelName"]),
                            Rating = Convert.ToInt32(reader["Rating"]),
                            Comment = DbHelper.SafeString(reader["Comment"]),
                            Status = DbHelper.SafeString(reader["Status"], "Published")
                        });
                    }
                }
            }
            return list;
        }

        public static void UpdateReviewStatus(int reviewId, string status)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "UPDATE Reviews SET Status = @Status WHERE ReviewId = @ReviewId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@ReviewId", reviewId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteReview(int reviewId)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "DELETE FROM Reviews WHERE ReviewId = @ReviewId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ReviewId", reviewId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SaveContactMessage(string name, string email, string phone, string subject, string message)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"INSERT INTO ContactMessages (Name, Email, Phone, Subject, Message, Status, SubmittedAt)
                               VALUES (@Name, @Email, @Phone, @Subject, @Message, 'Unread', GETDATE())";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Name", (name ?? "").Trim());
                    cmd.Parameters.AddWithValue("@Email", (email ?? "").Trim().ToLower());
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone.Trim());
                    cmd.Parameters.AddWithValue("@Subject", string.IsNullOrWhiteSpace(subject) ? (object)DBNull.Value : subject.Trim());
                    cmd.Parameters.AddWithValue("@Message", (message ?? "").Trim());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<AdminMessageItem> GetContactMessages()
        {
            var list = new List<AdminMessageItem>();
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT MessageId, Name, Email, Phone, Subject, Message, Status, SubmittedAt
                               FROM ContactMessages
                               ORDER BY SubmittedAt DESC, MessageId DESC";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime submitted = reader["SubmittedAt"] == DBNull.Value
                            ? DateTime.Now
                            : Convert.ToDateTime(reader["SubmittedAt"]);

                        list.Add(new AdminMessageItem
                        {
                            Id = Convert.ToInt32(reader["MessageId"]),
                            Name = DbHelper.SafeString(reader["Name"]),
                            Email = DbHelper.SafeString(reader["Email"]),
                            Phone = DbHelper.SafeString(reader["Phone"], "—"),
                            Subject = DbHelper.SafeString(reader["Subject"], "General enquiry"),
                            Message = DbHelper.SafeString(reader["Message"]),
                            Status = DbHelper.SafeString(reader["Status"], "Unread"),
                            SubmittedAt = submitted.ToString("yyyy-MM-dd HH:mm")
                        });
                    }
                }
            }
            return list;
        }

        public static void UpdateContactMessageStatus(int messageId, string status)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "UPDATE ContactMessages SET Status = @Status WHERE MessageId = @MessageId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@MessageId", messageId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteContactMessage(int messageId)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "DELETE FROM ContactMessages WHERE MessageId = @MessageId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MessageId", messageId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
