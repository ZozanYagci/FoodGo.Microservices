using FoodGo.CatalogService.Application.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FoodGo.CatalogService.Application.Common.Pagination
{
    public static class ProductCursorCodec
    {
        public static string Encode(ProductCursor cursor)
        {
            var json = JsonSerializer.Serialize(cursor);
            var bytes = Encoding.UTF8.GetBytes(json);

            return Convert.ToBase64String(bytes);
        }

        public static bool TryDecode(string? cursor, out ProductCursor? result)
        {
            result = null;

            if (string.IsNullOrWhiteSpace(cursor))
                return false;

            try
            {
                var bytes = Convert.FromBase64String(cursor);
                var json = Encoding.UTF8.GetString(bytes);
                result = JsonSerializer.Deserialize<ProductCursor>(json);

                return result is not null
                    && result.Id != Guid.Empty
                    && result.CreatedAt != default;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (JsonException)
            {
                return false;
            }
        }
    }
}
    
