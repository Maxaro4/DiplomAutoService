using System;

namespace DiplomAutoService.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string ClientName { get; set; }
        public string CarInfo { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? PlannedDate { get; set; }
        public string StatusName { get; set; }
        public string MasterName { get; set; }
        public decimal TotalCost { get; set; }
    }
}