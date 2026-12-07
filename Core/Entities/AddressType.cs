namespace Core.Entities;

public class AddressType : BaseEntity
{
    public required string Type { get; set; }
    public List<Address> Addresses { get; set; } = [];
}
