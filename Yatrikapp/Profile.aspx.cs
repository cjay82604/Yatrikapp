using System;
using System.Globalization;
using System.Web.UI;
using YourWebFormsProject;

namespace Yatrikapp
{
    public partial class Profile : Page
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
                LoadUserProfile();
                LoadStats();
                SetViewMode(true);
            }
        }

        private void LoadUserProfile()
        {
            var user = Session["CurrentUser"] as UserAccount;
            if (user == null) return;

            var dbUser = UserStore.GetByEmail(user.Email);
            if (dbUser != null)
            {
                user = dbUser;
                Session["CurrentUser"] = user;
            }

            litAvatarInitials.Text = GetInitials(user.FullName);

            litHeaderName.Text = Server.HtmlEncode(user.FullName);
            litHeaderEmail.Text = Server.HtmlEncode(user.Email);

            litDetailsName.Text = Server.HtmlEncode(user.FullName);
            litDetailsEmail.Text = Server.HtmlEncode(user.Email);
            litDetailsPhone.Text = string.IsNullOrWhiteSpace(user.Mobile) ? "&mdash;" : Server.HtmlEncode(user.Mobile);
            litDetailsLocation.Text = string.IsNullOrWhiteSpace(user.Location) ? "India" : Server.HtmlEncode(user.Location);

            txtEditName.Text = user.FullName;
            txtEditEmail.Text = user.Email;
            txtEditPhone.Text = user.Mobile ?? "";
            txtEditLocation.Text = string.IsNullOrWhiteSpace(user.Location) ? "India" : user.Location;
        }

        private void LoadStats()
        {
            var user = Session["CurrentUser"] as UserAccount;
            if (user == null) return;

            try
            {
                var trips = TripStore.GetTripsByUser(user.Email, user.UserId > 0 ? user.UserId : (int?)null);
                int tripCount = trips != null ? trips.Count : 0;
                litTripsCount.Text = tripCount.ToString();

                decimal totalSpent = TripStore.GetTotalSpentByUser(user.Email, user.UserId > 0 ? user.UserId : (int?)null);
                litTotalSpent.Text = "&#8377;" + totalSpent.ToString("N0", new CultureInfo("en-IN"));
            }
            catch
            {
                litTripsCount.Text = "0";
                litTotalSpent.Text = "&#8377;0";
            }
        }

        private void SetViewMode(bool isView)
        {
            phViewActions.Visible = isView;
            phEditActions.Visible = !isView;

            pnlViewDetails.Visible = isView;
            pnlEditDetails.Visible = !isView;

            lblMsg.Visible = false;
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            var user = Session["CurrentUser"] as UserAccount;
            if (user != null)
            {
                txtEditName.Text = user.FullName;
                txtEditEmail.Text = user.Email;
                txtEditPhone.Text = user.Mobile ?? "";
                txtEditLocation.Text = string.IsNullOrWhiteSpace(user.Location) ? "India" : user.Location;
            }
            SetViewMode(false);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            LoadUserProfile();
            SetViewMode(true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string newName = txtEditName.Text.Trim();
            string newEmail = txtEditEmail.Text.Trim();
            string newPhone = txtEditPhone.Text.Trim();
            string newLocation = txtEditLocation.Text.Trim();

            if (string.IsNullOrEmpty(newName))
            {
                lblMsg.Text = "Name cannot be empty.";
                lblMsg.CssClass = "yt-profile-msg error";
                lblMsg.Visible = true;
                return;
            }

            if (string.IsNullOrEmpty(newEmail))
            {
                lblMsg.Text = "Email cannot be empty.";
                lblMsg.CssClass = "yt-profile-msg error";
                lblMsg.Visible = true;
                return;
            }

            var user = Session["CurrentUser"] as UserAccount;
            if (user != null)
            {
                user.FullName = newName;
                user.Email = newEmail;
                user.Mobile = newPhone;
                user.Location = string.IsNullOrEmpty(newLocation) ? "India" : newLocation;

                UserStore.SaveOrUpdate(user);
                Session["CurrentUser"] = user;
                Session["UserEmail"] = user.Email;
                Session["UserName"] = user.FullName;
            }

            LoadUserProfile();
            LoadStats();
            SetViewMode(true);

            lblMsg.Text = "Profile updated successfully.";
            lblMsg.CssClass = "yt-profile-msg success";
            lblMsg.Visible = true;
        }

        private string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "U";
            string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpper();
            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }
    }
}
