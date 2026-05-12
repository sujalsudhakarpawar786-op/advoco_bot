using System;
using System.Data;
using System.Data.SqlClient;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class Cases : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin(Response, Session);
            if (!IsPostBack)
            {
                LoadCases();
                if (!AuthHelper.IsInRole(Session, "Admin"))
                    lnkNewCase.Visible = false;
            }
        }

        private void LoadCases(string search = "", string statusFilter = "")
        {
            string query = @"SELECT c.CaseID, c.Title, cl.Name AS ClientName, c.CaseType, c.Court, c.Status, c.StartDate
                            FROM Cases c LEFT JOIN Clients cl ON c.ClientID = cl.ClientID
                            WHERE 1=1";

            var parameters = new System.Collections.Generic.List<SqlParameter>();

            // Lawyers only see their own cases
            if (AuthHelper.IsInRole(Session, "Lawyer"))
            {
                query += " AND c.OwnerUserID = @UserID";
                parameters.Add(new SqlParameter("@UserID", AuthHelper.GetCurrentUserID(Session)));
            }

            if (!string.IsNullOrEmpty(search))
            {
                query += " AND (c.Title LIKE @Search OR cl.Name LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", "%" + search + "%"));
            }
            if (!string.IsNullOrEmpty(statusFilter))
            {
                query += " AND c.Status = @Status";
                parameters.Add(new SqlParameter("@Status", statusFilter));
            }

            query += " ORDER BY c.CreatedAt DESC";

            DataTable dt = DBHelper.ExecuteQuery(query, parameters.ToArray());
            if (dt.Rows.Count > 0)
            {
                rptCases.DataSource = dt;
                rptCases.DataBind();
                rptCases.Visible = true;
                lblNoCases.Visible = false;
            }
            else
            {
                rptCases.Visible = false;
                lblNoCases.Visible = true;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCases(txtSearch.Text.Trim(), ddlStatusFilter.SelectedValue);
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCases(txtSearch.Text.Trim(), ddlStatusFilter.SelectedValue);
        }
    }
}
