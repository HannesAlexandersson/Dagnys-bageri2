using Core.Entities;
namespace Core.Specifications;

public class SupplierSpecification : BaseSpecification<Supplier>
{
    // When loading Suppliers for the list, we need to include the related data used in the mapping:
    public SupplierSpecification(string? searchValue, string? sort)
           : base(s =>
               string.IsNullOrWhiteSpace(searchValue) ||
               s.Name.ToLower().Contains(searchValue.ToLower()))
    {
        AddOrderByAscending(c => c.Name);
        AddInclude(s => s.ContactPerson!);
        AddInclude(s => s.Address!);
        AddInclude(s => s.Address!.PostalCode!);
        AddInclude(s => s.Address!.PostalCode!.City!);
    }
}
