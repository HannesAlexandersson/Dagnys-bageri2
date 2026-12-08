using Client.Enums;

namespace Client.DTOs;

public class AddressCreateDto // a data transfer object used in the creation of new suppliers form
{
    public string AddressLine { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty; // we need a way to access the city from the ADdNewSuppleir vm, and thats where this DTO cmoes into play
    public AddressTypeEnum AddressType { get; set; }
}
