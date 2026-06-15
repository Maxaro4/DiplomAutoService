using System;
using System.Data;
using Npgsql;

namespace DiplomAutoService.DAL
{
    public class OrderRepository
    {
        private DatabaseHelper db = new DatabaseHelper();

        public DataTable GetAllOrders()
        {
            string query = @"
                SELECT o.Id, o.OrderNumber, 
                       c.LastName || ' ' || c.FirstName as ClientName,
                       cars.Brand || ' ' || cars.Model || ' (' || cars.LicensePlate || ')' as CarInfo,
                       o.CreatedDate, o.PlannedDate, os.Name as StatusName,
                       u.FullName as MasterName, o.TotalCost
                FROM Orders o
                JOIN Clients c ON o.ClientId = c.Id
                JOIN Cars ON o.CarId = Cars.Id
                JOIN OrderStatuses os ON o.StatusId = os.Id
                LEFT JOIN Users u ON o.MasterId = u.Id
                ORDER BY o.CreatedDate DESC";
            return db.ExecuteQuery(query);
        }

        public DataTable GetOrdersByMaster(int masterId)
        {
            string query = @"
                SELECT o.Id, o.OrderNumber, 
                       c.LastName || ' ' || c.FirstName as ClientName,
                       cars.Brand || ' ' || cars.Model as CarInfo,
                       o.PlannedDate, os.Name as StatusName, o.TotalCost
                FROM Orders o
                JOIN Clients c ON o.ClientId = c.Id
                JOIN Cars ON o.CarId = Cars.Id
                JOIN OrderStatuses os ON o.StatusId = os.Id
                WHERE o.MasterId = @masterId
                ORDER BY o.PlannedDate";

            NpgsqlParameter[] parameters = { new NpgsqlParameter("@masterId", masterId) };
            return db.ExecuteQuery(query, parameters);
        }

        public DataTable GetOrderById(int orderId)
        {
            string query = @"
                SELECT o.Id, o.OrderNumber, o.ClientId, o.CarId, o.MasterId,
                       o.CreatedDate, o.PlannedDate, o.StatusId, o.TotalCost,
                       c.LastName || ' ' || c.FirstName as ClientName,
                       cars.Brand || ' ' || cars.Model || ' (' || cars.LicensePlate || ')' as CarInfo,
                       u.FullName as MasterName, os.Name as StatusName
                FROM Orders o
                JOIN Clients c ON o.ClientId = c.Id
                JOIN Cars ON o.CarId = Cars.Id
                JOIN OrderStatuses os ON o.StatusId = os.Id
                LEFT JOIN Users u ON o.MasterId = u.Id
                WHERE o.Id = @orderId";

            NpgsqlParameter[] parameters = { new NpgsqlParameter("@orderId", orderId) };
            return db.ExecuteQuery(query, parameters);
        }

        public void UpdateOrderStatus(int orderId, int statusId)
        {
            string query = "UPDATE Orders SET StatusId = @statusId WHERE Id = @orderId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@statusId", statusId),
                new NpgsqlParameter("@orderId", orderId)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void AssignMaster(int orderId, int masterId)
        {
            string query = "UPDATE Orders SET MasterId = @masterId WHERE Id = @orderId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@masterId", masterId),
                new NpgsqlParameter("@orderId", orderId)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void UpdatePlannedDate(int orderId, DateTime plannedDate)
        {
            string query = "UPDATE Orders SET PlannedDate = @plannedDate WHERE Id = @orderId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@plannedDate", plannedDate),
                new NpgsqlParameter("@orderId", orderId)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void UpdateOrderTotalCost(int orderId, decimal totalCost)
        {
            string query = "UPDATE Orders SET TotalCost = @totalCost WHERE Id = @orderId";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@totalCost", totalCost),
                new NpgsqlParameter("@orderId", orderId)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void DeleteOrder(int orderId)
        {
            string query = "DELETE FROM Orders WHERE Id = @orderId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@orderId", orderId) };
            db.ExecuteNonQuery(query, parameters);
        }

