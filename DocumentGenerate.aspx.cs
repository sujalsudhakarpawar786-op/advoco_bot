using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class DocumentGenerate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAnyRole(Response, Session, "Admin", "Lawyer");
            if (!IsPostBack)
            {
                LoadCases();
                if (Request.QueryString["caseId"] != null)
                    ddlCase.SelectedValue = Request.QueryString["caseId"];
            }
        }

        private void LoadCases()
        {
            DataTable dt = DBHelper.ExecuteQuery("SELECT CaseID, Title FROM Cases ORDER BY Title");
            ddlCase.Items.Clear();
            ddlCase.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Case --", ""));
            foreach (DataRow row in dt.Rows)
                ddlCase.Items.Add(new System.Web.UI.WebControls.ListItem(row["Title"].ToString(), row["CaseID"].ToString()));
        }

        private string SubstituteTemplate(string templateName, string caseId)
        {
            string templatePath = Server.MapPath("~/Templates/" + templateName + ".html");
            if (!File.Exists(templatePath))
                return null;

            DataTable dt = DBHelper.ExecuteQuery(
                @"SELECT c.Title AS CaseTitle, c.CaseType, c.Court, c.StartDate,
                         cl.Name AS ClientName, cl.Email AS ClientEmail, cl.Address AS ClientAddress
                  FROM Cases c LEFT JOIN Clients cl ON c.ClientID = cl.ClientID
                  WHERE c.CaseID = @CaseID",
                new SqlParameter("@CaseID", int.Parse(caseId)));

            if (dt.Rows.Count == 0)
                return null;

            DataRow caseData = dt.Rows[0];
            string lawyerName = AuthHelper.GetCurrentUserName(Session);
            string caseTitle = caseData["CaseTitle"].ToString();
            string caseType = caseData["CaseType"].ToString();
            string court = caseData["Court"].ToString();
            string clientName = caseData["ClientName"].ToString();

            // Generate AI content via Groq API
            string aiContent = GroqHelper.GenerateContent(templateName, caseTitle, caseType, court, clientName, lawyerName);

            // Read and process template
            string content = File.ReadAllText(templatePath);
            content = content.Replace("{AIContent}", aiContent);
            content = content.Replace("{ClientName}", clientName);
            content = content.Replace("{ClientEmail}", caseData["ClientEmail"].ToString());
            content = content.Replace("{ClientAddress}", caseData["ClientAddress"].ToString());
            content = content.Replace("{CaseTitle}", caseTitle);
            content = content.Replace("{CaseType}", caseType);
            content = content.Replace("{Court}", court);
            content = content.Replace("{Date}", DateTime.Now.ToString("MMMM dd, yyyy"));
            content = content.Replace("{LawyerName}", lawyerName);
            content = content.Replace("{StartDate}", caseData["StartDate"] != DBNull.Value
                ? Convert.ToDateTime(caseData["StartDate"]).ToString("MMMM dd, yyyy") : "N/A");

            return content;
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            lblSuccess.Visible = false;

            if (string.IsNullOrEmpty(ddlCase.SelectedValue) || string.IsNullOrEmpty(ddlTemplate.SelectedValue))
            {
                lblError.Text = "Please select both a case and a template.";
                lblError.Visible = true;
                return;
            }

            string content = SubstituteTemplate(ddlTemplate.SelectedValue, ddlCase.SelectedValue);
            if (content == null)
            {
                lblError.Text = "Template file not found or case not found.";
                lblError.Visible = true;
                return;
            }

            // Store state for the save step
            hdnCaseID.Value = ddlCase.SelectedValue;
            hdnTemplateName.Value = ddlTemplate.SelectedValue;
            hdnDocTitle.Value = string.IsNullOrEmpty(txtDocTitle.Text.Trim())
                ? ddlTemplate.SelectedItem.Text + " - " + DateTime.Now.ToString("yyyy-MM-dd")
                : txtDocTitle.Text.Trim();

            // Set content for preview and editing
            txtEditContent.Text = content;

            // Toggle panels
            pnlSelectForm.Visible = false;
            pnlPreview.Visible = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string content = txtEditContent.Text;
            if (string.IsNullOrEmpty(content))
            {
                lblError.Text = "Document content is empty.";
                lblError.Visible = true;
                return;
            }

            string templateName = hdnTemplateName.Value;
            string caseId = hdnCaseID.Value;
            string docTitle = hdnDocTitle.Value;

            // Save generated document to disk
            string outputDir = Server.MapPath("~/App_Data/GeneratedDocs/");
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            string fileName = templateName + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".html";
            string outputPath = Path.Combine(outputDir, fileName);
            File.WriteAllText(outputPath, content);

            // Save to database
            DBHelper.ExecuteNonQuery(
                "INSERT INTO Documents (CaseID, Title, FilePath, TemplateName) VALUES (@CaseID, @Title, @FilePath, @TemplateName)",
                new SqlParameter("@CaseID", int.Parse(caseId)),
                new SqlParameter("@Title", docTitle),
                new SqlParameter("@FilePath", "App_Data/GeneratedDocs/" + fileName),
                new SqlParameter("@TemplateName", templateName));

            Response.Redirect("Documents.aspx");
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            pnlSelectForm.Visible = true;
            pnlPreview.Visible = false;

            // Restore selections
            if (!string.IsNullOrEmpty(hdnCaseID.Value))
            {
                LoadCases();
                ddlCase.SelectedValue = hdnCaseID.Value;
            }
            if (!string.IsNullOrEmpty(hdnTemplateName.Value))
                ddlTemplate.SelectedValue = hdnTemplateName.Value;
            if (!string.IsNullOrEmpty(hdnDocTitle.Value))
                txtDocTitle.Text = hdnDocTitle.Value;
        }
    }
}
