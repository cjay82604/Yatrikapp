using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using YourWebFormsProject;

namespace Yatrikapp
{
    public partial class Saved : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["CurrentUser"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=Saved.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindWishlist();
            }
        }

        private void BindWishlist()
        {
            var user = Session["CurrentUser"] as UserAccount;
            int? userId = (user != null && user.UserId > 0) ? user.UserId : (int?)null;

            var savedList = HotelStore.GetSavedHotels(userId);

            litSavedCount.Text = $"{savedList.Count} saved";

            if (savedList.Count > 0)
            {
                rptSavedHotels.Visible = true;
                pnlEmpty.Visible = false;
                rptSavedHotels.DataSource = savedList;
                rptSavedHotels.DataBind();
            }
            else
            {
                rptSavedHotels.Visible = false;
                pnlEmpty.Visible = true;
            }
        }

        protected void rptSavedHotels_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Unsave")
            {
                var user = Session["CurrentUser"] as UserAccount;
                if (user != null && user.UserId > 0)
                {
                    int id = Convert.ToInt32(e.CommandArgument);
                    HotelStore.ToggleSaveHotel(id, user.UserId);
                }
                BindWishlist();
            }
        }
    }
}
