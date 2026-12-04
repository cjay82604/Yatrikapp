using System;
using System.Web.UI;
using YourWebFormsProject;

namespace Yatrikapp
{
    public partial class Contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblError.Visible = false;

                if (Session["CurrentUser"] != null)
                {
                    var user = (UserAccount)Session["CurrentUser"];
                    if (user != null)
                    {
                        txtName.Text = user.FullName ?? "";
                        txtEmail.Text = user.Email ?? "";
                        if (!string.IsNullOrEmpty(user.Mobile))
                        {
                            txtPhone.Text = user.Mobile;
                        }
                    }
                }
            }
        }

        protected void btnSendMessage_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string subject = ddlSubject.SelectedValue;
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                lblError.Text = "Please enter your full name.";
                lblError.Visible = true;
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                lblError.Text = "Please enter your email address.";
                lblError.Visible = true;
                return;
            }

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                if (!addr.Address.Equals(email, StringComparison.OrdinalIgnoreCase))
                {
                    lblError.Text = "Please enter a valid email address.";
                    lblError.Visible = true;
                    return;
                }
            }
            catch
            {
                lblError.Text = "Please enter a valid email address.";
                lblError.Visible = true;
                return;
            }

            if (string.IsNullOrEmpty(message))
            {
                lblError.Text = "Please enter your message.";
                lblError.Visible = true;
                return;
            }

            AdminStore.SaveContactMessage(name, email, phone, subject, message);

            litSentName.Text = Server.HtmlEncode(name);
            litSentEmail.Text = Server.HtmlEncode(email);

            pnlContactForm.Visible = false;
            pnlContactSuccess.Visible = true;
        }

        protected void btnSendAnother_Click(object sender, EventArgs e)
        {
            txtMessage.Text = "";
            lblError.Visible = false;

            if (Session["CurrentUser"] == null)
            {
                txtName.Text = "";
                txtEmail.Text = "";
                txtPhone.Text = "";
                ddlSubject.SelectedIndex = 0;
            }

            pnlContactSuccess.Visible = false;
            pnlContactForm.Visible = true;
        }
    }
}
