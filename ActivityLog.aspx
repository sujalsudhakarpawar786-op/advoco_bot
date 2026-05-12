<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ActivityLog.aspx.cs" Inherits="ADVOCABOT.ActivityLog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Activity Log</h1>
    </div>

    <!-- Filters -->
    <div class="card" style="margin-bottom:16px;">
        <div style="display:flex;gap:12px;align-items:flex-end;flex-wrap:wrap;">
            <div class="form-group" style="margin-bottom:0;">
                <label class="form-label">From Date</label>
                <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date" style="width:180px;" />
            </div>
            <div class="form-group" style="margin-bottom:0;">
                <label class="form-label">To Date</label>
                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date" style="width:180px;" />
            </div>
            <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline" OnClick="btnClear_Click" />
        </div>
    </div>

    <!-- Summary -->
    <div class="stat-cards" style="margin-bottom:24px;">
        <div class="stat-card card">
            <div class="stat-label">Total Hours</div>
            <div class="stat-number"><asp:Label ID="lblTotalHours" runat="server" Text="0.00" /></div>
        </div>
        <div class="stat-card card">
            <div class="stat-label">Unbilled Hours</div>
            <div class="stat-number"><asp:Label ID="lblUnbilledHours" runat="server" Text="0.00" /></div>
        </div>
        <div class="stat-card card">
            <div class="stat-label">Total Activities</div>
            <div class="stat-number"><asp:Label ID="lblTotalActivities" runat="server" Text="0" /></div>
        </div>
    </div>

    <!-- Activities Table -->
    <div class="card">
        <asp:Repeater ID="rptActivities" runat="server">
            <HeaderTemplate>
                <table class="data-table">
                    <thead>
                        <tr>
                            <th>Case</th>
                            <asp:PlaceHolder ID="phLawyerHeader" runat="server" Visible='<%# IsAdmin %>'>
                                <th>Lawyer</th>
                            </asp:PlaceHolder>
                            <th>Activity Type</th>
                            <th>Description</th>
                            <th>Date</th>
                            <th>Hours</th>
                            <th>Status</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><a href='CaseDetails.aspx?id=<%# Eval("CaseID") %>' style="color:#2563EB;"><%# Eval("CaseTitle") %></a></td>
                    <%# IsAdmin ? "<td>" + Eval("LawyerName") + "</td>" : "" %>
                    <td><%# Eval("ActivityType") %></td>
                    <td><%# Eval("Description") %></td>
                    <td><%# Eval("ActivityDate", "{0:MMM dd, yyyy}") %></td>
                    <td><%# Eval("DurationHours", "{0:N2}") %></td>
                    <td>
                        <span class='badge <%# Convert.ToBoolean(Eval("Billed")) ? "badge-paid" : "badge-pending" %>'>
                            <%# Convert.ToBoolean(Eval("Billed")) ? "Billed" : "Unbilled" %>
                        </span>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <asp:Label ID="lblNoActivities" runat="server" Text="No activities found." CssClass="text-muted" Visible="false" />
    </div>
</asp:Content>
