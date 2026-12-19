
using Core.Entities;

namespace Core.Specifications;

public class SupplySpecification : BaseSpecification<Supply>
{
    public SupplySpecification(string? searchValue, string? sort, int? id = null)
         : base(s =>
    (!id.HasValue || s.Id == id.Value) &&
    (
              string.IsNullOrWhiteSpace(searchValue) ||
              s.ArticleNumber.ToLower().Contains(searchValue.ToLower()) ||
              s.Name.ToLower().Contains(searchValue.ToLower()) ||
              (s.Supplier != null &&
               s.Supplier.Name.ToLower().Contains(searchValue.ToLower())) ||
              s.PricePerKg.ToString().Contains(searchValue)))
    {
        switch (sort)
        {
            case "priceAsc":
                AddOrderByAscending(s => s.PricePerKg);
                break;

            case "priceDesc":
                AddOrderByDescending(s => s.PricePerKg);
                break;

            default:
                AddOrderByAscending(s => s.Name);
                break;
        }

        AddInclude(s => s.Supplier!);
    }
}
