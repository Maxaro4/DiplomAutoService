using System;

namespace DiplomAutoService.Models
{
    public class Alert
    {
        public int Id { get; set; }
        public int PartId { get; set; }
        public string PartNumber { get; set; }
        public string PartName { get; set; }
        public DateTime AlertDate { get; set; }
        public bool IsResolved { get; set; }
        public int CurrentStock { get; set; }
        public int MinStock { get; set; }
        public string AlertInfo => $"{PartNumber} - {PartName}: остаток {CurrentStock} шт. (мин. {MinStock})";
    }
}