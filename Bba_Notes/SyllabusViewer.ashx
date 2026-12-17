<%@ WebHandler Language="C#" Class="Learning_System.Bba_Notes.SyllabusViewer" %>

using System;
using System.Web;

namespace Learning_System.Bba_Notes
{
    // Shows a subject's syllabus PDF in the browser. URL: SyllabusViewer.ashx?id=42
    public class SyllabusViewer : IHttpHandler
    {
        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            SubjectMap.SubjectInfo subject;
            if (!SubjectMap.TryGet(context.Request.QueryString["id"], "BBA", out subject))
            {
                context.Response.StatusCode = 404;
                return;
            }

            StoredFile file = SubjectData.GetSyllabusFile(subject.Id);
            if (file == null)
            {
                context.Response.StatusCode = 404;
                context.Response.Write("No syllabus uploaded yet for this subject.");
                return;
            }

            if (string.IsNullOrWhiteSpace(file.ContentType))
                file.ContentType = "application/pdf";

            SubjectData.SendFile(context.Response, file, true);
        }
    }
}
