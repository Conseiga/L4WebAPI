namespace L4WebAPI.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation (1 -> N)
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
