using System;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using Yatrikapp;

namespace YourWebFormsProject
{
    public partial class Booking : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if (Session["CurrentUser"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl));
                return;
            }

            if (!IsPostBack)
            {
                pnlAlert.Visible = false;

                int hotelId = 2;
                if (int.TryParse(Request.QueryString["id"], out int id) && id > 0)
                {
                    hotelId = id;
                }

                lnkBack.NavigateUrl = "HotelDetails.aspx?id=" + hotelId;

                txtCheckIn.Text = Request.QueryString["in"] ?? DateTime.Today.ToString("yyyy-MM-dd");
                txtCheckOut.Text = Request.QueryString["out"] ?? DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

                if (!string.IsNullOrEmpty(Request.QueryString["guests"]) && ddlGuests.Items.FindByValue(Request.QueryString["guests"]) != null)
                {
                    ddlGuests.SelectedValue = Request.QueryString["guests"];
                }
                if (!string.IsNullOrEmpty(Request.QueryString["rooms"]) && ddlRooms.Items.FindByValue(Request.QueryString["rooms"]) != null)
                {
                    ddlRooms.SelectedValue = Request.QueryString["rooms"];
                }

                UserAccount user = (UserAccount)Session["CurrentUser"];
                string[] nameParts = (user.FullName ?? "").Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                txtFirstName.Text = nameParts.Length > 0 ? nameParts[0] : "";
                txtLastName.Text = nameParts.Length > 1 ? nameParts[1] : "";
                txtEmail.Text = user.Email ?? "";
                txtPhone.Text = user.Mobile ?? "";

                LoadSummary(hotelId);
            }
        }

        private void LoadSummary(int id)
        {
            var hotel = HotelStore.GetHotelById(id) ?? HotelStore.GetHotels().FirstOrDefault();
            if (hotel == null) return;

            ViewState["HotelId"] = hotel.Id;
            ViewState["BaseRate"] = hotel.Price;

            litCategory.Text = Server.HtmlEncode(hotel.Category);
            litHotelName.Text = Server.HtmlEncode(hotel.Name);
            litLocation.Text = Server.HtmlEncode(hotel.Location);
            imgHotel.ImageUrl = hotel.ImageUrl;

            RecalculatePricing();
        }

        private void RecalculatePricing()
        {
            decimal baseRate = ViewState["BaseRate"] != null ? (decimal)ViewState["BaseRate"] : 12000m;

            int nights = 1;
            if (DateTime.TryParse(txtCheckIn.Text, out DateTime ci) && DateTime.TryParse(txtCheckOut.Text, out DateTime co) && co > ci)
            {
                nights = (int)(co - ci).TotalDays;
            }

            int rooms = 1;
            int.TryParse(ddlRooms.SelectedValue, out rooms);
            if (rooms < 1) rooms = 1;

            decimal subTotal = baseRate * nights * rooms;
            decimal tax = Math.Round(subTotal * 0.12m, 0);
            decimal total = subTotal + tax;

            ViewState["Nights"] = nights;
            ViewState["SubTotal"] = subTotal;
            ViewState["TaxAmount"] = tax;
            ViewState["TotalAmount"] = total;

            var inCulture = new CultureInfo("en-IN");
            litBaseRate.Text = baseRate.ToString("N0", inCulture);
            litSubTotal.Text = subTotal.ToString("N0", inCulture);
            litTax.Text = tax.ToString("N0", inCulture);
            litTotal.Text = total.ToString("N0", inCulture);
            litPaymentDue.Text = total.ToString("N0", inCulture);
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            Page.Validate("BookingGroup");

            if (!Page.IsValid)
            {
                return;
            }

            DateTime checkInDate, checkOutDate;
            if (DateTime.TryParse(txtCheckIn.Text, out checkInDate) && DateTime.TryParse(txtCheckOut.Text, out checkOutDate))
            {
                if (checkOutDate <= checkInDate)
                {
                    pnlAlert.Visible = true;
                    litAlertMessage.Text = "<div class='yt-alert yt-alert-danger'>Check-out date must be after Check-in date.</div>";
                    return;
                }
            }

            RecalculatePricing();
            pnlAlert.Visible = false;

            pnlStep1.Visible = false;
            pnlStep2.Visible = true;
        }

        protected void btnBackToStep1_Click(object sender, EventArgs e)
        {
            pnlStep2.Visible = false;
            pnlStep1.Visible = true;
        }

        protected void btnConfirmBooking_Click(object sender, EventArgs e)
        {
            RecalculatePricing();

            string bookingId = "YT-" + new Random().Next(1000, 9999).ToString();
            int hotelId = ViewState["HotelId"] != null ? (int)ViewState["HotelId"] : 2;
            decimal baseRate = ViewState["BaseRate"] != null ? (decimal)ViewState["BaseRate"] : 12000m;
            int nights = ViewState["Nights"] != null ? (int)ViewState["Nights"] : 1;
            decimal subTotal = ViewState["SubTotal"] != null ? (decimal)ViewState["SubTotal"] : baseRate;
            decimal tax = ViewState["TaxAmount"] != null ? (decimal)ViewState["TaxAmount"] : Math.Round(subTotal * 0.12m, 0);
            decimal total = ViewState["TotalAmount"] != null ? (decimal)ViewState["TotalAmount"] : (subTotal + tax);

            int guests = 2;
            int.TryParse(ddlGuests.SelectedValue, out guests);
            int rooms = 1;
            int.TryParse(ddlRooms.SelectedValue, out rooms);

            string guestName = (txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim()).Trim();
            if (string.IsNullOrEmpty(guestName)) guestName = "Guest User";

            var user = Session["CurrentUser"] as UserAccount;
            int? userId = (user != null && user.UserId > 0) ? user.UserId : (int?)null;

            var trip = new TripItem
            {
                BookingId = bookingId,
                HotelId = hotelId,
                HotelName = litHotelName.Text,
                Location = litLocation.Text,
                Status = "Upcoming",
                CheckIn = txtCheckIn.Text,
                CheckOut = txtCheckOut.Text,
                DateRangeText = $"{txtCheckIn.Text} — {txtCheckOut.Text}",
                Nights = nights,
                Guests = guests,
                Rooms = rooms,
                BaseRate = baseRate,
                SubTotal = subTotal,
                GST = tax,
                TotalPrice = total.ToString("N0", new CultureInfo("en-IN")),
                ImageUrl = imgHotel.ImageUrl,
                PaymentMethod = "Pay at hotel",
                Email = txtEmail.Text.Trim()
            };

            TripStore.CreateBooking(trip, userId, hotelId, guestName, txtPhone.Text.Trim());

            Session["LastBookingId"] = bookingId;
            Session["ConfirmedHotel"] = litHotelName.Text;
            Session["ConfirmedEmail"] = txtEmail.Text.Trim();
            Session["ConfirmedCheckIn"] = txtCheckIn.Text;
            Session["ConfirmedCheckOut"] = txtCheckOut.Text;
            Session["ConfirmedTotal"] = trip.TotalPrice;

            Response.Redirect("BookingConfirmation.aspx");
        }
    }
}
