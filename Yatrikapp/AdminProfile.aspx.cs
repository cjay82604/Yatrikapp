using System;
using System.Web.UI;

namespace Yatrikapp
{
    public partial class AdminProfile : Page
    {
        public string AlertPwdClass { get; set; } = "yt-alert-success";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminEmail"] == null)
            {
                Response.Redirect("~/Admin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfileData();
            }
        }

        private void LoadProfileData()
        {
            string sessionEmail = Session["AdminEmail"] as string;
            var admin = AdminStore.GetAdminByEmail(sessionEmail);

            string name = admin?.FullName ?? (Session["AdminName"] as string ?? "Admin User");
            string email = admin?.Email ?? (sessionEmail ?? "admin@yatrik.in");
            string phone = admin?.Phone ?? (Session["AdminPhone"] as string ?? "+91 98000 00001");
            string loc = admin?.Location ?? (Session["AdminLocation"] as string ?? "Mumbai, Maharashtra");

            if (admin != null)
            {
                Session["AdminId"] = admin.AdminId;
                Session["AdminName"] = admin.FullName;
                Session["AdminEmail"] = admin.Email;
                Session["AdminPhone"] = admin.Phone;
                Session["AdminLocation"] = admin.Location;
            }

            litHeadName.Text = Server.HtmlEncode(name);
            litFullName.Text = Server.HtmlEncode(name);
            litEmail.Text = Server.HtmlEncode(email);
            litPhone.Text = Server.HtmlEncode(phone);
            litLocation.Text = Server.HtmlEncode(loc);

            txtFullName.Text = name;
            txtEmail.Text = email;
            txtPhone.Text = phone;
            txtLocation.Text = loc;
        }

        protected void btnEditToggle_Click(object sender, EventArgs e)
        {
            pnlViewMode.Visible = false;
            pnlEditMode.Visible = true;
            btnEditToggle.Visible = false;
            pnlAlertProfile.Visible = false;
        }

        protected void btnCancelProfile_Click(object sender, EventArgs e)
        {
            pnlViewMode.Visible = true;
            pnlEditMode.Visible = false;
            btnEditToggle.Visible = true;
            LoadProfileData();
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string newName = txtFullName.Text.Trim();
            string newEmail = txtEmail.Text.Trim();
            string newPhone = txtPhone.Text.Trim();
            string newLocation = txtLocation.Text.Trim();

            int adminId = Session["AdminId"] != null ? (int)Session["AdminId"] : 0;
            if (adminId == 0)
            {
                var admin = AdminStore.GetAdminByEmail(Session["AdminEmail"] as string);
                if (admin != null) adminId = admin.AdminId;
            }

            if (adminId > 0)
            {
                AdminStore.UpdateAdminProfile(adminId, newName, newEmail, newPhone, newLocation);
            }

            Session["AdminName"] = newName;
            Session["AdminEmail"] = newEmail;
            Session["AdminPhone"] = newPhone;
            Session["AdminLocation"] = newLocation;

            LoadProfileData();

            pnlViewMode.Visible = true;
            pnlEditMode.Visible = false;
            btnEditToggle.Visible = true;

            litAlertProfile.Text = "Profile details updated successfully!";
            pnlAlertProfile.Visible = true;
        }

        protected void btnUpdatePwd_Click(object sender, EventArgs e)
        {
            string curr = txtCurrPwd.Text.Trim();
            string next = txtNewPwd.Text.Trim();
            string conf = txtConfirmPwd.Text.Trim();

            if (string.IsNullOrEmpty(curr) || string.IsNullOrEmpty(next) || string.IsNullOrEmpty(conf))
            {
                AlertPwdClass = "yt-alert-danger";
                litAlertPwd.Text = "Please fill in all password fields.";
                pnlAlertPwd.Visible = true;
                return;
            }

            if (next != conf)
            {
                AlertPwdClass = "yt-alert-danger";
                litAlertPwd.Text = "New password and Confirm password do not match.";
                pnlAlertPwd.Visible = true;
                return;
            }

            string adminEmail = Session["AdminEmail"] as string;
            bool updated = AdminStore.UpdateAdminPassword(adminEmail, curr, next);
            if (!updated)
            {
                AlertPwdClass = "yt-alert-danger";
                litAlertPwd.Text = "Current password is incorrect.";
                pnlAlertPwd.Visible = true;
                return;
            }

            txtCurrPwd.Text = "";
            txtNewPwd.Text = "";
            txtConfirmPwd.Text = "";

            AlertPwdClass = "yt-alert-success";
            litAlertPwd.Text = "Password updated successfully!";
            pnlAlertPwd.Visible = true;
        }
    }
}
