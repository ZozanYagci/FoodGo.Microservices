using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodGo.CatalogService.Application.Features.Products.Queries.GetProducts
{
    public class ProductListResponse
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = default!;
        public Guid RestaurantId { get; init; }
        public Guid CategoryId { get; init; }
        public bool IsActive { get; init; }
        public decimal CurrentPrice { get; init; }
        public string Currency { get; init; } = default!;
        public string? PrimaryImage { get; init; }

    }
}
