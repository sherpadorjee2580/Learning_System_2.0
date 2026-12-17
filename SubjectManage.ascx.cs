using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using Learning_System.Common;

namespace Learning_System
{
    // Shared by MainAdmin, SuperAdmin and the department admin portals (Bit_Admin, ...).
    // MainAdmin / SuperAdmin: all departments.  DepartmentAdmin: own department only.
    public partial class SubjectManageControl : System.Web.UI.UserControl, IDynamicSection
    {
        protected string constr = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

        private const int MaxSemester = 8;
        private static readonly Regex UniCodeRule = new Regex("^[A-Za-z0-9 ]{1,20}$");   // e.g. BIT6013, BCSNT 6013, ENG I

        // Departments live in dbo.Programs (ProgramCode = BIT, BCS, ...). GROUP BY removes duplicate rows.
        private const string DepartmentsSql = @"
                  SELECT ProgramCode AS DepartmentCode, MIN(ProgramName) AS DepartmentName
                  FROM dbo.Programs
                  WHERE ProgramCode IS NOT NULL AND LTRIM(RTRIM(ProgramCode)) <> ''
                  GROUP BY ProgramCode";

        // Adds a subject: one row in dbo.Subject. Notes go to dbo.SubjectNote, so no table is created.
        // Values arrive already trimmed / upper-cased and validated by AddSubject().
        private const string AddSubjectSql = @"
SET NOCOUNT ON;

IF NOT EXISTS (SELECT 1 FROM dbo.Programs WHERE ProgramCode = @DepartmentCode)
    THROW 50005, N'Department does not exist.', 1;

IF EXISTS (SELECT 1 FROM dbo.Subject
           WHERE DepartmentCode = @DepartmentCode AND SubjectCode = @SubjectCode)
    THROW 50006, N'A subject with this subject code already exists in this department.', 1;

INSERT dbo.Subject (SubjectName, DepartmentCode, Semester, SubjectCode, Credits, TotalHours, CreatedBy)
VALUES (@SubjectName, @DepartmentCode, @Semester, @SubjectCode, @Credits, @Credits * 16, @CreatedBy);";

        // Edit: name, semester, code and credits. An empty code / credits box keeps the current value.
        private const string UpdateSubjectSql = @"
SET NOCOUNT ON;

IF @SubjectCode IS NOT NULL AND EXISTS (
       SELECT 1 FROM dbo.Subject s
       JOIN dbo.Subject me ON me.SubjectId = @Id
       WHERE s.DepartmentCode = me.DepartmentCode
         AND s.SubjectCode    = @SubjectCode
         AND s.SubjectId     <> @Id)
    THROW 50006, N'This subject code is already used by another subject in this department.', 1;

UPDATE dbo.Subject
SET    SubjectName = @SubjectName,
       Semester    = @Semester,
       SubjectCode = COALESCE(@SubjectCode, SubjectCode),
       Credits     = COALESCE(@Credits, Credits),
       TotalHours  = CASE WHEN @Credits IS NULL THEN TotalHours ELSE @Credits * 16 END
WHERE  SubjectId = @Id;";

        public class SubjectRow
        {
            public int Id { get; set; }
            public string UniCode { get; set; }      // subject code, e.g. BIT6013
            public string CreditText { get; set; }   // e.g. "3 cr"
            public string Title { get; set; }
            public bool IsActive { get; set; }
        }

        public class SemesterGroup
        {
            public int Semester { get; set; }
            public List<SubjectRow> Subjects { get; set; }
        }

        public class DepartmentGroup
        {
            public string DepartmentCode { get; set; }
            public string DepartmentName { get; set; }
            public int SubjectCount { get; set; }
            public List<SemesterGroup> Semesters { get; set; }
        }

        private string Role => Session["AccessLevel"] as string;
        private string MyDeptCode => Session["DepartmentCode"] as string;
        private bool IsDeptAdmin => Role == "DepartmentAdmin";

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.RequireAccessLevel(this.Page, "MainAdmin", "SuperAdmin", "DepartmentAdmin");
            // Data loading happens in LoadInitialData() — see BaseAdminMaster.
        }

