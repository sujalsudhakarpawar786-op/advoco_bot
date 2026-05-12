using System;
using System.Data;
using System.Data.SqlClient;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class Clients : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin(Response, Session);

            if (!IsPostBack)
            {
                LoadClients();
                if (AuthHelper.IsInRole(Session, "Clerk"))
                    lnkNewClient.Visible = false;
            }
        }

        private void LoadClients(string search = "")
        {
            string query = @"SELECT c.ClientID, c.Name, c.Email, c.Contact, c.Status,
                            (SELECT TOP 1 CaseType FROM Cases WHERE ClientID = c.ClientID ORDER BY CreatedAt DESC) AS CaseType
                            FROM Clients c";

            if (!string.IsNullOrEmpty(search))
            {
                query += " WHERE c.Name LIKE @Search OR c.Email LIKE @Search";
            }

            query += " ORDER BY c.CreatedAt DESC";

            DataTable dt;
            if (!string.IsNullOrEmpty(search))
            {
                dt = DBHelper.ExecuteQuery(query, new SqlParameter("@Search", "%" + search + "%"));
            }
            else
            {
                dt = DBHelper.ExecuteQuery(query);
            }

            if (dt.Rows.Count > 0)
            {
                rptClients.DataSource = dt;
                rptClients.DataBind();
                rptClients.Visible = true;
                lblNoClients.Visible = false;
            }
            else
            {
                rptClients.Visible = false;
                lblNoClients.Visible = true;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadClients(txtSearch.Text.Trim());
        }

        protected void rptClients_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int clientId = Convert.ToInt32(e.CommandArgument);
                DBHelper.ExecuteNonQuery("DELETE FROM Clients WHERE ClientID = @ClientID",
                    new SqlParameter("@ClientID", clientId));
                LoadClients();
            }
        }

        protected string GetCaseTypeBadgeClass(string caseType)
        {
            switch (caseType)
            {
                case "Personal Injury": return "in-progress";
                case "Family Law": return "pending";
                case "Criminal Defense": return "closed";
                case "Real Estate": return "active";
                case "Business Litigation": return "scheduled";
                default: return "closed";
            }
        }
    }
}
