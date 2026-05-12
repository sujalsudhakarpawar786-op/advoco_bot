using System;
using System.Data;
using System.Data.SqlClient;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class CaseNew : System.Web.UI.Page
    {
        private int editCaseId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireRole(Response, Session, "Admin");

            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out editCaseId);

            // Show lawyer assignment panel for Admin
            if (AuthHelper.IsInRole(Session, "Admin"))
            {
                pnlAssignLawyer.Visible = true;
            }

            if (!IsPostBack)
            {
                LoadClients();
                if (AuthHelper.IsInRole(Session, "Admin"))
                    LoadLawyers();

                if (editCaseId > 0)
                {
                    lblPageTitle.Text = "Edit Case";
                    LoadCase();
                }
                else
                {
                    txtStartDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                }
            }
        }

        private void LoadClients()
        {
            DataTable dt = DBHelper.ExecuteQuery("SELECT ClientID, Name FROM Clients ORDER BY Name");
            ddlClient.Items.Clear();
            ddlClient.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Client --", ""));
            foreach (DataRow row in dt.Rows)
            {
                ddlClient.Items.Add(new System.Web.UI.WebControls.ListItem(row["Name"].ToString(), row["ClientID"].ToString()));
            }
        }

        private void LoadLawyers()
        {
            DataTable dt = DBHelper.ExecuteQuery("SELECT UserID, Name FROM Users WHERE Role = 'Lawyer' ORDER BY Name");
            ddlLawyer.Items.Clear();
            ddlLawyer.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Lawyer --", ""));
            foreach (DataRow row in dt.Rows)
            {
                ddlLawyer.Items.Add(new System.Web.UI.WebControls.ListItem(row["Name"].ToString(), row["UserID"].ToString()));
            }
        }

        protected void btnSuggestLawyer_Click(object sender, EventArgs e)
        {
            string caseType = ddlCaseType.SelectedValue;
            string court = txtCourt.Text.Trim();

            DataTable dt = DBHelper.ExecuteQuery(
                @"SELECT TOP 1 u.UserID, u.Name,
                    CASE WHEN ',' + lp.Specialities + ',' LIKE '%,' + @CaseType + ',%' THEN 2 ELSE 0 END +
                    CASE WHEN lp.Courts LIKE '%' + @Court + '%' AND @Court != '' THEN 2 ELSE 0 END AS MatchScore
                  FROM Users u
                  INNER JOIN LawyerProfiles lp ON u.UserID = lp.UserID
                  WHERE u.Role = 'Lawyer'
                  ORDER BY MatchScore DESC, lp.ExperienceYears DESC",
                new SqlParameter("@CaseType", caseType),
                new SqlParameter("@Court", court));

            if (dt.Rows.Count > 0)
            {
                string lawyerId = dt.Rows[0]["UserID"].ToString();
                string lawyerName = dt.Rows[0]["Name"].ToString();
                int score = Convert.ToInt32(dt.Rows[0]["MatchScore"]);

                ddlLawyer.SelectedValue = lawyerId;

                string reason = "";
                if (score >= 4) reason = "Matches speciality and court";
                else if (score >= 2) reason = "Matches speciality or court";
                else reason = "Best available (most experienced)";

                lblSuggestion.Text = "Suggested: " + lawyerName + " — " + reason;
                lblSuggestion.Visible = true;
            }
            else
            {
                lblSuggestion.Text = "No lawyer profiles found. Please create lawyer profiles first.";
                lblSuggestion.Visible = true;
            }
        }

        private void LoadCase()
        {
            DataTable dt = DBHelper.ExecuteQuery("SELECT Title, ClientID, OwnerUserID, CaseType, Court, Status, StartDate FROM Cases WHERE CaseID = @CaseID",
                new SqlParameter("@CaseID", editCaseId));

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtTitle.Text = row["Title"].ToString();
                ddlClient.SelectedValue = row["ClientID"].ToString();
                ddlCaseType.SelectedValue = row["CaseType"].ToString();
                txtCourt.Text = row["Court"].ToString();
                ddlStatus.SelectedValue = row["Status"].ToString();
                if (row["StartDate"] != DBNull.Value)
                    txtStartDate.Text = Convert.ToDateTime(row["StartDate"]).ToString("yyyy-MM-dd");

                // Load assigned lawyer for Admin
                if (AuthHelper.IsInRole(Session, "Admin") && row["OwnerUserID"] != DBNull.Value)
                {
                    ddlLawyer.SelectedValue = row["OwnerUserID"].ToString();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                lblError.Text = "Case title is required.";
                lblError.Visible = true;
                return;
            }

            if (string.IsNullOrEmpty(ddlClient.SelectedValue))
            {
                lblError.Text = "Please select a client.";
                lblError.Visible = true;
                return;
            }

            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out editCaseId);

            DateTime? startDate = null;
            if (!string.IsNullOrEmpty(txtStartDate.Text))
                startDate = DateTime.Parse(txtStartDate.Text);

            // Determine the owner (assigned lawyer)
            int ownerUserId = AuthHelper.GetCurrentUserID(Session);
            if (AuthHelper.IsInRole(Session, "Admin") && !string.IsNullOrEmpty(ddlLawyer.SelectedValue))
            {
                ownerUserId = int.Parse(ddlLawyer.SelectedValue);
            }

            if (editCaseId > 0)
            {
                DBHelper.ExecuteNonQuery(
                    @"UPDATE Cases SET Title=@Title, ClientID=@ClientID, OwnerUserID=@OwnerUserID, CaseType=@CaseType, Court=@Court,
                      Status=@Status, StartDate=@StartDate WHERE CaseID=@CaseID",
                    new SqlParameter("@Title", title),
                    new SqlParameter("@ClientID", int.Parse(ddlClient.SelectedValue)),
                    new SqlParameter("@OwnerUserID", ownerUserId),
                    new SqlParameter("@CaseType", ddlCaseType.SelectedValue),
                    new SqlParameter("@Court", txtCourt.Text.Trim()),
                    new SqlParameter("@Status", ddlStatus.SelectedValue),
                    new SqlParameter("@StartDate", (object)startDate ?? DBNull.Value),
                    new SqlParameter("@CaseID", editCaseId));

                Response.Redirect("CaseDetails.aspx?id=" + editCaseId, true);
            }
            else
            {
                object result = DBHelper.ExecuteScalar(
                    @"INSERT INTO Cases (Title, ClientID, OwnerUserID, CaseType, Court, Status, StartDate)
                      VALUES (@Title, @ClientID, @OwnerUserID, @CaseType, @Court, @Status, @StartDate);
                      SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@Title", title),
                    new SqlParameter("@ClientID", int.Parse(ddlClient.SelectedValue)),
                    new SqlParameter("@OwnerUserID", ownerUserId),
                    new SqlParameter("@CaseType", ddlCaseType.SelectedValue),
                    new SqlParameter("@Court", txtCourt.Text.Trim()),
                    new SqlParameter("@Status", ddlStatus.SelectedValue),
                    new SqlParameter("@StartDate", (object)startDate ?? DBNull.Value));

                int newCaseId = Convert.ToInt32(result);
                Response.Redirect("CaseDetails.aspx?id=" + newCaseId, true);
            }
        }
    }
}
