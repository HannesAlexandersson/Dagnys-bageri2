namespace Core.Entities;

public class Supply : BaseEntity
{
    public int ArticleNumber { get; set; }
    public required string Name { get; set; }
    public double PricePerKg { get; set; }
    public double SupplierId { get; set; }
}
