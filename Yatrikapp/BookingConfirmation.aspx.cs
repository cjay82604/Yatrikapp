using System;
using System.Web.UI;

namespace YourWebFormsProject
{
    public partial class BookingConfirmation : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string bookingId = Request.QueryString["id"] ?? Session["LastBookingId"] as string;
                var trip = !string.IsNullOrEmpty(bookingId) ? TripStore.GetTripById(bookingId) : null;

                if (trip != null)
                {
                    litBookingId.Text = Server.HtmlEncode(trip.BookingId);
                    litEmail.Text = Server.HtmlEncode(trip.Email);
                    litHotelName.Text = Server.HtmlEncode(trip.HotelName);
                    litCheckIn.Text = Server.HtmlEncode(trip.CheckIn);
                    litCheckOut.Text = Server.HtmlEncode(trip.CheckOut);
                    litAmountDue.Text = Server.HtmlEncode(trip.TotalPrice);
                }
                else
                {
                    litBookingId.Text = Server.HtmlEncode(Session["LastBookingId"] as string ?? "YT-7470");
                    litEmail.Text = Server.HtmlEncode(Session["ConfirmedEmail"] as string ?? "j@gmail.com");
                    litHotelName.Text = Server.HtmlEncode(Session["ConfirmedHotel"] as string ?? "Rann Desert Camp");
                    litCheckIn.Text = Server.HtmlEncode(Session["ConfirmedCheckIn"] as string ?? DateTime.Today.ToString("yyyy-MM-dd"));
                    litCheckOut.Text = Server.HtmlEncode(Session["ConfirmedCheckOut"] as string ?? DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"));
                    litAmountDue.Text = Server.HtmlEncode(Session["ConfirmedTotal"] as string ?? "13,440");
                }
            }
        }
    }
}