        public int AddOrder(string orderNumber, int clientId, int carId, int masterId, DateTime plannedDate)
        {
            string query = @"
                INSERT INTO Orders (OrderNumber, ClientId, CarId, MasterId, PlannedDate, CreatedDate, StatusId, TotalCost)
                VALUES (@orderNumber, @clientId, @carId, @masterId, @plannedDate, CURRENT_DATE, 1, 0)
                RETURNING Id";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@orderNumber", orderNumber),
                new NpgsqlParameter("@clientId", clientId),
                new NpgsqlParameter("@carId", carId),
                new NpgsqlParameter("@masterId", masterId),
                new NpgsqlParameter("@plannedDate", plannedDate)
            };

            object result = db.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        public void AddOrderService(int orderId, int serviceId, int quantity, decimal unitPrice)
        {
            string query = @"
                INSERT INTO OrderServices (OrderId, ServiceId, Quantity, UnitPrice)
                VALUES (@orderId, @serviceId, @quantity, @unitPrice)";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@orderId", orderId),
                new NpgsqlParameter("@serviceId", serviceId),
                new NpgsqlParameter("@quantity", quantity),
                new NpgsqlParameter("@unitPrice", unitPrice)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public DataTable GetOrderServices(int orderId)
        {
            string query = @"
                SELECT os.Id, os.ServiceId, s.Name, os.Quantity, os.UnitPrice,
                       (os.Quantity * os.UnitPrice) as LineTotal
                FROM OrderServices os
                JOIN Services s ON os.ServiceId = s.Id
                WHERE os.OrderId = @orderId";

            NpgsqlParameter[] parameters = { new NpgsqlParameter("@orderId", orderId) };
            return db.ExecuteQuery(query, parameters);
        }

        public void DeleteOrderService(int orderServiceId)
        {
            string query = "DELETE FROM OrderServices WHERE Id = @id";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@id", orderServiceId) };
            db.ExecuteNonQuery(query, parameters);
        }

        public void DeleteAllOrderServices(int orderId)
        {
            string query = "DELETE FROM OrderServices WHERE OrderId = @orderId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@orderId", orderId) };
            db.ExecuteNonQuery(query, parameters);
        }

        public void AddOrderSparePart(int orderId, int partId, int quantity, decimal unitPrice)
        {
            string query = @"
                INSERT INTO OrderSpareParts (OrderId, PartId, Quantity, UnitPrice)
                VALUES (@orderId, @partId, @quantity, @unitPrice)";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@orderId", orderId),
                new NpgsqlParameter("@partId", partId),
                new NpgsqlParameter("@quantity", quantity),
                new NpgsqlParameter("@unitPrice", unitPrice)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public DataTable GetOrderSpareParts(int orderId)
        {
            string query = @"
                SELECT osp.Id, osp.PartId, sp.PartNumber, sp.Name, 
                       osp.Quantity, osp.UnitPrice,
                       (osp.Quantity * osp.UnitPrice) as LineTotal
                FROM OrderSpareParts osp
                JOIN SpareParts sp ON osp.PartId = sp.Id
                WHERE osp.OrderId = @orderId";

            NpgsqlParameter[] parameters = { new NpgsqlParameter("@orderId", orderId) };
            return db.ExecuteQuery(query, parameters);
        }

        public void DeleteOrderSparePart(int orderSparePartId)
        {
            string query = "DELETE FROM OrderSpareParts WHERE Id = @id";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@id", orderSparePartId) };
            db.ExecuteNonQuery(query, parameters);
        }

        public void DeleteAllOrderSpareParts(int orderId)
        {
            string query = "DELETE FROM OrderSpareParts WHERE OrderId = @orderId";
            NpgsqlParameter[] parameters = { new NpgsqlParameter("@orderId", orderId) };
            db.ExecuteNonQuery(query, parameters);
        }

        public DataTable GetOrdersStatistics(DateTime startDate, DateTime endDate)
        {
            string query = @"
                SELECT 
                    COUNT(*) as TotalOrders,
                    SUM(TotalCost) as TotalRevenue,
                    AVG(TotalCost) as AverageOrderValue
                FROM Orders
                WHERE CreatedDate BETWEEN @startDate AND @endDate";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@startDate", startDate),
                new NpgsqlParameter("@endDate", endDate)
            };
            return db.ExecuteQuery(query, parameters);
        }

        public DataTable GetOrdersByDateRange(DateTime startDate, DateTime endDate)
        {
            string query = @"
                SELECT o.Id, o.OrderNumber, 
                       c.LastName || ' ' || c.FirstName as ClientName,
                       cars.Brand || ' ' || cars.Model as CarInfo,
                       o.CreatedDate, o.PlannedDate, os.Name as StatusName,
                       u.FullName as MasterName, o.TotalCost
                FROM Orders o
                JOIN Clients c ON o.ClientId = c.Id
                JOIN Cars ON o.CarId = Cars.Id
                JOIN OrderStatuses os ON o.StatusId = os.Id
                LEFT JOIN Users u ON o.MasterId = u.Id
                WHERE o.CreatedDate BETWEEN @startDate AND @endDate
                ORDER BY o.CreatedDate DESC";

            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@startDate", startDate),
                new NpgsqlParameter("@endDate", endDate)
            };
            return db.ExecuteQuery(query, parameters);
        }

        
        public DataTable GetMastersLoadReport()
        {
            string query = @"
        SELECT 
            u.FullName as Мастер,
            COUNT(o.Id) as КоличествоЗаказов,
            COALESCE(SUM(o.TotalCost), 0) as ОбщаяВыручка
        FROM Users u
        LEFT JOIN Orders o ON u.Id = o.MasterId
        WHERE u.RoleId = 2
        GROUP BY u.Id, u.FullName
        ORDER BY ОбщаяВыручка DESC";

            return db.ExecuteQuery(query);
        }
    }

}