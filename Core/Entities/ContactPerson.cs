namespace Core.Entities;

public class ContactPerson : BaseEntity
{
    public required string Name { get; set; }
    public Supplier? Supplier { get; set; }
}
