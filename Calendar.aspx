<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Calendar.aspx.cs" Inherits="ADVOCABOT.Calendar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Calendar</h1>
    </div>

    <div class="card">
        <!-- Month Navigation -->
        <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:24px;">
            <asp:LinkButton ID="btnPrev" runat="server" CssClass="btn btn-outline" OnClick="btnPrev_Click">&lt; Previous</asp:LinkButton>
            <h2 style="margin:0;"><asp:Label ID="lblMonthYear" runat="server" /></h2>
            <asp:LinkButton ID="btnNext" runat="server" CssClass="btn btn-outline" OnClick="btnNext_Click">Next &gt;</asp:LinkButton>
        </div>

        <!-- Calendar Grid -->
        <table class="calendar-grid">
            <thead>
                <tr>
                    <th>Sun</th><th>Mon</th><th>Tue</th><th>Wed</th><th>Thu</th><th>Fri</th><th>Sat</th>
                </tr>
            </thead>
            <tbody>
                <asp:Literal ID="litCalendarBody" runat="server" />
            </tbody>
        </table>
    </div>

    <!-- Upcoming Tasks/Hearings -->
    <div class="card" style="margin-top:24px;">
        <h3 class="section-title">Upcoming Tasks &amp; Hearings</h3>
        <asp:Repeater ID="rptUpcoming" runat="server">
            <HeaderTemplate>
                <table class="data-table">
                    <thead><tr><th>Title</th><th>Type</th><th>Case</th><th>Due Date</th><th>Status</th></tr></thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Title") %></td>
                    <td><%# Eval("TaskType") %></td>
                    <td><%# Eval("CaseTitle") %></td>
                    <td><%# Eval("DueDate", "{0:MMM dd, yyyy}") %></td>
                    <td><span class='badge badge-<%# Eval("Status").ToString().ToLower().Replace(" ", "-") %>'><%# Eval("Status") %></span></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
        <asp:Label ID="lblNoUpcoming" runat="server" Text="No upcoming tasks or hearings." CssClass="text-muted" Visible="false" />
    </div>
</asp:Content>