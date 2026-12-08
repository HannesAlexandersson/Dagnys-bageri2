namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }

    public int? ContactPersonId { get; set; }
    public ContactPerson? ContactPerson { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public int AddressId { get; set; }
    public Address Address { get; set; } = null!; // OBS my suppliers only have ONE address in this system since Dagny never ships or sends anything to the suppliers ever. So there is no need for Shipping/visiting addresses, only billing
    public List<Supply> Supplies { get; set; } = [];

}
