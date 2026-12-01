using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using Yatrikapp;

namespace YourWebFormsProject
{
    [Serializable]
    public class TripItem
    {
        public string BookingId { get; set; }
        public int HotelId { get; set; }
        public string HotelName { get; set; }
        public string Location { get; set; }
        public string Status { get; set; } // "Upcoming", "Past", "Cancelled"
        public string CheckIn { get; set; }
        public string CheckOut { get; set; }
        public int Nights { get; set; }
        public int Guests { get; set; }
        public int Rooms { get; set; }
        public decimal BaseRate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal GST { get; set; }
        public string TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public string ImageUrl { get; set; }
        public string Email { get; set; }
        public string DateRangeText { get; set; }
    }

    public static class TripStore
    {
        public static List<TripItem> GetTrips()
        {
            var user = HttpContext.Current?.Session?["CurrentUser"] as UserAccount;
            if (user == null)
            {
                return new List<TripItem>();
            }
            return GetTripsByUser(user.Email, user.UserId > 0 ? user.UserId : (int?)null);
        }

        public static List<TripItem> GetTripsByUser(string email, int? userId = null)
        {
            var list = new List<TripItem>();
            string normalizedEmail = (email ?? "").Trim().ToLower();

            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT b.BookingId, b.HotelId, b.GuestEmail, b.CheckInDate, b.CheckOutDate,
                                      b.Nights, b.Guests, b.Rooms, b.BaseRate, b.SubTotal, b.TaxAmount,
                                      b.TotalAmount, b.PaymentMethod, b.Status,
                                      h.Name AS HotelTitle, h.Location AS HotelLoc, h.ImageUrl AS HotelImg
                               FROM Bookings b
                               INNER JOIN Hotels h ON b.HotelId = h.HotelId
                               WHERE LOWER(b.GuestEmail) = @Email
                                  OR (@UserId IS NOT NULL AND b.UserId = @UserId)
                               ORDER BY b.BookingDate DESC";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", normalizedEmail);
                    cmd.Parameters.AddWithValue("@UserId", userId.HasValue ? (object)userId.Value : DBNull.Value);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapTrip(reader));
                        }
                    }
                }
            }
            return list;
        }

        public static bool CreateBooking(TripItem trip, int? userId = null, int hotelId = 1, string guestName = null, string guestPhone = null)
        {
            DateTime checkIn = DateTime.TryParse(trip.CheckIn, out var ci) ? ci : DateTime.Today;
            DateTime checkOut = DateTime.TryParse(trip.CheckOut, out var co) ? co : checkIn.AddDays(1);
            int nights = trip.Nights > 0 ? trip.Nights : Math.Max(1, (int)(checkOut - checkIn).TotalDays);
            int rooms = trip.Rooms > 0 ? trip.Rooms : 1;
            int guests = trip.Guests > 0 ? trip.Guests : 2;

            decimal totalAmount = 0;
            if (!string.IsNullOrEmpty(trip.TotalPrice))
            {
                string cleaned = trip.TotalPrice.Replace("₹", "").Replace(",", "").Trim();
                decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out totalAmount);
            }
            if (totalAmount <= 0)
            {
                totalAmount = trip.SubTotal + trip.GST;
            }

            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"INSERT INTO Bookings
                    (BookingId, UserId, HotelId, GuestName, GuestEmail, GuestPhone,
                     CheckInDate, CheckOutDate, Nights, Guests, Rooms,
                     BaseRate, SubTotal, TaxAmount, TotalAmount, PaymentMethod, Status, BookingDate)
                    VALUES
                    (@BookingId, @UserId, @HotelId, @GuestName, @GuestEmail, @GuestPhone,
                     @CheckInDate, @CheckOutDate, @Nights, @Guests, @Rooms,
                     @BaseRate, @SubTotal, @TaxAmount, @TotalAmount, @PaymentMethod, 'Confirmed', GETDATE())";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@BookingId", trip.BookingId);
                    cmd.Parameters.AddWithValue("@UserId", userId.HasValue && userId.Value > 0 ? (object)userId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@HotelId", hotelId);
                    cmd.Parameters.AddWithValue("@GuestName", string.IsNullOrWhiteSpace(guestName) ? (trip.HotelName ?? "Guest User") : guestName.Trim());
                    cmd.Parameters.AddWithValue("@GuestEmail", (trip.Email ?? "").Trim().ToLower());
                    cmd.Parameters.AddWithValue("@GuestPhone", string.IsNullOrWhiteSpace(guestPhone) ? (object)DBNull.Value : guestPhone.Trim());
                    cmd.Parameters.AddWithValue("@CheckInDate", checkIn.Date);
                    cmd.Parameters.AddWithValue("@CheckOutDate", checkOut.Date);
                    cmd.Parameters.AddWithValue("@Nights", nights);
                    cmd.Parameters.AddWithValue("@Guests", guests);
                    cmd.Parameters.AddWithValue("@Rooms", rooms);
                    cmd.Parameters.AddWithValue("@BaseRate", trip.BaseRate);
                    cmd.Parameters.AddWithValue("@SubTotal", trip.SubTotal);
                    cmd.Parameters.AddWithValue("@TaxAmount", trip.GST);
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    cmd.Parameters.AddWithValue("@PaymentMethod", string.IsNullOrWhiteSpace(trip.PaymentMethod) ? "Pay at hotel" : trip.PaymentMethod);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static void AddTrip(TripItem trip)
        {
            var user = HttpContext.Current?.Session?["CurrentUser"] as UserAccount;
            CreateBooking(trip, user?.UserId, trip.HotelId > 0 ? trip.HotelId : 1, user?.FullName, user?.Mobile);
        }

        public static TripItem GetTripById(string bookingId)
        {
            if (string.IsNullOrWhiteSpace(bookingId)) return null;

            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT b.BookingId, b.HotelId, b.GuestEmail, b.CheckInDate, b.CheckOutDate,
                                      b.Nights, b.Guests, b.Rooms, b.BaseRate, b.SubTotal, b.TaxAmount,
                                      b.TotalAmount, b.PaymentMethod, b.Status,
                                      h.Name AS HotelTitle, h.Location AS HotelLoc, h.ImageUrl AS HotelImg
                               FROM Bookings b
                               INNER JOIN Hotels h ON b.HotelId = h.HotelId
                               WHERE b.BookingId = @BookingId";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@BookingId", bookingId.Trim());
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapTrip(reader);
                        }
                    }
                }
            }
            return null;
        }

        public static bool CancelTrip(string bookingId)
        {
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = "UPDATE Bookings SET Status = 'Cancelled' WHERE BookingId = @BookingId AND Status <> 'Cancelled'";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@BookingId", bookingId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static decimal GetTotalSpentByUser(string email, int? userId = null)
        {
            string normalizedEmail = (email ?? "").Trim().ToLower();
            using (var con = DbHelper.GetOpenConnection())
            {
                string sql = @"SELECT ISNULL(SUM(TotalAmount), 0)
                               FROM Bookings
                               WHERE Status <> 'Cancelled'
                                 AND (LOWER(GuestEmail) = @Email OR (@UserId IS NOT NULL AND UserId = @UserId))";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", normalizedEmail);
                    cmd.Parameters.AddWithValue("@UserId", userId.HasValue ? (object)userId.Value : DBNull.Value);
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        private static TripItem MapTrip(SqlDataReader reader)
        {
            DateTime checkIn = Convert.ToDateTime(reader["CheckInDate"]);
            DateTime checkOut = Convert.ToDateTime(reader["CheckOutDate"]);
            string dbStatus = DbHelper.SafeString(reader["Status"], "Confirmed");

            string tripStatus;
            if (dbStatus.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                tripStatus = "Cancelled";
            }
            else if (checkOut.Date < DateTime.Today || dbStatus.Equals("Past", StringComparison.OrdinalIgnoreCase))
            {
                tripStatus = "Past";
            }
            else
            {
                tripStatus = "Upcoming";
            }

            string checkInStr = checkIn.ToString("yyyy-MM-dd");
            string checkOutStr = checkOut.ToString("yyyy-MM-dd");

            return new TripItem
            {
                BookingId = DbHelper.SafeString(reader["BookingId"]),
                HotelId = Convert.ToInt32(reader["HotelId"]),
                HotelName = DbHelper.SafeString(reader["HotelTitle"]),
                Location = DbHelper.SafeString(reader["HotelLoc"]),
                Status = tripStatus,
                CheckIn = checkInStr,
                CheckOut = checkOutStr,
                DateRangeText = $"{checkInStr} — {checkOutStr}",
                Nights = Convert.ToInt32(reader["Nights"]),
                Guests = reader["Guests"] == DBNull.Value ? 2 : Convert.ToInt32(reader["Guests"]),
                Rooms = reader["Rooms"] == DBNull.Value ? 1 : Convert.ToInt32(reader["Rooms"]),
                BaseRate = Convert.ToDecimal(reader["BaseRate"]),
                SubTotal = Convert.ToDecimal(reader["SubTotal"]),
                GST = Convert.ToDecimal(reader["TaxAmount"]),
                TotalPrice = Convert.ToDecimal(reader["TotalAmount"]).ToString("N0", new CultureInfo("en-IN")),
                PaymentMethod = DbHelper.SafeString(reader["PaymentMethod"], "Pay at hotel"),
                ImageUrl = DbHelper.SafeString(reader["HotelImg"]),
                Email = DbHelper.SafeString(reader["GuestEmail"])
            };
        }
    }
}
