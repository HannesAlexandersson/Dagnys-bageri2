namespace Core.Entities;

public class AddressType : BaseEntity
{
    public required string Name { get; set; }
    public List<Address> Addresses { get; set; } = [];
}
