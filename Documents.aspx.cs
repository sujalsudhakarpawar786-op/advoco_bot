using System;
using System.Data;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class Documents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin(Response, Session);
            if (!IsPostBack)
            {
                LoadDocuments();
                if (AuthHelper.IsInRole(Session, "Clerk"))
                    lnkGenerateDoc.Visible = false;
            }
        }

        private void LoadDocuments()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                @"SELECT d.DocID, d.Title, d.FilePath, d.TemplateName, d.CreatedAt, c.Title AS CaseTitle
                  FROM Documents d LEFT JOIN Cases c ON d.CaseID = c.CaseID
                  ORDER BY d.CreatedAt DESC");

            if (dt.Rows.Count > 0)
            {
                rptDocuments.DataSource = dt;
                rptDocuments.DataBind();
                lblNoDocuments.Visible = false;
            }
            else
            {
                rptDocuments.Visible = false;
                lblNoDocuments.Visible = true;
            }
        }
    }
}
