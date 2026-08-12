using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;

namespace Learning_System
{
    public partial class login : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string username = Username.Text.Trim();
            string password = Password.Text;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // 1. Check Users table for username/password and get Role
                int userId;
                string role;
                bool isActive;

                string userQuery = @"SELECT UserId, Role, IsActive
                                      FROM Users
                                      WHERE Username = @Username AND Password = @Password";

                using (SqlCommand cmd = new SqlCommand(userQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            Label1.Text = "Incorrect username or password";
                            return;
                        }

                        reader.Read();
                        userId = Convert.ToInt32(reader["UserId"]);
                        role = reader["Role"].ToString();
                        isActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"]);
                    }
                }

                if (!isActive)
                {
                    Label1.Text = "Your account is not active.";
                    return;
                }

                Session["ProfileId"] = userId;
                Session["Username"] = username;
                Session["Role"] = role;

                // 2. If Admin, check Admins table for AccessLevel and ProgramId
                if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    string accessLevel = null;
                    int? programId = null;

                    string adminQuery = @"SELECT AccessLevel, ProgramId
                                           FROM Admins
                                           WHERE UserId = @UserId";

                    using (SqlCommand cmd = new SqlCommand(adminQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                accessLevel = reader["AccessLevel"] == DBNull.Value ? null : reader["AccessLevel"].ToString();
                                programId = reader["ProgramId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ProgramId"]);
                            }
                        }
                    }

                    Session["AccessLevel"] = accessLevel;
                    Session["DepartmentId"] = programId;

                    if (accessLevel == "MainAdmin")
                    {
                        Response.Redirect("~/MainAdmin/Dash.aspx");
                        return;
                    }
                    else if (accessLevel == "SuperAdmin")
                    {
                        Response.Redirect("~/SuperAdmin/Dash.aspx");
                        return;
                    }
                    else if (accessLevel == "DepartmentAdmin")
                    {
                        if (!programId.HasValue)
                        {
                            Label1.Text = "Your admin account has no department assigned. Contact MainAdmin.";
                            return;
                        }

                        string programCode = GetProgramCode(conn, programId.Value);
                        Session["DepartmentCode"] = programCode;

                        if (programCode == "BIT")
                        {
                            Response.Redirect("~/BIT_Admin/dash.aspx");
                        }
                        else
                        {
                            Label1.Text = "No dashboard is set up yet for the "
                                + (programCode ?? "assigned") + " department.";
                        }
                    }
                    else
                    {
                        Label1.Text = "Your account role is invalid. Please contact support.";
                    }
                }
                // 3. If Student, check Students table for StudentId, Department, and Semester
                else if (string.Equals(role, "Student", StringComparison.OrdinalIgnoreCase))
                {
                    int studentId = 0;
                    string departmentCode = null;
                    string semester = null;

                    string studentQuery = @"SELECT StudentId, Department, Semester
                                             FROM Students
                                             WHERE UserId = @UserId";

                    using (SqlCommand cmd = new SqlCommand(studentQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                studentId = reader["StudentId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StudentId"]);
                                departmentCode = reader["Department"] == DBNull.Value ? null : reader["Department"].ToString();
                                semester = reader["Semester"] == DBNull.Value ? null : reader["Semester"].ToString();
                            }
                        }
                    }

                    // Assign StudentId and student attributes to Session
                    Session["StudentId"] = studentId;
                    Session["DepartmentCode"] = departmentCode;
                    Session["Semester"] = semester;

                    Response.Redirect("~/default.aspx");
                }
                else
                {
                    Label1.Text = "Your account role is not recognized. Please contact support.";
                }
            }
        }

        private string GetProgramCode(SqlConnection conn, int programId)
        {
            string programQuery = @"SELECT ProgramCode FROM Programs WHERE ProgramID = @ProgramId";

            using (SqlCommand cmd = new SqlCommand(programQuery, conn))
            {
                cmd.Parameters.AddWithValue("@ProgramId", programId);
                object result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value ? null : result.ToString();
            }
        }

        protected void BackHomeButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");
        }
    }
}