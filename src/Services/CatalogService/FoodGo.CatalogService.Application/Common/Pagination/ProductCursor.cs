using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodGo.CatalogService.Application.Common.Pagination
{
    public sealed class ProductCursor
    {
        public DateTime CreatedAt { get; init; }
        public Guid Id { get; init; }

    }
}
