using System;
using System.Data;
using System.Data.SqlClient;

namespace Learning_System
{
    public static class DepartmentDataService
    {
        // departmentId here is actually ProgramId (e.g. 1 for BIT).

        public static int GetStaffCount(string connStr, int departmentId) =>
            ScalarInt(connStr, @"
                SELECT COUNT(*)
                FROM Teachers T
                JOIN TeacherProfileExt TPE ON T.TeacherId = TPE.TeacherID
                WHERE TPE.ProgramId = @DeptId", departmentId);

        public static int GetStudentCount(string connStr, int departmentId) =>
            ScalarInt(connStr, @"
                SELECT COUNT(*)
                FROM Students S
                JOIN Programs P ON S.Department = P.ProgramCode
                WHERE P.ProgramID = @DeptId", departmentId);

        private static int ScalarInt(string connStr, string sql, int departmentId)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@DeptId", departmentId);
                con.Open();
                object result = cmd.ExecuteScalar();
                return result == null ? 0 : Convert.ToInt32(result);
            }
        }

        public static DataTable GetStaffList(string connStr, int departmentId) => Fill(connStr, @"
            SELECT T.UserId AS ProfileId, U.Username AS UserName, U.IsActive
            FROM Teachers T
            JOIN TeacherProfileExt TPE ON T.TeacherId = TPE.TeacherID
            JOIN Users U ON U.UserId = T.UserId
            WHERE TPE.ProgramId = @DeptId
            ORDER BY U.Username", departmentId);

        public static DataTable GetStudentList(string connStr, int departmentId) => Fill(connStr, @"
            SELECT S.UserId AS ProfileId,
                   S.FirstName + ' ' + S.LastName AS FullName,
                   U.Username AS UserName,
                   U.IsActive
            FROM Students S
            JOIN Programs P ON S.Department = P.ProgramCode
            JOIN Users U ON U.UserId = S.UserId
            WHERE P.ProgramID = @DeptId
            ORDER BY S.FirstName", departmentId);

        private static DataTable Fill(string connStr, string sql, int departmentId)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@DeptId", departmentId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void SetActive(string connStr, int profileId, bool active)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET IsActive = @Active WHERE UserId = @ProfileId", con))
            {
                cmd.Parameters.AddWithValue("@Active", active);
                cmd.Parameters.AddWithValue("@ProfileId", profileId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // roleTable is always a hardcoded literal from the code-behind ("Teachers" / "Students").
        public static void Delete(string connStr, string roleTable, int profileId)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                SqlTransaction tx = con.BeginTransaction();
                try
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM " + roleTable + " WHERE UserId = @ProfileId", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@ProfileId", profileId);
                        cmd.ExecuteNonQuery();
                    }
                    using (SqlCommand cmd2 = new SqlCommand(
                        "DELETE FROM Users WHERE UserId = @ProfileId", con, tx))
                    {
                        cmd2.Parameters.AddWithValue("@ProfileId", profileId);
                        cmd2.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}