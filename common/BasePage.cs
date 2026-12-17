using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;

namespace Learning_System
{
    public class BasePage : System.Web.UI.Page
    {
        protected string constr = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

        // Subject shown on the student notes page (dbo.Subject.SubjectId). 0 = none.
        protected int SubjectId { get; set; }

        // Fills the notes grid and the past-papers grid from dbo.SubjectNote.
        protected void BindData(GridView gvNotes, GridView gvPapers)
        {
            if (SubjectId <= 0) return;

            DataTable dt = SubjectData.GetNotes(SubjectId);

            DataView dvNotes = new DataView(dt);
            dvNotes.RowFilter = "FileCategory IS NULL OR FileCategory <> 'Past Year Question'";
            gvNotes.DataSource = dvNotes;
            gvNotes.DataBind();

            DataView dvPapers = new DataView(dt);
            dvPapers.RowFilter = "FileCategory = 'Past Year Question'";
            gvPapers.DataSource = dvPapers;
            gvPapers.DataBind();
        }

        // Download button in the notes grids (CommandArgument = note id).
        protected void DownloadFile(object sender, EventArgs e)
        {
            int noteId;
            var button = sender as LinkButton;
            if (SubjectId <= 0 || button == null || !int.TryParse(button.CommandArgument, out noteId))
                return;

            StoredFile file = SubjectData.GetNoteFile(SubjectId, noteId);
            if (file == null)
            {
                Response.StatusCode = 404;
                return;
            }

            SubjectData.SendFile(Response, file, false);
        }

        protected void btnBackToDash_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Bit_Notes/dash.aspx");
        }
    }
}
