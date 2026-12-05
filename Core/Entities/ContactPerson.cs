namespace Core.Entities;

public class ContactPerson : BaseEntity
{
    public required string Name { get; set; }
    public List<Supplier> Suppliers { get; set; } = [];
}
