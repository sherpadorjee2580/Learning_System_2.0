using System;
using System.Linq;
using System.Web.UI;

namespace Learning_System.Common
{
    // Semester menu built from dbo.Subject. Links use the SubjectId: course_content.aspx?id=42
    public partial class SubjectSidebar : UserControl
    {
        // Department whose subjects are listed, e.g. "BIT".
        public string DepartmentCode { get; set; }

        // Admin portal folder, e.g. "Bit_Admin"  -> links to ~/Bit_Admin/course_content.aspx
        public string AdminFolder { get; set; }

        // Student notes folder, e.g. "Bit_Notes" -> links to ~/Bit_Notes/course_content.aspx
        // When set, the student menu style is used.
        public string NotesFolder { get; set; }

        private static readonly string[] Ordinals =
            { "", "first", "second", "third", "fourth", "fifth", "sixth", "seventh", "eighth", "ninth", "tenth", "eleventh", "twelfth" };

        // Bound in PreRender so a subject added in this same postback already shows.
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            bool notes = !string.IsNullOrEmpty(NotesFolder);
            string pageUrl = ResolveUrl("~/" + (notes ? NotesFolder : AdminFolder) + "/course_content.aspx?id=");

            var data = SubjectMap.GetByDepartment(DepartmentCode)
                .GroupBy(s => s.Semester)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Semester = g.Key,
                    Key = g.Key < Ordinals.Length ? Ordinals[g.Key] : "sem" + g.Key,
                    Label = (g.Key < Ordinals.Length ? Capitalize(Ordinals[g.Key]) : "Semester " + g.Key) + " Semester",
                    ShortLabel = (g.Key < Ordinals.Length ? Capitalize(Ordinals[g.Key]) : "Semester " + g.Key) + " Sem",
                    Subjects = g.Select(s => new
                    {
                        s.Title,
                        Url = pageUrl + s.Id
                    }).ToList()
                })
                .ToList();

            phAdmin.Visible = !notes;
            phNotes.Visible = notes;

            if (notes)
            {
                rptNotesSemesters.DataSource = data;
                rptNotesSemesters.DataBind();
            }
            else
            {
                rptSemesters.DataSource = data;
                rptSemesters.DataBind();
            }
        }

        private static string Capitalize(string s)
        {
            return string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
        }
    }
}
