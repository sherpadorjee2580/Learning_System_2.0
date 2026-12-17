using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

namespace Learning_System.Mba_Admin
{
    public partial class Syllabus : System.Web.UI.Page
    {
        private const string Department = "MBA";
        private static readonly Regex CodeRule = new Regex("^[A-Za-z0-9 ]{1,20}$");   // e.g. BIT6013, ENG I

        protected string PageTitleText;
        protected int subjectId;   // also used in the page links (?id=)

        protected void Page_Load(object sender, EventArgs e)
        {
            // URL: Syllabus.aspx?id=42  (42 = SubjectId)
            SubjectMap.SubjectInfo subject;
            if (!SubjectMap.TryGet(Request.QueryString["id"], Department, out subject))
            {
                Response.Redirect("~/Mba_Admin/dash.aspx");
                return;
            }

            subjectId = subject.Id;
            PageTitleText = Server.HtmlEncode(subject.Title);

            if (!IsPostBack)
            {
                BindData();
                LoadExistingMetadata();
            }
        }

        private void BindData()
        {
            GridView1.DataSource = SubjectData.GetSyllabusGrid(subjectId);
            GridView1.DataBind();
        }

        // Pre-fills the form with the current code / credits / hours.
        private void LoadExistingMetadata()
        {
            SyllabusDetails syl = SubjectData.GetSyllabus(subjectId);
            if (syl == null) return;

            txtSubjectCode.Text = syl.SubjectCode;
            txtCreditScore.Text = syl.Credits.HasValue ? syl.Credits.Value.ToString() : "";
            txtTotalHours.Text = syl.TotalHours.HasValue ? syl.TotalHours.Value.ToString() : "";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string subjectCode = txtSubjectCode.Text.Trim().ToUpperInvariant();

            if (!CodeRule.IsMatch(subjectCode))
            {
                ShowMessage("Please enter the Subject Code: letters, numbers and spaces, max 20 (e.g. BIT6013).", false);
                return;
            }

            int credits;
            if (!int.TryParse(txtCreditScore.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out credits)
                || credits < 1 || credits > 12)
            {
                ShowMessage("Credits must be a whole number between 1 and 12.", false);
                return;
            }

            // hours are always calculated here, never taken from the browser
            txtTotalHours.Text = (credits * 16).ToString();

            StoredFile file = null;
            if (FileUpload1.HasFile)
            {
                byte[] bytes;
                using (BinaryReader br = new BinaryReader(FileUpload1.PostedFile.InputStream))
                {
                    bytes = br.ReadBytes(FileUpload1.PostedFile.ContentLength);
                }
                file = new StoredFile
                {
                    FileName = Path.GetFileName(FileUpload1.PostedFile.FileName),
                    ContentType = FileUpload1.PostedFile.ContentType,
                    Data = bytes
                };
            }

            try
            {
                string error = SubjectData.SaveSyllabus(subjectId, subjectCode, credits, file);
                if (error != null)
                {
                    ShowMessage(error, false);
                    return;
                }

                SubjectMap.Reload();
                txtSubjectCode.Text = subjectCode;
                ShowMessage("Syllabus saved successfully.", true);
                BindData();
            }
            catch (Exception ex)
            {
                ShowMessage("Save failed: " + ex.Message, false);
            }
        }

        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            StoredFile file = SubjectData.GetSyllabusFile(subjectId);
            if (file == null)
            {
                ShowMessage("No file has been uploaded for this subject yet.", false);
                return;
            }

            SubjectData.SendFile(Response, file, false);
        }

        // "Clear File": removes only the file, code and credits stay.
        protected void GridView1_RowDeleting1(object sender, GridViewDeleteEventArgs e)
        {
            SubjectData.ClearSyllabusFile(subjectId);
            BindData();
        }

        private void ShowMessage(string text, bool ok)
        {
            lblMessage.ForeColor = ok ? System.Drawing.Color.Green : System.Drawing.Color.Red;
            lblMessage.Text = Server.HtmlEncode(text);
        }
    }
}
