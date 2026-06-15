using System.Data;
using Npgsql;

namespace DiplomAutoService.DAL
{
    public class ServiceRepository
    {
        private DatabaseHelper db = new DatabaseHelper();

        public DataTable GetAllServices()
        {
            string query = "SELECT Id, Name, StandardCost FROM Services ORDER BY Name";
            return db.ExecuteQuery(query);
        }

        public DataTable GetServiceById(int serviceId)
        {
            string query = "SELECT Id, Name, StandardCost FROM Services WHERE Id = @id";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@id", serviceId) };
            return db.ExecuteQuery(query, parameters);
        }

        public DataTable SearchServices(string searchText)
        {
            string query = "SELECT Id, Name, StandardCost FROM Services WHERE Name ILIKE @search ORDER BY Name";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@search", $"%{searchText}%") };
            return db.ExecuteQuery(query, parameters);
        }

        public void AddService(string name, decimal standardCost)
        {
            string query = "INSERT INTO Services (Name, StandardCost) VALUES (@name, @cost)";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@name", name),
                new NpgsqlParameter("@cost", standardCost)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void UpdateService(int serviceId, string name, decimal standardCost)
        {
            string query = "UPDATE Services SET Name = @name, StandardCost = @cost WHERE Id = @id";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@id", serviceId),
                new NpgsqlParameter("@name", name),
                new NpgsqlParameter("@cost", standardCost)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void DeleteService(int serviceId)
        {
            string query = "DELETE FROM Services WHERE Id = @id";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@id", serviceId) };
            db.ExecuteNonQuery(query, parameters);
        }
    }
}