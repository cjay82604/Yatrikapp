using System;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using Yatrikapp;

namespace YourWebFormsProject
{
    public partial class HotelDetails : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtCheckIn.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtCheckOut.Text = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

                int hotelId = 2;
                if (int.TryParse(Request.QueryString["id"], out int parsedId) && parsedId > 0)
                {
                    hotelId = parsedId;
                }

                LoadHotelData(hotelId);
                CheckAuthenticationState();
            }
        }

        private void CheckAuthenticationState()
        {
            if (Session["CurrentUser"] != null)
            {
                phLoggedInAction.Visible = true;
                phAnonymousAction.Visible = false;
            }
            else
            {
                phLoggedInAction.Visible = false;
                phAnonymousAction.Visible = true;
            }
        }

        private void LoadHotelData(int id)
        {
            var hotel = HotelStore.GetHotelById(id) ?? HotelStore.GetHotels().FirstOrDefault();
            if (hotel == null) return;

            ViewState["HotelId"] = hotel.Id;

            litCategory.Text = Server.HtmlEncode(hotel.Category);
            litHotelName.Text = Server.HtmlEncode(hotel.Name);
            litLocation.Text = Server.HtmlEncode(hotel.Location);
            litRating.Text = hotel.Rating.ToString("0.0");
            litReviews.Text = hotel.Reviews.ToString();

            var inCulture = new CultureInfo("en-IN");
            litPrice.Text = hotel.Price.ToString("N0", inCulture);

            string mainImg = string.IsNullOrWhiteSpace(hotel.ImageUrl)
                ? "https://images.unsplash.com/photo-1509316975850-ff9c5deb0cd9?auto=format&fit=crop&w=1000&q=80"
                : hotel.ImageUrl;
            imgMain.ImageUrl = mainImg;
            imgThumb1.ImageUrl = mainImg;
            imgThumb2.ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?auto=format&fit=crop&w=300&q=80";
            imgThumb3.ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=300&q=80";

            litDescription.Text = string.IsNullOrWhiteSpace(hotel.Description)
                ? $"Experience curated Indian hospitality at {Server.HtmlEncode(hotel.Name)} in {Server.HtmlEncode(hotel.Location)}."
                : Server.HtmlEncode(hotel.Description);

            decimal baseRate = hotel.Price;
            decimal tax = Math.Round(baseRate * 0.12m, 0);
            decimal total = baseRate + tax;

            litCalcBaseRate.Text = baseRate.ToString("N0", inCulture);
            litCalcSubTotal.Text = baseRate.ToString("N0", inCulture);
            litCalcTax.Text = tax.ToString("N0", inCulture);
            litCalcTotal.Text = total.ToString("N0", inCulture);
        }

        protected void btnSignInToBook_Click(object sender, EventArgs e)
        {
            string currentUrl = Request.RawUrl;
            Response.Redirect("Login.aspx?returnUrl=" + Server.UrlEncode(currentUrl));
        }

        protected void btnReserveNow_Click(object sender, EventArgs e)
        {
            int hotelId = ViewState["HotelId"] != null ? (int)ViewState["HotelId"] : 2;
            string checkIn = txtCheckIn.Text;
            string checkOut = txtCheckOut.Text;

            Response.Redirect($"Booking.aspx?id={hotelId}&in={Server.UrlEncode(checkIn)}&out={Server.UrlEncode(checkOut)}&guests={ddlGuests.SelectedValue}&rooms={ddlRooms.SelectedValue}");
        }
    }
}
