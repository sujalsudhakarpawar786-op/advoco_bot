using System;
using System.Data;
using System.Data.SqlClient;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class CaseDetails : System.Web.UI.Page
    {
        private int caseId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin(Response, Session);

            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out caseId);

            if (caseId == 0)
            {
                Response.Redirect("Cases.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                LoadCaseDetails();
                LoadTasks();
                LoadDocuments();
                LoadInvoices();
                LoadActivities();
                LoadNotes();

                // Set the New Invoice link
                lnkNewInvoice.HRef = "InvoiceNew.aspx?caseId=" + caseId;

                // Admin: show reassign panel
                if (AuthHelper.IsInRole(Session, "Admin"))
                {
                    pnlReassign.Visible = true;
                    LoadLawyersForReassign();
                }

                // Case Result: visible to Admin and Lawyer
                if (!AuthHelper.IsInRole(Session, "Clerk"))
                {
                    pnlCaseResult.Visible = true;
                }

                // Clerk: read-only — hide action buttons
                if (AuthHelper.IsInRole(Session, "Clerk"))
                {
                    btnShowAddTask.Visible = false;
                    btnSaveNotes.Visible = false;
                    lnkNewInvoice.Visible = false;
                    txtNotes.Enabled = false;
                    btnShowAddActivity.Visible = false;
                }
            }
        }

        private void LoadCaseDetails()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                @"SELECT c.CaseID, c.Title, c.CaseType, c.Court, c.Status, c.StartDate, c.Notes, c.CaseResult,
                         cl.Name AS ClientName, u.Name AS LawyerName
                  FROM Cases c
                  LEFT JOIN Clients cl ON c.ClientID = cl.ClientID
                  LEFT JOIN Users u ON c.OwnerUserID = u.UserID
                  WHERE c.CaseID = @CaseID",
                new SqlParameter("@CaseID", caseId));

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                lblCaseId.Text = row["CaseID"].ToString();
                lblCaseName.Text = row["Title"].ToString();
                lblClient.Text = row["ClientName"].ToString();
                lblStatus.Text = row["Status"].ToString();
                lblCaseType.Text = row["CaseType"].ToString();
                lblCourt.Text = row["Court"].ToString();
                lblDateOpened.Text = row["StartDate"] != DBNull.Value
                    ? Convert.ToDateTime(row["StartDate"]).ToString("yyyy-MM-dd") : "N/A";
                lblAssignedLawyer.Text = row["LawyerName"] != DBNull.Value ? row["LawyerName"].ToString() : "Unassigned";

                // Set case result dropdown
                if (row["CaseResult"] != DBNull.Value)
                    ddlCaseResult.SelectedValue = row["CaseResult"].ToString();
            }
        }

        private void LoadLawyersForReassign()
        {
            DataTable dt = DBHelper.ExecuteQuery("SELECT UserID, Name FROM Users WHERE Role = 'Lawyer' ORDER BY Name");
            ddlReassign.Items.Clear();
            ddlReassign.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Lawyer --", ""));
            foreach (DataRow row in dt.Rows)
            {
                ddlReassign.Items.Add(new System.Web.UI.WebControls.ListItem(row["Name"].ToString(), row["UserID"].ToString()));
            }
        }

        protected void btnReassign_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out caseId);

            if (!string.IsNullOrEmpty(ddlReassign.SelectedValue))
            {
                DBHelper.ExecuteNonQuery(
                    "UPDATE Cases SET OwnerUserID = @NewUserID WHERE CaseID = @CaseID",
                    new SqlParameter("@NewUserID", int.Parse(ddlReassign.SelectedValue)),
                    new SqlParameter("@CaseID", caseId));

                lblReassignMsg.Text = "Case reassigned successfully.";
                lblReassignMsg.Visible = true;
                LoadCaseDetails();
            }
            SetActiveTab(0);
        }

        private void LoadTasks()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT TaskID, Title, DueDate, Status FROM Tasks WHERE CaseID = @CaseID ORDER BY DueDate",
                new SqlParameter("@CaseID", caseId));

            if (dt.Rows.Count > 0)
            {
                rptTasks.DataSource = dt;
                rptTasks.DataBind();
                rptTasks.Visible = true;
                lblNoTasks.Visible = false;
            }
            else
            {
                rptTasks.Visible = false;
                lblNoTasks.Visible = true;
            }
        }

        private void LoadDocuments()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT DocID, Title, TemplateName, CreatedAt FROM Documents WHERE CaseID = @CaseID ORDER BY CreatedAt DESC",
                new SqlParameter("@CaseID", caseId));

            if (dt.Rows.Count > 0)
            {
                rptDocuments.DataSource = dt;
                rptDocuments.DataBind();
                rptDocuments.Visible = true;
                lblNoDocuments.Visible = false;
            }
            else
            {
                rptDocuments.Visible = false;
                lblNoDocuments.Visible = true;
            }
        }

        private void LoadInvoices()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT InvoiceID, InvoiceNumber, TotalAmount, Status, IssuedOn FROM Invoices WHERE CaseID = @CaseID ORDER BY IssuedOn DESC",
                new SqlParameter("@CaseID", caseId));

            if (dt.Rows.Count > 0)
            {
                rptInvoices.DataSource = dt;
                rptInvoices.DataBind();
                rptInvoices.Visible = true;
                lblNoInvoices.Visible = false;
            }
            else
            {
                rptInvoices.Visible = false;
                lblNoInvoices.Visible = true;
            }
        }

        private void LoadActivities()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT ActivityID, ActivityType, Description, ActivityDate, DurationHours, Billed FROM Activities WHERE CaseID = @CaseID ORDER BY ActivityDate DESC",
                new SqlParameter("@CaseID", caseId));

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

            // Total hours
            object totalObj = DBHelper.ExecuteScalar(
                "SELECT ISNULL(SUM(DurationHours), 0) FROM Activities WHERE CaseID = @CaseID",
                new SqlParameter("@CaseID", caseId));
            lblTotalHours.Text = Convert.ToDecimal(totalObj).ToString("N2");

            // Show Generate Invoice link if unbilled activities exist
            object unbilledCount = DBHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Activities WHERE CaseID = @CaseID AND Billed = 0",
                new SqlParameter("@CaseID", caseId));
            int unbilled = Convert.ToInt32(unbilledCount);
            if (unbilled > 0 && !AuthHelper.IsInRole(Session, "Clerk"))
            {
                lnkGenerateInvoice.Visible = true;
                lnkGenerateInvoice.NavigateUrl = "InvoiceGenerate.aspx?caseId=" + caseId;
            }
        }

        private void LoadNotes()
        {
            DataTable dt = DBHelper.ExecuteQuery("SELECT Notes FROM Cases WHERE CaseID = @CaseID",
                new SqlParameter("@CaseID", caseId));
            if (dt.Rows.Count > 0 && dt.Rows[0]["Notes"] != DBNull.Value)
            {
                txtNotes.Text = dt.Rows[0]["Notes"].ToString();
            }
        }

        // Tab click handlers
        protected void tabOverview_Click(object sender, EventArgs e) { SetActiveTab(0); }
        protected void tabTasks_Click(object sender, EventArgs e) { SetActiveTab(1); }
        protected void tabDocuments_Click(object sender, EventArgs e) { SetActiveTab(2); }
        protected void tabInvoices_Click(object sender, EventArgs e) { SetActiveTab(3); }
        protected void tabActivities_Click(object sender, EventArgs e) { SetActiveTab(4); }
        protected void tabNotes_Click(object sender, EventArgs e) { SetActiveTab(5); }

        private void SetActiveTab(int index)
        {
            mvTabs.ActiveViewIndex = index;
            tabOverview.CssClass = index == 0 ? "tab-link active" : "tab-link";
            tabTasks.CssClass = index == 1 ? "tab-link active" : "tab-link";
            tabDocuments.CssClass = index == 2 ? "tab-link active" : "tab-link";
            tabInvoices.CssClass = index == 3 ? "tab-link active" : "tab-link";
            tabActivities.CssClass = index == 4 ? "tab-link active" : "tab-link";
            tabNotes.CssClass = index == 5 ? "tab-link active" : "tab-link";
        }

        // Tasks & Hearings
        protected void btnShowAddTask_Click(object sender, EventArgs e)
        {
            pnlAddTask.Visible = true;
            SetActiveTab(1);
        }

        protected void btnCancelTask_Click(object sender, EventArgs e)
        {
            pnlAddTask.Visible = false;
            SetActiveTab(1);
        }

        protected void btnSaveTask_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out caseId);

            string title = txtTaskTitle.Text.Trim();
            if (!string.IsNullOrEmpty(title))
            {
                DateTime? dueDate = null;
                if (!string.IsNullOrEmpty(txtTaskDueDate.Text))
                    dueDate = DateTime.Parse(txtTaskDueDate.Text);

                DBHelper.ExecuteNonQuery(
                    "INSERT INTO Tasks (CaseID, TaskType, Title, DueDate, Status, Notes) VALUES (@CaseID, @TaskType, @Title, @DueDate, @Status, @Notes)",
                    new SqlParameter("@CaseID", caseId),
                    new SqlParameter("@TaskType", ddlTaskType.SelectedValue),
                    new SqlParameter("@Title", title),
                    new SqlParameter("@DueDate", (object)dueDate ?? DBNull.Value),
                    new SqlParameter("@Status", ddlTaskStatus.SelectedValue),
                    new SqlParameter("@Notes", txtTaskNotes.Text.Trim()));

                // Clear form
                txtTaskTitle.Text = "";
                txtTaskDueDate.Text = "";
                txtTaskNotes.Text = "";
                pnlAddTask.Visible = false;
            }

            LoadTasks();
            SetActiveTab(1);
        }

        protected void rptTasks_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int taskId = Convert.ToInt32(e.CommandArgument);
                DBHelper.ExecuteNonQuery("DELETE FROM Tasks WHERE TaskID = @TaskID",
                    new SqlParameter("@TaskID", taskId));
                LoadTasks();
                SetActiveTab(1);
            }
        }

        // Activities
        protected void btnShowAddActivity_Click(object sender, EventArgs e)
        {
            pnlAddActivity.Visible = true;
            txtActivityDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            SetActiveTab(4);
        }

        protected void btnCancelActivity_Click(object sender, EventArgs e)
        {
            pnlAddActivity.Visible = false;
            SetActiveTab(4);
        }

        protected void btnSaveActivity_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out caseId);

            decimal hours = 0;
            decimal.TryParse(txtActivityHours.Text, out hours);

            if (hours > 0 && !string.IsNullOrEmpty(txtActivityDate.Text))
            {
                DBHelper.ExecuteNonQuery(
                    @"INSERT INTO Activities (CaseID, UserID, ActivityType, Description, ActivityDate, DurationHours)
                      VALUES (@CaseID, @UserID, @ActivityType, @Description, @ActivityDate, @DurationHours)",
                    new SqlParameter("@CaseID", caseId),
                    new SqlParameter("@UserID", AuthHelper.GetCurrentUserID(Session)),
                    new SqlParameter("@ActivityType", ddlActivityType.SelectedValue),
                    new SqlParameter("@Description", txtActivityDesc.Text.Trim()),
                    new SqlParameter("@ActivityDate", DateTime.Parse(txtActivityDate.Text)),
                    new SqlParameter("@DurationHours", hours));

                // Clear form
                txtActivityHours.Text = "";
                txtActivityDesc.Text = "";
                pnlAddActivity.Visible = false;
            }

            LoadActivities();
            SetActiveTab(4);
        }

        protected void rptActivities_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int activityId = Convert.ToInt32(e.CommandArgument);
                DBHelper.ExecuteNonQuery("DELETE FROM Activities WHERE ActivityID = @ActivityID AND Billed = 0",
                    new SqlParameter("@ActivityID", activityId));
                LoadActivities();
                SetActiveTab(4);
            }
        }

        // Case Result
        protected void btnSaveResult_Click(object sender, EventArgs e)
        {
            if (AuthHelper.IsInRole(Session, "Clerk")) return;

            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out caseId);

            string result = ddlCaseResult.SelectedValue;
            DBHelper.ExecuteNonQuery(
                "UPDATE Cases SET CaseResult = @CaseResult WHERE CaseID = @CaseID",
                new SqlParameter("@CaseResult", string.IsNullOrEmpty(result) ? (object)DBNull.Value : result),
                new SqlParameter("@CaseID", caseId));

            lblResultMsg.Text = "Case result saved successfully.";
            lblResultMsg.Visible = true;
            SetActiveTab(0);
        }

        // Notes
        protected void btnSaveNotes_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out caseId);

            DBHelper.ExecuteNonQuery("UPDATE Cases SET Notes = @Notes WHERE CaseID = @CaseID",
                new SqlParameter("@Notes", txtNotes.Text),
                new SqlParameter("@CaseID", caseId));

            lblNotesSaved.Visible = true;
            SetActiveTab(5);
        }
    }
}
