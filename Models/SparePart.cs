namespace DiplomAutoService.Models
{
    public class SparePart
    {
        public int Id { get; set; }
        public string PartNumber { get; set; }
        public string Name { get; set; }
        public int CurrentStock { get; set; }
        public int MinStock { get; set; }
        public decimal Price { get; set; }
        public bool IsLowStock => CurrentStock <= MinStock;
    }
}