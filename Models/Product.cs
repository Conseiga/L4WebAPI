namespace L4WebAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UnitPrice { get; set; } = 0;
        public int SalePrice { get; set; } = 0;
        public double Threshold { get; set; } = 0;
        // Clé étrangère
        public int CategoryId { get; set; }
        // Navigation vers Category
        public Category? Category { get; set; }
        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}
