using System;
using System.IO;
using System.Web.UI.WebControls;

namespace Learning_System.Mba_Admin
{
    public partial class course_content : System.Web.UI.Page
    {
        private const string Department = "MBA";

        protected string PageTitleText;
        protected int subjectId;   // also used in the page links (?id=)

        protected void Page_Load(object sender, EventArgs e)
        {
            // URL: course_content.aspx?id=42  (42 = SubjectId)
            SubjectMap.SubjectInfo subject;
            if (!SubjectMap.TryGet(Request.QueryString["id"], Department, out subject))
            {
                Response.Redirect("~/Mba_Admin/dash.aspx");
                return;
            }

            subjectId = subject.Id;
            PageTitleText = Server.HtmlEncode(subject.Title);

            if (!IsPostBack) BindGrid();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string fileType = ddlFileType.SelectedValue;
            bool needsDestination = (fileType == "Lecture" || fileType == "Tutorial" || fileType == "Workshop");

            if (needsDestination && string.IsNullOrEmpty(ddlContentType.SelectedValue))
            {
                lblMessage.Text = "Error: Please select a File Destination.";
                return;
            }

            if (!FileUpload1.HasFile)
            {
                lblMessage.Text = "Please select a file first.";
                return;
            }

            try
            {
                byte[] bytes;
                using (BinaryReader br = new BinaryReader(FileUpload1.PostedFile.InputStream))
                {
                    bytes = br.ReadBytes(FileUpload1.PostedFile.ContentLength);
                }

                SubjectData.AddNote(
                    subjectId,
                    TextBox1.Text.Trim(),
                    Path.GetFileName(FileUpload1.PostedFile.FileName),
                    FileUpload1.PostedFile.ContentType,
                    bytes,
                    ddlFileType.SelectedItem.Text,
                    needsDestination ? ddlContentType.SelectedValue : ddlFileType.SelectedItem.Text,
                    Session["Username"] as string);

                BindGrid();
                lblMessage.Text = "Successfully Added.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Upload failed: " + Server.HtmlEncode(ex.Message);
            }
        }

        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            int noteId;
            if (!int.TryParse(((LinkButton)sender).CommandArgument, out noteId)) return;

            StoredFile file = SubjectData.GetNoteFile(subjectId, noteId);
            if (file == null)
            {
                lblMessage.Text = "File not found.";
                return;
            }

            SubjectData.SendFile(Response, file, false);
        }

        private void BindGrid()
        {
            GridView1.DataSource = SubjectData.GetNotes(subjectId);
            GridView1.DataBind();
        }

        protected void GridView1_RowUpdating1(object sender, GridViewUpdateEventArgs e)
        {
            int noteId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            SubjectData.UpdateNote(
                subjectId,
                noteId,
                Convert.ToString(e.NewValues["Topic"]),
                Convert.ToString(e.NewValues["Name"]),
                Convert.ToString(e.NewValues["ContentType"]));

            GridView1.EditIndex = -1;
            BindGrid();
        }

        protected void GridView1_RowEditing1(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void GridView1_RowDeleting1(object sender, GridViewDeleteEventArgs e)
        {
            SubjectData.DeleteNote(subjectId, Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value));
            BindGrid();
        }

        protected void GridView1_RowCancelingEdit1(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            BindGrid();
        }
    }
}
