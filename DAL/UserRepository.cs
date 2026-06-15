using System.Data;
using Npgsql;

namespace DiplomAutoService.DAL
{
    public class UserRepository
    {
        private DatabaseHelper db = new DatabaseHelper();

        public DataTable GetAllMasters()
        {
            string query = @"
                SELECT u.Id, u.Login, u.FullName, u.RoleId, r.Name as RoleName
                FROM Users u
                JOIN Roles r ON u.RoleId = r.Id
                WHERE r.Name IN ('Мастер', 'Администратор') AND u.IsActive = true
                ORDER BY u.FullName";
            return db.ExecuteQuery(query);
        }

        public DataTable GetAllStorekeepers()
        {
            string query = @"
                SELECT u.Id, u.Login, u.FullName, u.RoleId, r.Name as RoleName
                FROM Users u
                JOIN Roles r ON u.RoleId = r.Id
                WHERE r.Name = 'Кладовщик' AND u.IsActive = true
                ORDER BY u.FullName";
            return db.ExecuteQuery(query);
        }

        public DataTable GetAllUsers()
        {
            string query = @"
                SELECT u.Id, u.Login, u.FullName, u.IsActive, u.RoleId, r.Name as RoleName
                FROM Users u
                JOIN Roles r ON u.RoleId = r.Id
                ORDER BY u.FullName";
            return db.ExecuteQuery(query);
        }

        public DataTable GetUserById(int userId)
        {
            string query = @"
                SELECT u.Id, u.Login, u.FullName, u.IsActive, u.RoleId, r.Name as RoleName
                FROM Users u
                JOIN Roles r ON u.RoleId = r.Id
                WHERE u.Id = @id";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@id", userId) };
            return db.ExecuteQuery(query, parameters);
        }

        public DataTable GetUserByLogin(string login)
        {
            string query = @"
                SELECT u.Id, u.Login, u.FullName, u.IsActive, u.RoleId, r.Name as RoleName
                FROM Users u
                JOIN Roles r ON u.RoleId = r.Id
                WHERE u.Login = @login";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@login", login) };
            return db.ExecuteQuery(query, parameters);
        }

        public DataTable GetAllRoles()
        {
            string query = "SELECT Id, Name FROM Roles ORDER BY Id";
            return db.ExecuteQuery(query);
        }

        public void AddUser(string login, string passwordHash, string fullName, int roleId)
        {
            string query = @"
                INSERT INTO Users (Login, PasswordHash, FullName, RoleId, IsActive)
                VALUES (@login, @passwordHash, @fullName, @roleId, true)";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@login", login),
                new NpgsqlParameter("@passwordHash", passwordHash),
                new NpgsqlParameter("@fullName", fullName),
                new NpgsqlParameter("@roleId", roleId)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void UpdateUser(int userId, string login, string fullName, int roleId, bool isActive)
        {
            string query = @"
                UPDATE Users 
                SET Login = @login, FullName = @fullName, RoleId = @roleId, IsActive = @isActive
                WHERE Id = @userId";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@userId", userId),
                new NpgsqlParameter("@login", login),
                new NpgsqlParameter("@fullName", fullName),
                new NpgsqlParameter("@roleId", roleId),
                new NpgsqlParameter("@isActive", isActive)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void ResetPassword(int userId, string newPasswordHash)
        {
            string query = "UPDATE Users SET PasswordHash = @passwordHash WHERE Id = @userId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@userId", userId),
                new NpgsqlParameter("@passwordHash", newPasswordHash)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void DeleteUser(int userId)
        {
            string query = "DELETE FROM Users WHERE Id = @userId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@userId", userId) };
            db.ExecuteNonQuery(query, parameters);
        }

        public void SetUserActive(int userId, bool isActive)
        {
            string query = "UPDATE Users SET IsActive = @isActive WHERE Id = @userId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@userId", userId),
                new NpgsqlParameter("@isActive", isActive)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public bool LoginExists(string login)
        {
            string query = "SELECT COUNT(*) FROM Users WHERE Login = @login";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@login", login) };
            object result = db.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }
    }
}