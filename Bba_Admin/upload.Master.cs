using System;
using System.Collections.Generic;
using System.Web.Security;
using System.Web.UI.WebControls;
using Learning_System.Common;

namespace Learning_System.Bba_Admin
{
    public partial class upload : BaseAdminMaster
    {
        protected override PlaceHolder DynamicPlaceHolder => phDynamic;

        protected bool IsDepartmentAdmin;
        protected bool IsTeacher;

        // Quick Action items that have a working .ascx control
        private static readonly Dictionary<string, string> Sections = new Dictionary<string, string>
        {
            { "ApproveStudents", "~/ApproveStudents.ascx" },
            { "SubjectManage",   "~/SubjectManage.ascx" },   // add / rename / hide subjects
        };

        protected void Page_Init(object sender, EventArgs e)
        {
            if (IsPostBack)
                RestoreSection();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // User must be logged in
            if (!PermissionHelper.IsLoggedIn(Session))
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            IsTeacher = PermissionHelper.GetRole(Session) == "Teacher";
            IsDepartmentAdmin = PermissionHelper.GetAccessLevel(Session) == "DepartmentAdmin";

            // Only Department Admin and Teacher can access this master page
            if (!(IsTeacher || IsDepartmentAdmin))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (IsDepartmentAdmin)
            {
                lnkApproveStudents.CssClass = GetNavClass("ApproveStudents");
                lnkManageSubjects.CssClass = GetNavClass("SubjectManage");
            }

            if (!IsPostBack)
            {
                ClearSection();   // normal page visit: forget any section opened earlier
                pnlStaticContent.Visible = true;
                pnlDynamicContent.Visible = false;
            }
            else if (HasActiveSection)
            {
                // Section was restored in Page_Init — just fix panel visibility here.
                pnlStaticContent.Visible = false;
                pnlDynamicContent.Visible = true;
            }
        }

        protected void NavLink_Click(object sender, EventArgs e)
        {
            var key = ((LinkButton)sender).CommandArgument;
            if (Sections.TryGetValue(key, out var path))
            {
                LoadSection(key, path);
                pnlStaticContent.Visible = false;
                pnlDynamicContent.Visible = true;
            }
        }

        protected void LinkOut_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();

            Response.Redirect("~/Default.aspx");
        }
    }
}
