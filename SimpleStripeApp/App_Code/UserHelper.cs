using System;
using System.Data;
using System.Data.SqlClient;

namespace SimpleStripeApp
{
    /// <summary>Plain data object representing a row in dbo.Users.</summary>
    public class AppUser
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// User registration and lookup, all through stored procedures.
    /// </summary>
    public static class UserHelper
    {
        /// <summary>
        /// Registers a new user with a hashed password.
        /// Returns the new UserId, or -1 if the email is already taken.
        /// </summary>
        public static int RegisterUser(string fullName, string email, string plainPassword)
        {
            string passwordHash = PasswordHelper.HashPassword(plainPassword);

            try
            {
                object result = DatabaseHelper.ExecuteScalar("dbo.Users_Create",
                    new SqlParameter("@FullName", SqlDbType.NVarChar, 150) { Value = fullName },
                    new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = email },
                    new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 500) { Value = passwordHash });

                return Convert.ToInt32(result);
            }
            catch (SqlException ex)
            {
                // 2627 = unique constraint violation, 2601 = duplicate key.
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    return -1;
                }
                throw;
            }
        }

        /// <summary>Returns the user with the given email, or null.</summary>
        public static AppUser GetByEmail(string email)
        {
            DataTable table = DatabaseHelper.ExecuteDataTable("dbo.Users_GetByEmail",
                new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = email });

            return table.Rows.Count == 0 ? null : MapUser(table.Rows[0]);
        }

        /// <summary>Returns the user with the given id, or null.</summary>
        public static AppUser GetById(int userId)
        {
            DataTable table = DatabaseHelper.ExecuteDataTable("dbo.Users_GetById",
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });

            return table.Rows.Count == 0 ? null : MapUser(table.Rows[0]);
        }

        /// <summary>
        /// Validates email + password. Returns the user on success, else null.
        /// Inactive users are rejected.
        /// </summary>
        public static AppUser ValidateCredentials(string email, string plainPassword)
        {
            AppUser user = GetByEmail(email);
            if (user == null || !user.IsActive) return null;
            return PasswordHelper.VerifyPassword(plainPassword, user.PasswordHash) ? user : null;
        }

        private static AppUser MapUser(DataRow row)
        {
            return new AppUser
            {
                UserId = Convert.ToInt32(row["UserId"]),
                FullName = Convert.ToString(row["FullName"]),
                Email = Convert.ToString(row["Email"]),
                PasswordHash = Convert.ToString(row["PasswordHash"]),
                CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                IsActive = Convert.ToBoolean(row["IsActive"])
            };
        }
    }
}
