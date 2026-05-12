using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin(Response, Session);

            if (!IsPostBack)
            {
                LoadStatistics();
                LoadCharts();
                LoadRecentActivity();
            }
        }

        private void LoadStatistics()
        {
            bool isLawyer = AuthHelper.IsInRole(Session, "Lawyer");
            int userId = AuthHelper.GetCurrentUserID(Session);

            // Active Cases
            object result;
            if (isLawyer)
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Cases WHERE Status IN ('Open', 'In Progress') AND OwnerUserID = @UserID",
                    new SqlParameter("@UserID", userId));
            }
            else
            {
                result = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM Cases WHERE Status IN ('Open', 'In Progress')");
            }
            lblActiveCases.Text = result?.ToString() ?? "0";

            // Upcoming Hearings
            if (isLawyer)
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Tasks t INNER JOIN Cases c ON t.CaseID = c.CaseID WHERE t.TaskType = 'Hearing' AND t.DueDate >= GETDATE() AND t.Status != 'Completed' AND c.OwnerUserID = @UserID",
                    new SqlParameter("@UserID", userId));
            }
            else
            {
                result = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM Tasks WHERE TaskType = 'Hearing' AND DueDate >= GETDATE() AND Status != 'Completed'");
            }
            lblUpcomingHearings.Text = result?.ToString() ?? "0";

            // Unpaid Invoices
            if (isLawyer)
            {
                result = DBHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Invoices i INNER JOIN Cases c ON i.CaseID = c.CaseID WHERE i.Status = 'Unpaid' AND c.OwnerUserID = @UserID",
                    new SqlParameter("@UserID", userId));
            }
            else
            {
                result = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM Invoices WHERE Status = 'Unpaid'");
            }
            lblUnpaidInvoices.Text = result?.ToString() ?? "0";

            // Unbilled Hours (for Lawyers and Admins)
            if (!AuthHelper.IsInRole(Session, "Clerk"))
            {
                pnlUnbilledHours.Visible = true;
                if (isLawyer)
                {
                    result = DBHelper.ExecuteScalar(
                        "SELECT ISNULL(SUM(a.DurationHours), 0) FROM Activities a INNER JOIN Cases c ON a.CaseID = c.CaseID WHERE a.Billed = 0 AND c.OwnerUserID = @UserID",
                        new SqlParameter("@UserID", userId));
                }
                else
                {
                    result = DBHelper.ExecuteScalar("SELECT ISNULL(SUM(DurationHours), 0) FROM Activities WHERE Billed = 0");
                }
                lblUnbilledHours.Text = result != null ? Convert.ToDecimal(result).ToString("N1") : "0";
            }
        }

        private void LoadCharts()
        {
            bool isLawyer = AuthHelper.IsInRole(Session, "Lawyer");
            int userId = AuthHelper.GetCurrentUserID(Session);

            // Cases by Type data
            DataTable dtTypes;
            if (isLawyer)
            {
                dtTypes = DBHelper.ExecuteQuery(
                    "SELECT CaseType, COUNT(*) AS Count FROM Cases WHERE OwnerUserID = @UserID GROUP BY CaseType ORDER BY CaseType",
                    new SqlParameter("@UserID", userId));
            }
            else
            {
                dtTypes = DBHelper.ExecuteQuery(
                    "SELECT CaseType, COUNT(*) AS Count FROM Cases GROUP BY CaseType ORDER BY CaseType");
            }

            StringBuilder labels = new StringBuilder();
            StringBuilder data = new StringBuilder();
            foreach (DataRow row in dtTypes.Rows)
            {
                if (labels.Length > 0) { labels.Append(","); data.Append(","); }
                labels.AppendFormat("'{0}'", row["CaseType"].ToString().Replace("'", "\\'"));
                data.Append(row["Count"]);
            }

            // If no data, provide defaults
            if (dtTypes.Rows.Count == 0)
            {
                labels.Append("'No Data'");
                data.Append("0");
            }

            // Monthly resolution data (last 6 months)
            DataTable dtResolution;
            if (isLawyer)
            {
                dtResolution = DBHelper.ExecuteQuery(
                    @"SELECT MONTH(CreatedAt) AS Month, COUNT(*) AS Count
                      FROM Cases WHERE Status = 'Closed' AND CreatedAt >= DATEADD(MONTH, -6, GETDATE()) AND OwnerUserID = @UserID
                      GROUP BY MONTH(CreatedAt) ORDER BY MONTH(CreatedAt)",
                    new SqlParameter("@UserID", userId));
            }
            else
            {
                dtResolution = DBHelper.ExecuteQuery(
                    @"SELECT MONTH(CreatedAt) AS Month, COUNT(*) AS Count
                      FROM Cases WHERE Status = 'Closed' AND CreatedAt >= DATEADD(MONTH, -6, GETDATE())
                      GROUP BY MONTH(CreatedAt) ORDER BY MONTH(CreatedAt)");
            }

            StringBuilder resLabels = new StringBuilder();
            StringBuilder resData = new StringBuilder();
            string[] monthNames = { "", "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
            foreach (DataRow row in dtResolution.Rows)
            {
                if (resLabels.Length > 0) { resLabels.Append(","); resData.Append(","); }
                int monthNum = Convert.ToInt32(row["Month"]);
                resLabels.AppendFormat("'{0}'", monthNames[monthNum]);
                resData.Append(row["Count"]);
            }

            if (dtResolution.Rows.Count == 0)
            {
                resLabels.Append("'Jan','Feb','Mar','Apr','May','Jun'");
                resData.Append("0,0,0,0,0,0");
            }

            string script = string.Format(@"
                <script>
                document.addEventListener('DOMContentLoaded', function() {{
                    // Cases by Type - Bar Chart
                    new Chart(document.getElementById('casesByTypeChart'), {{
                        type: 'bar',
                        data: {{
                            labels: [{0}],
                            datasets: [{{
                                label: 'Cases',
                                data: [{1}],
                                backgroundColor: ['#3B82F6', '#60A5FA', '#93C5FD', '#BFDBFE', '#DBEAFE'],
                                borderRadius: 6
                            }}]
                        }},
                        options: {{
                            responsive: true,
                            plugins: {{ legend: {{ display: false }} }},
                            scales: {{ y: {{ beginAtZero: true, ticks: {{ stepSize: 1 }} }} }}
                        }}
                    }});

                    // Resolution Rate - Line Chart
                    new Chart(document.getElementById('resolutionRateChart'), {{
                        type: 'line',
                        data: {{
                            labels: [{2}],
                            datasets: [{{
                                label: 'Resolved Cases',
                                data: [{3}],
                                borderColor: '#2563EB',
                                backgroundColor: 'rgba(37, 99, 235, 0.1)',
                                fill: true,
                                tension: 0.4
                            }}]
                        }},
                        options: {{
                            responsive: true,
                            plugins: {{ legend: {{ display: false }} }},
                            scales: {{ y: {{ beginAtZero: true, ticks: {{ stepSize: 1 }} }} }}
                        }}
                    }});
                }});
                </script>", labels, data, resLabels, resData);

            litChartScript.Text = script;
        }

        private void LoadRecentActivity()
        {
            bool isLawyer = AuthHelper.IsInRole(Session, "Lawyer");
            int userId = AuthHelper.GetCurrentUserID(Session);

            DataTable dt;
            if (isLawyer)
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT TOP 10 Activity, CreatedAt FROM (
                        SELECT 'New case: ' + c.Title AS Activity, c.CreatedAt FROM Cases c WHERE c.OwnerUserID = @UserID
                        UNION ALL
                        SELECT 'Invoice ' + i.InvoiceNumber + ' created' AS Activity, i.IssuedOn AS CreatedAt FROM Invoices i INNER JOIN Cases c2 ON i.CaseID = c2.CaseID WHERE i.InvoiceNumber IS NOT NULL AND c2.OwnerUserID = @UserID
                        UNION ALL
                        SELECT 'Task: ' + t.Title AS Activity, t.CreatedAt FROM Tasks t INNER JOIN Cases c3 ON t.CaseID = c3.CaseID WHERE c3.OwnerUserID = @UserID
                        UNION ALL
                        SELECT a.ActivityType + ': ' + ISNULL(a.Description, '') AS Activity, a.CreatedAt FROM Activities a INNER JOIN Cases c4 ON a.CaseID = c4.CaseID WHERE c4.OwnerUserID = @UserID
                    ) AS AllActivity ORDER BY CreatedAt DESC",
                    new SqlParameter("@UserID", userId));
            }
            else
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT TOP 10 Activity, CreatedAt FROM (
                        SELECT 'New case: ' + Title AS Activity, CreatedAt FROM Cases
                        UNION ALL
                        SELECT 'New client: ' + Name AS Activity, CreatedAt FROM Clients
                        UNION ALL
                        SELECT 'Invoice ' + InvoiceNumber + ' created' AS Activity, IssuedOn AS CreatedAt FROM Invoices WHERE InvoiceNumber IS NOT NULL
                        UNION ALL
                        SELECT 'Task: ' + Title AS Activity, CreatedAt FROM Tasks
                        UNION ALL
                        SELECT ActivityType + ': ' + ISNULL(Description, '') AS Activity, CreatedAt FROM Activities
                    ) AS AllActivity ORDER BY CreatedAt DESC");
            }

            if (dt.Rows.Count > 0)
            {
                rptRecentActivity.DataSource = dt;
                rptRecentActivity.DataBind();
            }
            else
            {
                rptRecentActivity.Visible = false;
                lblNoActivity.Visible = true;
            }
        }
    }
}
