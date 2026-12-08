using Microsoft.AspNetCore.Http.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodGo.CatalogService.Application.Common.DTOs
{
    public class CursorPagedResult<T>
    {
        public IReadOnlyCollection<T> Items { get; }
        public string? NextCursor { get; }

        public bool HasNext => NextCursor is not null;

        private CursorPagedResult(IReadOnlyCollection<T> items, string? nextCursor)
        {
            Items= items;
            NextCursor= nextCursor;
        }

        public static CursorPagedResult<T> Create(IReadOnlyCollection<T> items, string? nextCursor)
            => new(items, nextCursor);
    }
}
