namespace Core.Entities;

public class Inventory : BaseEntity
{
    public int SupplyId { get; set; }
    public int QuantityInStock { get; set; }
}
