using FoodGo.CatalogService.Application.Features.Products.Queries.GetProducts;
using FoodGo.CatalogService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodGo.CatalogService.Application.Interfaces.Repositories
{
    public interface IProductRepository
    {

        Task<Product?> GetByIdAsync(Guid Id, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(Guid restaurantId, string name, Guid? excludeProductId = null, CancellationToken cancellationToken = default);

        void Add(Product product);

        Task<IReadOnlyList<ProductListItem>> GetPagedAsync(Guid restaurantId, Guid? categoryId, DateTime? cursorCreatedAt,
            Guid? cursorId,
            int take,
            CancellationToken cancellationToken = default);


    }
}
