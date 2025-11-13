using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
namespace Core.Common
{
    public static class QueryableExtensions
    {

        public static IQueryable<T> ApplySearch<T>(this IQueryable<T> query, string search = null, params string[] searchColumns)
        {
            if (string.IsNullOrWhiteSpace(search) || searchColumns.Length == 0)
                return query;
            var lowerSearch = search.Trim().ToLower();
            var filter = string.Join(" || ", searchColumns.Select(c => $"{c}.ToLower().Contains(@0)"));
            return query.Where(filter, lowerSearch);
        }

        public static IQueryable<T> ApplySort<T>(this IQueryable<T> query, string sortBy, string orderBy)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
                return query;
            var direction = orderBy?.ToLower() == "desc" ? "descending" : "ascending";
            return query.OrderBy($"{sortBy} {direction}");
        }

        public static async Task<ApiResponse<IEnumerable<T>>> ToPagedResponse<T>(this IQueryable<T> query, int pageNumber, int pageSize)
        {
            var totalRecords = await query.CountAsync();
            var data = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return ApiResponse<IEnumerable<T>>.SuccessResponse(
                data, "Data retrieved successfully",
                pageNumber, pageSize, totalRecords

                );
        }
    }
}
