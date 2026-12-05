namespace Core.Entities;

public class Order : BaseEntity
{
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public decimal Orderprice { get; set; }
    public List<Purchase> Purchases { get; set; } = [];
}
