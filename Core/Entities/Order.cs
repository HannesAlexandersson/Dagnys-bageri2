namespace Core.Entities;

public class Order : BaseEntity
{
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public int Orderprice { get; set; }
}
