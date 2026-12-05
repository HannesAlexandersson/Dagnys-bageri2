namespace Core.Entities;

public class Inventory : BaseEntity
{
    public int SupplyId { get; set; }
    public Supply Supply { get; set; } = null!;
    public int QuantityInStock { get; set; }
}
