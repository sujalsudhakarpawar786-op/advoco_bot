<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ADVOCABOT.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Dashboard</h1>
    </div>

    <!-- Stat Cards -->
    <div class="stat-cards">
        <div class="stat-card card">
            <div class="stat-label">Active Cases</div>
            <div class="stat-number"><asp:Label ID="lblActiveCases" runat="server" Text="0" /></div>
        </div>
        <div class="stat-card card">
            <div class="stat-label">Upcoming Hearings</div>
            <div class="stat-number"><asp:Label ID="lblUpcomingHearings" runat="server" Text="0" /></div>
        </div>
        <div class="stat-card card">
            <div class="stat-label">Unpaid Invoices</div>
            <div class="stat-number"><asp:Label ID="lblUnpaidInvoices" runat="server" Text="0" /></div>
        </div>
        <asp:Panel ID="pnlUnbilledHours" runat="server" Visible="false">
            <div class="stat-card card">
                <div class="stat-label">Unbilled Hours</div>
                <div class="stat-number"><asp:Label ID="lblUnbilledHours" runat="server" Text="0" /></div>
            </div>
        </asp:Panel>
    </div>

    <!-- Quick Actions -->
    <div class="section-title">Quick Actions</div>
    <div class="quick-actions">
        <a href="CaseNew.aspx" class="btn btn-primary">New Case</a>
        <a href="InvoiceNew.aspx" class="btn btn-outline">New Invoice</a>
    </div>

    <!-- Charts -->
    <div class="chart-container">
        <div class="card">
            <h3 class="section-title">Cases by Type</h3>
            <canvas id="casesByTypeChart"></canvas>
        </div>
        <div class="card">
            <h3 class="section-title">Case Resolution Rate</h3>
            <canvas id="resolutionRateChart"></canvas>
        </div>
    </div>

    <!-- Recent Activity -->
    <div class="card" style="margin-top: 24px;">
        <h3 class="section-title">Recent Activity</h3>
        <asp:Repeater ID="rptRecentActivity" runat="server">
            <HeaderTemplate>
                <table class="data-table">
                    <thead>
                        <tr>
                            <th>Activity</th>
                            <th>Date</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Activity") %></td>
                    <td><%# Eval("CreatedAt", "{0:MMM dd, yyyy}") %></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <asp:Label ID="lblNoActivity" runat="server" Text="No recent activity." CssClass="text-muted" Visible="false" />
    </div>

    <asp:Literal ID="litChartScript" runat="server" />
</asp:Content>
