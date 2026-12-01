using System;
using System.Linq;
using System.Web.UI;

namespace YourWebFormsProject
{
    public partial class TripDetails : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["CurrentUser"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl));
                return;
            }

            if (!IsPostBack)
            {
                string bookingId = Request.QueryString["id"];
                LoadTrip(bookingId);
            }
        }

        private void LoadTrip(string bookingId)
        {
            var trip = !string.IsNullOrEmpty(bookingId)
                ? TripStore.GetTripById(bookingId)
                : TripStore.GetTrips().FirstOrDefault();

            if (trip == null)
            {
                trip = TripStore.GetTrips().FirstOrDefault();
            }

            if (trip == null)
            {
                Response.Redirect("MyTrips.aspx");
                return;
            }

            imgBanner.ImageUrl = trip.ImageUrl;
            litHotelName.Text = Server.HtmlEncode(trip.HotelName);
            litLocation.Text = Server.HtmlEncode(trip.Location ?? "India");

            litBookingId.Text = trip.BookingId;
            litNights.Text = trip.Nights.ToString();
            litGuests.Text = trip.Guests.ToString();
            litRooms.Text = trip.Rooms.ToString();

            litCheckIn.Text = trip.CheckIn;
            litCheckOut.Text = trip.CheckOut;

            litBaseRate.Text = string.Format("{0:N0}", trip.BaseRate);
            litCalcFormula.Text = $"{trip.Nights}N &times; {trip.Rooms} room";
            litSubTotal.Text = string.Format("{0:N0}", trip.SubTotal);
            litTax.Text = string.Format("{0:N0}", trip.GST);
            litTotal.Text = trip.TotalPrice;

            if (trip.Status == "Upcoming")
            {
                badgeStatus.Attributes["class"] = "yt-td-badge confirmed";
                litBadgeText.Text = "Confirmed";

                phPaymentMethodRow.Visible = true;
                litPaymentMethod.Text = trip.PaymentMethod ?? "Pay at hotel";
                litTotalLabel.Text = "Amount due at hotel";

                phUpcomingActions.Visible = true;
                phPastActions.Visible = false;
                phCancelledActions.Visible = false;
            }
            else if (trip.Status == "Past")
            {
                badgeStatus.Attributes["class"] = "yt-td-badge confirmed";
                litBadgeText.Text = "Confirmed";

                phPaymentMethodRow.Visible = false;
                litTotalLabel.Text = "Total paid";

                phUpcomingActions.Visible = false;
                phPastActions.Visible = true;
                phCancelledActions.Visible = false;
            }
            else
            {
                badgeStatus.Attributes["class"] = "yt-td-badge cancelled";
                litBadgeText.Text = "Cancelled";

                phPaymentMethodRow.Visible = false;
                litTotalLabel.Text = "Total paid";

                phUpcomingActions.Visible = false;
                phPastActions.Visible = false;
                phCancelledActions.Visible = true;
            }
        }

        protected void btnCancelBooking_Click(object sender, EventArgs e)
        {
            string bookingId = litBookingId.Text;
            TripStore.CancelTrip(bookingId);
            LoadTrip(bookingId);
        }
    }
}
