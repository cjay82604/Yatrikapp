using System;
using System.Web.UI;

namespace YourWebFormsProject
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if (!IsPostBack)
            {
                if (Request.QueryString["registered"] == "true")
                {
                    pnlAlert.Visible = true;
                    litAlertMessage.Text = "<div class='yt-alert yt-alert-success'>Account created successfully! Please enter your password to sign in.</div>";

                    if (!string.IsNullOrEmpty(Request.QueryString["email"]))
                    {
                        txtEmail.Text = Request.QueryString["email"];
                    }
                }
                else
                {
                    pnlAlert.Visible = false;
                }
            }
        }

        protected void btnSignIn_Click(object sender, EventArgs e)
        {
            Page.Validate("LoginGroup");

            if (!Page.IsValid)
            {
                return;
            }

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            UserAccount user = UserStore.Validate(email, password);

            if (user != null)
            {
                Session["CurrentUser"] = user;
                Session["UserId"] = user.UserId;
                Session["UserEmail"] = user.Email;
                Session["UserName"] = user.FullName;

                string returnUrl = Request.QueryString["returnUrl"];
                if (!string.IsNullOrWhiteSpace(returnUrl) && !returnUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !returnUrl.StartsWith("//"))
                {
                    Response.Redirect(returnUrl);
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
            else
            {
                pnlAlert.Visible = true;
                litAlertMessage.Text = "<div class='yt-alert yt-alert-danger'>Invalid email or password. Please try again.</div>";
            }
        }
    }
}
