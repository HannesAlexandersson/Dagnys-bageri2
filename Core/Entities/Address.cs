namespace Core.Entities;

public class Address : BaseEntity
{
    public required string AddressLine { get; set; }

    public int AddressTypeId { get; set; }
    public AddressType AddressType { get; set; } = null!;

    public int PostalCodeId { get; set; }
    public PostalCode PostalCode { get; set; } = null!;

    public Supplier Supplier { get; set; } = null!;
}
