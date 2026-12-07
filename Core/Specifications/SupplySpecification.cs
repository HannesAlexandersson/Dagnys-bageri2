using Core.Entities;

namespace Core.Specifications;

public class SupplySpecification : BaseSpecification<Supply>
{
    public SupplySpecification(string? SearchValue, string? sort) : base(c =>
    string.IsNullOrWhiteSpace(SearchValue) || c.Name.ToLower().Contains(SearchValue.ToLower())
    )
    {
        switch (sort)
        {
            case "priceAsc":
                AddOrderByAscending(c => c.PricePerKg);
                break;
            case "priceDesc":
                AddOrderByDescending(c => c.PricePerKg);
                break;
            default:
                AddOrderByAscending(c => c.Name);
                break;
        }

        AddInclude(c => c.Supplier!);
    }
}
