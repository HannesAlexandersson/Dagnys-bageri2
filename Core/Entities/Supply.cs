namespace Core.Entities;

public class Supply : BaseEntity
{
    public int ArticleNumber { get; set; }
    public decimal PricePerKg { get; set; }
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
}
