namespace Client.DTOs;

public class SupplyCreateDto
{
    public string ArticleNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal PricePerKg { get; set; }
    public int? SupplierId { get; set; }
}
