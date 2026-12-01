using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Yatrikapp
{
    [Serializable]
    public class AdminUserItem
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public string JoinedDate { get; set; }
        public int BookingsCount { get; set; }
        public string Status { get; set; }

        public string Initials
        {
            get
            {
                if (string.IsNullOrEmpty(FullName)) return "U";
                var parts = FullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            }
        }
    }

    public partial class AdminUsers : Page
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
                BindUsers();
            }
        }

        private void BindUsers()
        {
            var list = AdminStore.GetAdminUsers();

            int total = list.Count;
            int active = list.Count(u => u.Status.Equals("Active", StringComparison.OrdinalIgnoreCase));
            int totalBookings = list.Sum(u => u.BookingsCount);

            litTotalUsers.Text = total.ToString();
            litActiveUsers.Text = active.ToString();
            litTotalBookings.Text = totalBookings.ToString();
            litSubCount.Text = $"{total} registered users";

            btnFilterAll.CssClass = "yt-filter-btn" + (CurrentFilter == "All" ? " active" : "");
            btnFilterActive.CssClass = "yt-filter-btn" + (CurrentFilter == "Active" ? " active" : "");
            btnFilterInactive.CssClass = "yt-filter-btn" + (CurrentFilter == "Inactive" ? " active" : "");

            var query = list.AsEnumerable();
            if (CurrentFilter != "All")
            {
                query = query.Where(u => u.Status.Equals(CurrentFilter, StringComparison.OrdinalIgnoreCase));
            }

            string search = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u =>
                    (u.FullName != null && u.FullName.ToLower().Contains(search)) ||
                    (u.Email != null && u.Email.ToLower().Contains(search)) ||
                    (u.City != null && u.City.ToLower().Contains(search))
                );
            }

            rptUsers.DataSource = query.ToList();
            rptUsers.DataBind();
        }

        protected void Filter_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            CurrentFilter = btn.CommandArgument;
            BindUsers();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindUsers();
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string email = e.CommandArgument.ToString();

            if (e.CommandName == "ToggleStatus")
            {
                AdminStore.ToggleUserStatus(email);
                BindUsers();
            }
            else if (e.CommandName == "DeleteUser")
            {
                AdminStore.DeleteUser(email);
                BindUsers();
            }
        }
    }
}
