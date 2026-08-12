using System;

namespace Learning_System
{
    public partial class _default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write("<h3>Session Values</h3>");

            //Response.Write("ProfileId: " + Session["ProfileId"] + "<br/>");
            //Response.Write("Username: " + Session["Username"] + "<br/>");
            //Response.Write("Role: " + Session["Role"] + "<br/>");
            //Response.Write("AccessLevel: " + Session["AccessLevel"] + "<br/>");
            //Response.Write("DepartmentId: " + Session["DepartmentId"] + "<br/>");
            //Response.Write("DepartmentCode: " + Session["DepartmentCode"] + "<br/>");
            //Response.Write("Semester: " + Session["Semester"] + "<br/>");
        }
        protected void cPro_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/BIT/Default.aspx");
        }

        protected void LinkButton18_Click(object sender, EventArgs e)
        {
            Response.Redirect("#");
        }
    }
}