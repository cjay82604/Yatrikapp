using System;
using System.Globalization;
using System.Linq;
using System.Web.UI;

namespace Yatrikapp
{
    public partial class AdminDashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminEmail"] == null)
            {
                Response.Redirect("~/Admin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadDashboardMetrics();
                LoadRecentBookings();
                LoadTopHotels();
            }
        }

        private void LoadDashboardMetrics()
        {
            decimal revenue = AdminStore.GetTotalRevenue();
            litRevenue.Text = "₹" + revenue.ToString("N0", new CultureInfo("en-IN"));

            litBookings.Text = AdminStore.GetTotalBookingsCount().ToString();

            var hotels = HotelStore.GetHotels();
            litHotelsCount.Text = (hotels != null ? hotels.Count : 0).ToString();

            litConfirmedStays.Text = AdminStore.GetConfirmedCount().ToString();
            litPendingCount.Text = AdminStore.GetPendingCount().ToString();
        }

        private void LoadRecentBookings()
        {
            var bookings = AdminStore.GetBookings();
            rptRecentBookings.DataSource = bookings.Take(4).ToList();
            rptRecentBookings.DataBind();
        }

        private void LoadTopHotels()
        {
            var hotels = HotelStore.GetHotels();
            rptDashHotels.DataSource = hotels.Take(4).ToList();
            rptDashHotels.DataBind();
        }
    }
}
