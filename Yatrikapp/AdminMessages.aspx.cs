using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Yatrikapp
{
    public partial class AdminMessages : Page
    {
        private string CurrentFilter
        {
            get => (ViewState["CurrentFilter"] as string) ?? "All";
            set => ViewState["CurrentFilter"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminEmail"] == null)
            {
                Response.Redirect("~/Admin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindMessages();
            }
        }

        private void BindMessages()
        {
            var list = AdminStore.GetContactMessages();

            int total = list.Count;
            int unread = list.Count(m => m.Status.Equals("Unread", StringComparison.OrdinalIgnoreCase));
            int read = list.Count(m => m.Status.Equals("Read", StringComparison.OrdinalIgnoreCase));

            litTotalMessages.Text = total.ToString();
            litUnreadMessages.Text = unread.ToString();
            litReadMessages.Text = read.ToString();
            litSubCount.Text = $"{total} customer enquiries ({unread} unread)";

            btnFilterAll.CssClass = "yt-filter-btn" + (CurrentFilter == "All" ? " active" : "");
            btnFilterUnread.CssClass = "yt-filter-btn" + (CurrentFilter == "Unread" ? " active" : "");
            btnFilterRead.CssClass = "yt-filter-btn" + (CurrentFilter == "Read" ? " active" : "");

            var query = list.AsEnumerable();
            if (CurrentFilter != "All")
            {
                query = query.Where(m => m.Status.Equals(CurrentFilter, StringComparison.OrdinalIgnoreCase));
            }

            string search = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(m =>
                    (m.Name != null && m.Name.ToLower().Contains(search)) ||
                    (m.Email != null && m.Email.ToLower().Contains(search)) ||
                    (m.Subject != null && m.Subject.ToLower().Contains(search)) ||
                    (m.Message != null && m.Message.ToLower().Contains(search))
                );
            }

            var filtered = query.ToList();
            pnlEmpty.Visible = filtered.Count == 0;
            rptMessages.Visible = filtered.Count > 0;
            rptMessages.DataSource = filtered;
            rptMessages.DataBind();
        }

        protected void Filter_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            CurrentFilter = btn.CommandArgument;
            BindMessages();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindMessages();
        }

        protected void rptMessages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int messageId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "MarkRead")
            {
                AdminStore.UpdateContactMessageStatus(messageId, "Read");
            }
            else if (e.CommandName == "MarkUnread")
            {
                AdminStore.UpdateContactMessageStatus(messageId, "Unread");
            }
            else if (e.CommandName == "DeleteMessage")
            {
                AdminStore.DeleteContactMessage(messageId);
            }

            BindMessages();
        }
    }
}
