using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class ActivityLog : System.Web.UI.Page
    {
        public bool IsAdmin { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAnyRole(Response, Session, "Admin", "Lawyer");
            IsAdmin = AuthHelper.IsInRole(Session, "Admin");

            if (!IsPostBack)
            {
                LoadActivities();
            }
        }

        private void LoadActivities()
        {
            int userId = AuthHelper.GetCurrentUserID(Session);
            string query = @"SELECT a.ActivityID, a.CaseID, a.ActivityType, a.Description, a.ActivityDate,
                                    a.DurationHours, a.Billed, c.Title AS CaseTitle, u.Name AS LawyerName
                             FROM Activities a
                             INNER JOIN Cases c ON a.CaseID = c.CaseID
                             INNER JOIN Users u ON a.UserID = u.UserID
                             WHERE 1=1";

            List<SqlParameter> parameters = new List<SqlParameter>();

            // Role-based filtering
            if (!IsAdmin)
            {
                query += " AND a.UserID = @UserID";
                parameters.Add(new SqlParameter("@UserID", userId));
            }

            // Date filters
            if (!string.IsNullOrEmpty(txtFromDate.Text))
            {
                query += " AND a.ActivityDate >= @FromDate";
                parameters.Add(new SqlParameter("@FromDate", DateTime.Parse(txtFromDate.Text)));
            }
            if (!string.IsNullOrEmpty(txtToDate.Text))
            {
                query += " AND a.ActivityDate <= @ToDate";
                parameters.Add(new SqlParameter("@ToDate", DateTime.Parse(txtToDate.Text)));
            }

            query += " ORDER BY a.ActivityDate DESC";

            DataTable dt = DBHelper.ExecuteQuery(query, parameters.ToArray());

            if (dt.Rows.Count > 0)
            {
                rptActivities.DataSource = dt;
                rptActivities.DataBind();
                rptActivities.Visible = true;
                lblNoActivities.Visible = false;
            }
            else
            {
                rptActivities.Visible = false;
                lblNoActivities.Visible = true;
            }

            // Summary stats
            string sumQuery = @"SELECT
                ISNULL(SUM(a.DurationHours), 0) AS TotalHours,
                ISNULL(SUM(CASE WHEN a.Billed = 0 THEN a.DurationHours ELSE 0 END), 0) AS UnbilledHours,
                COUNT(*) AS TotalCount
                FROM Activities a WHERE 1=1";

            List<SqlParameter> sumParams = new List<SqlParameter>();
            if (!IsAdmin)
            {
                sumQuery += " AND a.UserID = @UserID";
                sumParams.Add(new SqlParameter("@UserID", userId));
            }
            if (!string.IsNullOrEmpty(txtFromDate.Text))
            {
                sumQuery += " AND a.ActivityDate >= @FromDate";
                sumParams.Add(new SqlParameter("@FromDate", DateTime.Parse(txtFromDate.Text)));
            }
            if (!string.IsNullOrEmpty(txtToDate.Text))
            {
                sumQuery += " AND a.ActivityDate <= @ToDate";
                sumParams.Add(new SqlParameter("@ToDate", DateTime.Parse(txtToDate.Text)));
            }

            DataTable dtSum = DBHelper.ExecuteQuery(sumQuery, sumParams.ToArray());
            if (dtSum.Rows.Count > 0)
            {
                lblTotalHours.Text = Convert.ToDecimal(dtSum.Rows[0]["TotalHours"]).ToString("N2");
                lblUnbilledHours.Text = Convert.ToDecimal(dtSum.Rows[0]["UnbilledHours"]).ToString("N2");
                lblTotalActivities.Text = dtSum.Rows[0]["TotalCount"].ToString();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadActivities();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = "";
            txtToDate.Text = "";
            LoadActivities();
        }
    }
}
