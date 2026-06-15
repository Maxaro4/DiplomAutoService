using System;
using System.Data;
using Npgsql;

namespace DiplomAutoService.DAL
{
    public class SparePartRepository
    {
        private DatabaseHelper db = new DatabaseHelper();

        public DataTable GetAllSpareParts()
        {
            string query = @"
                SELECT Id, PartNumber, Name, CurrentStock, ReservedStock,
                       (CurrentStock - ReservedStock) as AvailableStock, 
                       MinStock, Price,
                       CASE WHEN (CurrentStock - ReservedStock) <= MinStock THEN 'Дефицит' ELSE 'Норма' END as Status
                FROM SpareParts
                ORDER BY Name";
            return db.ExecuteQuery(query);
        }

        public DataTable GetLowStockParts()
        {
            string query = @"
                SELECT Id, PartNumber, Name, CurrentStock, ReservedStock,
                       (CurrentStock - ReservedStock) as AvailableStock, MinStock, Price
                FROM SpareParts
                WHERE (CurrentStock - ReservedStock) <= MinStock
                ORDER BY (CurrentStock::float / NULLIF(MinStock, 0)) ASC";
            return db.ExecuteQuery(query);
        }

        public DataTable GetReservedParts()
        {
            string query = @"
                SELECT Id, PartNumber, Name, ReservedStock, CurrentStock, 
                       (CurrentStock - ReservedStock) as AvailableStock, Price
                FROM SpareParts
                WHERE ReservedStock > 0
                ORDER BY ReservedStock DESC";
            return db.ExecuteQuery(query);
        }

        public DataTable GetSparePartById(int partId)
        {
            string query = @"
                SELECT Id, PartNumber, Name, CurrentStock, ReservedStock, 
                       (CurrentStock - ReservedStock) as AvailableStock, MinStock, Price
                FROM SpareParts
                WHERE Id = @partId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@partId", partId) };
            return db.ExecuteQuery(query, parameters);
        }

