using QRCoder;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace Learning_System
{
    public partial class RegisterStudents : System.Web.UI.Page
    {
        private string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings =
                    ConfigurationManager
                        .ConnectionStrings["Attend"];

                if (settings == null ||
                    string.IsNullOrWhiteSpace(
                        settings.ConnectionString))
                {
                    throw new ConfigurationErrorsException(
                        "The Attend connection string is missing.");
                }

                return settings.ConnectionString;
            }
        }

        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            if (Session["Role"] == null ||
                !string.Equals(
                    Convert.ToString(Session["Role"]),
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect(
                    "~/Login.aspx",
                    false);

                Context.ApplicationInstance
                    .CompleteRequest();

                return;
            }

            if (!IsPostBack)
            {
                lblMessage.Text = string.Empty;
                lblMessage.CssClass = string.Empty;

                txtDateOfBirth.Text =
                    DateTime.Now
                        .AddYears(-18)
                        .ToString("yyyy-MM-dd");

                ShowStep(1);
            }
            else
            {
                int currentStep = 1;

                if (ViewState["CurrentStep"] != null)
                {
                    currentStep =
                        Convert.ToInt32(
                            ViewState["CurrentStep"]);
                }

                ShowStep(currentStep);
            }
        }

        private void ShowStep(int step)
        {
            bool firstStep =
                step == 1;

            bool secondStep =
                step == 2;

            pnlStep1.Visible =
                firstStep;

            pnlStep2.Visible =
                secondStep;

            btnNext.Visible =
                firstStep;

            btnPrevious.Visible =
                secondStep;

            btnRegister.Visible =
                secondStep;

            stepHeader1.Attributes["class"] =
                firstStep
                    ? "step-item active"
                    : "step-item completed";

            stepHeader2.Attributes["class"] =
                secondStep
                    ? "step-item active"
                    : "step-item";

            vsRegister.ValidationGroup =
                firstStep
                    ? "Step1"
                    : "Step2";

            ViewState["CurrentStep"] =
                step;
        }

        private void RestoreGeneratedCredentials()
        {
            try
            {
                string username =
                    GenerateDefaultUsername(
                        txtEmail.Text.Trim());

                string password =
                    GenerateDefaultPassword(
                        txtFirstName.Text.Trim());

                SetGeneratedCredentials(
                    username,
                    password);
            }
            catch
            {
                txtUsername.Text =
                    string.Empty;

                txtPassword.Text =
                    string.Empty;

                txtConfirmPassword.Text =
                    string.Empty;
            }
        }

        protected void btnNext_Click(
            object sender,
            EventArgs e)
        {
            string generatedUsername;
            string generatedPassword;

            try
            {
                generatedUsername =
                    GenerateDefaultUsername(
                        txtEmail.Text.Trim());

                generatedPassword =
                    GenerateDefaultPassword(
                        txtFirstName.Text.Trim());

                SetGeneratedCredentials(
                    generatedUsername,
                    generatedPassword);
            }
            catch (Exception exception)
            {
                ShowMessage(
                    exception.Message,
                    "error");

                ShowStep(1);
                return;
            }

            // Generated fields are created on the server before validation.
            Page.Validate("Step1");

            if (!Page.IsValid)
            {
                ShowMessage(
                    "Please fix the Step 1 validation errors.",
                    "error");

                ShowStep(1);

                SetGeneratedCredentials(
                    generatedUsername,
                    generatedPassword);

                return;
            }

            if (UsernameExists(
                generatedUsername))
            {
                ShowMessage(
                    "The generated username '" +
                    generatedUsername +
                    "' already exists. Use a different student email.",
                    "error");

                ShowStep(1);

                SetGeneratedCredentials(
                    generatedUsername,
                    generatedPassword);

                return;
            }

            ShowStep(2);
            LoadSubjects();
        }

        private void SetGeneratedCredentials(
            string username,
            string password)
        {
            txtUsername.Text =
                username;

            txtPassword.Text =
                password;

            txtConfirmPassword.Text =
                password;

            txtPassword.Attributes["value"] =
                password;

            txtConfirmPassword.Attributes["value"] =
                password;
        }

        protected void btnPrevious_Click(
            object sender,
            EventArgs e)
        {
            ShowStep(1);
            RestoreGeneratedCredentials();
        }

        protected void ddlDepartment_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ShowStep(2);
            LoadSubjects();
        }

        protected void ddlSemester_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ShowStep(2);
            LoadSubjects();
        }

        protected void btnRegister_Click(
            object sender,
            EventArgs e)
        {
            ShowStep(2);

            Page.Validate("Step2");

            if (!Page.IsValid)
            {
                ShowMessage(
                    "Please correct the academic information.",
                    "error");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                ddlDepartment.SelectedValue))
            {
                ShowMessage(
                    "Please select a department.",
                    "error");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                ddlSemester.SelectedValue))
            {
                ShowMessage(
                    "Please select a semester.",
                    "error");

                return;
            }

            if (!HasSelectedSubject())
            {
                ShowMessage(
                    "Please select at least one subject.",
                    "error");

                return;
            }

            string generatedUsername;
            string generatedPassword;

            try
            {
                generatedUsername =
                    GenerateDefaultUsername(
                        txtEmail.Text.Trim());

                generatedPassword =
                    GenerateDefaultPassword(
                        txtFirstName.Text.Trim());
            }
            catch (Exception exception)
            {
                ShowMessage(
                    exception.Message,
                    "error");

                ShowStep(1);
                return;
            }

            if (UsernameExists(
                generatedUsername))
            {
                ShowMessage(
                    "The generated username already exists. Use a different student email.",
                    "error");

                ShowStep(1);
                return;
            }

            string studentName =
                (
                    txtFirstName.Text.Trim() +
                    " " +
                    txtLastName.Text.Trim()
                ).Trim();

            int studentId;
            string qrCodeString;
            byte[] qrCodeImage;
            DateTime qrExpiry;

            try
            {
                RegisterStudentInDatabase(
                    generatedUsername,
                    generatedPassword,
                    out studentId,
                    out qrCodeString,
                    out qrCodeImage,
                    out qrExpiry);

                ViewState["StudentId"] =
                    studentId;

                ViewState["QRCodeString"] =
                    qrCodeString;

                ViewState["StudentName"] =
                    studentName;

                ViewState["StudentRoll"] =
                    txtRollNumber.Text.Trim();

                ViewState["StudentDepartment"] =
                    ddlDepartment.SelectedValue;

                DisplayQRCode(
                    qrCodeImage,
                    qrExpiry);

                string message =
                    "Student registered successfully and subjects enrolled successfully.";

                string messageType =
                    "success";

                string emailError;

                bool emailSent =
                    SendCredentialsEmail(
                        txtEmail.Text.Trim(),
                        studentName,
                        generatedUsername,
                        generatedPassword,
                        out emailError);

                if (emailSent)
                {
                    message +=
                        " Login credentials were emailed successfully to " +
                        txtEmail.Text.Trim() +
                        ".";
                }
                else
                {
                    message +=
                        " Registration succeeded, but the credentials email could not be sent. " +
                        emailError;

                    messageType =
                        "warning";
                }

                ShowMessage(
                    message,
                    messageType);

                btnRegister.Visible =
                    false;

                btnPrevious.Visible =
                    false;
            }
            catch (SqlException exception)
            {
                HandleSqlException(
                    exception);

                qrCard.Visible =
                    false;

                ShowStep(2);
            }
            catch (Exception exception)
            {
                ShowMessage(
                    "Registration failed: " +
                    exception.Message,
                    "error");

                qrCard.Visible =
                    false;

                ShowStep(2);
            }
        }

        private void RegisterStudentInDatabase(
            string generatedUsername,
            string generatedPassword,
            out int studentId,
            out string qrCodeString,
            out byte[] qrCodeImage,
            out DateTime qrExpiry)
        {
            studentId = 0;
            qrCodeString = string.Empty;
            qrCodeImage = null;
            qrExpiry = DateTime.MinValue;

            using (SqlConnection connection =
                new SqlConnection(
                    ConnectionString))
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        int userId =
                            InsertUser(
                                connection,
                                transaction,
                                generatedUsername,
                                generatedPassword);

                        string dailyToken =
                            GenerateSecureToken();

                        qrExpiry =
                            DateTime.Now.AddHours(24);

                        DateTime tokenExpiry =
                            DateTime.Now.AddHours(24);

                        qrCodeString =
                            GenerateQRCodeString(
                                txtRollNumber.Text.Trim(),
                                dailyToken,
                                qrExpiry);

                        qrCodeImage =
                            GenerateQRCodeImage(
                                qrCodeString,
                                250);

                        studentId =
                            InsertStudent(
                                connection,
                                transaction,
                                userId,
                                dailyToken,
                                qrCodeString,
                                qrCodeImage,
                                qrExpiry,
                                tokenExpiry);

                        EnrollStudentInSubjects(
                            studentId,
                            connection,
                            transaction);

                        transaction.Commit();
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                        }

                        throw;
                    }
                }
            }
        }

        private int InsertUser(
            SqlConnection connection,
            SqlTransaction transaction,
            string username,
            string password)
        {
            /*
             * Your current Users.UserId column is not an IDENTITY column.
             * Therefore, the application must generate and insert UserId.
             *
             * UPDLOCK + HOLDLOCK keeps concurrent registrations from
             * receiving the same MAX(UserId) + 1 value.
             */
            const string query = @"
                DECLARE @NewUserId INT;

                SELECT
                    @NewUserId = ISNULL(MAX(UserId), 0) + 1
                FROM dbo.Users
                    WITH (UPDLOCK, HOLDLOCK);

                INSERT INTO dbo.Users
                (
                    UserId,
                    Username,
                    Password,
                    Role,
                    Email,
                    IsActive,
                    CreatedDate
                )
                OUTPUT INSERTED.UserId
                VALUES
                (
                    @NewUserId,
                    @Username,
                    @Password,
                    N'Student',
                    @Email,
                    1,
                    GETDATE()
                );";

            using (SqlCommand command =
                new SqlCommand(
                    query,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@Username",
                    SqlDbType.VarChar,
                    30).Value =
                    username.Trim();

                command.Parameters.Add(
                    "@Password",
                    SqlDbType.VarChar,
                    20).Value =
                    password;

                command.Parameters.Add(
                    "@Email",
                    SqlDbType.VarChar,
                    50).Value =
                    txtEmail.Text.Trim();

                object insertedUserId =
                    command.ExecuteScalar();

                if (insertedUserId == null ||
                    insertedUserId == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "The user account was inserted, but UserId was not returned.");
                }

                return Convert.ToInt32(
                    insertedUserId);
            }
        }

        private int InsertStudent(
    SqlConnection connection,
    SqlTransaction transaction,
    int userId,
    string dailyToken,
    string qrCodeString,
    byte[] qrCodeImage,
    DateTime qrExpiry,
    DateTime tokenExpiry)
        {
            const string query = @"
        DECLARE @NewStudentId INT;

        SELECT
            @NewStudentId = ISNULL(MAX(StudentId), 0) + 1
        FROM dbo.Students
            WITH (UPDLOCK, HOLDLOCK);

        INSERT INTO dbo.Students
        (
            StudentId,
            UserId,
            FirstName,
            LastName,
            RollNumber,
            Email,
            Phone,
            DateOfBirth,
            Gender,
            Department,
            Semester,
            Section,
            Address,
            QRCodeString,
            QRCodeImage,
            DailyToken,
            QRExpiryTime,
            TokenExpiryTime,
            LastQRGenerated,
            IsActive,
            CreatedDate
        )
        OUTPUT INSERTED.StudentId
        VALUES
        (
            @NewStudentId,
            @UserId,
            @FirstName,
            @LastName,
            @RollNumber,
            @Email,
            @Phone,
            @DateOfBirth,
            @Gender,
            @Department,
            @Semester,
            @Section,
            @Address,
            @QRCodeString,
            @QRCodeImage,
            @DailyToken,
            @QRExpiryTime,
            @TokenExpiryTime,
            GETDATE(),
            1,
            GETDATE()
        );";

            using (SqlCommand command =
                new SqlCommand(
                    query,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@UserId",
                    SqlDbType.Int).Value =
                    userId;

                command.Parameters.Add(
                    "@FirstName",
                    SqlDbType.NVarChar,
                    50).Value =
                    txtFirstName.Text.Trim();

                command.Parameters.Add(
                    "@LastName",
                    SqlDbType.NVarChar,
                    50).Value =
                    txtLastName.Text.Trim();

                command.Parameters.Add(
                    "@RollNumber",
                    SqlDbType.NVarChar,
                    20).Value =
                    txtRollNumber.Text.Trim();

                command.Parameters.Add(
                    "@Email",
                    SqlDbType.NVarChar,
                    100).Value =
                    txtEmail.Text.Trim();

                command.Parameters.Add(
                    "@Phone",
                    SqlDbType.NVarChar,
                    15).Value =
                    txtPhone.Text.Trim();

                DateTime dateOfBirth;

                if (DateTime.TryParse(
                    txtDateOfBirth.Text,
                    out dateOfBirth))
                {
                    command.Parameters.Add(
                        "@DateOfBirth",
                        SqlDbType.Date).Value =
                        dateOfBirth.Date;
                }
                else
                {
                    command.Parameters.Add(
                        "@DateOfBirth",
                        SqlDbType.Date).Value =
                        DBNull.Value;
                }

                command.Parameters.Add(
                    "@Gender",
                    SqlDbType.NVarChar,
                    50).Value =
                    ToDatabaseValue(
                        ddlGender.SelectedValue);

                command.Parameters.Add(
                    "@Department",
                    SqlDbType.NVarChar,
                    100).Value =
                    ddlDepartment.SelectedValue;

                command.Parameters.Add(
                    "@Semester",
                    SqlDbType.NVarChar,
                    20).Value =
                    ddlSemester.SelectedValue;

                command.Parameters.Add(
                    "@Section",
                    SqlDbType.NVarChar,
                    10).Value =
                    ToDatabaseValue(
                        ddlSection.SelectedValue);

                command.Parameters.Add(
                    "@Address",
                    SqlDbType.NVarChar,
                    200).Value =
                    ToDatabaseValue(
                        txtAddress.Text);

                command.Parameters.Add(
                    "@QRCodeString",
                    SqlDbType.NVarChar,
                    500).Value =
                    qrCodeString;

                command.Parameters.Add(
                    "@QRCodeImage",
                    SqlDbType.VarBinary,
                    -1).Value =
                    qrCodeImage;

                command.Parameters.Add(
                    "@DailyToken",
                    SqlDbType.NVarChar,
                    100).Value =
                    dailyToken;

                command.Parameters.Add(
                    "@QRExpiryTime",
                    SqlDbType.DateTime).Value =
                    qrExpiry;

                command.Parameters.Add(
                    "@TokenExpiryTime",
                    SqlDbType.DateTime).Value =
                    tokenExpiry;

                object insertedStudentId =
                    command.ExecuteScalar();

                if (insertedStudentId == null ||
                    insertedStudentId == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "Student was inserted, but StudentId was not returned.");
                }

                return Convert.ToInt32(
                    insertedStudentId);
            }
        }

        private static string GenerateDefaultUsername(
            string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new InvalidOperationException(
                    "Student email is required to generate the username.");
            }

            int atPosition =
                email.IndexOf('@');

            if (atPosition <= 0)
            {
                throw new InvalidOperationException(
                    "Enter a valid student email address.");
            }

            string localPart =
                email.Substring(
                    0,
                    atPosition)
                .ToLowerInvariant();

            StringBuilder cleaned =
                new StringBuilder();

            foreach (char character in localPart)
            {
                if (char.IsLetterOrDigit(character))
                {
                    cleaned.Append(character);
                }
            }

            if (cleaned.Length == 0)
            {
                throw new InvalidOperationException(
                    "The email cannot be used to generate a username.");
            }

            string usernamePart =
                cleaned.ToString();

            if (usernamePart.Length > 24)
            {
                usernamePart =
                    usernamePart.Substring(
                        0,
                        24);
            }

            return usernamePart +
                   "-texas";
        }

        private static string GenerateDefaultPassword(
            string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new InvalidOperationException(
                    "Student first name is required to generate the password.");
            }

            StringBuilder cleaned =
                new StringBuilder();

            foreach (char character in
                firstName.Trim())
            {
                if (char.IsLetterOrDigit(character))
                {
                    cleaned.Append(character);
                }
            }

            if (cleaned.Length == 0)
            {
                throw new InvalidOperationException(
                    "The first name cannot be used to generate a password.");
            }

            string passwordName =
                cleaned.ToString()
                    .ToLowerInvariant();

            if (passwordName.Length > 14)
            {
                passwordName =
                    passwordName.Substring(
                        0,
                        14);
            }

            passwordName =
                char.ToUpperInvariant(
                    passwordName[0]) +
                passwordName.Substring(1);

            return passwordName +
                   "@2026#";
        }

        private bool HasSelectedSubject()
        {
            foreach (ListItem item in
                cblSubjects.Items)
            {
                if (item.Selected)
                {
                    return true;
                }
            }

            return false;
        }

        protected void ValidateRollNumber(
            object source,
            ServerValidateEventArgs args)
        {
            args.IsValid =
                !RollNumberExists(
                    args.Value.Trim());
        }

        protected void ValidateUsername(
            object source,
            ServerValidateEventArgs args)
        {
            args.IsValid =
                !UsernameExists(
                    args.Value.Trim());
        }

        protected void ValidateEmail(
            object source,
            ServerValidateEventArgs args)
        {
            args.IsValid =
                !EmailExists(
                    args.Value.Trim());
        }

        private void LoadSubjects()
        {
            cblSubjects.Items.Clear();

            lblSubjectsMessage.Text =
                string.Empty;

            if (string.IsNullOrWhiteSpace(
                    ddlDepartment.SelectedValue) ||
                string.IsNullOrWhiteSpace(
                    ddlSemester.SelectedValue))
            {
                lblSubjectsMessage.Text =
                    "Please select both department and semester.";

                return;
            }

            const string query = @"
                SELECT
                    SubjectID,
                    SubjectCode + N' - ' + SubjectName
                        AS SubjectText
                FROM dbo.Subjects
                WHERE Department = @Department
                  AND CAST(
                        Semester AS NVARCHAR(20)
                      ) = @Semester
                  AND ISNULL(IsActive, 1) = 1
                ORDER BY SubjectName;";

            using (SqlConnection connection =
                new SqlConnection(
                    ConnectionString))
            using (SqlCommand command =
                new SqlCommand(
                    query,
                    connection))
            {
                command.Parameters.Add(
                    "@Department",
                    SqlDbType.NVarChar,
                    100).Value =
                    ddlDepartment.SelectedValue;

                command.Parameters.Add(
                    "@Semester",
                    SqlDbType.NVarChar,
                    20).Value =
                    ddlSemester.SelectedValue;

                connection.Open();

                using (SqlDataReader reader =
                    command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ListItem item =
                            new ListItem(
                                Convert.ToString(
                                    reader["SubjectText"]),
                                Convert.ToString(
                                    reader["SubjectID"]));

                        item.Selected =
                            true;

                        cblSubjects.Items.Add(
                            item);
                    }
                }
            }

            if (cblSubjects.Items.Count == 0)
            {
                lblSubjectsMessage.Text =
                    "No active subjects were found.";
            }
            else
            {
                lblSubjectsMessage.Text =
                    cblSubjects.Items.Count +
                    " subject(s) found and selected.";
            }
        }

        private void EnrollStudentInSubjects(
            int studentId,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string academicYear =
                GetAcademicYear();

            /*
             * StudentSubjects.AssignmentID is not an IDENTITY column,
             * so the application must generate and insert it.
             *
             * The lock is held until the registration transaction commits,
             * preventing concurrent registrations from reusing the same ID.
             */
            int nextAssignmentId;

            const string nextIdQuery = @"
                SELECT
                    ISNULL(MAX(AssignmentID), 0) + 1
                FROM dbo.StudentSubjects
                    WITH (UPDLOCK, HOLDLOCK);";

            using (SqlCommand nextIdCommand =
                new SqlCommand(
                    nextIdQuery,
                    connection,
                    transaction))
            {
                object result =
                    nextIdCommand.ExecuteScalar();

                nextAssignmentId =
                    result == null ||
                    result == DBNull.Value
                        ? 1
                        : Convert.ToInt32(result);
            }

            const string insertQuery = @"
                INSERT INTO dbo.StudentSubjects
                (
                    AssignmentID,
                    StudentID,
                    SubjectID,
                    EnrollmentDate,
                    AcademicYear,
                    Status
                )
                VALUES
                (
                    @AssignmentID,
                    @StudentID,
                    @SubjectID,
                    GETDATE(),
                    @AcademicYear,
                    N'Enrolled'
                );";

            foreach (ListItem item in
                cblSubjects.Items)
            {
                if (!item.Selected)
                {
                    continue;
                }

                int subjectId;

                if (!int.TryParse(
                    item.Value,
                    out subjectId))
                {
                    throw new InvalidOperationException(
                        "An invalid SubjectID was found in the selected subjects.");
                }

                using (SqlCommand command =
                    new SqlCommand(
                        insertQuery,
                        connection,
                        transaction))
                {
                    command.Parameters.Add(
                        "@AssignmentID",
                        SqlDbType.Int).Value =
                        nextAssignmentId;

                    command.Parameters.Add(
                        "@StudentID",
                        SqlDbType.Int).Value =
                        studentId;

                    command.Parameters.Add(
                        "@SubjectID",
                        SqlDbType.Int).Value =
                        subjectId;

                    command.Parameters.Add(
                        "@AcademicYear",
                        SqlDbType.NVarChar,
                        20).Value =
                        academicYear;

                    command.ExecuteNonQuery();
                }

                nextAssignmentId++;
            }
        }

        private static string GetAcademicYear()
        {
            int year =
                DateTime.Now.Year;

            return year +
                   "-" +
                   (year + 1);
        }

        private bool RollNumberExists(
            string rollNumber)
        {
            const string query = @"
                SELECT COUNT(*)
                FROM dbo.Students
                WHERE RollNumber = @Value;";

            return RecordExists(
                query,
                SqlDbType.NVarChar,
                20,
                rollNumber);
        }

        private bool UsernameExists(
            string username)
        {
            const string query = @"
                SELECT COUNT(*)
                FROM dbo.Users
                WHERE Username = @Value;";

            return RecordExists(
                query,
                SqlDbType.VarChar,
                30,
                username);
        }

        private bool EmailExists(
            string email)
        {
            const string query = @"
                SELECT COUNT(*)
                FROM
                (
                    SELECT Email
                    FROM dbo.Students

                    UNION ALL

                    SELECT Email
                    FROM dbo.Users
                ) AS EmailList
                WHERE Email = @Value;";

            return RecordExists(
                query,
                SqlDbType.NVarChar,
                100,
                email);
        }

        private bool RecordExists(
            string query,
            SqlDbType dataType,
            int size,
            string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            using (SqlConnection connection =
                new SqlConnection(
                    ConnectionString))
            using (SqlCommand command =
                new SqlCommand(
                    query,
                    connection))
            {
                command.Parameters.Add(
                    "@Value",
                    dataType,
                    size).Value =
                    value.Trim();

                connection.Open();

                return Convert.ToInt32(
                    command.ExecuteScalar()) > 0;
            }
        }

        private static string GenerateSecureToken()
        {
            using (RandomNumberGenerator generator =
                RandomNumberGenerator.Create())
            {
                byte[] bytes =
                    new byte[32];

                generator.GetBytes(bytes);

                string token =
                    Convert.ToBase64String(bytes)
                        .Replace("+", string.Empty)
                        .Replace("/", string.Empty)
                        .Replace("=", string.Empty);

                return token.Length >= 32
                    ? token.Substring(0, 32)
                    : token;
            }
        }

        private static string GenerateQRCodeString(
            string rollNumber,
            string token,
            DateTime expiry)
        {
            return "STU|" +
                   rollNumber +
                   "|" +
                   token +
                   "|" +
                   expiry.ToString(
                       "yyyyMMddHHmmss") +
                   "|v1";
        }

        private static byte[] GenerateQRCodeImage(
            string qrCodeString,
            int size)
        {
            using (QRCodeGenerator generator =
                new QRCodeGenerator())
            using (QRCodeData data =
                generator.CreateQrCode(
                    qrCodeString,
                    QRCodeGenerator.ECCLevel.Q))
            using (QRCode qrCode =
                new QRCode(data))
            using (Bitmap bitmap =
                qrCode.GetGraphic(
                    20,
                    Color.Black,
                    Color.White,
                    true))
            using (MemoryStream stream =
                new MemoryStream())
            {
                if (size > 0 &&
                    (
                        bitmap.Width != size ||
                        bitmap.Height != size
                    ))
                {
                    using (Bitmap resized =
                        new Bitmap(
                            bitmap,
                            new Size(size, size)))
                    {
                        resized.Save(
                            stream,
                            ImageFormat.Png);
                    }
                }
                else
                {
                    bitmap.Save(
                        stream,
                        ImageFormat.Png);
                }

                return stream.ToArray();
            }
        }

        private void DisplayQRCode(
            byte[] qrCodeImage,
            DateTime expiryTime)
        {
            imgQRCode.ImageUrl =
                "data:image/png;base64," +
                Convert.ToBase64String(
                    qrCodeImage);

            lblStudentName.Text =
                Convert.ToString(
                    ViewState["StudentName"]);

            lblStudentRoll.Text =
                Convert.ToString(
                    ViewState["StudentRoll"]);

            lblStudentDepartment.Text =
                Convert.ToString(
                    ViewState["StudentDepartment"]);

            lblQRGenerated.Text =
                DateTime.Now.ToString(
                    "MMM dd, yyyy hh:mm tt");

            lblQRExpiry.Text =
                expiryTime.ToString(
                    "MMM dd, yyyy hh:mm tt");

            qrCard.Visible =
                true;
        }

        private bool SendCredentialsEmail(
    string email,
    string studentName,
    string username,
    string password,
    out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                string fromAddress =
                    ConfigurationManager.AppSettings["MailFromAddress"];

                string fromName =
                    ConfigurationManager.AppSettings["MailFromName"];

                string loginUrl =
                    ConfigurationManager.AppSettings["StudentLoginUrl"];

                if (string.IsNullOrWhiteSpace(fromAddress))
                {
                    errorMessage =
                        "MailFromAddress is missing from Web.config.";

                    return false;
                }

                if (string.IsNullOrWhiteSpace(fromName))
                {
                    fromName =
                        "Texas College";
                }

                if (string.IsNullOrWhiteSpace(loginUrl))
                {
                    loginUrl =
                        "https://texascollegenepal.com/Login.aspx";
                }

                string safeStudentName =
                    HttpUtility.HtmlEncode(studentName);

                string safeUsername =
                    HttpUtility.HtmlEncode(username);

                string safePassword =
                    HttpUtility.HtmlEncode(password);

                string safeLoginUrl =
                    HttpUtility.HtmlAttributeEncode(loginUrl);

                StringBuilder body =
                    new StringBuilder();

                body.Append(@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"" />
</head>

<body style=""margin:0;padding:24px;background:#f4f6fb;
             font-family:Segoe UI,Arial,sans-serif;color:#1e293b;"">

    <div style=""max-width:600px;margin:auto;background:#ffffff;
                border:1px solid #e2e8f0;border-radius:14px;
                overflow:hidden;"">

        <div style=""padding:20px 24px;background:#2B397D;color:#ffffff;"">

            <h2 style=""margin:0;font-size:21px;"">
                Texas College
            </h2>

            <p style=""margin:6px 0 0;color:#dbeafe;"">
                Attendance System Testing
            </p>

        </div>

        <div style=""padding:25px;"">

            <p>
                Hi <strong>" + safeStudentName + @"</strong>,
            </p>

            <p style=""line-height:1.7;"">
                This is a message from Texas College Imaginology. Our new attendance
                system is currently in the testing phase.
            </p>

            <p style=""line-height:1.7;"">
                You can access the attendance system using the URL and
                login credentials provided below.
            </p>

            <div style=""margin:20px 0;padding:17px;background:#f8fafc;
                        border:1px solid #e2e8f0;border-radius:10px;"">

                <p style=""margin:0 0 12px;"">
                    <strong>System URL:</strong><br />

                    <a href=""" + safeLoginUrl + @"""
                       style=""color:#2B397D;text-decoration:none;"">
                        " + HttpUtility.HtmlEncode(loginUrl) + @"
                    </a>
                </p>

                <p style=""margin:0 0 10px;"">
                    <strong>Username:</strong>
                    <span style=""color:#2B397D;font-weight:700;"">
                        " + safeUsername + @"
                    </span>
                </p>

                <p style=""margin:0;"">
                    <strong>Password:</strong>
                    <span style=""color:#2B397D;font-weight:700;"">
                        " + safePassword + @"
                    </span>
                </p>

            </div>

            <p style=""line-height:1.7;"">
                Please use these credentials to log in. Do not share your
                login credentials with anyone and keep them stored safely.
            </p>

            <p style=""margin-top:24px;"">
                Thank you,<br />
                <strong>Texas College Imaginology</strong>
            </p>

        </div>

        <div style=""padding:14px 24px;background:#f8fafc;
                    border-top:1px solid #e2e8f0;
                    color:#64748b;font-size:12px;"">

            This is an automated message from the Texas College Imaginology
            Attendance System.

        </div>

    </div>

</body>
</html>");

                using (MailMessage mail =
                    new MailMessage())
                {
                    mail.From =
                        new MailAddress(
                            fromAddress,
                            fromName);

                    mail.To.Add(
                        new MailAddress(
                            email,
                            studentName));

                    mail.Subject =
                        "Texas College Attendance System Login Credentials";

                    mail.SubjectEncoding =
                        Encoding.UTF8;

                    mail.BodyEncoding =
                        Encoding.UTF8;

                    mail.IsBodyHtml = true;

                    mail.Body =
                        body.ToString();

                    using (SmtpClient smtp =
                        new SmtpClient())
                    {
                        smtp.DeliveryMethod =
                            SmtpDeliveryMethod.Network;

                        smtp.Timeout = 30000;

                        smtp.Send(mail);
                    }
                }

                return true;
            }
            catch (SmtpException exception)
            {
                errorMessage =
                    "SMTP error: " +
                    exception.Message;

                return false;
            }
            catch (Exception exception)
            {
                errorMessage =
                    "Email error: " +
                    exception.Message;

                return false;
            }
        }
        private void HandleSqlException(
            SqlException exception)
        {
            if (exception.Number == 2601 ||
                exception.Number == 2627)
            {
                string message =
                    exception.Message;

                if (message.IndexOf(
                        "Username",
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    ShowMessage(
                        "The generated username already exists.",
                        "error");
                }
                else if (message.IndexOf(
                        "RollNumber",
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    ShowMessage(
                        "Roll number already exists.",
                        "error");
                }
                else if (message.IndexOf(
                        "Email",
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    ShowMessage(
                        "Email address already exists.",
                        "error");
                }
                else
                {
                    ShowMessage(
                        "A duplicate student record already exists.",
                        "error");
                }

                return;
            }

            ShowMessage(
                "Database error: " +
                exception.Message,
                "error");
        }

        private static object ToDatabaseValue(
            string value)
        {
            return string.IsNullOrWhiteSpace(
                value)
                ? (object)DBNull.Value
                : value.Trim();
        }

        private void ShowMessage(
            string message,
            string type)
        {
            lblMessage.Text =
                Server.HtmlEncode(
                    message ?? string.Empty);

            switch (
                Convert.ToString(type)
                    .ToLowerInvariant())
            {
                case "success":
                    lblMessage.CssClass =
                        "alert alert-success d-block mt-3";
                    break;

                case "error":
                    lblMessage.CssClass =
                        "alert alert-danger d-block mt-3";
                    break;

                case "warning":
                    lblMessage.CssClass =
                        "alert alert-warning d-block mt-3";
                    break;

                default:
                    lblMessage.CssClass =
                        "alert alert-info d-block mt-3";
                    break;
            }
        }
    }
}