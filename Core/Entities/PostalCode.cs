namespace Core.Entities;

public class PostalCode : BaseEntity
{
    public required string Code { get; set; }

    public City CityId { get; set; } = null!;
    /*  public List<Address> Addresses { get; set; } = []; */
}
