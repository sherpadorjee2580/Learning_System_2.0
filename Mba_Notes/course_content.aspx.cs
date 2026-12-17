using System;

namespace Learning_System.Mba_Notes
{
    public partial class course_content : BasePage
    {
        private const string Department = "MBA";

        protected void Page_Load(object sender, EventArgs e)
        {
            // URL: course_content.aspx?id=42  (42 = SubjectId)
            SubjectMap.SubjectInfo subject;
            if (!SubjectMap.TryGet(Request.QueryString["id"], Department, out subject))
            {
                Response.Redirect("~/Mba_Notes/dash.aspx");
                return;
            }

            Title = subject.Title + " - MBA Notes";
            bool hasAccess = CheckAccess(subject);

            // Files can only be listed / downloaded when the student has access.
            SubjectId = hasAccess ? subject.Id : 0;

            if (Session["ProfileId"] == null)
            {
                // Not logged in
                MaterialsPanel.Visible = false;
                pnlDeptDenied.Visible = false;
                pnlLoginPrompt.Visible = true;
                lnkLogin.NavigateUrl = "~/login.aspx?ReturnUrl=" + Server.UrlEncode(Request.Url.PathAndQuery);
            }
            else
            {
                MaterialsPanel.Visible = hasAccess;
                pnlLoginPrompt.Visible = false;
                pnlDeptDenied.Visible = !hasAccess;   // other department, or semester not reached yet
            }

            if (!IsPostBack)
            {
                LoadSyllabusInfo(subject);

                if (hasAccess)
                    BindData(GridViewNotes, GridViewPapers);
            }
        }

        // Logged in + same department + subject's semester is current or already passed
        private bool CheckAccess(SubjectMap.SubjectInfo subject)
        {
            if (Session["ProfileId"] == null)
                return false;

            string userDeptCode = Session["DepartmentCode"] as string;
            if (!string.Equals(userDeptCode, subject.DepartmentCode, StringComparison.OrdinalIgnoreCase))
                return false;

            int userSemester;
            if (!int.TryParse(Convert.ToString(Session["Semester"]), out userSemester))
                return false;

            // a 4th semester student can open semesters 1-4, not 5
            return subject.Semester <= userSemester;
        }

        private void LoadSyllabusInfo(SubjectMap.SubjectInfo subject)
        {
            litTitle.Text = Server.HtmlEncode(subject.Title);

            SyllabusDetails syl = SubjectData.GetSyllabus(subject.Id);
            string code = syl == null || string.IsNullOrEmpty(syl.SubjectCode) ? "-" : syl.SubjectCode;

            litDisplayCode.Text = Server.HtmlEncode(code);
            litCredits.Text = syl != null && syl.Credits.HasValue ? syl.Credits.Value.ToString() : "-";
            litHours.Text = syl != null && syl.TotalHours.HasValue ? syl.TotalHours.Value + "h" : "-";
            litSylTitle.Text = Server.HtmlEncode((code == "-" ? subject.Title : code) + " Syllabus");

            if (syl != null && syl.HasFile)
                hidSylUrl.Value = ResolveUrl("~/Mba_Notes/SyllabusViewer.ashx?id=" + subject.Id);
        }
    }
}
