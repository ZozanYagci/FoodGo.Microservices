using FoodGo.CatalogService.Application.Common.DTOs;
using FoodGo.CatalogService.Application.Common.Errors;
using FoodGo.CatalogService.Application.Common.Pagination;
using FoodGo.CatalogService.Application.Common.Results;
using FoodGo.CatalogService.Application.Interfaces.Repositories;
using MediatR;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodGo.CatalogService.Application.Features.Products.Queries.GetProducts
{
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, Result<CursorPagedResult<ProductListResponse>>>
    {
        private const int DefaultPageSize = 20;
        private const int MaxPageSize = 100;

        private readonly IProductRepository _productRepository;

        public GetProductsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Result<CursorPagedResult<ProductListResponse>>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
        {
            ProductCursor? cursor = null;

            if (!string.IsNullOrWhiteSpace(query.Cursor))
            {
                if (!ProductCursorCodec.TryDecode(query.Cursor, out cursor))
                {
                    return Result<CursorPagedResult<ProductListResponse>>
                        .Failure(ProductErrors.InvalidCursor);
                }
            }

            var pageSize = query.PageSize;

            var items = await _productRepository.GetPagedAsync(
                query.RestaurantId, query.CategoryId, cursor?.CreatedAt, cursor?.Id,
                pageSize + 1, cancellationToken);

            var hasNext = items.Count > pageSize;

            var pageItems = items.Take(pageSize).ToList();

            string? nextCursor = null;

            if (hasNext && pageItems.Count > 0)
            {
                var lastItem = pageItems[^1];

                nextCursor = ProductCursorCodec.Encode(
                    new ProductCursor
                    {
                        CreatedAt = lastItem.CreatedAt,
                        Id = lastItem.Id
                    });
            }

            var responseItems = pageItems
                .Select(item => new ProductListResponse
                {
                    Id = item.Id,
                    Name = item.Name,
                    RestaurantId = item.RestaurantId,
                    CategoryId = item.CategoryId,
                    IsActive = item.IsActive,
                    CurrentPrice = item.CurrentPrice,
                    Currency = item.Currency,
                    PrimaryImage = item.PrimaryImage,
                }).ToList();

            var result = CursorPagedResult<ProductListResponse>.Create(
                responseItems, nextCursor);

            return Result<CursorPagedResult<ProductListResponse>>.Success(result);
        }



    }
}
