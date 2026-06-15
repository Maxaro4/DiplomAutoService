using System.Data;
using Npgsql;

namespace DiplomAutoService.DAL
{
    public class ClientRepository
    {
        private DatabaseHelper db = new DatabaseHelper();

        public DataTable GetAllClients()
        {
            string query = @"
        SELECT Id, LastName, FirstName, Phone, Email,
               LastName || ' ' || FirstName as FullName
        FROM Clients
        ORDER BY LastName";
            return db.ExecuteQuery(query);
        }

        public void AddClient(string lastName, string firstName, string phone, string email)
        {
            string query = @"
                INSERT INTO Clients (LastName, FirstName, Phone, Email)
                VALUES (@lastName, @firstName, @phone, @email)";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@lastName", lastName),
                new NpgsqlParameter("@firstName", firstName),
                new NpgsqlParameter("@phone", phone ?? ""),
                new NpgsqlParameter("@email", email ?? "")
            };
            db.ExecuteNonQuery(query, parameters);
        }
        public int GetLastClientId()
        {
            string query = "SELECT MAX(Id) FROM Clients";
            object result = db.ExecuteScalar(query);
            return Convert.ToInt32(result);
        }
    }
}