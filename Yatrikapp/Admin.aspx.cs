using System;
using System.Web.UI;

namespace Yatrikapp
{
    public partial class Admin : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Title = "Admin Sign In";

            if (Request.QueryString["logout"] != null || Request.QueryString["signout"] != null)
            {
                Session["IsAdmin"] = null;
                Session["AdminId"] = null;
                Session["AdminEmail"] = null;
                Session["AdminName"] = null;
                Session["AdminPhone"] = null;
                Session["AdminLocation"] = null;
            }

            if (!IsPostBack)
            {
                lblError.Visible = false;
                if (string.IsNullOrEmpty(txtEmail.Text))
                {
                    txtEmail.Text = "admin@yatrik.in";
                }
            }
        }

        protected void btnSignIn_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                lblError.Text = "Please enter your admin email.";
                lblError.Visible = true;
                return;
            }

            if (string.IsNullOrEmpty(password) || password.Length < 4)
            {
                lblError.Text = "Password must be at least 4 characters.";
                lblError.Visible = true;
                return;
            }

            AdminAccount admin = AdminStore.ValidateAdmin(email, password);
            if (admin == null)
            {
                lblError.Text = "Invalid admin email or password.";
                lblError.Visible = true;
                return;
            }

            Session["IsAdmin"] = true;
            Session["AdminId"] = admin.AdminId;
            Session["AdminEmail"] = admin.Email;
            Session["AdminName"] = admin.FullName;
            Session["AdminPhone"] = admin.Phone;
            Session["AdminLocation"] = admin.Location;

            Response.Redirect("~/AdminDashboard.aspx");
        }
    }
}
