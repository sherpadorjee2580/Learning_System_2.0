using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace uattendance.Student
{
    public partial class StudentProfile : Page
    {
        private string CS
        {
            get
            {
                ConnectionStringSettings setting =
                    ConfigurationManager.ConnectionStrings["Attend"];

                return setting == null ? "" : setting.ConnectionString;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Form != null)
            {
                Page.Form.Enctype = "multipart/form-data";
            }

            if (!IsStudentAuthenticated())
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            EnsureStudentId();
            EnsureProfileTable();

            if (!IsPostBack)
            {
                LoadProfile();
                ShowView();
            }
        }

        private bool IsStudentAuthenticated()
        {
            // Check if either UserId or ProfileId exists
            bool hasUserId = Session["UserId"] != null || Session["ProfileId"] != null;

            // Verify role exists and matches 'Student'
            bool isStudent = Session["Role"] != null &&
                             Session["Role"].ToString().Equals("Student", StringComparison.OrdinalIgnoreCase);

            return hasUserId && isStudent;
        }

        private void EnsureStudentId()
        {
            if (Session["StudentId"] != null) return;
            if (string.IsNullOrWhiteSpace(CS)) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(CS))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 StudentId FROM Students WHERE UserId=@UserId", conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", Convert.ToInt32(Session["UserId"]));
                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        Session["StudentId"] = Convert.ToInt32(result);
                    }
                }
            }
            catch
            {
            }
        }

        private void EnsureProfileTable()
        {
            if (string.IsNullOrWhiteSpace(CS)) return;

            try
            {
                string query = @"
IF OBJECT_ID('dbo.StudentProfile','U') IS NULL
BEGIN
    CREATE TABLE dbo.StudentProfile
    (
        ProfileID INT IDENTITY(1,1) PRIMARY KEY,
        StudentID INT NOT NULL UNIQUE,
        Gender NVARCHAR(20) NULL,
        Phone NVARCHAR(30) NULL,
        DateOfBirth DATE NULL,
        Address NVARCHAR(300) NULL,
        City NVARCHAR(100) NULL,
        Province NVARCHAR(100) NULL,
        School NVARCHAR(180) NULL,
        College NVARCHAR(180) NULL,
        Background NVARCHAR(100) NULL,
        ParentFirstName NVARCHAR(100) NULL,
        ParentLastName NVARCHAR(100) NULL,
        ParentPhone NVARCHAR(30) NULL,
        ParentEmail NVARCHAR(150) NULL,
        Ethnicity NVARCHAR(80) NULL,
        PhotoPath NVARCHAR(300) NULL,
        UpdatedAt DATETIME NULL
    )
END";

                using (SqlConnection conn = new SqlConnection(CS))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandTimeout = 20;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
            }
        }

        private void LoadProfile()
        {
            if (Session["StudentId"] == null)
            {
                ShowAlert("Student profile was not found. Please login again.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(CS))
            {
                ShowAlert("Database connection string 'Attend' was not found.", false);
                return;
            }

            try
            {
                int studentId = Convert.ToInt32(Session["StudentId"]);

                using (SqlConnection conn = new SqlConnection(CS))
                {
                    conn.Open();

                    bool studentsEmailExists = ColumnExists(conn, "Students", "Email");
                    bool usersEmailExists = ColumnExists(conn, "Users", "Email");

                    string studentEmailSelect = studentsEmailExists
                        ? "ISNULL(s.Email,'') AS StudentEmail,"
                        : "CAST('' AS NVARCHAR(150)) AS StudentEmail,";

                    string userEmailSelect = usersEmailExists
                        ? "ISNULL(u.Email,'') AS UserEmail,"
                        : "CAST('' AS NVARCHAR(150)) AS UserEmail,";

                    string query = @"
SELECT TOP 1
    s.FirstName,
    s.LastName,
    ISNULL(s.FirstName,'') + ' ' + ISNULL(s.LastName,'') AS FullName,
    ISNULL(s.RollNumber,'') AS RollNumber,
    ISNULL(s.Department,'') AS Department,
    ISNULL(CONVERT(VARCHAR(20),s.Semester),'') AS Semester,
    ISNULL(s.Section,'N/A') AS Section,
    " + studentEmailSelect + @"
    " + userEmailSelect + @"
    ISNULL(sp.Gender,'') AS Gender,
    ISNULL(sp.Phone,'') AS Phone,
    ISNULL(CONVERT(VARCHAR,sp.DateOfBirth,23),'') AS DOB,
    ISNULL(sp.Address,'') AS Address,
    ISNULL(sp.City,'') AS City,
    ISNULL(sp.Province,'') AS Province,
    ISNULL(sp.School,'') AS School,
    ISNULL(sp.College,'') AS College,
    ISNULL(sp.Background,'') AS Background,
    ISNULL(sp.ParentFirstName,'') AS ParentFirstName,
    ISNULL(sp.ParentLastName,'') AS ParentLastName,
    ISNULL(sp.ParentPhone,'') AS ParentPhone,
    ISNULL(sp.ParentEmail,'') AS ParentEmail,
    ISNULL(sp.Ethnicity,'') AS Ethnicity,
    ISNULL(sp.PhotoPath,'') AS PhotoPath
FROM Students s
LEFT JOIN Users u ON s.UserId = u.UserId
LEFT JOIN StudentProfile sp ON sp.StudentID = s.StudentId
WHERE s.StudentId=@StudentId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentId", studentId);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                ShowAlert("Student record was not found.", false);
                                return;
                            }

                            string fullName = GetVal(dr, "FullName", "Student Name").Trim();
                            string dept = GetVal(dr, "Department", "BIT");
                            string sem = GetVal(dr, "Semester", "");
                            string section = GetVal(dr, "Section", "N/A");
                            string roll = GetVal(dr, "RollNumber", "LC000000000");
                            string email = GetVal(dr, "StudentEmail", "");

                            if (string.IsNullOrWhiteSpace(email))
                            {
                                email = GetVal(dr, "UserEmail", "");
                            }

                            string college = GetVal(dr, "College", "Texas College of Management and IT");
                            string photoPath = GetVal(dr, "PhotoPath", "");

                            lblHeroName.Text = Safe(fullName, "Student Name");
                            lblHeroSem.Text = BuildHeroSubText(dept, sem, section);
                            lblHeroRoll.Text = Safe(roll, "LC000000000");
                            lblInitials.Text = GetInitials(fullName);

                            lblViewEmail.Text = Safe(email, "student@example.com");
                            lblViewCollege.Text = Safe(college, "Texas College of Management and IT");
                            lblViewProgram.Text = Safe(dept, "BIT");

                            lblHeroEmail.Text = Safe(email, "");
                            lblHeroDept.Text = Safe(dept, "");
                            lblHeroSection.Text = Safe(section, "");
                            lblInfoRoll.Text = Safe(roll, "");
                            lblInfoDept.Text = Safe(dept, "");
                            lblInfoSem.Text = Safe(sem, "");
                            lblInfoSection.Text = Safe(section, "");

                            txtFullName.Text = Safe(fullName, "");
                            txtEmail.Text = Safe(email, "");

                            SetDropDown(ddlGender, GetVal(dr, "Gender", ""));
                            txtPhone.Text = GetVal(dr, "Phone", "");
                            txtDOB.Text = GetVal(dr, "DOB", "");
                            txtAddress.Text = GetVal(dr, "Address", "");
                            txtCity.Text = GetVal(dr, "City", "");
                            SetDropDown(ddlProvince, GetVal(dr, "Province", ""));
                            txtSchool.Text = GetVal(dr, "School", "");
                            txtCollege.Text = Safe(college, "Texas College of Management and IT");
                            SetDropDown(ddlBackground, GetVal(dr, "Background", ""));
                            txtParentFirst.Text = GetVal(dr, "ParentFirstName", "");
                            txtParentLast.Text = GetVal(dr, "ParentLastName", "");
                            txtParentPhone.Text = GetVal(dr, "ParentPhone", "");
                            txtParentEmail.Text = GetVal(dr, "ParentEmail", "");
                            SetDropDown(ddlEthnicity, GetVal(dr, "Ethnicity", ""));

                            SetProfilePhoto(photoPath, fullName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading profile: " + ex.Message, false);
            }
        }

        protected void btnOpenEdit_Click(object sender, EventArgs e)
        {
            HideAlert();
            LoadProfile();
            ShowEdit();
        }

        protected void btnBackToProfile_Click(object sender, EventArgs e)
        {
            HideAlert();
            LoadProfile();
            ShowView();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            HideAlert();
            LoadProfile();
            ShowEdit();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Session["StudentId"] == null)
            {
                ShowAlert("Student profile was not found.", false);
                ShowEdit();
                return;
            }

            string validationMessage;

            if (!ValidateMandatoryFields(out validationMessage))
            {
                ShowAlert(validationMessage, false);
                ShowEdit();
                return;
            }

            try
            {
                int studentId = Convert.ToInt32(Session["StudentId"]);
                int userId = Convert.ToInt32(Session["UserId"]);

                string firstName;
                string lastName;
                SplitName(txtFullName.Text.Trim(), out firstName, out lastName);

                DateTime dobValue;
                object dob = DBNull.Value;

                if (DateTime.TryParse(txtDOB.Text.Trim(), out dobValue))
                {
                    dob = dobValue;
                }

                using (SqlConnection conn = new SqlConnection(CS))
                {
                    conn.Open();

                    bool studentsEmailExists = ColumnExists(conn, "Students", "Email");
                    bool usersEmailExists = ColumnExists(conn, "Users", "Email");

                    string updateStudents = studentsEmailExists
                        ? @"UPDATE Students SET FirstName=@FirstName, LastName=@LastName, Email=@Email WHERE StudentId=@StudentId;"
                        : @"UPDATE Students SET FirstName=@FirstName, LastName=@LastName WHERE StudentId=@StudentId;";

                    string updateUsers = usersEmailExists
                        ? @"UPDATE Users SET Email=@Email WHERE UserId=@UserId;"
                        : @"";

                    string query = updateStudents + updateUsers + @"
IF EXISTS (SELECT 1 FROM StudentProfile WHERE StudentID=@StudentId)
    UPDATE StudentProfile SET
        Gender=@Gender,
        Phone=@Phone,
        DateOfBirth=@DOB,
        Address=@Address,
        City=@City,
        Province=@Province,
        School=@School,
        College=@College,
        Background=@Background,
        ParentFirstName=@ParentFirst,
        ParentLastName=@ParentLast,
        ParentPhone=@ParentPhone,
        ParentEmail=@ParentEmail,
        Ethnicity=@Ethnicity,
        UpdatedAt=GETDATE()
    WHERE StudentID=@StudentId
ELSE
    INSERT INTO StudentProfile
    (StudentID,Gender,Phone,DateOfBirth,Address,City,Province,School,College,Background,
     ParentFirstName,ParentLastName,ParentPhone,ParentEmail,Ethnicity,UpdatedAt)
    VALUES
    (@StudentId,@Gender,@Phone,@DOB,@Address,@City,@Province,@School,@College,@Background,
     @ParentFirst,@ParentLast,@ParentPhone,@ParentEmail,@Ethnicity,GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        AddCommonParams(cmd, studentId, userId, firstName, lastName, dob);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadProfile();
                ShowAlert("Profile updated successfully.", true);
                ShowView();
            }
            catch (Exception ex)
            {
                ShowAlert("Error saving profile: " + ex.Message, false);
                ShowEdit();
            }
        }

        protected void btnUploadPhoto_Click(object sender, EventArgs e)
        {
            HideAlert();

            if (Session["StudentId"] == null)
            {
                ShowUploadMsg("Student profile was not found.", false);
                ShowEdit();
                return;
            }

            if (!fuPhoto.HasFile)
            {
                ShowUploadMsg("Please select a photo.", false);
                ShowEdit();
                return;
            }

            string ext = Path.GetExtension(fuPhoto.FileName).ToLower();

            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".gif")
            {
                ShowUploadMsg("Only JPG, JPEG, PNG, or GIF files are allowed.", false);
                ShowEdit();
                return;
            }

            if (fuPhoto.PostedFile.ContentLength > 2 * 1024 * 1024)
            {
                ShowUploadMsg("Photo size must be less than 2 MB.", false);
                ShowEdit();
                return;
            }

            try
            {
                int studentId = Convert.ToInt32(Session["StudentId"]);
                string folder = Server.MapPath("~/Student/ProfilePhotos/");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string fileName = "student_" + studentId + "_" + DateTime.Now.Ticks + ext;
                string savePath = Path.Combine(folder, fileName);
                string dbPath = "~/Student/ProfilePhotos/" + fileName;

                fuPhoto.SaveAs(savePath);

                using (SqlConnection conn = new SqlConnection(CS))
                {
                    conn.Open();

                    string query = @"
IF EXISTS (SELECT 1 FROM StudentProfile WHERE StudentID=@StudentId)
    UPDATE StudentProfile SET PhotoPath=@PhotoPath, UpdatedAt=GETDATE()
    WHERE StudentID=@StudentId
ELSE
    INSERT INTO StudentProfile (StudentID,PhotoPath,UpdatedAt)
    VALUES (@StudentId,@PhotoPath,GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentId", studentId);
                        cmd.Parameters.AddWithValue("@PhotoPath", dbPath);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadProfile();
                ShowUploadMsg("Photo uploaded successfully.", true);
                ShowEdit();
            }
            catch (Exception ex)
            {
                ShowUploadMsg("Upload failed: " + ex.Message, false);
                ShowEdit();
            }
        }

        private void AddCommonParams(SqlCommand cmd, int studentId, int userId, string firstName, string lastName, object dob)
        {
            cmd.Parameters.AddWithValue("@StudentId", studentId);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@FirstName", firstName);
            cmd.Parameters.AddWithValue("@LastName", lastName);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@DOB", dob);
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@City", txtCity.Text.Trim());
            cmd.Parameters.AddWithValue("@Province", ddlProvince.SelectedValue);
            cmd.Parameters.AddWithValue("@School", txtSchool.Text.Trim());
            cmd.Parameters.AddWithValue("@College", txtCollege.Text.Trim());
            cmd.Parameters.AddWithValue("@Background", ddlBackground.SelectedValue);
            cmd.Parameters.AddWithValue("@ParentFirst", txtParentFirst.Text.Trim());
            cmd.Parameters.AddWithValue("@ParentLast", txtParentLast.Text.Trim());
            cmd.Parameters.AddWithValue("@ParentPhone", txtParentPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@ParentEmail", txtParentEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@Ethnicity", ddlEthnicity.SelectedValue);
        }

        private bool ColumnExists(SqlConnection conn, string tableName, string columnName)
        {
            string query = @"
SELECT COUNT(*)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME=@TableName AND COLUMN_NAME=@ColumnName";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TableName", tableName);
                cmd.Parameters.AddWithValue("@ColumnName", columnName);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private string GetVal(SqlDataReader dr, string column, string fallback)
        {
            try
            {
                int index = dr.GetOrdinal(column);

                if (dr.IsDBNull(index)) return fallback;

                return Convert.ToString(dr.GetValue(index));
            }
            catch
            {
                return fallback;
            }
        }

        private void SetProfilePhoto(string path, string fullName)
        {
            lblInitials.Text = GetInitials(fullName);
            imgProfileHero.ImageUrl = "";
            imgProfileHero.Style["display"] = "none";
            lblInitials.Style["display"] = "flex";

            if (!string.IsNullOrWhiteSpace(path))
            {
                imgProfileHero.ImageUrl = ResolveUrl(path);
                imgProfileHero.Style["display"] = "block";
                lblInitials.Style["display"] = "none";
                lblCurrentPhoto.Text = "Current photo: " + Path.GetFileName(path);
            }
            else
            {
                lblCurrentPhoto.Text = "No photo uploaded yet.";
            }
        }

        private void SetDropDown(DropDownList ddl, string value)
        {
            ddl.ClearSelection();

            ListItem item = ddl.Items.FindByValue(value);

            if (item != null)
            {
                item.Selected = true;
            }
        }

        private bool ValidateMandatoryFields(out string message)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                message = "Full name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                message = "Email is required.";
                return false;
            }

            if (!IsValidEmail(txtEmail.Text.Trim()))
            {
                message = "Please enter a valid email address.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(ddlGender.SelectedValue))
            {
                message = "Gender is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                message = "Phone number is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                message = "Address is required.";
                return false;
            }

            message = "";
            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address.Equals(email, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private void SplitName(string fullName, out string firstName, out string lastName)
        {
            fullName = fullName.Trim();
            int space = fullName.IndexOf(' ');

            if (space < 0)
            {
                firstName = fullName;
                lastName = "";
            }
            else
            {
                firstName = fullName.Substring(0, space).Trim();
                lastName = fullName.Substring(space + 1).Trim();
            }
        }

        private void ShowView()
        {
            if (pnlProfileView != null)
            {
                pnlProfileView.Visible = true;
            }

            if (pnlEditProfile != null)
            {
                pnlEditProfile.Visible = false;
            }
        }

        private void ShowEdit()
        {
            if (pnlProfileView != null)
            {
                pnlProfileView.Visible = false;
            }

            if (pnlEditProfile != null)
            {
                pnlEditProfile.Visible = true;
            }
        }

        private void ShowUploadMsg(string msg, bool success)
        {
            lblUploadMsg.Text = (success ? "✔ " : "✖ ") + msg;
            lblUploadMsg.CssClass = "alert-box " + (success ? "alert-success" : "alert-error");
            lblUploadMsg.Visible = true;
        }

        private void ShowAlert(string msg, bool success)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = "alert-box " + (success ? "alert-success" : "alert-error");
            pnlAlert.Controls.Clear();
            pnlAlert.Controls.Add(new LiteralControl(Server.HtmlEncode(msg)));
        }

        private void HideAlert()
        {
            if (pnlAlert != null)
            {
                pnlAlert.Visible = false;
            }

            if (lblUploadMsg != null)
            {
                lblUploadMsg.Visible = false;
            }
        }

        private string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "ST";

            string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length >= 2)
            {
                return (parts[0][0].ToString() + parts[parts.Length - 1][0].ToString()).ToUpper();
            }

            return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
        }

        private static string FormatSem(string sem)
        {
            int n;
            string[] ord = { "1st", "2nd", "3rd", "4th", "5th", "6th", "7th", "8th" };

            if (int.TryParse(sem, out n) && n >= 1 && n <= ord.Length)
            {
                return ord[n - 1];
            }

            return string.IsNullOrEmpty(sem) ? "Current" : sem;
        }

        private string BuildHeroSubText(string dept, string sem, string section)
        {
            string program = Safe(dept, "BIT");
            string semester = FormatSem(sem) + " Semester";
            string sec = string.IsNullOrWhiteSpace(section) || section == "N/A" ? "" : " " + section;

            return program + " " + semester + sec;
        }

        private string Safe(string value, string fallback)
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }
    }
}