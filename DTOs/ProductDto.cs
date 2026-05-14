namespace L4WebAPI.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UnitPrice { get; set; }
        public int SalePrice { get; set; }
        public double Threshold { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class ProductCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public int UnitPrice { get; set; }
        public int SalePrice { get; set; }
        public double Threshold { get; set; }
        public int CategoryId { get; set; }
    }

    public class ProductUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public int UnitPrice { get; set; }
        public int SalePrice { get; set; }
        public double Threshold { get; set; }
        public int CategoryId { get; set; }
    }
}
