using System;
using System.Data;
using System.Data.SqlClient;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class ClientNew : System.Web.UI.Page
    {
        private int editClientId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAnyRole(Response, Session, "Admin", "Lawyer");

            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out editClientId);

            if (!IsPostBack)
            {
                if (editClientId > 0)
                {
                    lblPageTitle.Text = "Edit Client";
                    LoadClient();
                }
            }
        }

        private void LoadClient()
        {
            DataTable dt = DBHelper.ExecuteQuery("SELECT Name, Email, Contact, Address, Status FROM Clients WHERE ClientID = @ClientID",
                new SqlParameter("@ClientID", editClientId));

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtName.Text = row["Name"].ToString();
                txtEmail.Text = row["Email"].ToString();
                txtContact.Text = row["Contact"].ToString();
                txtAddress.Text = row["Address"].ToString();
                ddlStatus.SelectedValue = row["Status"].ToString();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                lblError.Text = "Client name is required.";
                lblError.Visible = true;
                return;
            }

            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out editClientId);

            if (editClientId > 0)
            {
                DBHelper.ExecuteNonQuery(
                    "UPDATE Clients SET Name=@Name, Email=@Email, Contact=@Contact, Address=@Address, Status=@Status WHERE ClientID=@ClientID",
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Email", txtEmail.Text.Trim()),
                    new SqlParameter("@Contact", txtContact.Text.Trim()),
                    new SqlParameter("@Address", txtAddress.Text.Trim()),
                    new SqlParameter("@Status", ddlStatus.SelectedValue),
                    new SqlParameter("@ClientID", editClientId));
            }
            else
            {
                DBHelper.ExecuteNonQuery(
                    "INSERT INTO Clients (Name, Email, Contact, Address, Status) VALUES (@Name, @Email, @Contact, @Address, @Status)",
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Email", txtEmail.Text.Trim()),
                    new SqlParameter("@Contact", txtContact.Text.Trim()),
                    new SqlParameter("@Address", txtAddress.Text.Trim()),
                    new SqlParameter("@Status", ddlStatus.SelectedValue));
            }

            Response.Redirect("Clients.aspx", true);
        }
    }
}
