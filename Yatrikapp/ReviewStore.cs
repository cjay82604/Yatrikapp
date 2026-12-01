using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Yatrikapp
{
    [Serializable]
    public class ReviewItem
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public int? UserId { get; set; }
        public string AuthorName { get; set; }
        public string GuestEmail { get; set; }
        public string AvatarInitial => !string.IsNullOrEmpty(AuthorName) ? AuthorName[0].ToString().ToUpper() : "U";
        public string Date { get; set; }
        public int Rating { get; set; }
        public string HotelName { get; set; }
        public string Location { get; set; }
        public string ReviewText { get; set; }
        public int HelpfulCount { get; set; }
        public bool IsApproved { get; set; } = true;
    }

    public static class ReviewStore
    {
        public static List<ReviewItem> GetReviews()
        {
            var list = new List<ReviewItem>();
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT r.ReviewId, r.HotelId, r.UserId, r.GuestName, r.GuestEmail,
                                      r.Rating, r.Comment, r.Status, r.HelpfulCount, r.ReviewDate,
                                      h.Name AS HotelName, h.City AS HotelCity, h.Location AS HotelLocation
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
                        string status = DbHelper.SafeString(reader["Status"], "Published");
                        string city = DbHelper.SafeString(reader["HotelCity"]);
                        if (string.IsNullOrEmpty(city))
                        {
                            city = DbHelper.SafeString(reader["HotelLocation"]).Split(',')[0].Trim();
                        }

                        list.Add(new ReviewItem
                        {
                            Id = Convert.ToInt32(reader["ReviewId"]),
                            HotelId = Convert.ToInt32(reader["HotelId"]),
                            UserId = reader["UserId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["UserId"]),
                            AuthorName = DbHelper.SafeString(reader["GuestName"]),
                            GuestEmail = DbHelper.SafeString(reader["GuestEmail"]),
                            Date = reviewDate.ToString("yyyy-MM-dd"),
                            Rating = Convert.ToInt32(reader["Rating"]),
                            HotelName = DbHelper.SafeString(reader["HotelName"]),
                            Location = city,
                            ReviewText = DbHelper.SafeString(reader["Comment"]),
                            HelpfulCount = reader["HelpfulCount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["HelpfulCount"]),
                            IsApproved = status.Equals("Published", StringComparison.OrdinalIgnoreCase)
                        });
                    }
                }
            }
            return list;
        }

        public static void AddReview(ReviewItem rev)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                int hotelId = rev.HotelId;
                if (hotelId <= 0)
                {
                    string findHotelSql = "SELECT TOP 1 HotelId FROM Hotels WHERE Name = @Name";
                    using (var findCmd = new SqlCommand(findHotelSql, con))
                    {
                        findCmd.Parameters.AddWithValue("@Name", (rev.HotelName ?? "").Trim());
                        object found = findCmd.ExecuteScalar();
                        hotelId = (found != null && found != DBNull.Value) ? Convert.ToInt32(found) : 1;
                    }
                }

                string sql = @"INSERT INTO Reviews (HotelId, UserId, GuestName, GuestEmail, Rating, Comment, Status, HelpfulCount, ReviewDate)
                               VALUES (@HotelId, @UserId, @GuestName, @GuestEmail, @Rating, @Comment, 'Pending', 0, GETDATE())";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@HotelId", hotelId);
                    cmd.Parameters.AddWithValue("@UserId", rev.UserId.HasValue && rev.UserId.Value > 0 ? (object)rev.UserId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@GuestName", (rev.AuthorName ?? "Guest").Trim());
                    cmd.Parameters.AddWithValue("@GuestEmail", string.IsNullOrWhiteSpace(rev.GuestEmail) ? (object)DBNull.Value : rev.GuestEmail.Trim().ToLower());
                    cmd.Parameters.AddWithValue("@Rating", rev.Rating < 1 || rev.Rating > 5 ? 5 : rev.Rating);
                    cmd.Parameters.AddWithValue("@Comment", (rev.ReviewText ?? "").Trim());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ApproveReview(int id)
        {
            AdminStore.UpdateReviewStatus(id, "Published");
        }

        public static void IncrementHelpful(int id)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "UPDATE Reviews SET HelpfulCount = ISNULL(HelpfulCount, 0) + 1 WHERE ReviewId = @ReviewId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ReviewId", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
