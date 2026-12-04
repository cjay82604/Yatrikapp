<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminMessages.aspx.cs" Inherits="Yatrikapp.AdminMessages" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Contact Messages - Yatrik Admin</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link href="https://fonts.googleapis.com/css2?family=Playfair+Display:ital,wght@0,400..900;1,400..900&family=Plus+Jakarta+Sans:wght@300;400;500;600;700&display=swap" rel="stylesheet" />

    <style>
        * { box-sizing: border-box; margin: 0; padding: 0; }

        body {
            background-color: #FAF7F2;
            font-family: 'Plus Jakarta Sans', -apple-system, BlinkMacSystemFont, sans-serif;
            color: #2C1A0E;
            min-height: 100vh;
        }

        /* ADMIN TOPBAR */
        .yt-admin-topbar { background-color: #FAF7F2; border-bottom: 1px solid #ECE4DC; width: 100%; }
        .yt-admin-topbar-inner { max-width: 1120px; margin: 0 auto; padding: 14px 24px; display: flex; align-items: center; justify-content: space-between; }
        .yt-admin-brand { display: flex; align-items: center; gap: 10px; }
        .yt-admin-logo-circle { width: 28px; height: 28px; border-radius: 50%; background-color: #A0522D; color: #FFFFFF; display: flex; align-items: center; justify-content: center; font-size: 0.82rem; font-weight: 700; }
        .yt-admin-logo-text { font-size: 1rem; font-weight: 700; color: #2C1A0E; }
        .yt-admin-nav-right { display: flex; align-items: center; gap: 20px; }
        .yt-admin-nav-item { color: #6E5E52; text-decoration: none; font-size: 0.86rem; font-weight: 500; padding: 6px 14px; border-radius: 9999px; transition: all 0.2s; }
        .yt-admin-nav-item:hover { color: #2C1A0E; }
        .yt-admin-nav-item.active { background-color: #A0522D; color: #FFFFFF !important; font-weight: 600; }
        .yt-admin-divider { width: 1px; height: 20px; background-color: #D9CFC4; margin: 0 4px; }

        /* ADMIN USER DROPDOWN */
        .yt-admin-user-wrapper { position: relative; display: inline-block; }
        .yt-admin-user-badge { display: flex; align-items: center; gap: 8px; cursor: pointer; padding: 4px 8px; border-radius: 9999px; user-select: none; transition: background-color 0.2s; }
        .yt-admin-user-badge:hover { background-color: #F0EAE1; }
        .yt-admin-avatar { width: 28px; height: 28px; border-radius: 50%; background-color: #A0522D; color: #FFFFFF; font-size: 0.72rem; font-weight: 700; display: flex; align-items: center; justify-content: center; }
        .yt-admin-user-name { font-size: 0.86rem; font-weight: 600; color: #2C1A0E; }
        .yt-admin-caret { font-size: 0.7rem; color: #7A6B60; }
        .yt-admin-dropdown-menu { position: absolute; top: calc(100% + 8px); right: 0; width: 230px; background: #FFFFFF; border: 1px solid #EBE4DD; border-radius: 12px; box-shadow: 0 8px 24px rgba(44, 26, 14, 0.12); padding: 12px 0; display: none; z-index: 1000; }
        .yt-admin-dropdown-menu.show { display: block; }
        .yt-admin-dd-header { padding: 6px 18px 10px 18px; }
        .yt-admin-dd-name { font-size: 0.88rem; font-weight: 700; color: #2C1A0E; margin-bottom: 2px; }
        .yt-admin-dd-email { font-size: 0.74rem; color: #8C7C71; word-break: break-all; }
        .yt-admin-dd-divider { height: 1px; background-color: #F2ECE5; margin: 6px 0; }
        .yt-admin-dd-item { display: block; padding: 8px 18px; font-size: 0.82rem; color: #4A3E36; text-decoration: none; font-weight: 500; transition: background-color 0.15s; }
        .yt-admin-dd-item:hover { background-color: #FAF7F2; color: #2C1A0E; }
        .yt-admin-dd-signout { color: #D32F2F !important; }
        .yt-admin-dd-signout:hover { background-color: #FDF2F2 !important; }

        /* PAGE CONTAINER */
        .yt-admin-page { padding: 36px 0 60px 0; }
        .yt-admin-container { max-width: 1120px; margin: 0 auto; padding: 0 24px; }
        .yt-page-header { margin-bottom: 24px; }
        .yt-page-title { font-family: 'Playfair Display', Georgia, serif; font-size: 1.85rem; font-weight: 700; color: #2C1A0E; margin-bottom: 4px; }
        .yt-page-sub { font-size: 0.84rem; color: #7A6B60; }

        /* 3 KPI CARDS */
        .yt-msg-kpi-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 20px; margin-bottom: 24px; }
        .yt-msg-kpi-card { background: #FFFFFF; border: 1px solid #EBE4DD; border-radius: 12px; padding: 22px 24px; box-shadow: 0 1px 3px rgba(0,0,0,0.02); }
        .yt-msg-kpi-icon { font-size: 1.15rem; margin-bottom: 12px; display: inline-block; }
        .yt-msg-kpi-val { font-size: 1.7rem; font-weight: 700; color: #2C1A0E; margin-bottom: 3px; }
        .yt-msg-kpi-label { font-size: 0.76rem; color: #8C7C71; }

        /* SEARCH & FILTER ROW */
        .yt-msg-search-row { display: flex; align-items: center; justify-content: space-between; gap: 16px; margin-bottom: 24px; }
        .yt-msg-search-input { flex: 1; height: 42px; background: #FAF7F2; border: 1px solid #E5DDD5; border-radius: 9999px; padding: 0 20px; font-size: 0.84rem; color: #2C1A0E; outline: none; transition: all 0.2s; }
        .yt-msg-search-input:focus { background: #FFFFFF; border-color: #A0522D; }
        .yt-msg-filter-group { display: flex; align-items: center; gap: 8px; }
        .yt-filter-btn { background: #FFFFFF; border: 1px solid #EBE4DD; border-radius: 9999px; padding: 6px 18px; font-size: 0.82rem; font-weight: 600; color: #6E5E52; cursor: pointer; transition: all 0.2s; }
        .yt-filter-btn:hover { border-color: #A0522D; color: #2C1A0E; }
        .yt-filter-btn.active { background-color: #A0522D !important; color: #FFFFFF !important; border-color: #A0522D !important; }

        /* MESSAGES LIST */
        .yt-msg-list { display: flex; flex-direction: column; gap: 16px; }
        .yt-msg-card { background: #FFFFFF; border: 1px solid #EBE4DD; border-radius: 12px; padding: 20px 24px; box-shadow: 0 1px 3px rgba(0,0,0,0.02); }
        .yt-msg-card.unread { border-left: 4px solid #A0522D; }

        .yt-msg-top { display: flex; align-items: flex-start; justify-content: space-between; gap: 16px; margin-bottom: 12px; }
        .yt-msg-sender { display: flex; align-items: center; gap: 12px; }
        .yt-msg-avatar { width: 38px; height: 38px; border-radius: 50%; background-color: #A0522D; color: #FFFFFF; font-size: 0.78rem; font-weight: 700; display: flex; align-items: center; justify-content: center; flex-shrink: 0; }
        .yt-msg-name { font-weight: 700; color: #2C1A0E; font-size: 0.92rem; margin-bottom: 2px; }
        .yt-msg-meta { font-size: 0.78rem; color: #8C7C71; }
        .yt-msg-right { display: flex; align-items: center; gap: 10px; flex-wrap: wrap; justify-content: flex-end; }
        .yt-msg-subject-pill { background-color: #F4EFEA; color: #6E5E52; font-size: 0.74rem; font-weight: 600; padding: 4px 12px; border-radius: 9999px; }
        .yt-status-badge { font-size: 0.72rem; font-weight: 600; padding: 4px 12px; border-radius: 9999px; display: inline-block; }
        .yt-status-badge.unread { background-color: #FFF3CD; color: #856404; }
        .yt-status-badge.read { background-color: #D9F7E5; color: #237844; }

        .yt-msg-body { font-size: 0.88rem; line-height: 1.55; color: #3D2B1F; background-color: #FAF7F2; border: 1px solid #F0EAE1; border-radius: 8px; padding: 14px 16px; margin-bottom: 14px; white-space: pre-wrap; }

        .yt-msg-footer { display: flex; align-items: center; justify-content: space-between; gap: 12px; font-size: 0.78rem; color: #8C7C71; }
        .yt-msg-actions { display: flex; align-items: center; gap: 14px; }
        .yt-btn-read { color: #237844; text-decoration: none; font-weight: 600; font-size: 0.78rem; cursor: pointer; }
        .yt-btn-read:hover { text-decoration: underline; }
        .yt-btn-unread { color: #C07A38; text-decoration: none; font-weight: 600; font-size: 0.78rem; cursor: pointer; }
        .yt-btn-unread:hover { text-decoration: underline; }
        .yt-btn-delete { color: #E02424; text-decoration: none; font-weight: 600; font-size: 0.78rem; cursor: pointer; }
        .yt-btn-delete:hover { text-decoration: underline; }

        .yt-empty-box { background: #FFFFFF; border: 1px solid #EBE4DD; border-radius: 12px; padding: 48px 24px; text-align: center; color: #7A6B60; }
        .yt-empty-title { font-family: 'Playfair Display', Georgia, serif; font-size: 1.25rem; font-weight: 700; color: #2C1A0E; margin-bottom: 6px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <!-- ADMIN TOPBAR -->
        <header class="yt-admin-topbar">
            <div class="yt-admin-topbar-inner">
                <div class="yt-admin-brand">
                    <span class="yt-admin-logo-circle">Y</span>
                    <span class="yt-admin-logo-text">Yatrik Admin</span>
                </div>

                <div class="yt-admin-nav-right">
                    <a href="AdminDashboard.aspx" class="yt-admin-nav-item">Dashboard</a>
                    <a href="AdminHotels.aspx" class="yt-admin-nav-item">Hotels</a>
                    <a href="AdminBookings.aspx" class="yt-admin-nav-item">Bookings</a>
                    <a href="AdminUsers.aspx" class="yt-admin-nav-item">Users</a>
                    <a href="AdminReviews.aspx" class="yt-admin-nav-item">Reviews</a>
                    <a href="AdminMessages.aspx" class="yt-admin-nav-item active">Messages</a>

                    <div class="yt-admin-divider"></div>

                    <!-- DROPDOWN -->
                    <div class="yt-admin-user-wrapper">
                        <div class="yt-admin-user-badge" onclick="toggleAdminMenu(event)">
                            <span class="yt-admin-avatar">AU</span>
                            <span class="yt-admin-user-name">Admin User</span>
                            <span class="yt-admin-caret">&#9662;</span>
                        </div>

                        <div id="adminDropdownMenu" class="yt-admin-dropdown-menu">
                            <div class="yt-admin-dd-header">
                                <div class="yt-admin-dd-name">Admin User</div>
                                <div class="yt-admin-dd-email">admin@yatrik.in</div>
                            </div>
                            <div class="yt-admin-dd-divider"></div>
                            <a href="AdminProfile.aspx" class="yt-admin-dd-item">My Profile</a>
                            <a href="Default.aspx" class="yt-admin-dd-item">View Website</a>
                            <div class="yt-admin-dd-divider"></div>
                            <a href="Admin.aspx?logout=true" class="yt-admin-dd-item yt-admin-dd-signout">Sign out</a>
                        </div>
                    </div>
                </div>
            </div>
        </header>

        <!-- MAIN PAGE -->
        <div class="yt-admin-page">
            <div class="yt-admin-container">

                <div class="yt-page-header">
                    <h1 class="yt-page-title">Contact Messages</h1>
                    <p class="yt-page-sub"><asp:Literal ID="litSubCount" runat="server">0 customer messages</asp:Literal></p>
                </div>

                <!-- 3 KPI CARDS -->
                <div class="yt-msg-kpi-grid">
                    <div class="yt-msg-kpi-card">
                        <div class="yt-msg-kpi-icon" style="color: #A0522D;">&#9993;</div>
                        <div class="yt-msg-kpi-val"><asp:Literal ID="litTotalMessages" runat="server">0</asp:Literal></div>
                        <div class="yt-msg-kpi-label">Total Messages</div>
                    </div>

                    <div class="yt-msg-kpi-card">
                        <div class="yt-msg-kpi-icon" style="color: #D9822B;">&#9679;</div>
                        <div class="yt-msg-kpi-val"><asp:Literal ID="litUnreadMessages" runat="server">0</asp:Literal></div>
                        <div class="yt-msg-kpi-label">Unread</div>
                    </div>

                    <div class="yt-msg-kpi-card">
                        <div class="yt-msg-kpi-icon" style="color: #237844;">&#10003;</div>
                        <div class="yt-msg-kpi-val"><asp:Literal ID="litReadMessages" runat="server">0</asp:Literal></div>
                        <div class="yt-msg-kpi-label">Read</div>
                    </div>
                </div>

                <!-- SEARCH & FILTER ROW -->
                <div class="yt-msg-search-row">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="yt-msg-search-input"
                        placeholder="Search by sender, email, subject, or message..." AutoPostBack="true" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>

                    <div class="yt-msg-filter-group">
                        <asp:Button ID="btnFilterAll" runat="server" Text="All" CssClass="yt-filter-btn active" OnClick="Filter_Click" CommandArgument="All" />
                        <asp:Button ID="btnFilterUnread" runat="server" Text="Unread" CssClass="yt-filter-btn" OnClick="Filter_Click" CommandArgument="Unread" />
                        <asp:Button ID="btnFilterRead" runat="server" Text="Read" CssClass="yt-filter-btn" OnClick="Filter_Click" CommandArgument="Read" />
                    </div>
                </div>

                <!-- MESSAGES LIST -->
                <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="yt-empty-box">
                    <div class="yt-empty-title">No messages found</div>
                    <p>Messages submitted from the Contact Us page will appear here.</p>
                </asp:Panel>

                <div class="yt-msg-list">
                    <asp:Repeater ID="rptMessages" runat="server" OnItemCommand="rptMessages_ItemCommand">
                        <ItemTemplate>
                            <div class='yt-msg-card <%# Eval("Status").ToString().Equals("Unread", StringComparison.OrdinalIgnoreCase) ? "unread" : "" %>'>
                                <div class="yt-msg-top">
                                    <div class="yt-msg-sender">
                                        <div class="yt-msg-avatar"><%#: Eval("Initials") %></div>
                                        <div>
                                            <div class="yt-msg-name"><%#: Eval("Name") %></div>
                                            <div class="yt-msg-meta">
                                                <a href='mailto:<%#: Eval("Email") %>' style="color:#A0522D; text-decoration:none;"><%#: Eval("Email") %></a> &middot; <%#: Eval("Phone") %>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="yt-msg-right">
                                        <span class="yt-msg-subject-pill"><%#: Eval("Subject") %></span>
                                        <span class='yt-status-badge <%# Eval("Status").ToString().ToLower() %>'><%#: Eval("Status") %></span>
                                    </div>
                                </div>

                                <div class="yt-msg-body"><%#: Eval("Message") %></div>

                                <div class="yt-msg-footer">
                                    <span>Received: <%#: Eval("SubmittedAt") %></span>
                                    <div class="yt-msg-actions">
                                        <asp:LinkButton ID="btnMarkRead" runat="server"
                                            CommandName="MarkRead" CommandArgument='<%# Eval("Id") %>'
                                            CssClass="yt-btn-read"
                                            Visible='<%# Eval("Status").ToString().Equals("Unread", StringComparison.OrdinalIgnoreCase) %>'>
                                            Mark as Read
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnMarkUnread" runat="server"
                                            CommandName="MarkUnread" CommandArgument='<%# Eval("Id") %>'
                                            CssClass="yt-btn-unread"
                                            Visible='<%# !Eval("Status").ToString().Equals("Unread", StringComparison.OrdinalIgnoreCase) %>'>
                                            Mark Unread
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnDelete" runat="server"
                                            CommandName="DeleteMessage" CommandArgument='<%# Eval("Id") %>'
                                            CssClass="yt-btn-delete"
                                            OnClientClick="return confirm('Are you sure you want to delete this message?');">
                                            Delete
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

            </div>
        </div>

        <script>
            function toggleAdminMenu(e) {
                e.stopPropagation();
                var menu = document.getElementById('adminDropdownMenu');
                if (menu) menu.classList.toggle('show');
            }
            window.addEventListener('click', function () {
                var menu = document.getElementById('adminDropdownMenu');
                if (menu && menu.classList.contains('show')) menu.classList.remove('show');
            });
        </script>
    </form>
</body>
</html>
