using System;
using System.Data;
using System.Data.SqlClient;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class InvoiceNew : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAnyRole(Response, Session, "Admin", "Lawyer");
            if (!IsPostBack)
            {
                LoadDropdowns();
                GenerateInvoiceNumber();
                txtIssueDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtDueDate.Text = DateTime.Today.AddDays(30).ToString("yyyy-MM-dd");

                if (Request.QueryString["caseId"] != null)
                    ddlCase.SelectedValue = Request.QueryString["caseId"];
            }
        }

        private void LoadDropdowns()
        {
            // Load clients
            DataTable dtClients = DBHelper.ExecuteQuery("SELECT ClientID, Name FROM Clients ORDER BY Name");
            ddlClient.Items.Clear();
            ddlClient.Items.Add(new System.Web.UI.WebControls.ListItem("Select a client", ""));
            foreach (DataRow row in dtClients.Rows)
                ddlClient.Items.Add(new System.Web.UI.WebControls.ListItem(row["Name"].ToString(), row["ClientID"].ToString()));

            // Load cases
            DataTable dtCases = DBHelper.ExecuteQuery("SELECT CaseID, Title FROM Cases WHERE Status != 'Closed' ORDER BY Title");
            ddlCase.Items.Clear();
            ddlCase.Items.Add(new System.Web.UI.WebControls.ListItem("Select a case", ""));
            foreach (DataRow row in dtCases.Rows)
                ddlCase.Items.Add(new System.Web.UI.WebControls.ListItem(row["Title"].ToString(), row["CaseID"].ToString()));
        }

        private void GenerateInvoiceNumber()
        {
            object result = DBHelper.ExecuteScalar("SELECT COUNT(*) + 1 FROM Invoices");
            int nextNum = Convert.ToInt32(result);
            txtInvoiceNumber.Text = "INV-" + nextNum.ToString("D4");
        }

        protected void btnHourly_Click(object sender, EventArgs e)
        {
            hdnFeeType.Value = "Hourly";
            pnlHourly.Visible = true;
            pnlFixed.Visible = false;
            btnHourly.CssClass = "btn btn-primary";
            btnFixed.CssClass = "btn btn-outline";
        }

        protected void btnFixed_Click(object sender, EventArgs e)
        {
            hdnFeeType.Value = "Fixed";
            pnlHourly.Visible = false;
            pnlFixed.Visible = true;
            btnHourly.CssClass = "btn btn-outline";
            btnFixed.CssClass = "btn btn-primary";
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlCase.SelectedValue))
            {
                lblError.Text = "Please select a case.";
                lblError.Visible = true;
                return;
            }

            string feeType = hdnFeeType.Value;
            decimal hours = 0, rate = 0, fixedAmount = 0, subtotal = 0;

            if (feeType == "Hourly")
            {
                decimal.TryParse(txtRate.Text, out rate);
                decimal.TryParse(txtHours.Text, out hours);
                subtotal = rate * hours;
            }
            else
            {
                decimal.TryParse(txtFixedAmount.Text, out fixedAmount);
                subtotal = fixedAmount;
            }

            decimal tax = subtotal * 0.10m;
            decimal total = subtotal + tax;

            DBHelper.ExecuteNonQuery(
                @"INSERT INTO Invoices (CaseID, InvoiceNumber, FeeType, Hours, Rate, FixedAmount, TotalAmount, Status, IssuedOn, DueDate, Description, GeneratedFrom)
                  VALUES (@CaseID, @InvoiceNumber, @FeeType, @Hours, @Rate, @FixedAmount, @TotalAmount, 'Unpaid', @IssuedOn, @DueDate, @Description, 'Manual')",
                new SqlParameter("@CaseID", int.Parse(ddlCase.SelectedValue)),
                new SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
                new SqlParameter("@FeeType", feeType),
                new SqlParameter("@Hours", hours),
                new SqlParameter("@Rate", rate),
                new SqlParameter("@FixedAmount", fixedAmount),
                new SqlParameter("@TotalAmount", total),
                new SqlParameter("@IssuedOn", DateTime.Parse(txtIssueDate.Text)),
                new SqlParameter("@DueDate", DateTime.Parse(txtDueDate.Text)),
                new SqlParameter("@Description", txtDescription.Text.Trim()));

            Response.Redirect("Billing.aspx", true);
        }
    }
}
