<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LawyerAnalytics.aspx.cs" Inherits="ADVOCABOT.LawyerAnalytics" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Lawyer Analytics</h1>
    </div>

    <!-- Admin: Lawyer Filter -->
    <asp:Panel ID="pnlFilter" runat="server" Visible="false">
        <div class="card" style="margin-bottom:16px;">
            <div style="display:flex;gap:12px;align-items:center;">
                <label class="form-label" style="margin-bottom:0;">Select Lawyer:</label>
                <asp:DropDownList ID="ddlLawyerFilter" runat="server" CssClass="form-control" style="width:auto;min-width:200px;" />
                <asp:Button ID="btnApplyFilter" runat="server" Text="Apply" CssClass="btn btn-primary" OnClick="btnApplyFilter_Click" style="padding:6px 16px;" />
            </div>
        </div>
    </asp:Panel>

    <!-- Stat Cards -->
    <div class="stat-cards">
        <div class="stat-card">
            <div class="stat-value"><asp:Label ID="lblStatTotalCases" runat="server" Text="0" /></div>
            <div class="stat-label">Total Cases</div>
        </div>
        <div class="stat-card">
            <div class="stat-value"><asp:Label ID="lblStatWinRate" runat="server" Text="0%" /></div>
            <div class="stat-label">Win Rate</div>
        </div>
        <div class="stat-card">
            <div class="stat-value"><asp:Label ID="lblStatTotalHearings" runat="server" Text="0" /></div>
            <div class="stat-label">Total Hearings</div>
        </div>
        <div class="stat-card">
            <div class="stat-value"><asp:Label ID="lblStatTotalHours" runat="server" Text="0" /></div>
            <div class="stat-label">Total Hours</div>
        </div>
        <div class="stat-card">
            <div class="stat-value">&#8377;<asp:Label ID="lblStatRevenue" runat="server" Text="0" /></div>
            <div class="stat-label">Revenue Generated</div>
        </div>
        <div class="stat-card">
            <div class="stat-value"><asp:Label ID="lblStatAvgDuration" runat="server" Text="0" /></div>
            <div class="stat-label">Avg Case Duration (days)</div>
        </div>
    </div>

    <!-- Charts Row 1 -->
    <div class="chart-row" style="display:grid;grid-template-columns:1fr 1fr;gap:16px;margin-bottom:16px;">
        <div class="card">
            <h3 class="section-title">Cases vs Hearings Trend</h3>
            <canvas id="chartCasesVsHearings"></canvas>
        </div>
        <div class="card">
            <h3 class="section-title">Win/Loss Ratio</h3>
            <canvas id="chartWinLoss"></canvas>
        </div>
    </div>

    <!-- Charts Row 2 -->
    <div class="chart-row" style="display:grid;grid-template-columns:1fr 1fr;gap:16px;margin-bottom:16px;">
        <div class="card">
            <h3 class="section-title">Activity Breakdown</h3>
            <canvas id="chartActivityBreakdown"></canvas>
        </div>
        <div class="card">
            <h3 class="section-title">Revenue Over Time</h3>
            <canvas id="chartRevenue"></canvas>
        </div>
    </div>

    <!-- Charts Row 3 -->
    <div class="card" style="margin-bottom:16px;">
        <h3 class="section-title">Hours Worked Per Month</h3>
        <canvas id="chartHoursPerMonth"></canvas>
    </div>

    <asp:Literal ID="litChartScript" runat="server" />
</asp:Content>
