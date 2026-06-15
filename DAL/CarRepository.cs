using System.Data;
using Npgsql;

namespace DiplomAutoService.DAL
{
    public class CarRepository
    {
        private DatabaseHelper db = new DatabaseHelper();

        public DataTable GetCarsByClient(int clientId)
        {
            string query = @"
                SELECT Id, Brand, Model, LicensePlate, Year,
                       Brand || ' ' || Model || ' (' || LicensePlate || ')' as CarInfo
                FROM Cars
                WHERE ClientId = @clientId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@clientId", clientId) };
            return db.ExecuteQuery(query, parameters);
        }

        public void AddCar(int clientId, string brand, string model, string licensePlate, int year)
        {
            string query = @"
                INSERT INTO Cars (ClientId, Brand, Model, LicensePlate, Year)
                VALUES (@clientId, @brand, @model, @licensePlate, @year)";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@clientId", clientId),
                new NpgsqlParameter("@brand", brand),
                new NpgsqlParameter("@model", model),
                new NpgsqlParameter("@licensePlate", licensePlate),
                new NpgsqlParameter("@year", year)
            };
            db.ExecuteNonQuery(query, parameters);
        }
    }
}