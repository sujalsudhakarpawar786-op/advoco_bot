using System;
using System.Data;
using System.Data.SqlClient;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class InvoiceDetails : System.Web.UI.Page
    {
        private int invoiceId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin(Response, Session);

            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out invoiceId);

            if (invoiceId == 0)
            {
                Response.Redirect("Billing.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                LoadInvoice();
                LoadPayments();
                txtPayDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

                // Clerk: read-only — hide payment actions
                if (AuthHelper.IsInRole(Session, "Clerk"))
                {
                    btnShowPayment.Visible = false;
                }
            }
        }

        private void LoadInvoice()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                @"SELECT i.*, c.Title AS CaseTitle, cl.Name AS ClientName
                  FROM Invoices i
                  LEFT JOIN Cases c ON i.CaseID = c.CaseID
                  LEFT JOIN Clients cl ON c.ClientID = cl.ClientID
                  WHERE i.InvoiceID = @InvoiceID",
                new SqlParameter("@InvoiceID", invoiceId));

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                lblInvoiceNumber.Text = row["InvoiceNumber"].ToString();
                lblClient.Text = row["ClientName"].ToString();
                lblCase.Text = row["CaseTitle"].ToString();
                lblStatus.Text = row["Status"].ToString();
                lblFeeType.Text = row["FeeType"].ToString();
                lblTotal.Text = "\u20B9" + Convert.ToDecimal(row["TotalAmount"]).ToString("N2");
                lblDescription.Text = row["Description"].ToString();
                lblIssueDate.Text = row["IssuedOn"] != DBNull.Value ? Convert.ToDateTime(row["IssuedOn"]).ToString("MMM dd, yyyy") : "N/A";
                lblDueDate.Text = row["DueDate"] != DBNull.Value ? Convert.ToDateTime(row["DueDate"]).ToString("MMM dd, yyyy") : "N/A";

                // Show GeneratedFrom
                string genFrom = row["GeneratedFrom"] != DBNull.Value ? row["GeneratedFrom"].ToString() : "Manual";
                lblGeneratedFrom.Text = "<span class='badge " + (genFrom == "Auto" ? "badge-active" : "badge-pending") + "'>" + genFrom + "</span>";

                // Load linked activities for auto-generated invoices
                if (genFrom == "Auto")
                {
                    LoadLinkedActivities();
                }
            }
        }

        private void LoadLinkedActivities()
        {
            DataTable dtAct = DBHelper.ExecuteQuery(
                "SELECT ActivityType, Description, ActivityDate, DurationHours FROM Activities WHERE InvoiceID = @InvoiceID ORDER BY ActivityDate",
                new SqlParameter("@InvoiceID", invoiceId));

            if (dtAct.Rows.Count > 0)
            {
                pnlLinkedActivities.Visible = true;
                rptLinkedActivities.DataSource = dtAct;
                rptLinkedActivities.DataBind();
            }
        }

        private void LoadPayments()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT PaymentID, AmountPaid, PaidOn, Reference FROM Payments WHERE InvoiceID = @InvoiceID ORDER BY PaidOn DESC",
                new SqlParameter("@InvoiceID", invoiceId));

            if (dt.Rows.Count > 0)
            {
                rptPayments.DataSource = dt;
                rptPayments.DataBind();
                rptPayments.Visible = true;
                lblNoPayments.Visible = false;
            }
            else
            {
                rptPayments.Visible = false;
                lblNoPayments.Visible = true;
            }

            // Calculate totals
            object totalPaidObj = DBHelper.ExecuteScalar(
                "SELECT ISNULL(SUM(AmountPaid), 0) FROM Payments WHERE InvoiceID = @InvoiceID",
                new SqlParameter("@InvoiceID", invoiceId));
            decimal totalPaid = Convert.ToDecimal(totalPaidObj);

            object totalAmountObj = DBHelper.ExecuteScalar(
                "SELECT ISNULL(TotalAmount, 0) FROM Invoices WHERE InvoiceID = @InvoiceID",
                new SqlParameter("@InvoiceID", invoiceId));
            decimal totalAmount = Convert.ToDecimal(totalAmountObj);

            lblTotalPaid.Text = "\u20B9" + totalPaid.ToString("N2");
            lblBalance.Text = "\u20B9" + (totalAmount - totalPaid).ToString("N2");
        }

        protected void btnShowPayment_Click(object sender, EventArgs e)
        {
            pnlRecordPayment.Visible = true;
        }

        protected void btnCancelPayment_Click(object sender, EventArgs e)
        {
            pnlRecordPayment.Visible = false;
        }

        protected void btnSavePayment_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out invoiceId);

            decimal amount = 0;
            decimal.TryParse(txtPayAmount.Text, out amount);

            if (amount <= 0)
                return;

            DBHelper.ExecuteNonQuery(
                "INSERT INTO Payments (InvoiceID, AmountPaid, PaidOn, Reference) VALUES (@InvoiceID, @AmountPaid, @PaidOn, @Reference)",
                new SqlParameter("@InvoiceID", invoiceId),
                new SqlParameter("@AmountPaid", amount),
                new SqlParameter("@PaidOn", DateTime.Parse(txtPayDate.Text)),
                new SqlParameter("@Reference", txtPayReference.Text.Trim()));

            // Update invoice status
            object totalPaidObj = DBHelper.ExecuteScalar(
                "SELECT ISNULL(SUM(AmountPaid), 0) FROM Payments WHERE InvoiceID = @InvoiceID",
                new SqlParameter("@InvoiceID", invoiceId));
            decimal totalPaid = Convert.ToDecimal(totalPaidObj);

            object totalAmountObj = DBHelper.ExecuteScalar(
                "SELECT ISNULL(TotalAmount, 0) FROM Invoices WHERE InvoiceID = @InvoiceID",
                new SqlParameter("@InvoiceID", invoiceId));
            decimal totalAmount = Convert.ToDecimal(totalAmountObj);

            string newStatus = totalPaid >= totalAmount ? "Paid" : (totalPaid > 0 ? "Partially Paid" : "Unpaid");
            DBHelper.ExecuteNonQuery(
                "UPDATE Invoices SET Status = @Status WHERE InvoiceID = @InvoiceID",
                new SqlParameter("@Status", newStatus),
                new SqlParameter("@InvoiceID", invoiceId));

            pnlRecordPayment.Visible = false;
            LoadInvoice();
            LoadPayments();
        }
    }
}
