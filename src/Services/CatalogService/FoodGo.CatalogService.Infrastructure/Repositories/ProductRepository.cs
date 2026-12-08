using FoodGo.CatalogService.Application.Features.Products.Queries.GetProducts;
using FoodGo.CatalogService.Application.Interfaces.Repositories;
using FoodGo.CatalogService.Domain.Entities;
using FoodGo.CatalogService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodGo.CatalogService.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly CatalogDbContext _context;

        public ProductRepository(CatalogDbContext context)
        {
            _context = context;
        }
        public void Add(Product product)
        {
            _context.Products.Add(product);
        }

        public async Task<bool> ExistsAsync(Guid restaurantId, string name, Guid? excludeProductId = null, CancellationToken cancellationToken = default)
        {
            return await _context.Products.AnyAsync(
                p => p.RestaurantId == restaurantId &&
                p.Name == name && !p.IsDeleted &&
                (!excludeProductId.HasValue || p.Id != excludeProductId.Value), cancellationToken);
        }

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Include(p => p.Prices)
                .Include(p => p.Images)
                .Include(p => p.Options)
                .FirstOrDefaultAsync(
                p => p.Id == id && !p.IsDeleted, cancellationToken);
        }

        public async Task<IReadOnlyList<ProductListItem>> GetPagedAsync(Guid restaurantId, Guid? categoryId, DateTime? cursorCreatedAt, Guid? cursorId, int take, CancellationToken cancellationToken = default)
        {
            var query = _context.Products
                .AsNoTracking()
                .Where(p => !p.IsDeleted && p.RestaurantId == restaurantId);

            if (categoryId.HasValue)
            {
                query = query.Where(p=>p.CategoryId == categoryId.Value);
            }


            if (cursorCreatedAt.HasValue && cursorId.HasValue)
            {
                query = query.Where(p => p.CreatedAt < cursorCreatedAt.Value ||
                (p.CreatedAt == cursorCreatedAt.Value && p.Id < cursorId.Value));
            }

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .Take(take)
                .Select(p => new ProductListItem
                {
                    Id = p.Id,
                    Name = p.Name,
                    RestaurantId = p.RestaurantId,
                    CategoryId = p.CategoryId,
                    IsActive = p.IsActive,

                    CurrentPrice = p.Prices
                    .OrderByDescending(price => price.From)
                    .Select(price => price.Price.Amount)
                    .FirstOrDefault(),


                    Currency = p.Prices
                    .OrderByDescending(price => price.From)
                    .Select(price => price.Price.Currency)
                    .FirstOrDefault() ?? "TRY",

                    PrimaryImage = p.Images
                    .Where(image => image.IsPrimary)
                    .Select(image => image.Url)
                    .FirstOrDefault()
                }).ToListAsync(cancellationToken);
        }
    }
}
