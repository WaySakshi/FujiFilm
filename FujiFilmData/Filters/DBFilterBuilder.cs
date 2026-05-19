using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.Linq.Expressions;
using System.Text;

namespace FujiFilmData.Filters
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> ApplyFilters<T>(
    this IQueryable<T> query,
    Dictionary<string, (string value, string @operator)> filters)
        {
            if (filters == null || !filters.Any())
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");

            foreach (var filter in filters)
            {
                string propertyName = filter.Key;
                string value = filter.Value.value;
                string op = filter.Value.@operator;

                if (string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(op))
                    continue;

                // Check if property exists
                var propertyInfo = typeof(T).GetProperty(propertyName);
                if (propertyInfo == null)
                    continue; // skip if property does not exist

                var property = Expression.Property(parameter, propertyInfo);

                object typedValue;
                try
                {
                    typedValue = Convert.ChangeType(value, Nullable.GetUnderlyingType(property.Type) ?? property.Type);
                }
                catch
                {
                    continue; // skip if cannot convert type
                }

                var constant = Expression.Constant(typedValue, property.Type);
                Expression body;

                switch (op.ToLower())
                {
                    case "=":
                        body = Expression.Equal(property, constant);
                        break;
                    case "!=":
                        body = Expression.NotEqual(property, constant);
                        break;
                    case ">":
                        body = Expression.GreaterThan(property, constant);
                        break;
                    case ">=":
                        body = Expression.GreaterThanOrEqual(property, constant);
                        break;
                    case "<":
                        body = Expression.LessThan(property, constant);
                        break;
                    case "<=":
                        body = Expression.LessThanOrEqual(property, constant);
                        break;
                    case "contains":
                        body = Expression.Call(property, typeof(string).GetMethod("Contains", new[] { typeof(string) }), constant);
                        break;
                    case "startswith":
                        body = Expression.Call(property, typeof(string).GetMethod("StartsWith", new[] { typeof(string) }), constant);
                        break;
                    case "endswith":
                        body = Expression.Call(property, typeof(string).GetMethod("EndsWith", new[] { typeof(string) }), constant);
                        break;
                    default:
                        continue; // skip unsupported operators
                }

                var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);
                query = query.Where(lambda);
            }

            return query;
        }

        public static IQueryable<T> ApplyPaging<T>(
            this IQueryable<T> query,
            int page = 1,
            int pageSize = 50)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 50;

            int skip = (page - 1) * pageSize;
            return query.Skip(skip).Take(pageSize);
        }

        public static (int page, int pageSize) ExtractPaging(this Dictionary<string, (string value, string op)> filters)
        {
            int page = 1;
            int pageSize = 50;

            if (filters.TryGetValue("page", out var p))
            {
                int.TryParse(p.value, out page);
                filters.Remove("page");
            }

            if (filters.TryGetValue("pageSize", out var ps))
            {
                int.TryParse(ps.value, out pageSize);
                filters.Remove("pageSize");
            }

            return (page, pageSize);
        }

    }
}
