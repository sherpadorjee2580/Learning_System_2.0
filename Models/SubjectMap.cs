using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Learning_System
{
    // Subjects come from dbo.Subject. Pages find a subject by its SubjectId
    // (URL: course_content.aspx?id=42). No short codes, no per-subject tables.
    public static class SubjectMap
    {
        public class SubjectInfo
        {
            public int Id { get; set; }                 // SubjectId
            public string SubjectCode { get; set; }     // e.g. BIT6013 (may be empty)
            public string Title { get; set; }           // full subject name
            public string DepartmentCode { get; set; }  // e.g. BIT
            public int Semester { get; set; }
            public int? Credits { get; set; }
        }

        private static readonly object _lock = new object();
        private static Dictionary<string, SubjectInfo> _cache;
        private static DateTime _loadedAtUtc = DateTime.MinValue;
        private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(5);

        // Active subjects, keyed by SubjectId as text ("42").
        public static Dictionary<string, SubjectInfo> Subjects
        {
            get
            {
                var current = _cache;
                if (current != null && DateTime.UtcNow - _loadedAtUtc < CacheLifetime)
                    return current;

                lock (_lock)
                {
                    if (_cache == null || DateTime.UtcNow - _loadedAtUtc >= CacheLifetime)
                    {
                        _cache = LoadFromDatabase();
                        _loadedAtUtc = DateTime.UtcNow;
                    }
                    return _cache;
                }
            }
        }

        // Call after adding / renaming / hiding a subject.
        public static void Reload()
        {
            lock (_lock)
            {
                _cache = null;
                _loadedAtUtc = DateTime.MinValue;
            }
        }

        // Finds an active subject from the ?id= value.
        public static bool TryGet(string idText, out SubjectInfo info)
        {
            info = null;
            int id;
            if (!int.TryParse(idText, out id) || id <= 0) return false;
            return Subjects.TryGetValue(id.ToString(), out info);
        }

        // Same, but only if the subject belongs to this department
        // (so the BIT pages cannot open a BCS subject).
        public static bool TryGet(string idText, string departmentCode, out SubjectInfo info)
        {
            return TryGet(idText, out info)
                   && string.Equals(info.DepartmentCode, departmentCode, StringComparison.OrdinalIgnoreCase);
        }

        // Active subjects of one department, ordered by semester then name.
        public static List<SubjectInfo> GetByDepartment(string departmentCode)
        {
            return Subjects.Values
                .Where(s => string.Equals(s.DepartmentCode, departmentCode, StringComparison.OrdinalIgnoreCase))
                .OrderBy(s => s.Semester)
                .ThenBy(s => s.Title)
                .ToList();
        }

        private static Dictionary<string, SubjectInfo> LoadFromDatabase()
        {
            var result = new Dictionary<string, SubjectInfo>(StringComparer.OrdinalIgnoreCase);

            const string sql = @"
                SELECT SubjectId, SubjectCode, SubjectName, DepartmentCode, Semester, Credits
                FROM dbo.Subject
                WHERE IsActive = 1";

            try
            {
                using (var con = new SqlConnection(SubjectData.ConnectionString))
                using (var cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var info = new SubjectInfo
                            {
                                Id = Convert.ToInt32(rdr["SubjectId"]),
                                SubjectCode = rdr["SubjectCode"] == DBNull.Value ? "" : rdr["SubjectCode"].ToString(),
                                Title = rdr["SubjectName"].ToString(),
                                DepartmentCode = rdr["DepartmentCode"].ToString(),
                                Semester = Convert.ToInt32(rdr["Semester"]),
                                Credits = rdr["Credits"] == DBNull.Value ? (int?)null : Convert.ToInt32(rdr["Credits"])
                            };
                            result[info.Id.ToString()] = info;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException(
                    "SubjectMap: could not read dbo.Subject. Run Database/05_Clean_Design.sql first. " + ex.Message, ex);
            }

            return result;
        }
    }

    // A file read from the database (note or syllabus).
    public class StoredFile
    {
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public byte[] Data { get; set; }
    }

    // Syllabus details of one subject (now stored in dbo.Subject).
    public class SyllabusDetails
    {
        public string SubjectCode { get; set; }
        public int? Credits { get; set; }
        public int? TotalHours { get; set; }
        public string FileName { get; set; }
        public bool HasFile { get; set; }
    }

    // All database work for notes and syllabus. Every query is parameterised
    // and always filtered by SubjectId, so one subject can never touch another's files.
    public static class SubjectData
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["conn"].ConnectionString; }
        }

        // ───────── Notes (dbo.SubjectNote) ─────────

        // Column names match the old grids: id, Topic, Name, ContentType, FileCategory, FileType.
        public static DataTable GetNotes(int subjectId)
        {
            const string sql = @"
                SELECT NoteId AS id, Topic, FileName AS Name, ContentType, FileCategory, FileType, UploadedAt
                FROM dbo.SubjectNote
                WHERE SubjectId = @SubjectId
                ORDER BY UploadedAt DESC, NoteId DESC";

            var dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@SubjectId", SqlDbType.Int).Value = subjectId;
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            return dt;
        }

        public static void AddNote(int subjectId, string topic, string fileName, string contentType,
                                   byte[] data, string fileCategory, string fileType, string uploadedBy)
        {
            const string sql = @"
                INSERT INTO dbo.SubjectNote
                       (SubjectId, Topic, FileName, ContentType, FileData, FileCategory, FileType, UploadedAt, UploadedBy)
                VALUES (@SubjectId, @Topic, @FileName, @ContentType, @FileData, @FileCategory, @FileType, SYSDATETIME(), @UploadedBy)";

            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@SubjectId", SqlDbType.Int).Value = subjectId;
                cmd.Parameters.Add("@Topic", SqlDbType.NVarChar, 500).Value = DbText(topic, 500);
                cmd.Parameters.Add("@FileName", SqlDbType.NVarChar, 260).Value = Cut(fileName, 260) ?? "file";
                cmd.Parameters.Add("@ContentType", SqlDbType.NVarChar, 150).Value = DbText(contentType, 150);
                cmd.Parameters.Add("@FileData", SqlDbType.VarBinary, -1).Value = (object)data ?? DBNull.Value;
                cmd.Parameters.Add("@FileCategory", SqlDbType.NVarChar, 100).Value = DbText(fileCategory, 100);
                cmd.Parameters.Add("@FileType", SqlDbType.NVarChar, 100).Value = DbText(fileType, 100);
                cmd.Parameters.Add("@UploadedBy", SqlDbType.NVarChar, 100).Value = DbText(uploadedBy, 100);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // topic = null keeps the current topic.
        public static void UpdateNote(int subjectId, int noteId, string topic, string fileName, string contentType)
        {
            const string sql = @"
                UPDATE dbo.SubjectNote
                SET    Topic       = CASE WHEN @KeepTopic = 1 THEN Topic ELSE @Topic END,
                       FileName    = @FileName,
                       ContentType = @ContentType
                WHERE  NoteId = @NoteId AND SubjectId = @SubjectId";

            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@KeepTopic", SqlDbType.Bit).Value = topic == null;
                cmd.Parameters.Add("@Topic", SqlDbType.NVarChar, 500).Value = DbText(topic, 500);
                cmd.Parameters.Add("@FileName", SqlDbType.NVarChar, 260).Value =
                    string.IsNullOrWhiteSpace(fileName) ? "file" : Cut(fileName.Trim(), 260);
                cmd.Parameters.Add("@ContentType", SqlDbType.NVarChar, 150).Value = DbText(contentType, 150);
                cmd.Parameters.Add("@NoteId", SqlDbType.Int).Value = noteId;
                cmd.Parameters.Add("@SubjectId", SqlDbType.Int).Value = subjectId;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteNote(int subjectId, int noteId)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(
                "DELETE FROM dbo.SubjectNote WHERE NoteId = @NoteId AND SubjectId = @SubjectId", con))
            {
                cmd.Parameters.Add("@NoteId", SqlDbType.Int).Value = noteId;
                cmd.Parameters.Add("@SubjectId", SqlDbType.Int).Value = subjectId;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static StoredFile GetNoteFile(int subjectId, int noteId)
        {
            return ReadFile(
                "SELECT FileName, ContentType, FileData FROM dbo.SubjectNote WHERE NoteId = @Id AND SubjectId = @SubjectId",
                noteId, subjectId);
        }

        // ───────── Syllabus (columns of dbo.Subject) ─────────

        public static SyllabusDetails GetSyllabus(int subjectId)
        {
            const string sql = @"
                SELECT SubjectCode, Credits, TotalHours, SyllabusFileName,
                       CAST(CASE WHEN SyllabusFile IS NULL THEN 0 ELSE 1 END AS BIT) AS HasFile
                FROM dbo.Subject
                WHERE SubjectId = @SubjectId";

            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@SubjectId", SqlDbType.Int).Value = subjectId;
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read()) return null;
                    return new SyllabusDetails
                    {
                        SubjectCode = rdr["SubjectCode"] == DBNull.Value ? "" : rdr["SubjectCode"].ToString(),
                        Credits = rdr["Credits"] == DBNull.Value ? (int?)null : Convert.ToInt32(rdr["Credits"]),
                        TotalHours = rdr["TotalHours"] == DBNull.Value ? (int?)null : Convert.ToInt32(rdr["TotalHours"]),
                        FileName = rdr["SyllabusFileName"] == DBNull.Value ? "" : rdr["SyllabusFileName"].ToString(),
                        HasFile = Convert.ToBoolean(rdr["HasFile"])
                    };
                }
            }
        }

        // One row for the admin Syllabus grid (columns: Id, SubjectCode, CreditScore, TotalHours, FileName).
        public static DataTable GetSyllabusGrid(int subjectId)
        {
            const string sql = @"
                SELECT SubjectId AS Id, SubjectCode, Credits AS CreditScore, TotalHours, SyllabusFileName AS FileName
                FROM dbo.Subject
                WHERE SubjectId = @SubjectId
                  AND (SubjectCode IS NOT NULL OR Credits IS NOT NULL OR SyllabusFile IS NOT NULL)";

            var dt = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@SubjectId", SqlDbType.Int).Value = subjectId;
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            return dt;
        }

        // Saves code + credits (hours = credits x 16) and, if given, a new syllabus file.
        // Returns null when saved, otherwise a message for the user.
        public static string SaveSyllabus(int subjectId, string subjectCode, int credits, StoredFile file)
        {
            const string sql = @"
                SET NOCOUNT ON;
                IF EXISTS (SELECT 1 FROM dbo.Subject s
                           JOIN dbo.Subject me ON me.SubjectId = @SubjectId
                           WHERE s.DepartmentCode = me.DepartmentCode
                             AND s.SubjectCode    = @SubjectCode
                             AND s.SubjectId     <> @SubjectId)
                BEGIN
                    SELECT 1;   -- code already used in this department
                    RETURN;
                END

                UPDATE dbo.Subject
                SET    SubjectCode = @SubjectCode,
                       Credits     = @Credits,
                       TotalHours  = @Credits * 16
                WHERE  SubjectId = @SubjectId;

                IF @HasFile = 1
                    UPDATE dbo.Subject
                    SET    SyllabusFileName    = @FileName,
                           SyllabusContentType = @ContentType,
                           SyllabusFile        = @FileData,
                           SyllabusUploadedAt  = SYSDATETIME()
                    WHERE  SubjectId = @SubjectId;

                SELECT 0;";

            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@SubjectId", SqlDbType.Int).Value = subjectId;
                cmd.Parameters.Add("@SubjectCode", SqlDbType.NVarChar, 20).Value = subjectCode;
                cmd.Parameters.Add("@Credits", SqlDbType.Int).Value = credits;
                cmd.Parameters.Add("@HasFile", SqlDbType.Bit).Value = file != null;
                cmd.Parameters.Add("@FileName", SqlDbType.NVarChar, 255).Value =
                    file == null ? (object)DBNull.Value : (Cut(file.FileName, 255) ?? "syllabus.pdf");
                cmd.Parameters.Add("@ContentType", SqlDbType.NVarChar, 255).Value =
                    file == null ? (object)DBNull.Value : DbText(file.ContentType, 255);
                cmd.Parameters.Add("@FileData", SqlDbType.VarBinary, -1).Value =
                    file == null ? (object)DBNull.Value : file.Data;
                con.Open();

                int result = Convert.ToInt32(cmd.ExecuteScalar());
                return result == 1 ? "This subject code is already used by another subject in this department." : null;
            }
        }

        // Removes only the file; code and credits stay.
        public static void ClearSyllabusFile(int subjectId)
        {
            const string sql = @"
                UPDATE dbo.Subject
                SET    SyllabusFileName = NULL, SyllabusContentType = NULL,
                       SyllabusFile = NULL, SyllabusUploadedAt = NULL
                WHERE  SubjectId = @Id";

            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = subjectId;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static StoredFile GetSyllabusFile(int subjectId)
        {
            return ReadFile(
                "SELECT SyllabusFileName AS FileName, SyllabusContentType AS ContentType, SyllabusFile AS FileData " +
                "FROM dbo.Subject WHERE SubjectId = @SubjectId",
                0, subjectId);
        }

        // ───────── Sending a file to the browser ─────────

        // inline = true opens in the browser (PDF viewer), false downloads.
        public static void SendFile(HttpResponse response, StoredFile file, bool inline)
        {
            string name = SafeFileName(file.FileName);

            response.Clear();
            response.ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType;
            response.AddHeader("Content-Disposition",
                (inline ? "inline" : "attachment") + "; filename=\"" + name + "\"; filename*=UTF-8''" + Uri.EscapeDataString(name));
            response.AddHeader("X-Content-Type-Options", "nosniff");
            response.BinaryWrite(file.Data);
            response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        // ───────── Helpers ─────────

        // @Id = note id (not used for the syllabus), @SubjectId = subject id.
        private static StoredFile ReadFile(string sql, int id, int subjectId)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@SubjectId", SqlDbType.Int).Value = subjectId;
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read() || rdr["FileData"] == DBNull.Value) return null;
                    return new StoredFile
                    {
                        FileName = rdr["FileName"] == DBNull.Value ? "file" : rdr["FileName"].ToString(),
                        ContentType = rdr["ContentType"] == DBNull.Value ? "" : rdr["ContentType"].ToString(),
                        Data = (byte[])rdr["FileData"]
                    };
                }
            }
        }

        private static string SafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "file";
            var chars = name.Where(c => c >= 32 && c != '"' && c != '\\' && c != '/' && c != ';').ToArray();
            string clean = new string(chars).Trim();
            return clean.Length == 0 ? "file" : clean;
        }

        private static string Cut(string value, int max)
        {
            if (value == null) return null;
            return value.Length <= max ? value : value.Substring(0, max);
        }

        private static object DbText(string value, int max)
        {
            return value == null ? (object)DBNull.Value : Cut(value, max);
        }
    }
}
