using System;
using System.Web.UI;

namespace Yatrikapp
{
    public partial class Admin : Page


    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Title = "Admin Sign In";

            // If user explicitly logs out or visits sign-in page
            if (Request.QueryString["logout"] != null || Request.QueryString["signout"] != null)
            {
                Session["IsAdmin"] = null;
                Session["AdminEmail"] = null;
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

            // Set Admin session flags
            Session["IsAdmin"] = true;
            Session["AdminEmail"] = email;

            // Redirect to Admin Dashboard
            Response.Redirect("~/AdminDashboard.aspx");
        }
    }
}