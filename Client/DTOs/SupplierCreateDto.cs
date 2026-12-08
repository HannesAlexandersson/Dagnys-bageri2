namespace Client.DTOs;

public class SupplierCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public AddressCreateDto Address { get; set; } = new();
}
