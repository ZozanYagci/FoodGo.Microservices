using FluentAssertions;
using FoodGo.CatalogService.Application.Common.Errors;
using FoodGo.CatalogService.Application.Common.Pagination;
using FoodGo.CatalogService.Application.Features.Products.Queries.GetProducts;
using FoodGo.CatalogService.Application.Interfaces.Repositories;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodGo.CatalogService.Application.Tests.Features.Products.Queries
{
    public class GetProductsQueryHandlerTests
    {
        private readonly IProductRepository _productRepository;
        private readonly GetProductsQueryHandler _handler;

        private readonly Guid _restaurantId = Guid.NewGuid();
        private readonly Guid _categoryId = Guid.NewGuid();

        public GetProductsQueryHandlerTests()
        {
            _productRepository = Substitute.For<IProductRepository>();

            _handler = new GetProductsQueryHandler(_productRepository);
        }

        private GetProductsQuery CreateQuery(
         int pageSize = 20,
         Guid? categoryId = null,
         string? cursor = null)
        {
            return new GetProductsQuery
            {
                RestaurantId = _restaurantId,
                CategoryId = categoryId,
                PageSize = pageSize,
                Cursor = cursor
            };
        }


        private static ProductListItem CreateProductListItem(
            string name,
            DateTime createdAt,
            Guid? id = null,
            Guid? restaurantId = null,
            Guid? categoryId = null)
        {
            return new ProductListItem
            {
                Id = id ?? Guid.NewGuid(),
                CreatedAt = createdAt,
                Name = name,
                RestaurantId = restaurantId ?? Guid.NewGuid(),
                CategoryId = categoryId ?? Guid.NewGuid(),
                IsActive = true,
                CurrentPrice = 450,
                Currency = "TRY",
                PrimaryImage = "https://example.com/product.jpg"
            };

        }

        private void SetupPagedProducts(
           GetProductsQuery query,
           IReadOnlyList<ProductListItem> products,
           DateTime? cursorCreatedAt = null,
           Guid? cursorId = null)
        {
            _productRepository
                .GetPagedAsync(
                    query.RestaurantId,
                    query.CategoryId,
                    cursorCreatedAt,
                    cursorId,
                    query.PageSize + 1,
                    Arg.Any<CancellationToken>())
                .Returns(products);
        }

        [Fact]
        public async Task Handle_WhenNoProductsExist_ShouldReturnEmptyResult()
        {
            // Arrange
            var query = CreateQuery();

            SetupPagedProducts(
                query,
                Array.Empty<ProductListItem>());

            // Act
            var result = await _handler.Handle(
                query,
                CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();

            result.Value.Items.Should().BeEmpty();
            result.Value.HasNext.Should().BeFalse();
            result.Value.NextCursor.Should().BeNull();
        }

        [Fact]
        public async Task Handle_WhenProductsExist_ShouldReturnSuccessAndMapProductProperties()
        {
            
            var product = CreateProductListItem(
                name: "Adana Kebap",
                createdAt: DateTime.UtcNow);

            var query = CreateQuery();

            SetupPagedProducts(
                query,
                new List<ProductListItem> { product });

            
            var result = await _handler.Handle(
                query,
                CancellationToken.None);

            
            result.IsSuccess.Should().BeTrue();

            var response = result.Value.Items.Should()
                .ContainSingle()
                .Subject;

            response.Id.Should().Be(product.Id);
            response.Name.Should().Be(product.Name);
            response.RestaurantId.Should().Be(product.RestaurantId);
            response.CategoryId.Should().Be(product.CategoryId);
            response.IsActive.Should().Be(product.IsActive);
            response.CurrentPrice.Should().Be(product.CurrentPrice);
            response.Currency.Should().Be(product.Currency);
            response.PrimaryImage.Should().Be(product.PrimaryImage);
        }

        [Fact]
        public async Task Handle_WhenPageIsExactlyFull_ShouldNotHaveNextPage()
        {
            
            var query = CreateQuery(pageSize: 2);

            var products = new List<ProductListItem>
            {
                CreateProductListItem("Product 1", DateTime.UtcNow),
                CreateProductListItem("Product 2", DateTime.UtcNow.AddMinutes(-1))
            };

            SetupPagedProducts(query, products);

            
            var result = await _handler.Handle(
                query,
                CancellationToken.None);

            
            result.IsSuccess.Should().BeTrue();

            result.Value.Items.Should().HaveCount(2);
            result.Value.HasNext.Should().BeFalse();
            result.Value.NextCursor.Should().BeNull();
        }

        [Fact]
        public async Task Handle_WhenNextPageExists_ShouldExcludeExtraProductAndCreateCursorFromLastReturnedProduct()
        {
            
            var firstProduct = CreateProductListItem(
                "Product 1",
                DateTime.UtcNow);

            var lastReturnedProduct = CreateProductListItem(
                "Product 2",
                DateTime.UtcNow.AddMinutes(-1));

            var extraProduct = CreateProductListItem(
                "Product 3",
                DateTime.UtcNow.AddMinutes(-2));

            var query = CreateQuery(pageSize: 2);

            SetupPagedProducts(
                query,
                new List<ProductListItem>
                {
                    firstProduct,
                    lastReturnedProduct,
                    extraProduct
                });

            
            var result = await _handler.Handle(
                query,
                CancellationToken.None);

            
            result.IsSuccess.Should().BeTrue();

            result.Value.Items.Should().HaveCount(2);
            result.Value.Items.Should().NotContain(
                item => item.Id == extraProduct.Id);

            result.Value.HasNext.Should().BeTrue();
            result.Value.NextCursor.Should().NotBeNullOrWhiteSpace();

            ProductCursorCodec.TryDecode(
                result.Value.NextCursor,
                out var cursor).Should().BeTrue();

            cursor.Should().NotBeNull();
            cursor!.Id.Should().Be(lastReturnedProduct.Id);
            cursor.CreatedAt.Should().Be(lastReturnedProduct.CreatedAt);

            cursor.Id.Should().NotBe(extraProduct.Id);
        }

        [Fact]
        public async Task Handle_ShouldRequestPageSizePlusOneProducts()
        {
            
            var query = CreateQuery(
                pageSize: 20,
                categoryId: _categoryId);

        
            await _handler.Handle(
                query,
                CancellationToken.None);

            
            await _productRepository.Received(1).GetPagedAsync(
                query.RestaurantId,
                query.CategoryId,
                null,
                null,
                21,
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCategoryIdIsNotProvided_ShouldPassNullCategoryIdToRepository()
        {
            
            var query = CreateQuery();

            
            await _handler.Handle(
                query,
                CancellationToken.None);

            
            await _productRepository.Received(1).GetPagedAsync(
                query.RestaurantId,
                null,
                null,
                null,
                query.PageSize + 1,
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCursorIsProvided_ShouldPassDecodedCursorToRepository()
        {
            
            var cursorCreatedAt = DateTime.UtcNow.AddDays(-1);
            var cursorId = Guid.NewGuid();

            var encodedCursor = ProductCursorCodec.Encode(
                new ProductCursor
                {
                    CreatedAt = cursorCreatedAt,
                    Id = cursorId
                });

            var query = CreateQuery(cursor: encodedCursor);

            
            await _handler.Handle(
                query,
                CancellationToken.None);

            
            await _productRepository.Received(1).GetPagedAsync(
                query.RestaurantId,
                query.CategoryId,
                cursorCreatedAt,
                cursorId,
                query.PageSize + 1,
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCursorIsInvalid_ShouldReturnFailureAndNotCallRepository()
        {
            
            var query = CreateQuery(cursor: "invalid-cursor");

            
            var result = await _handler.Handle(
                query,
                CancellationToken.None);

            
            result.IsFailure.Should().BeTrue();

            result.Errors.Should()
                .Contain(ProductErrors.InvalidCursor);

            await _productRepository.DidNotReceive().GetPagedAsync(
                Arg.Any<Guid>(),
                Arg.Any<Guid?>(),
                Arg.Any<DateTime?>(),
                Arg.Any<Guid?>(),
                Arg.Any<int>(),
                Arg.Any<CancellationToken>());
        }
    }
}
   