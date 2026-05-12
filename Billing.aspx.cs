using System;
using System.Data;
using System.Data.SqlClient;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class Billing : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin(Response, Session);
            if (!IsPostBack)
            {
                LoadInvoices();
                if (AuthHelper.IsInRole(Session, "Clerk"))
                    lnkNewInvoice.Visible = false;
            }
        }

        private void LoadInvoices(string statusFilter = "")
        {
            string query = @"SELECT i.InvoiceID, i.InvoiceNumber, i.TotalAmount, i.Status, i.IssuedOn,
                            c.Title AS CaseTitle, cl.Name AS ClientName
                            FROM Invoices i
                            LEFT JOIN Cases c ON i.CaseID = c.CaseID
                            LEFT JOIN Clients cl ON c.ClientID = cl.ClientID";

            if (!string.IsNullOrEmpty(statusFilter))
                query += " WHERE i.Status = @Status";
            query += " ORDER BY i.IssuedOn DESC";

            DataTable dt = !string.IsNullOrEmpty(statusFilter)
                ? DBHelper.ExecuteQuery(query, new SqlParameter("@Status", statusFilter))
                : DBHelper.ExecuteQuery(query);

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

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadInvoices(ddlStatusFilter.SelectedValue);
        }
    }
}
