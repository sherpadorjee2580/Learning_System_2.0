using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace Learning_System.Bhm_Admin
{
    public partial class bulk_upload : System.Web.UI.Page
    {
        private const string Department = "BHM";

        protected string PageTitleText;
        protected int subjectId;   // also used in the page links (?id=)

        protected void Page_Load(object sender, EventArgs e)
        {
            // URL: bulk_upload.aspx?id=42  (42 = SubjectId)
            SubjectMap.SubjectInfo subject;
            if (!SubjectMap.TryGet(Request.QueryString["id"], Department, out subject))
            {
                Response.Redirect("~/Bhm_Admin/dash.aspx");
                return;
            }

            subjectId = subject.Id;
            PageTitleText = Server.HtmlEncode(subject.Title);

            if (!IsPostBack) BindData();
        }

        // Uploads every file selected in FileUpload1 (AllowMultiple="true").
        protected void Button1_Click(object sender, EventArgs e)
        {
            string fileType = ddlFileType.SelectedValue;
            bool needsDestination = (fileType == "Lecture" || fileType == "Tutorial" || fileType == "Workshop");

            if (needsDestination && string.IsNullOrEmpty(ddlContentType.SelectedValue))
            {
                ShowError("Error: Please select a File Destination.");
                return;
            }

            if (!FileUpload1.HasFiles)
            {
                ShowError("Please select at least one file to upload.");
                return;
            }

            int successCount = 0;
            int failCount = 0;
            var failedNames = new StringBuilder();

            foreach (HttpPostedFile postedFile in FileUpload1.PostedFiles)
            {
                if (postedFile == null || postedFile.ContentLength <= 0)
                    continue;

                try
                {
                    byte[] bytes;
                    using (BinaryReader br = new BinaryReader(postedFile.InputStream))
                    {
                        bytes = br.ReadBytes(postedFile.ContentLength);
                    }

                    SubjectData.AddNote(
                        subjectId,
                        Path.GetFileNameWithoutExtension(postedFile.FileName),
                        Path.GetFileName(postedFile.FileName),
                        postedFile.ContentType,
                        bytes,
                        ddlFileType.SelectedItem.Text,
                        needsDestination ? ddlContentType.SelectedValue : "N/A",
                        Session["Username"] as string);

                    successCount++;
                }
                catch (Exception)
                {
                    failCount++;
                    failedNames.Append(Path.GetFileName(postedFile.FileName)).Append(", ");
                }
            }

            if (successCount == 0 && failCount == 0)
            {
                ShowError("No valid files were found in the selection.");
            }
            else if (failCount == 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = successCount + " file(s) uploaded successfully.";
            }
            else
            {
                ShowError(successCount + " file(s) uploaded, " + failCount + " failed (" +
                          Server.HtmlEncode(failedNames.ToString().TrimEnd(',', ' ')) + ").");
            }

            BindData();
        }

        private void BindData()
        {
            GridView1.DataSource = SubjectData.GetNotes(subjectId);
            GridView1.DataBind();
        }

        protected void GridView1_RowDeleting1(object sender, GridViewDeleteEventArgs e)
        {
            SubjectData.DeleteNote(subjectId, Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value));
            BindData();
        }

        protected void GridView1_RowEditing1(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            BindData();
        }

        protected void GridView1_RowCancelingEdit1(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            BindData();
        }

        protected void GridView1_RowUpdating1(object sender, GridViewUpdateEventArgs e)
        {
            int noteId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            // This grid edits only Name and ContentType; the topic is kept (null).
            TextBox txtName = (TextBox)GridView1.Rows[e.RowIndex].Cells[0].Controls[0];
            TextBox txtContentType = (TextBox)GridView1.Rows[e.RowIndex].Cells[1].Controls[0];

            SubjectData.UpdateNote(subjectId, noteId, null, txtName.Text, txtContentType.Text.Trim());

            GridView1.EditIndex = -1;
            BindData();
        }

        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            int noteId;
            if (!int.TryParse(((LinkButton)sender).CommandArgument, out noteId)) return;

            StoredFile file = SubjectData.GetNoteFile(subjectId, noteId);
            if (file == null)
            {
                ShowError("File not found.");
                return;
            }

            SubjectData.SendFile(Response, file, false);
        }

        private void ShowError(string text)
        {
            lblMessage.ForeColor = System.Drawing.Color.Red;
            lblMessage.Text = text;
        }
    }
}
