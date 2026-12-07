namespace Core.Entities;

public class Supply : BaseEntity
{
    public required string ArticleNumber { get; set; }
    public required string Name { get; set; }
    public decimal PricePerKg { get; set; }
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public Inventory Inventory { get; set; } = null!;
    public List<Purchase> Purchases { get; set; } = [];
}
