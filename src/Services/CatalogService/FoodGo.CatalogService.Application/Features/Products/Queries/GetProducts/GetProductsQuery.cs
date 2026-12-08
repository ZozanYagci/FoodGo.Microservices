using FoodGo.CatalogService.Application.Common.DTOs;
using FoodGo.CatalogService.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodGo.CatalogService.Application.Features.Products.Queries.GetProducts
{
    public class GetProductsQuery : IRequest<Result<CursorPagedResult<ProductListResponse>>>
    {
        public Guid RestaurantId { get; init; }
        public Guid? CategoryId { get; set; }
        public int PageSize { get; init; } = 20;
        public string? Cursor { get; init; }

    }
}