        // Called by BaseAdminMaster.LoadSection() right after this control is added.
        public void LoadInitialData()
        {
            BindDepartmentDropDown();
            BindSemesterDropDown();
            ResetForm();
            LoadSubjects();
        }

        // ───────── Form ─────────

        private void BindDepartmentDropDown()
        {
            ddlDept.Items.Clear();

            using (var con = new SqlConnection(constr))
            using (var cmd = new SqlCommand(DepartmentsSql + " ORDER BY MIN(ProgramName)", con))
            {
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        string code = rdr["DepartmentCode"].ToString();
                        if (IsDeptAdmin && !string.Equals(code, MyDeptCode, StringComparison.OrdinalIgnoreCase))
                            continue;
                        ddlDept.Items.Add(new ListItem(rdr["DepartmentName"] + " (" + code + ")", code));
                    }
                }
            }

            if (!IsDeptAdmin)
                ddlDept.Items.Insert(0, new ListItem("-- Select Department --", ""));
        }

        private void BindSemesterDropDown()
        {
            ddlSemester.Items.Clear();
            ddlSemester.Items.Add(new ListItem("-- Select --", ""));
            for (int i = 1; i <= MaxSemester; i++)
                ddlSemester.Items.Add(new ListItem("Semester " + i, i.ToString()));
        }

        private void ResetForm()
        {
            hfEditId.Value = "";
            txtSubjectName.Text = "";
            txtUniCode.Text = "";
            txtCredit.Text = "";
            ddlSemester.SelectedIndex = 0;
            if (ddlDept.Items.Count > 0) ddlDept.SelectedIndex = 0;

            ddlDept.Enabled = !IsDeptAdmin;   // dept admin: locked to own department
            ddlSemester.Enabled = true;

            litFormTitle.Text = "Add New Subject";
            litSaveText.Text = "Add Subject";
            btnCancel.Visible = false;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int editId;
            if (int.TryParse(hfEditId.Value, out editId) && editId > 0)
                UpdateSubject(editId);
            else
                AddSubject();
        }

        // Reads + checks the Subject Code and Credits boxes.
        private bool ReadCodeAndCredit(out string uniCode, out int? credit)
        {
            uniCode = txtUniCode.Text.Trim().ToUpperInvariant();
            credit = null;

            if (uniCode.Length > 0 && !UniCodeRule.IsMatch(uniCode))
            {
                ShowMessage("Subject code may only contain letters, numbers and spaces, max 20 (e.g. BIT6013).", false);
                return false;
            }

            string c = txtCredit.Text.Trim();
            if (c.Length > 0)
            {
                int value;
                if (!int.TryParse(c, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) || value < 1 || value > 12)
                {
                    ShowMessage("Credits must be a whole number between 1 and 12.", false);
                    return false;
                }
                credit = value;
            }
            return true;
        }

        private bool ReadSemester(out int semester)
        {
            if (!int.TryParse(ddlSemester.SelectedValue, out semester) || semester < 1 || semester > MaxSemester)
            {
                ShowMessage("Please select a semester.", false);
                return false;
            }
            return true;
        }

        private void AddSubject()
        {
            string dept = IsDeptAdmin ? MyDeptCode : ddlDept.SelectedValue;
            string name = txtSubjectName.Text.Trim();
            int semester;
            string uniCode;
            int? credit;

            if (string.IsNullOrEmpty(dept)) { ShowMessage("Please select a department.", false); return; }
            if (!ReadSemester(out semester)) return;
            if (name.Length == 0) { ShowMessage("Please enter the full subject name.", false); return; }
            if (!ReadCodeAndCredit(out uniCode, out credit)) return;
            if (uniCode.Length == 0) { ShowMessage("Please enter the subject code (e.g. BIT6013).", false); return; }

            try
            {
                using (var con = new SqlConnection(constr))
                using (var cmd = new SqlCommand(AddSubjectSql, con))
                {
                    cmd.Parameters.Add("@DepartmentCode", SqlDbType.NVarChar, 10).Value = dept.ToUpperInvariant();
                    cmd.Parameters.Add("@Semester", SqlDbType.TinyInt).Value = semester;
                    cmd.Parameters.Add("@SubjectName", SqlDbType.NVarChar, 200).Value = name;
                    cmd.Parameters.Add("@SubjectCode", SqlDbType.NVarChar, 20).Value = uniCode;
                    cmd.Parameters.Add("@Credits", SqlDbType.Int).Value =
                        credit.HasValue ? (object)credit.Value : DBNull.Value;
                    cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 100).Value =
                        (object)(Session["Username"] as string) ?? DBNull.Value;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                SubjectMap.Reload();
                ShowMessage("\"" + name + "\" added to Semester " + semester +
                            ". Open it from the semester menu to upload notes.", true);
                ResetForm();
                LoadSubjects();
            }
            catch (SqlException ex)
            {
                ShowMessage(FriendlyError(ex, "Could not add subject: "), false);
            }
        }

        // Edit: full name, semester, subject code and credits (department stays fixed).
        private void UpdateSubject(int id)
        {
            string name = txtSubjectName.Text.Trim();
            int semester;
            string uniCode;
            int? credit;

            if (name.Length == 0) { ShowMessage("Please enter the full subject name.", false); return; }
            if (!CanEdit(id)) { ShowMessage("You can only edit subjects of your own department.", false); return; }
            if (!ReadSemester(out semester)) return;
            if (!ReadCodeAndCredit(out uniCode, out credit)) return;

            try
            {
                using (var con = new SqlConnection(constr))
                using (var cmd = new SqlCommand(UpdateSubjectSql, con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@SubjectName", SqlDbType.NVarChar, 200).Value = name;
                    cmd.Parameters.Add("@Semester", SqlDbType.TinyInt).Value = semester;
                    cmd.Parameters.Add("@SubjectCode", SqlDbType.NVarChar, 20).Value =
                        uniCode.Length > 0 ? (object)uniCode : DBNull.Value;
                    cmd.Parameters.Add("@Credits", SqlDbType.Int).Value =
                        credit.HasValue ? (object)credit.Value : DBNull.Value;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                SubjectMap.Reload();
                ShowMessage("Subject updated.", true);
                ResetForm();
                LoadSubjects();
            }
            catch (SqlException ex)
            {
                ShowMessage(FriendlyError(ex, "Could not update subject: "), false);
            }
        }

        // ───────── List buttons (Edit / Hide / Show) ─────────

        protected void rptSubjects_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(e.CommandArgument as string, out id)) return;
            if (!CanEdit(id)) { ShowMessage("You can only edit subjects of your own department.", false); return; }

            if (e.CommandName == "EditSubject")
            {
                StartEdit(id);
            }
            else if (e.CommandName == "ToggleActive")
            {
                using (var con = new SqlConnection(constr))
                using (var cmd = new SqlCommand("UPDATE dbo.Subject SET IsActive = 1 - IsActive WHERE SubjectId = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                SubjectMap.Reload();
                ShowMessage("Subject visibility updated.", true);
                LoadSubjects();
            }
        }

        private void StartEdit(int id)
        {
            const string sql = @"
                SELECT DepartmentCode, Semester, SubjectName, SubjectCode, Credits
                FROM dbo.Subject
                WHERE SubjectId = @Id";

            using (var con = new SqlConnection(constr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read()) return;

                    hfEditId.Value = id.ToString();
                    SelectValue(ddlDept, rdr["DepartmentCode"].ToString());
                    SelectValue(ddlSemester, rdr["Semester"].ToString());
                    txtSubjectName.Text = rdr["SubjectName"].ToString();
                    txtUniCode.Text = rdr["SubjectCode"] == DBNull.Value ? "" : rdr["SubjectCode"].ToString();
                    txtCredit.Text = rdr["Credits"] == DBNull.Value ? "" : rdr["Credits"].ToString();
                }
            }

            // The department stays fixed (the code is unique per department); the semester can change.
            ddlDept.Enabled = false;
            ddlSemester.Enabled = true;

            litFormTitle.Text = "Edit Subject";
            litSaveText.Text = "Save Changes";
            btnCancel.Visible = true;
        }

        // DepartmentAdmin may only touch their own department's subjects.
        private bool CanEdit(int subjectId)
        {
            if (!IsDeptAdmin) return true;
            if (string.IsNullOrEmpty(MyDeptCode)) return false;

            using (var con = new SqlConnection(constr))
            using (var cmd = new SqlCommand("SELECT DepartmentCode FROM dbo.Subject WHERE SubjectId = @Id", con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = subjectId;
                con.Open();
                string dept = cmd.ExecuteScalar() as string;
                return string.Equals(dept, MyDeptCode, StringComparison.OrdinalIgnoreCase);
            }
        }

        // ───────── Subject list ─────────

        private void LoadSubjects()
        {
            if (IsDeptAdmin && string.IsNullOrEmpty(MyDeptCode))
            {
                rptDepartments.DataSource = new List<DepartmentGroup>();
                rptDepartments.DataBind();
                return;
            }

            var deptNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var rows = new List<Tuple<string, int, SubjectRow>>();

            using (var con = new SqlConnection(constr))
            {
                con.Open();

                using (var cmd = new SqlCommand(DepartmentsSql, con))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                        deptNames[rdr["DepartmentCode"].ToString()] = rdr["DepartmentName"].ToString();
                }

                string sql = @"SELECT SubjectId, SubjectName, DepartmentCode, Semester, IsActive, SubjectCode, Credits
                               FROM dbo.Subject"
                             + (IsDeptAdmin ? " WHERE DepartmentCode = @Dept" : "");

                using (var cmd = new SqlCommand(sql, con))
                {
                    if (IsDeptAdmin) cmd.Parameters.Add("@Dept", SqlDbType.NVarChar, 10).Value = MyDeptCode;

                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string code = rdr["SubjectCode"] == DBNull.Value ? "" : rdr["SubjectCode"].ToString();

                            rows.Add(Tuple.Create(
                                rdr["DepartmentCode"].ToString(),
                                Convert.ToInt32(rdr["Semester"]),
                                new SubjectRow
                                {
                                    Id = Convert.ToInt32(rdr["SubjectId"]),
                                    UniCode = code.Length > 0 ? code : "no code",
                                    CreditText = rdr["Credits"] == DBNull.Value ? "- cr" : rdr["Credits"] + " cr",
                                    Title = rdr["SubjectName"].ToString(),
                                    IsActive = Convert.ToBoolean(rdr["IsActive"])
                                }));
                        }
                    }
                }
            }

            var groups = rows
                .GroupBy(r => r.Item1, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key)
                .Select(g => new DepartmentGroup
                {
                    DepartmentCode = g.Key,
                    DepartmentName = deptNames.ContainsKey(g.Key) ? deptNames[g.Key] : g.Key,
                    SubjectCount = g.Count(),
                    Semesters = g.GroupBy(r => r.Item2)
                                 .OrderBy(sg => sg.Key)
                                 .Select(sg => new SemesterGroup
                                 {
                                     Semester = sg.Key,
                                     Subjects = sg.Select(r => r.Item3).OrderBy(s => s.Title).ToList()
                                 })
                                 .ToList()
                })
                .ToList();

            rptDepartments.DataSource = groups;
            rptDepartments.DataBind();
        }

        // ───────── Helpers ─────────

        // 50005/50006 are our own messages; 2601/2627 = unique index hit (two admins at once).
        private static string FriendlyError(SqlException ex, string prefix)
        {
            if (ex.Number >= 50000) return ex.Message;
            if (ex.Number == 2601 || ex.Number == 2627)
                return "A subject with this subject code already exists in this department.";
            return prefix + ex.Message;
        }

        private static void SelectValue(DropDownList ddl, string value)
        {
            ddl.ClearSelection();
            var item = ddl.Items.FindByValue(value);
            if (item != null) item.Selected = true;
        }

        private void ShowMessage(string text, bool ok)
        {
            lblMsg.Visible = true;
            lblMsg.CssClass = "c-msg " + (ok ? "ok" : "err");
            lblMsg.Text = Server.HtmlEncode(text);
        }
    }
}
