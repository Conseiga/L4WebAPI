namespace L4WebAPI.DTOs
{
    public class SaleDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public List<SaleItemDto> Items { get; set; } = new();
        public int TotalAmount { get; set; }
    }

    public class SaleCreateDto
    {
        public DateTime Date { get; set; }
        public List<SaleItemCreateDto> Items { get; set; } = new();
    }
}
