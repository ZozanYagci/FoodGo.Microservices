using FluentValidation;
using FoodGo.CatalogService.Application.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodGo.CatalogService.Application.Features.Products.Queries.GetProducts
{
    public class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>
    {
        public GetProductsQueryValidator()
        {
            RuleFor(x => x.RestaurantId)
                .NotEmpty()
                .WithMessage("Restaurant is required.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.Cursor)
                .Must(BeValidCursor)
                .When(x => !string.IsNullOrWhiteSpace(x.Cursor))
                .WithMessage("The provided cursor is invalid.");
        }

        private static bool BeValidCursor(string? cursor)
        {
            return ProductCursorCodec.TryDecode(cursor, out _);
        }
    }
}

