using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class LawyerProfile : System.Web.UI.Page
    {
        private int profileUserId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAnyRole(Response, Session, "Admin", "Lawyer");

            // Admin can view/edit any lawyer profile via ?userId=X
            if (AuthHelper.IsInRole(Session, "Admin") && Request.QueryString["userId"] != null)
            {
                int.TryParse(Request.QueryString["userId"], out profileUserId);
                // Verify the target user is actually a Lawyer
                object role = DBHelper.ExecuteScalar(
                    "SELECT Role FROM Users WHERE UserID = @UserID",
                    new SqlParameter("@UserID", profileUserId));
                if (role == null || role.ToString() != "Lawyer")
                {
                    Response.Redirect("Admin/LawyerProfiles.aspx", true);
                    return;
                }
            }
            else
            {
                profileUserId = AuthHelper.GetCurrentUserID(Session);
            }

            if (!IsPostBack)
            {
                if (AuthHelper.IsInRole(Session, "Admin") && Request.QueryString["userId"] != null)
                {
                    object userName = DBHelper.ExecuteScalar(
                        "SELECT Name FROM Users WHERE UserID = @UserID",
                        new SqlParameter("@UserID", profileUserId));
                    lblPageTitle.Text = "Edit Profile: " + (userName ?? "");
                }
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT BarNumber, ExperienceYears, HourlyRate, Specialities, Courts, SectionsAndActs, BillingMode, LumpSumAmount FROM LawyerProfiles WHERE UserID = @UserID",
                new SqlParameter("@UserID", profileUserId));

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtBarNumber.Text = row["BarNumber"].ToString();
                txtExperience.Text = row["ExperienceYears"] != DBNull.Value ? row["ExperienceYears"].ToString() : "";
                txtHourlyRate.Text = row["HourlyRate"] != DBNull.Value ? Convert.ToDecimal(row["HourlyRate"]).ToString("F2") : "";
                txtCourts.Text = row["Courts"].ToString();
                txtSections.Text = row["SectionsAndActs"].ToString();

                // Billing mode
                string billingMode = row["BillingMode"] != DBNull.Value ? row["BillingMode"].ToString() : "TaskWise";
                ddlBillingMode.SelectedValue = billingMode;
                pnlLumpSum.Visible = (billingMode == "LumpSum");
                txtLumpSumAmount.Text = row["LumpSumAmount"] != DBNull.Value ? Convert.ToDecimal(row["LumpSumAmount"]).ToString("F2") : "";

                // Set specialities checkboxes
                string specs = row["Specialities"].ToString();
                if (!string.IsNullOrEmpty(specs))
                {
                    string[] specList = specs.Split(',');
                    foreach (string spec in specList)
                    {
                        ListItem item = cblSpecialities.Items.FindByValue(spec.Trim());
                        if (item != null) item.Selected = true;
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Re-parse userId on postback
            if (AuthHelper.IsInRole(Session, "Admin") && Request.QueryString["userId"] != null)
                int.TryParse(Request.QueryString["userId"], out profileUserId);
            else
                profileUserId = AuthHelper.GetCurrentUserID(Session);

            // Build specialities string from checkboxes
            string specialities = "";
            foreach (ListItem item in cblSpecialities.Items)
            {
                if (item.Selected)
                {
                    if (specialities.Length > 0) specialities += ",";
                    specialities += item.Value;
                }
            }

            int experience = 0;
            int.TryParse(txtExperience.Text, out experience);

            decimal hourlyRate = 0;
            decimal.TryParse(txtHourlyRate.Text, out hourlyRate);

            string billingMode = ddlBillingMode.SelectedValue;
            decimal lumpSumAmount = 0;
            decimal.TryParse(txtLumpSumAmount.Text, out lumpSumAmount);

            // UPSERT: check if profile exists
            object existing = DBHelper.ExecuteScalar(
                "SELECT ProfileID FROM LawyerProfiles WHERE UserID = @UserID",
                new SqlParameter("@UserID", profileUserId));

            if (existing != null)
            {
                DBHelper.ExecuteNonQuery(
                    @"UPDATE LawyerProfiles SET BarNumber=@BarNumber, ExperienceYears=@ExperienceYears,
                      HourlyRate=@HourlyRate, Specialities=@Specialities, Courts=@Courts, SectionsAndActs=@SectionsAndActs,
                      BillingMode=@BillingMode, LumpSumAmount=@LumpSumAmount
                      WHERE UserID=@UserID",
                    new SqlParameter("@BarNumber", txtBarNumber.Text.Trim()),
                    new SqlParameter("@ExperienceYears", experience),
                    new SqlParameter("@HourlyRate", hourlyRate),
                    new SqlParameter("@Specialities", specialities),
                    new SqlParameter("@Courts", txtCourts.Text.Trim()),
                    new SqlParameter("@SectionsAndActs", txtSections.Text.Trim()),
                    new SqlParameter("@BillingMode", billingMode),
                    new SqlParameter("@LumpSumAmount", lumpSumAmount),
                    new SqlParameter("@UserID", profileUserId));
            }
            else
            {
                DBHelper.ExecuteNonQuery(
                    @"INSERT INTO LawyerProfiles (UserID, BarNumber, ExperienceYears, HourlyRate, Specialities, Courts, SectionsAndActs, BillingMode, LumpSumAmount)
                      VALUES (@UserID, @BarNumber, @ExperienceYears, @HourlyRate, @Specialities, @Courts, @SectionsAndActs, @BillingMode, @LumpSumAmount)",
                    new SqlParameter("@UserID", profileUserId),
                    new SqlParameter("@BarNumber", txtBarNumber.Text.Trim()),
                    new SqlParameter("@ExperienceYears", experience),
                    new SqlParameter("@HourlyRate", hourlyRate),
                    new SqlParameter("@Specialities", specialities),
                    new SqlParameter("@Courts", txtCourts.Text.Trim()),
                    new SqlParameter("@SectionsAndActs", txtSections.Text.Trim()),
                    new SqlParameter("@BillingMode", billingMode),
                    new SqlParameter("@LumpSumAmount", lumpSumAmount));
            }

            lblSuccess.Text = "Profile saved successfully.";
            lblSuccess.Visible = true;
        }

        protected void ddlBillingMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlLumpSum.Visible = (ddlBillingMode.SelectedValue == "LumpSum");
        }
    }
}
