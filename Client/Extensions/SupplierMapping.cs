using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class SupplierMapping
{
    public static SupplierListDto MapTo(this Supplier supplier)
    {
        return new SupplierListDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            ContactPerson = supplier.ContactPerson is null ? "Saknas" : supplier.ContactPerson.Name,
            Phone = supplier.Phone,
            Email = supplier.Email,
            Address = supplier.Address.AddressLine,
            PostalCode = supplier.Address.PostalCode.Code,
            City = supplier.Address.PostalCode.City.Name
        };
    }
}
