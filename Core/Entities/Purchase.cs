namespace Core.Entities;

public class Purchase : BaseEntity
{
    public int SupplyId { get; set; }
    public Supply Supply { get; set; } = null!;

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal PurchasePrice { get; set; }
}
