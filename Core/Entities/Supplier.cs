namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public List<int> AddressId { get; set; } = [];// redo the structure from adressId to this because a supplier can have more then one address, with AddressId they can have only one
    public int ContactPersonId { get; set; }
    public int Phone { get; set; }
    public string? Email { get; set; }
    /* public List<Supply> Supplies { get; set; } = []; */

}
