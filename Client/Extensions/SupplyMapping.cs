using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class SupplyMapping
{
    public static SupplyListDto MapTo(this Supply s)
    {
        return new SupplyListDto
        {
            Id = s.Id,
            ArticleNumber = s.ArticleNumber,
            Name = s.Name,
            PricePerKg = s.PricePerKg,
            Supplier = s.Supplier is null ? "Saknas" : s.Supplier.Name
        };
    }
}
