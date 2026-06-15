using System;
using System.Data;
using Npgsql;

namespace DiplomAutoService.DAL
{
    public class AlertRepository
    {
        private DatabaseHelper db = new DatabaseHelper();

        public DataTable GetActiveAlerts()
        {
            string query = @"
                SELECT a.Id, a.PartId, a.AlertDate, a.IsResolved,
                       s.PartNumber, s.Name, s.CurrentStock, s.MinStock
                FROM StockAlerts a
                JOIN SpareParts s ON a.PartId = s.Id
                WHERE a.IsResolved = false
                ORDER BY a.AlertDate";
            return db.ExecuteQuery(query);
        }

        public DataTable GetAllAlerts()
        {
            string query = @"
                SELECT a.Id, a.PartId, a.AlertDate, a.IsResolved,
                       s.PartNumber, s.Name, s.CurrentStock, s.MinStock
                FROM StockAlerts a
                JOIN SpareParts s ON a.PartId = s.Id
                ORDER BY a.AlertDate DESC";
            return db.ExecuteQuery(query);
        }
        public void CreateAlert(int partId)
        {
            string checkQuery = @"
                SELECT Id FROM StockAlerts 
                WHERE PartId = @partId AND IsResolved = false";
            NpgsqlParameter[] checkParams = { new NpgsqlParameter("@partId", partId) };
            DataTable existing = db.ExecuteQuery(checkQuery, checkParams);

            if (existing.Rows.Count > 0)
                return; 

            string query = @"
                INSERT INTO StockAlerts (PartId, AlertDate, IsResolved)
                VALUES (@partId, CURRENT_DATE, false)";

            NpgsqlParameter[] parameters = { new NpgsqlParameter("@partId", partId) };
            db.ExecuteNonQuery(query, parameters);
        }

        public void ResolveAlert(int alertId)
        {
            string query = "UPDATE StockAlerts SET IsResolved = true WHERE Id = @alertId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@alertId", alertId) };
            db.ExecuteNonQuery(query, parameters);
        }

        public void CheckAndCreateAlerts()
        {
            string query = @"
                SELECT Id FROM SpareParts
                WHERE CurrentStock <= MinStock";
            DataTable lowStockParts = db.ExecuteQuery(query);

            foreach (DataRow row in lowStockParts.Rows)
            {
                int partId = Convert.ToInt32(row["Id"]);
                CreateAlert(partId);
            }
        }
    }
}