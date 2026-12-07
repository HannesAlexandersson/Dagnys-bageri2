namespace Client.DTOs;

public class SupplierListDto // what we want to display in avalonia needs to be datatransferd withthese objects, TODO: dont forget to map the propertys
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public required string ContactPerson { get; set; }
    public required string Address { get; set; }
    public required string PostalCode { get; set; }
    public required string City { get; set; }
}
