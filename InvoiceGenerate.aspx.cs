using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class InvoiceGenerate : System.Web.UI.Page
    {
        private int caseId = 0;
        private decimal hourlyRate = 0;
        private string billingMode = "TaskWise";
        private decimal lumpSumAmount = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAnyRole(Response, Session, "Admin", "Lawyer");

            if (Request.QueryString["caseId"] != null)
                int.TryParse(Request.QueryString["caseId"], out caseId);

            if (caseId == 0)
            {
                Response.Redirect("Cases.aspx", true);
                return;
            }

            lnkBack.NavigateUrl = "CaseDetails.aspx?id=" + caseId;

            if (!IsPostBack)
            {
                LoadCaseInfo();
                LoadUnbilledActivities();
            }
        }

        private void LoadCaseInfo()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                @"SELECT c.Title, u.Name AS LawyerName, ISNULL(lp.HourlyRate, 0) AS HourlyRate,
                         ISNULL(lp.BillingMode, 'TaskWise') AS BillingMode, ISNULL(lp.LumpSumAmount, 0) AS LumpSumAmount
                  FROM Cases c
                  LEFT JOIN Users u ON c.OwnerUserID = u.UserID
                  LEFT JOIN LawyerProfiles lp ON c.OwnerUserID = lp.UserID
                  WHERE c.CaseID = @CaseID",
                new SqlParameter("@CaseID", caseId));

            if (dt.Rows.Count > 0)
            {
                lblCaseTitle.Text = dt.Rows[0]["Title"].ToString();
                lblLawyerName.Text = dt.Rows[0]["LawyerName"] != DBNull.Value ? dt.Rows[0]["LawyerName"].ToString() : "Unassigned";
                hourlyRate = Convert.ToDecimal(dt.Rows[0]["HourlyRate"]);
                billingMode = dt.Rows[0]["BillingMode"].ToString();
                lumpSumAmount = Convert.ToDecimal(dt.Rows[0]["LumpSumAmount"]);

                lblBillingMode.Text = billingMode == "LumpSum" ? "Lump Sum (Fixed)" : "Task/Work-wise (Hourly)";

                if (billingMode == "LumpSum")
                {
                    pnlRateLabel.Visible = false;
                    pnlLumpSumLabel.Visible = true;
                    lblFixedAmount.Text = lumpSumAmount.ToString("N2");
                }
                else
                {
                    lblHourlyRate.Text = hourlyRate.ToString("N2");
                    lblRateDisplay.Text = hourlyRate.ToString("N2");
                    pnlRateLabel.Visible = true;
                    pnlLumpSumLabel.Visible = false;
                }
            }
        }

        private void LoadUnbilledActivities()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                @"SELECT ActivityID, ActivityType, Description, ActivityDate, DurationHours
                  FROM Activities WHERE CaseID = @CaseID AND Billed = 0
                  ORDER BY ActivityDate",
                new SqlParameter("@CaseID", caseId));

            if (dt.Rows.Count > 0)
            {
                rptActivities.DataSource = dt;
                rptActivities.DataBind();
                rptActivities.Visible = true;
                lblNoActivities.Visible = false;

                // Calculate totals
                decimal totalHours = 0;
                foreach (DataRow row in dt.Rows)
                    totalHours += Convert.ToDecimal(row["DurationHours"]);

                // Get billing info
                DataTable profileDt = DBHelper.ExecuteQuery(
                    "SELECT ISNULL(lp.HourlyRate, 0) AS HourlyRate, ISNULL(lp.BillingMode, 'TaskWise') AS BillingMode, ISNULL(lp.LumpSumAmount, 0) AS LumpSumAmount FROM Cases c LEFT JOIN LawyerProfiles lp ON c.OwnerUserID = lp.UserID WHERE c.CaseID = @CaseID",
                    new SqlParameter("@CaseID", caseId));
                if (profileDt.Rows.Count > 0)
                {
                    hourlyRate = Convert.ToDecimal(profileDt.Rows[0]["HourlyRate"]);
                    billingMode = profileDt.Rows[0]["BillingMode"].ToString();
                    lumpSumAmount = Convert.ToDecimal(profileDt.Rows[0]["LumpSumAmount"]);
                }

                lblTotalHours.Text = totalHours.ToString("N2");

                if (billingMode == "LumpSum")
                {
                    // LumpSum: fixed amount + tax
                    pnlSummary.Visible = false;
                    pnlSummaryLumpSum.Visible = true;
                    lblLumpSumTotalHours.Text = totalHours.ToString("N2");
                    lblLumpSumFixedAmount.Text = lumpSumAmount.ToString("N2");
                    decimal tax = lumpSumAmount * 0.10m;
                    decimal total = lumpSumAmount + tax;
                    lblLumpSumTax.Text = tax.ToString("N2");
                    lblLumpSumTotal.Text = total.ToString("N2");
                }
                else
                {
                    // TaskWise: hours * rate + tax
                    pnlSummary.Visible = true;
                    pnlSummaryLumpSum.Visible = false;
                    decimal subtotal = totalHours * hourlyRate;
                    decimal tax = subtotal * 0.10m;
                    decimal total = subtotal + tax;
                    lblSubtotal.Text = subtotal.ToString("N2");
                    lblTax.Text = tax.ToString("N2");
                    lblTotal.Text = total.ToString("N2");
                }
            }
            else
            {
                rptActivities.Visible = false;
                lblNoActivities.Visible = true;
                pnlSummary.Visible = false;
                pnlSummaryLumpSum.Visible = false;
            }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["caseId"] != null)
                int.TryParse(Request.QueryString["caseId"], out caseId);

            // Re-load UI state on postback
            LoadCaseInfo();
            LoadUnbilledActivities();

            // Get billing info
            DataTable profileDt = DBHelper.ExecuteQuery(
                "SELECT ISNULL(lp.HourlyRate, 0) AS HourlyRate, ISNULL(lp.BillingMode, 'TaskWise') AS BillingMode, ISNULL(lp.LumpSumAmount, 0) AS LumpSumAmount FROM Cases c LEFT JOIN LawyerProfiles lp ON c.OwnerUserID = lp.UserID WHERE c.CaseID = @CaseID",
                new SqlParameter("@CaseID", caseId));
            if (profileDt.Rows.Count > 0)
            {
                hourlyRate = Convert.ToDecimal(profileDt.Rows[0]["HourlyRate"]);
                billingMode = profileDt.Rows[0]["BillingMode"].ToString();
                lumpSumAmount = Convert.ToDecimal(profileDt.Rows[0]["LumpSumAmount"]);
            }

            if (billingMode == "TaskWise" && hourlyRate <= 0)
            {
                lblError.Text = "Lawyer's hourly rate is not set. Please update the lawyer profile first.";
                lblError.Visible = true;
                return;
            }

            if (billingMode == "LumpSum" && lumpSumAmount <= 0)
            {
                lblError.Text = "Lawyer's lump sum amount is not set. Please update the lawyer profile first.";
                lblError.Visible = true;
                return;
            }

            // Collect selected activity IDs and total hours
            List<int> selectedIds = new List<int>();
            decimal totalHours = 0;

            foreach (RepeaterItem item in rptActivities.Items)
            {
                CheckBox chk = (CheckBox)item.FindControl("chkSelect");
                HiddenField hdnId = (HiddenField)item.FindControl("hdnActivityId");
                HiddenField hdnHrs = (HiddenField)item.FindControl("hdnHours");

                if (chk != null && chk.Checked)
                {
                    selectedIds.Add(int.Parse(hdnId.Value));
                    totalHours += decimal.Parse(hdnHrs.Value);
                }
            }

            if (selectedIds.Count == 0)
            {
                lblError.Text = "Please select at least one activity.";
                lblError.Visible = true;
                return;
            }

            // Generate invoice number
            object countObj = DBHelper.ExecuteScalar("SELECT COUNT(*) + 1 FROM Invoices");
            int nextNum = Convert.ToInt32(countObj);
            string invoiceNumber = "INV-" + nextNum.ToString("D4");

            object invoiceIdObj;
            if (billingMode == "LumpSum")
            {
                decimal tax = lumpSumAmount * 0.10m;
                decimal total = lumpSumAmount + tax;

                invoiceIdObj = DBHelper.ExecuteScalar(
                    @"INSERT INTO Invoices (CaseID, InvoiceNumber, FeeType, Hours, FixedAmount, TotalAmount, Status, IssuedOn, DueDate, Description, GeneratedFrom)
                      VALUES (@CaseID, @InvoiceNumber, 'Fixed', @Hours, @FixedAmount, @TotalAmount, 'Unpaid', @IssuedOn, @DueDate, @Description, 'Auto');
                      SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@CaseID", caseId),
                    new SqlParameter("@InvoiceNumber", invoiceNumber),
                    new SqlParameter("@Hours", totalHours),
                    new SqlParameter("@FixedAmount", lumpSumAmount),
                    new SqlParameter("@TotalAmount", total),
                    new SqlParameter("@IssuedOn", DateTime.Today),
                    new SqlParameter("@DueDate", DateTime.Today.AddDays(30)),
                    new SqlParameter("@Description", "Auto-generated (Lump Sum) from " + selectedIds.Count + " activities"));
            }
            else
            {
                decimal subtotal = totalHours * hourlyRate;
                decimal tax = subtotal * 0.10m;
                decimal total = subtotal + tax;

                invoiceIdObj = DBHelper.ExecuteScalar(
                    @"INSERT INTO Invoices (CaseID, InvoiceNumber, FeeType, Hours, Rate, TotalAmount, Status, IssuedOn, DueDate, Description, GeneratedFrom)
                      VALUES (@CaseID, @InvoiceNumber, 'Hourly', @Hours, @Rate, @TotalAmount, 'Unpaid', @IssuedOn, @DueDate, @Description, 'Auto');
                      SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@CaseID", caseId),
                    new SqlParameter("@InvoiceNumber", invoiceNumber),
                    new SqlParameter("@Hours", totalHours),
                    new SqlParameter("@Rate", hourlyRate),
                    new SqlParameter("@TotalAmount", total),
                    new SqlParameter("@IssuedOn", DateTime.Today),
                    new SqlParameter("@DueDate", DateTime.Today.AddDays(30)),
                    new SqlParameter("@Description", "Auto-generated from " + selectedIds.Count + " activities"));
            }

            int invoiceId = Convert.ToInt32(invoiceIdObj);

            // Mark activities as billed
            foreach (int actId in selectedIds)
            {
                DBHelper.ExecuteNonQuery(
                    "UPDATE Activities SET Billed = 1, InvoiceID = @InvoiceID WHERE ActivityID = @ActivityID",
                    new SqlParameter("@InvoiceID", invoiceId),
                    new SqlParameter("@ActivityID", actId));
            }

            Response.Redirect("InvoiceDetails.aspx?id=" + invoiceId, true);
        }
    }
}
