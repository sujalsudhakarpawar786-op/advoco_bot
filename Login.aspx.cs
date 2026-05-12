using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] != null)
            {
                Response.Redirect("~/Dashboard.aspx", true);
            }

            String hash_password = AuthHelper.HashPassword("123456");

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter both email and password.";
                lblError.Visible = true;
                return;
            }

            string hashedPassword = AuthHelper.HashPassword(password);

            string query = "SELECT UserID, Name, Email, Role FROM Users WHERE Email = @Email AND PasswordHash = @PasswordHash";

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Session["UserID"] = reader.GetInt32(0);
                            Session["UserName"] = reader.GetString(1);
                            Session["UserEmail"] = reader.GetString(2);
                            Session["UserRole"] = reader.GetString(3);

                            Response.Redirect("~/Dashboard.aspx", true);
                        }
                        else
                        {
                            lblError.Text = "Invalid email or password. Please try again.";
                            lblError.Visible = true;
                        }
                    }
                }
            }
        }
    }
}
