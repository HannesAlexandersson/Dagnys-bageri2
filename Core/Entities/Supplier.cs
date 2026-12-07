namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }

    public int? ContactPersonId { get; set; }
    public ContactPerson? ContactPerson { get; set; }

    public required string Phone { get; set; }
    public required string Email { get; set; }
    public int AddressId { get; set; }
    public Address Address { get; set; } = null!;
    public List<Supply> Supplies { get; set; } = [];

}
