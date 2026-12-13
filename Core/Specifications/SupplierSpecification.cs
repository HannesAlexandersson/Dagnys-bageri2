using Core.Entities;

namespace Core.Specifications;

public class SupplierSpecification : BaseSpecification<Supplier>
{
    public SupplierSpecification(string? searchValue = null, string? sort = null, int? id = null)
        : base(s =>
            (!id.HasValue || s.Id == id.Value) &&
            (string.IsNullOrWhiteSpace(searchValue) ||
             s.Id.ToString().Contains(searchValue) ||
             s.Name.ToLower().Contains(searchValue.ToLower()) ||
             (s.ContactPerson != null &&
              s.ContactPerson.Name.ToLower().Contains(searchValue.ToLower())) ||
             s.Email.ToLower().Contains(searchValue.ToLower()) ||
             s.Phone.ToLower().Contains(searchValue.ToLower()) ||
             s.Address.AddressLine.ToLower().Contains(searchValue.ToLower()) ||
             s.Address.PostalCode.Code.ToLower().Contains(searchValue.ToLower()) ||
             s.Address.PostalCode.City.Name.ToLower().Contains(searchValue.ToLower())))
    {
        AddOrderByAscending(s => s.Name);

        AddInclude(s => s.ContactPerson!);
        AddInclude(s => s.Address!);
        AddInclude(s => s.Address!.PostalCode!);
        AddInclude(s => s.Address!.PostalCode!.City!);
    }
}