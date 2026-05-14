namespace L4WebAPI.DTOs
{
    public class SaleItemDto
    {
        public int SaleId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int SalePrice { get; set; }
        public int SubTotal { get; set; }
    }

    public class SaleItemCreateDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int SalePrice { get; set; }
    }
}
