using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web;
using YourWebFormsProject;

namespace Yatrikapp
{
    [Serializable]
    public class HotelItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }
        public int Reviews { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public bool IsFullyBooked { get; set; }
        public bool IsSaved { get; set; }
        public string ShortLocation => !string.IsNullOrEmpty(Location) ? Location.Split(',')[0].Trim() : "";
    }

    public static class HotelStore
    {
        private static int? GetCurrentUserId()
        {
            var user = HttpContext.Current?.Session?["CurrentUser"] as UserAccount;
            return (user != null && user.UserId > 0) ? user.UserId : (int?)null;
        }

        public static List<HotelItem> GetHotels(int? userId = null)
        {
            int? uid = userId ?? GetCurrentUserId();
            var list = new List<HotelItem>();

            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT h.HotelId, h.Name, h.Category, h.City, h.State, h.Location, h.Description,
                                      h.Price, h.Rating, h.ReviewsCount, h.ImageUrl, h.IsFullyBooked,
                                      CASE WHEN s.SavedId IS NOT NULL THEN 1 ELSE 0 END AS IsSaved
                               FROM Hotels h
                               LEFT JOIN SavedHotels s ON h.HotelId = s.HotelId AND s.UserId = @UserId
                               ORDER BY h.Rating DESC, h.Price ASC";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", uid.HasValue ? (object)uid.Value : -1);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapHotel(reader));
                        }
                    }
                }
            }
            return list;
        }

        public static HotelItem GetHotelById(int id, int? userId = null)
        {
            int? uid = userId ?? GetCurrentUserId();
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT h.HotelId, h.Name, h.Category, h.City, h.State, h.Location, h.Description,
                                      h.Price, h.Rating, h.ReviewsCount, h.ImageUrl, h.IsFullyBooked,
                                      CASE WHEN s.SavedId IS NOT NULL THEN 1 ELSE 0 END AS IsSaved
                               FROM Hotels h
                               LEFT JOIN SavedHotels s ON h.HotelId = s.HotelId AND s.UserId = @UserId
                               WHERE h.HotelId = @HotelId";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@HotelId", id);
                    cmd.Parameters.AddWithValue("@UserId", uid.HasValue ? (object)uid.Value : -1);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapHotel(reader);
                        }
                    }
                }
            }
            return null;
        }

        public static List<HotelItem> GetSavedHotels(int? userId = null)
        {
            int? uid = userId ?? GetCurrentUserId();
            var list = new List<HotelItem>();
            if (!uid.HasValue) return list;

            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT h.HotelId, h.Name, h.Category, h.City, h.State, h.Location, h.Description,
                                      h.Price, h.Rating, h.ReviewsCount, h.ImageUrl, h.IsFullyBooked,
                                      CAST(1 AS BIT) AS IsSaved
                               FROM Hotels h
                               INNER JOIN SavedHotels s ON h.HotelId = s.HotelId
                               WHERE s.UserId = @UserId
                               ORDER BY s.SavedAt DESC";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", uid.Value);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapHotel(reader));
                        }
                    }
                }
            }
            return list;
        }

        public static void ToggleSaveHotel(int hotelId)
        {
            int? uid = GetCurrentUserId();
            if (uid.HasValue)
            {
                ToggleSaveHotel(hotelId, uid.Value);
            }
        }

        public static void ToggleSaveHotel(int hotelId, int userId)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string checkSql = "SELECT COUNT(*) FROM SavedHotels WHERE UserId = @UserId AND HotelId = @HotelId";
                using (var cmd = new SqlCommand(checkSql, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@HotelId", hotelId);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    string actionSql = count > 0
                        ? "DELETE FROM SavedHotels WHERE UserId = @UserId AND HotelId = @HotelId"
                        : "INSERT INTO SavedHotels (UserId, HotelId, SavedAt) VALUES (@UserId, @HotelId, GETDATE())";

                    using (var actionCmd = new SqlCommand(actionSql, con))
                    {
                        actionCmd.Parameters.AddWithValue("@UserId", userId);
                        actionCmd.Parameters.AddWithValue("@HotelId", hotelId);
                        actionCmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public static void AddHotel(string name, string category, string city, string state, decimal price, bool available)
        {
            string loc = string.IsNullOrWhiteSpace(state) ? city : $"{city}, {state}";
            string defaultImg = "https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=600&q=80";

            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"INSERT INTO Hotels (Name, Category, City, State, Location, Description, Price, Rating, ReviewsCount, ImageUrl, IsFullyBooked, CreatedAt)
                               VALUES (@Name, @Category, @City, @State, @Location, @Description, @Price, 4.8, 10, @ImageUrl, @IsFullyBooked, GETDATE())";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Name", (name ?? "").Trim());
                    cmd.Parameters.AddWithValue("@Category", category ?? "Heritage");
                    cmd.Parameters.AddWithValue("@City", (city ?? "").Trim());
                    cmd.Parameters.AddWithValue("@State", string.IsNullOrWhiteSpace(state) ? (object)DBNull.Value : state.Trim());
                    cmd.Parameters.AddWithValue("@Location", loc);
                    cmd.Parameters.AddWithValue("@Description", $"Experience curated Indian hospitality at {name} in {loc}.");
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@ImageUrl", defaultImg);
                    cmd.Parameters.AddWithValue("@IsFullyBooked", !available);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateHotel(int id, string name, string category, string city, string state, decimal price, bool available)
        {
            string loc = string.IsNullOrWhiteSpace(state) ? city : $"{city}, {state}";

            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"UPDATE Hotels
                               SET Name = @Name, Category = @Category, City = @City, State = @State,
                                   Location = @Location, Price = @Price, IsFullyBooked = @IsFullyBooked
                               WHERE HotelId = @HotelId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@HotelId", id);
                    cmd.Parameters.AddWithValue("@Name", (name ?? "").Trim());
                    cmd.Parameters.AddWithValue("@Category", category ?? "Heritage");
                    cmd.Parameters.AddWithValue("@City", (city ?? "").Trim());
                    cmd.Parameters.AddWithValue("@State", string.IsNullOrWhiteSpace(state) ? (object)DBNull.Value : state.Trim());
                    cmd.Parameters.AddWithValue("@Location", loc);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@IsFullyBooked", !available);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteHotel(int id)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "DELETE FROM Hotels WHERE HotelId = @HotelId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@HotelId", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static HotelItem MapHotel(SqlDataReader reader)
        {
            string city = DbHelper.SafeString(reader["City"]);
            string state = DbHelper.SafeString(reader["State"]);
            string location = DbHelper.SafeString(reader["Location"]);
            if (string.IsNullOrEmpty(location))
            {
                location = string.IsNullOrEmpty(state) ? city : $"{city}, {state}";
            }

            return new HotelItem
            {
                Id = Convert.ToInt32(reader["HotelId"]),
                Name = DbHelper.SafeString(reader["Name"]),
                Category = DbHelper.SafeString(reader["Category"]),
                City = city,
                State = state,
                Location = location,
                Description = DbHelper.SafeString(reader["Description"]),
                Rating = reader["Rating"] == DBNull.Value ? 4.5 : Convert.ToDouble(reader["Rating"]),
                Reviews = reader["ReviewsCount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ReviewsCount"]),
                Price = Convert.ToDecimal(reader["Price"]),
                ImageUrl = DbHelper.SafeString(reader["ImageUrl"]),
                IsFullyBooked = reader["IsFullyBooked"] != DBNull.Value && Convert.ToBoolean(reader["IsFullyBooked"]),
                IsSaved = reader["IsSaved"] != DBNull.Value && Convert.ToBoolean(reader["IsSaved"])
            };
        }
    }
}
