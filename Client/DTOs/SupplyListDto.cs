namespace Client.DTOs;

public class SupplyListDto
{
    public int Id { get; set; }
    public required string ArticleNumber { get; set; }
    public required string Name { get; set; }
    public decimal PricePerKg { get; set; }
    public required string Supplier { get; set; }
}
