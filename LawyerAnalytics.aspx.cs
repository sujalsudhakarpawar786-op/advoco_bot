using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class LawyerAnalytics : System.Web.UI.Page
    {
        private int targetUserId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAnyRole(Response, Session, "Admin", "Lawyer");

            if (!IsPostBack)
            {
                if (AuthHelper.IsInRole(Session, "Admin"))
                {
                    pnlFilter.Visible = true;
                    LoadLawyerDropdown();
                    targetUserId = 0; // All lawyers
                }
                else
                {
                    targetUserId = AuthHelper.GetCurrentUserID(Session);
                }

                LoadStatCards();
                LoadCharts();
            }
        }

        private void LoadLawyerDropdown()
        {
            DataTable dt = DBHelper.ExecuteQuery("SELECT UserID, Name FROM Users WHERE Role = 'Lawyer' ORDER BY Name");
            ddlLawyerFilter.Items.Clear();
            ddlLawyerFilter.Items.Add(new ListItem("All Lawyers", "0"));
            foreach (DataRow row in dt.Rows)
            {
                ddlLawyerFilter.Items.Add(new ListItem(row["Name"].ToString(), row["UserID"].ToString()));
            }
        }

        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            int.TryParse(ddlLawyerFilter.SelectedValue, out targetUserId);
            LoadStatCards();
            LoadCharts();
        }

        private void LoadStatCards()
        {
            if (AuthHelper.IsInRole(Session, "Lawyer"))
                targetUserId = AuthHelper.GetCurrentUserID(Session);
            else if (IsPostBack)
                int.TryParse(ddlLawyerFilter.SelectedValue, out targetUserId);

            object result;

            // Total Cases
            if (targetUserId > 0)
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Cases WHERE OwnerUserID = @UserID",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Cases WHERE OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer')");
            }
            lblStatTotalCases.Text = result?.ToString() ?? "0";

            // Win Rate
            if (targetUserId > 0)
            {
                result = DBHelper.ExecuteScalar(
                    @"SELECT CAST(ISNULL(
                        COUNT(CASE WHEN CaseResult='Won' THEN 1 END) * 100.0 /
                        NULLIF(COUNT(CASE WHEN CaseResult IS NOT NULL THEN 1 END), 0)
                      , 0) AS INT)
                      FROM Cases WHERE OwnerUserID = @UserID",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                result = DBHelper.ExecuteScalar(
                    @"SELECT CAST(ISNULL(
                        COUNT(CASE WHEN CaseResult='Won' THEN 1 END) * 100.0 /
                        NULLIF(COUNT(CASE WHEN CaseResult IS NOT NULL THEN 1 END), 0)
                      , 0) AS INT)
                      FROM Cases WHERE OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer')");
            }
            lblStatWinRate.Text = (result?.ToString() ?? "0") + "%";

            // Total Hearings
            if (targetUserId > 0)
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Tasks t INNER JOIN Cases c ON t.CaseID = c.CaseID WHERE t.TaskType = 'Hearing' AND c.OwnerUserID = @UserID",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Tasks t INNER JOIN Cases c ON t.CaseID = c.CaseID WHERE t.TaskType = 'Hearing' AND c.OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer')");
            }
            lblStatTotalHearings.Text = result?.ToString() ?? "0";

            // Total Hours
            if (targetUserId > 0)
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT ISNULL(SUM(a.DurationHours),0) FROM Activities a INNER JOIN Cases c ON a.CaseID = c.CaseID WHERE c.OwnerUserID = @UserID",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT ISNULL(SUM(a.DurationHours),0) FROM Activities a INNER JOIN Cases c ON a.CaseID = c.CaseID WHERE c.OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer')");
            }
            lblStatTotalHours.Text = result != null ? Convert.ToDecimal(result).ToString("N1") : "0";

            // Revenue Generated (Paid invoices)
            if (targetUserId > 0)
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT ISNULL(SUM(i.TotalAmount),0) FROM Invoices i INNER JOIN Cases c ON i.CaseID = c.CaseID WHERE i.Status = 'Paid' AND c.OwnerUserID = @UserID",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT ISNULL(SUM(i.TotalAmount),0) FROM Invoices i INNER JOIN Cases c ON i.CaseID = c.CaseID WHERE i.Status = 'Paid' AND c.OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer')");
            }
            lblStatRevenue.Text = result != null ? Convert.ToDecimal(result).ToString("N0") : "0";

            // Avg Case Duration
            if (targetUserId > 0)
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT ISNULL(AVG(DATEDIFF(DAY, StartDate, ISNULL(CASE WHEN Status='Closed' THEN CreatedAt END, GETDATE()))),0) FROM Cases WHERE StartDate IS NOT NULL AND OwnerUserID = @UserID",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT ISNULL(AVG(DATEDIFF(DAY, StartDate, ISNULL(CASE WHEN Status='Closed' THEN CreatedAt END, GETDATE()))),0) FROM Cases WHERE StartDate IS NOT NULL AND OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer')");
            }
            lblStatAvgDuration.Text = result?.ToString() ?? "0";
        }

        private void LoadCharts()
        {
            if (AuthHelper.IsInRole(Session, "Lawyer"))
                targetUserId = AuthHelper.GetCurrentUserID(Session);
            else if (IsPostBack)
                int.TryParse(ddlLawyerFilter.SelectedValue, out targetUserId);

            // 1. Cases vs Hearings Trend (last 12 months)
            string casesVsHearingsLabels, casesData, hearingsData;
            LoadCasesVsHearings(out casesVsHearingsLabels, out casesData, out hearingsData);

            // 2. Win/Loss Ratio
            string winLossLabels, winLossData, winLossColors;
            LoadWinLoss(out winLossLabels, out winLossData, out winLossColors);

            // 3. Activity Breakdown
            string activityLabels, activityData, activityColors;
            LoadActivityBreakdown(out activityLabels, out activityData, out activityColors);

            // 4. Revenue Over Time
            string revenueLabels, revenueData;
            LoadRevenueOverTime(out revenueLabels, out revenueData);

            // 5. Hours Per Month
            string hoursLabels, hoursData;
            LoadHoursPerMonth(out hoursLabels, out hoursData);

            string script = string.Format(@"
                <script>
                document.addEventListener('DOMContentLoaded', function() {{
                    // Cases vs Hearings Trend
                    new Chart(document.getElementById('chartCasesVsHearings'), {{
                        type: 'bar',
                        data: {{
                            labels: [{0}],
                            datasets: [
                                {{ label: 'Cases', data: [{1}], backgroundColor: '#3B82F6', borderRadius: 4 }},
                                {{ label: 'Hearings', data: [{2}], backgroundColor: '#F59E0B', borderRadius: 4 }}
                            ]
                        }},
                        options: {{
                            responsive: true,
                            scales: {{ y: {{ beginAtZero: true, ticks: {{ stepSize: 1 }} }} }}
                        }}
                    }});

                    // Win/Loss Ratio
                    new Chart(document.getElementById('chartWinLoss'), {{
                        type: 'doughnut',
                        data: {{
                            labels: [{3}],
                            datasets: [{{ data: [{4}], backgroundColor: [{5}] }}]
                        }},
                        options: {{
                            responsive: true,
                            plugins: {{ legend: {{ position: 'bottom' }} }}
                        }}
                    }});

                    // Activity Breakdown
                    new Chart(document.getElementById('chartActivityBreakdown'), {{
                        type: 'doughnut',
                        data: {{
                            labels: [{6}],
                            datasets: [{{ data: [{7}], backgroundColor: [{8}] }}]
                        }},
                        options: {{
                            responsive: true,
                            plugins: {{ legend: {{ position: 'bottom' }} }}
                        }}
                    }});

                    // Revenue Over Time
                    new Chart(document.getElementById('chartRevenue'), {{
                        type: 'line',
                        data: {{
                            labels: [{9}],
                            datasets: [{{
                                label: 'Revenue (\u20B9)',
                                data: [{10}],
                                borderColor: '#2563EB',
                                backgroundColor: 'rgba(37, 99, 235, 0.1)',
                                fill: true,
                                tension: 0.4
                            }}]
                        }},
                        options: {{
                            responsive: true,
                            scales: {{ y: {{ beginAtZero: true }} }}
                        }}
                    }});

                    // Hours Per Month
                    new Chart(document.getElementById('chartHoursPerMonth'), {{
                        type: 'bar',
                        data: {{
                            labels: [{11}],
                            datasets: [{{
                                label: 'Hours',
                                data: [{12}],
                                backgroundColor: '#10B981',
                                borderRadius: 6
                            }}]
                        }},
                        options: {{
                            responsive: true,
                            plugins: {{ legend: {{ display: false }} }},
                            scales: {{ y: {{ beginAtZero: true }} }}
                        }}
                    }});
                }});
                </script>",
                casesVsHearingsLabels, casesData, hearingsData,
                winLossLabels, winLossData, winLossColors,
                activityLabels, activityData, activityColors,
                revenueLabels, revenueData,
                hoursLabels, hoursData);

            litChartScript.Text = script;
        }

        private void LoadCasesVsHearings(out string labels, out string casesData, out string hearingsData)
        {
            DataTable dt;
            if (targetUserId > 0)
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT FORMAT(m.Month, 'yyyy-MM') AS MonthLabel,
                             ISNULL(cs.CaseCount, 0) AS CaseCount,
                             ISNULL(hr.HearingCount, 0) AS HearingCount
                      FROM (
                          SELECT DATEADD(MONTH, -n, DATEADD(DAY, 1-DAY(GETDATE()), GETDATE())) AS Month
                          FROM (VALUES(0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11)) AS nums(n)
                      ) m
                      LEFT JOIN (
                          SELECT DATEADD(DAY, 1-DAY(StartDate), StartDate) AS Mon, COUNT(*) AS CaseCount
                          FROM Cases WHERE OwnerUserID = @UserID AND StartDate >= DATEADD(MONTH, -11, GETDATE())
                          GROUP BY DATEADD(DAY, 1-DAY(StartDate), StartDate)
                      ) cs ON FORMAT(cs.Mon, 'yyyy-MM') = FORMAT(m.Month, 'yyyy-MM')
                      LEFT JOIN (
                          SELECT DATEADD(DAY, 1-DAY(t.DueDate), t.DueDate) AS Mon, COUNT(*) AS HearingCount
                          FROM Tasks t INNER JOIN Cases c ON t.CaseID = c.CaseID
                          WHERE t.TaskType = 'Hearing' AND c.OwnerUserID = @UserID AND t.DueDate >= DATEADD(MONTH, -11, GETDATE())
                          GROUP BY DATEADD(DAY, 1-DAY(t.DueDate), t.DueDate)
                      ) hr ON FORMAT(hr.Mon, 'yyyy-MM') = FORMAT(m.Month, 'yyyy-MM')
                      ORDER BY m.Month",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT FORMAT(m.Month, 'yyyy-MM') AS MonthLabel,
                             ISNULL(cs.CaseCount, 0) AS CaseCount,
                             ISNULL(hr.HearingCount, 0) AS HearingCount
                      FROM (
                          SELECT DATEADD(MONTH, -n, DATEADD(DAY, 1-DAY(GETDATE()), GETDATE())) AS Month
                          FROM (VALUES(0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11)) AS nums(n)
                      ) m
                      LEFT JOIN (
                          SELECT DATEADD(DAY, 1-DAY(StartDate), StartDate) AS Mon, COUNT(*) AS CaseCount
                          FROM Cases WHERE OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer') AND StartDate >= DATEADD(MONTH, -11, GETDATE())
                          GROUP BY DATEADD(DAY, 1-DAY(StartDate), StartDate)
                      ) cs ON FORMAT(cs.Mon, 'yyyy-MM') = FORMAT(m.Month, 'yyyy-MM')
                      LEFT JOIN (
                          SELECT DATEADD(DAY, 1-DAY(t.DueDate), t.DueDate) AS Mon, COUNT(*) AS HearingCount
                          FROM Tasks t INNER JOIN Cases c ON t.CaseID = c.CaseID
                          WHERE t.TaskType = 'Hearing' AND c.OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer') AND t.DueDate >= DATEADD(MONTH, -11, GETDATE())
                          GROUP BY DATEADD(DAY, 1-DAY(t.DueDate), t.DueDate)
                      ) hr ON FORMAT(hr.Mon, 'yyyy-MM') = FORMAT(m.Month, 'yyyy-MM')
                      ORDER BY m.Month");
            }

            StringBuilder lbls = new StringBuilder();
            StringBuilder cData = new StringBuilder();
            StringBuilder hData = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                if (lbls.Length > 0) { lbls.Append(","); cData.Append(","); hData.Append(","); }
                lbls.AppendFormat("'{0}'", row["MonthLabel"]);
                cData.Append(row["CaseCount"]);
                hData.Append(row["HearingCount"]);
            }
            labels = lbls.Length > 0 ? lbls.ToString() : "'No Data'";
            casesData = cData.Length > 0 ? cData.ToString() : "0";
            hearingsData = hData.Length > 0 ? hData.ToString() : "0";
        }

        private void LoadWinLoss(out string labels, out string data, out string colors)
        {
            DataTable dt;
            if (targetUserId > 0)
            {
                dt = DBHelper.ExecuteQuery(
                    "SELECT CaseResult, COUNT(*) AS Count FROM Cases WHERE CaseResult IS NOT NULL AND OwnerUserID = @UserID GROUP BY CaseResult",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                dt = DBHelper.ExecuteQuery(
                    "SELECT CaseResult, COUNT(*) AS Count FROM Cases WHERE CaseResult IS NOT NULL AND OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer') GROUP BY CaseResult");
            }

            StringBuilder lbls = new StringBuilder();
            StringBuilder vals = new StringBuilder();
            StringBuilder cols = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                if (lbls.Length > 0) { lbls.Append(","); vals.Append(","); cols.Append(","); }
                string result = row["CaseResult"].ToString();
                lbls.AppendFormat("'{0}'", result.Replace("'", "\\'"));
                vals.Append(row["Count"]);
                switch (result)
                {
                    case "Won": cols.Append("'#22C55E'"); break;
                    case "Lost": cols.Append("'#EF4444'"); break;
                    case "Settled": cols.Append("'#3B82F6'"); break;
                    case "Dismissed": cols.Append("'#94A3B8'"); break;
                    default: cols.Append("'#64748B'"); break;
                }
            }
            labels = lbls.Length > 0 ? lbls.ToString() : "'No Data'";
            data = vals.Length > 0 ? vals.ToString() : "0";
            colors = cols.Length > 0 ? cols.ToString() : "'#E2E8F0'";
        }

        private void LoadActivityBreakdown(out string labels, out string data, out string colors)
        {
            DataTable dt;
            if (targetUserId > 0)
            {
                dt = DBHelper.ExecuteQuery(
                    "SELECT a.ActivityType, COUNT(*) AS Count FROM Activities a INNER JOIN Cases c ON a.CaseID = c.CaseID WHERE c.OwnerUserID = @UserID GROUP BY a.ActivityType ORDER BY Count DESC",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                dt = DBHelper.ExecuteQuery(
                    "SELECT a.ActivityType, COUNT(*) AS Count FROM Activities a INNER JOIN Cases c ON a.CaseID = c.CaseID WHERE c.OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer') GROUP BY a.ActivityType ORDER BY Count DESC");
            }

            string[] palette = { "#3B82F6", "#F59E0B", "#10B981", "#EF4444", "#8B5CF6", "#EC4899", "#06B6D4", "#F97316" };
            StringBuilder lbls = new StringBuilder();
            StringBuilder vals = new StringBuilder();
            StringBuilder cols = new StringBuilder();
            int colorIdx = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (lbls.Length > 0) { lbls.Append(","); vals.Append(","); cols.Append(","); }
                lbls.AppendFormat("'{0}'", row["ActivityType"].ToString().Replace("'", "\\'"));
                vals.Append(row["Count"]);
                cols.AppendFormat("'{0}'", palette[colorIdx % palette.Length]);
                colorIdx++;
            }
            labels = lbls.Length > 0 ? lbls.ToString() : "'No Data'";
            data = vals.Length > 0 ? vals.ToString() : "0";
            colors = cols.Length > 0 ? cols.ToString() : "'#E2E8F0'";
        }

        private void LoadRevenueOverTime(out string labels, out string data)
        {
            DataTable dt;
            if (targetUserId > 0)
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT FORMAT(m.Month, 'yyyy-MM') AS MonthLabel, ISNULL(r.Revenue, 0) AS Revenue
                      FROM (
                          SELECT DATEADD(MONTH, -n, DATEADD(DAY, 1-DAY(GETDATE()), GETDATE())) AS Month
                          FROM (VALUES(0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11)) AS nums(n)
                      ) m
                      LEFT JOIN (
                          SELECT DATEADD(DAY, 1-DAY(i.IssuedOn), i.IssuedOn) AS Mon, SUM(i.TotalAmount) AS Revenue
                          FROM Invoices i INNER JOIN Cases c ON i.CaseID = c.CaseID
                          WHERE i.Status = 'Paid' AND c.OwnerUserID = @UserID AND i.IssuedOn >= DATEADD(MONTH, -11, GETDATE())
                          GROUP BY DATEADD(DAY, 1-DAY(i.IssuedOn), i.IssuedOn)
                      ) r ON FORMAT(r.Mon, 'yyyy-MM') = FORMAT(m.Month, 'yyyy-MM')
                      ORDER BY m.Month",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT FORMAT(m.Month, 'yyyy-MM') AS MonthLabel, ISNULL(r.Revenue, 0) AS Revenue
                      FROM (
                          SELECT DATEADD(MONTH, -n, DATEADD(DAY, 1-DAY(GETDATE()), GETDATE())) AS Month
                          FROM (VALUES(0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11)) AS nums(n)
                      ) m
                      LEFT JOIN (
                          SELECT DATEADD(DAY, 1-DAY(i.IssuedOn), i.IssuedOn) AS Mon, SUM(i.TotalAmount) AS Revenue
                          FROM Invoices i INNER JOIN Cases c ON i.CaseID = c.CaseID
                          WHERE i.Status = 'Paid' AND c.OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer') AND i.IssuedOn >= DATEADD(MONTH, -11, GETDATE())
                          GROUP BY DATEADD(DAY, 1-DAY(i.IssuedOn), i.IssuedOn)
                      ) r ON FORMAT(r.Mon, 'yyyy-MM') = FORMAT(m.Month, 'yyyy-MM')
                      ORDER BY m.Month");
            }

            StringBuilder lbls = new StringBuilder();
            StringBuilder vals = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                if (lbls.Length > 0) { lbls.Append(","); vals.Append(","); }
                lbls.AppendFormat("'{0}'", row["MonthLabel"]);
                vals.Append(Convert.ToDecimal(row["Revenue"]).ToString("F0"));
            }
            labels = lbls.Length > 0 ? lbls.ToString() : "'No Data'";
            data = vals.Length > 0 ? vals.ToString() : "0";
        }

        private void LoadHoursPerMonth(out string labels, out string data)
        {
            DataTable dt;
            if (targetUserId > 0)
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT FORMAT(m.Month, 'yyyy-MM') AS MonthLabel, ISNULL(h.Hours, 0) AS Hours
                      FROM (
                          SELECT DATEADD(MONTH, -n, DATEADD(DAY, 1-DAY(GETDATE()), GETDATE())) AS Month
                          FROM (VALUES(0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11)) AS nums(n)
                      ) m
                      LEFT JOIN (
                          SELECT DATEADD(DAY, 1-DAY(a.ActivityDate), a.ActivityDate) AS Mon, SUM(a.DurationHours) AS Hours
                          FROM Activities a INNER JOIN Cases c ON a.CaseID = c.CaseID
                          WHERE c.OwnerUserID = @UserID AND a.ActivityDate >= DATEADD(MONTH, -11, GETDATE())
                          GROUP BY DATEADD(DAY, 1-DAY(a.ActivityDate), a.ActivityDate)
                      ) h ON FORMAT(h.Mon, 'yyyy-MM') = FORMAT(m.Month, 'yyyy-MM')
                      ORDER BY m.Month",
                    new SqlParameter("@UserID", targetUserId));
            }
            else
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT FORMAT(m.Month, 'yyyy-MM') AS MonthLabel, ISNULL(h.Hours, 0) AS Hours
                      FROM (
                          SELECT DATEADD(MONTH, -n, DATEADD(DAY, 1-DAY(GETDATE()), GETDATE())) AS Month
                          FROM (VALUES(0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11)) AS nums(n)
                      ) m
                      LEFT JOIN (
                          SELECT DATEADD(DAY, 1-DAY(a.ActivityDate), a.ActivityDate) AS Mon, SUM(a.DurationHours) AS Hours
                          FROM Activities a INNER JOIN Cases c ON a.CaseID = c.CaseID
                          WHERE c.OwnerUserID IN (SELECT UserID FROM Users WHERE Role='Lawyer') AND a.ActivityDate >= DATEADD(MONTH, -11, GETDATE())
                          GROUP BY DATEADD(DAY, 1-DAY(a.ActivityDate), a.ActivityDate)
                      ) h ON FORMAT(h.Mon, 'yyyy-MM') = FORMAT(m.Month, 'yyyy-MM')
                      ORDER BY m.Month");
            }

            StringBuilder lbls = new StringBuilder();
            StringBuilder vals = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                if (lbls.Length > 0) { lbls.Append(","); vals.Append(","); }
                lbls.AppendFormat("'{0}'", row["MonthLabel"]);
                vals.Append(Convert.ToDecimal(row["Hours"]).ToString("F1"));
            }
            labels = lbls.Length > 0 ? lbls.ToString() : "'No Data'";
            data = vals.Length > 0 ? vals.ToString() : "0";
        }
    }
}
