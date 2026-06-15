using System.Data;
using DiplomAutoService.Models;
using Npgsql;

namespace DiplomAutoService.DAL
{
    public class AuthService
    {
        private DatabaseHelper db = new DatabaseHelper();

        public User Authenticate(string login, string password)
        {
            string query = @"
                SELECT u.Id, u.Login, u.FullName, u.RoleId, r.Name as RoleName
                FROM Users u
                JOIN Roles r ON u.RoleId = r.Id
                WHERE u.Login = @login AND u.PasswordHash = @password AND u.IsActive = true";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@login", login),
                new NpgsqlParameter("@password", password)
            };

            DataTable result = db.ExecuteQuery(query, parameters);

            if (result.Rows.Count == 0)
                return null;

            var row = result.Rows[0];
            return new User
            {
                Id = int.Parse(row["Id"].ToString()),
                Login = row["Login"].ToString(),
                FullName = row["FullName"].ToString(),
                RoleId = int.Parse(row["RoleId"].ToString()),
                RoleName = row["RoleName"].ToString()
            };
        }
    }
}