using System;

namespace ADVOCABOT
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Login.aspx", true);
        }
    }
}