        public DataTable SearchSpareParts(string searchText)
        {
            string query = @"
                SELECT Id, PartNumber, Name, CurrentStock, ReservedStock,
                       (CurrentStock - ReservedStock) as AvailableStock, MinStock, Price
                FROM SpareParts
                WHERE PartNumber ILIKE @search OR Name ILIKE @search
                ORDER BY Name";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@search", $"%{searchText}%") };
            return db.ExecuteQuery(query, parameters);
        }

        public void AddSparePart(string partNumber, string name, int minStock, decimal price)
        {
            string query = @"
                INSERT INTO SpareParts (PartNumber, Name, MinStock, CurrentStock, ReservedStock, Price)
                VALUES (@partNumber, @name, @minStock, 0, 0, @price)";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@partNumber", partNumber),
                new NpgsqlParameter("@name", name),
                new NpgsqlParameter("@minStock", minStock),
                new NpgsqlParameter("@price", price)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void UpdateSparePart(int partId, string partNumber, string name, int minStock, decimal price)
        {
            string query = @"
                UPDATE SpareParts 
                SET PartNumber = @partNumber, Name = @name, MinStock = @minStock, Price = @price
                WHERE Id = @partId";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@partId", partId),
                new NpgsqlParameter("@partNumber", partNumber),
                new NpgsqlParameter("@name", name),
                new NpgsqlParameter("@minStock", minStock),
                new NpgsqlParameter("@price", price)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void DeleteSparePart(int partId)
        {
            // Сначала удаляем связанные уведомления
            string deleteAlerts = "DELETE FROM StockAlerts WHERE PartId = @partId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@partId", partId) };
            db.ExecuteNonQuery(deleteAlerts, parameters);

            // Затем удаляем саму запчасть
            string deletePart = "DELETE FROM SpareParts WHERE Id = @partId";
            db.ExecuteNonQuery(deletePart, parameters);
        }

        public int GetAvailableStock(int partId)
        {
            string query = "SELECT (CurrentStock - ReservedStock) as Avail FROM SpareParts WHERE Id = @partId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@partId", partId) };
            DataTable dt = db.ExecuteQuery(query, parameters);
            if (dt.Rows.Count == 0) return 0;
            return Convert.ToInt32(dt.Rows[0]["Avail"]);
        }

        public int GetCurrentStock(int partId)
        {
            string query = "SELECT CurrentStock FROM SpareParts WHERE Id = @partId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@partId", partId) };
            DataTable dt = db.ExecuteQuery(query, parameters);
            if (dt.Rows.Count == 0) return 0;
            return Convert.ToInt32(dt.Rows[0]["CurrentStock"]);
        }

        public int GetReservedStock(int partId)
        {
            string query = "SELECT ReservedStock FROM SpareParts WHERE Id = @partId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@partId", partId) };
            DataTable dt = db.ExecuteQuery(query, parameters);
            if (dt.Rows.Count == 0) return 0;
            return Convert.ToInt32(dt.Rows[0]["ReservedStock"]);
        }

        public bool HasEnoughStock(int partId, int requestedQuantity)
        {
            return GetAvailableStock(partId) >= requestedQuantity;
        }

        public void AddStock(int partId, int quantity)
        {
            if (quantity <= 0) return;

            string query = "UPDATE SpareParts SET CurrentStock = CurrentStock + @quantity WHERE Id = @partId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@quantity", quantity),
                new NpgsqlParameter("@partId", partId)
            };
            db.ExecuteNonQuery(query, parameters);

            ResolveAlertIfStockNormal(partId);
        }

        public bool RemoveStock(int partId, int quantity)
        {
            if (quantity <= 0) return false;

            int available = GetAvailableStock(partId);
            if (available < quantity) return false;

            string query = "UPDATE SpareParts SET CurrentStock = CurrentStock - @quantity WHERE Id = @partId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@quantity", quantity),
                new NpgsqlParameter("@partId", partId)
            };
            db.ExecuteNonQuery(query, parameters);

            CheckAndCreateAlert(partId);
            return true;
        }

        public bool ReservePart(int partId, int quantity)
        {
            if (quantity <= 0) return false;

            int available = GetAvailableStock(partId);
            if (available < quantity) return false;

            string query = "UPDATE SpareParts SET ReservedStock = ReservedStock + @quantity WHERE Id = @partId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@quantity", quantity),
                new NpgsqlParameter("@partId", partId)
            };
            db.ExecuteNonQuery(query, parameters);

            CheckAndCreateAlert(partId);
            return true;
        }

        public void UnreservePart(int partId, int quantity)
        {
            if (quantity <= 0) return;

            string query = "UPDATE SpareParts SET ReservedStock = ReservedStock - @quantity WHERE Id = @partId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@quantity", quantity),
                new NpgsqlParameter("@partId", partId)
            };
            db.ExecuteNonQuery(query, parameters);

            CheckAndCreateAlert(partId);
        }

        public bool CommitReservation(int partId, int quantity)
        {
            if (quantity <= 0) return false;

            int reserved = GetReservedStock(partId);
            if (reserved < quantity) return false;

            string query = @"
                UPDATE SpareParts 
                SET CurrentStock = CurrentStock - @quantity, 
                    ReservedStock = ReservedStock - @quantity 
                WHERE Id = @partId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@quantity", quantity),
                new NpgsqlParameter("@partId", partId)
            };
            db.ExecuteNonQuery(query, parameters);

            CheckAndCreateAlert(partId);
            return true;
        }

        private void CheckAndCreateAlert(int partId)
        {
            string query = @"
                SELECT (CurrentStock - ReservedStock) as AvailableStock, MinStock 
                FROM SpareParts WHERE Id = @partId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@partId", partId) };
            DataTable result = db.ExecuteQuery(query, parameters);

            if (result.Rows.Count == 0) return;

            int availableStock = Convert.ToInt32(result.Rows[0]["AvailableStock"]);
            int minStock = Convert.ToInt32(result.Rows[0]["MinStock"]);

            if (availableStock <= minStock)
            {
                CreateAlert(partId);
            }
        }

        private void CreateAlert(int partId)
        {
            string checkQuery = @"
                SELECT Id FROM StockAlerts 
                WHERE PartId = @partId AND IsResolved = false";
            NpgsqlParameter[] checkParams = { new NpgsqlParameter("@partId", partId) };
            DataTable existing = db.ExecuteQuery(checkQuery, checkParams);

            if (existing.Rows.Count > 0) return;

            string insertQuery = @"
                INSERT INTO StockAlerts (PartId, AlertDate, IsResolved)
                VALUES (@partId, CURRENT_DATE, false)";
            NpgsqlParameter[] insertParams = { new NpgsqlParameter("@partId", partId) };
            db.ExecuteNonQuery(insertQuery, insertParams);
        }

        private void ResolveAlertIfStockNormal(int partId)
        {
            string query = @"
                UPDATE StockAlerts 
                SET IsResolved = true 
                WHERE PartId = @partId 
                  AND IsResolved = false 
                  AND EXISTS (SELECT 1 FROM SpareParts WHERE Id = @partId AND (CurrentStock - ReservedStock) > MinStock)";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@partId", partId) };
            db.ExecuteNonQuery(query, parameters);
        }

        public void CheckAllAndCreateAlerts()
        {
            string query = @"
                SELECT Id FROM SpareParts
                WHERE (CurrentStock - ReservedStock) <= MinStock";
            DataTable lowStockParts = db.ExecuteQuery(query);

            foreach (DataRow row in lowStockParts.Rows)
            {
                int partId = Convert.ToInt32(row["Id"]);
                CreateAlert(partId);
            }
        }

        public DataTable GetActiveAlerts()
        {
            string query = @"
                SELECT a.Id, a.PartId, a.AlertDate, a.IsResolved,
                       s.PartNumber, s.Name, 
                       (s.CurrentStock - s.ReservedStock) as AvailableStock, 
                       s.MinStock, s.CurrentStock, s.ReservedStock,
                       (s.MinStock - (s.CurrentStock - s.ReservedStock)) as Deficit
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
                       s.PartNumber, s.Name, 
                       (s.CurrentStock - s.ReservedStock) as AvailableStock, s.MinStock
                FROM StockAlerts a
                JOIN SpareParts s ON a.PartId = s.Id
                ORDER BY a.AlertDate DESC";
            return db.ExecuteQuery(query);
        }

        public void ResolveAlert(int alertId)
        {
            string query = "UPDATE StockAlerts SET IsResolved = true WHERE Id = @alertId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@alertId", alertId) };
            db.ExecuteNonQuery(query, parameters);
        }
    }

}