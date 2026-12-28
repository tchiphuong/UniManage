using System;
using System.Linq;
using System.Linq.Expressions;

namespace UniManage.Shared.Infrastructure.Utilities
{
    /// <summary>
    /// Common extension methods for IQueryable queries.
    /// </summary>
    public static class QueryableExtensions
    {
        /// <summary>
        /// Filters an IQueryable by a boolean condition.
        /// </summary>
        /// <typeparam name="T">Entity type.</typeparam>
        /// <param name="query">Source queryable.</param>
        /// <param name="condition">Condition flag.</param>
        /// <param name="predicate">Filter predicate to apply when condition is true.</param>
        /// <returns>Filtered queryable.</returns>
        public static IQueryable<T> WhereIf<T>(
            this IQueryable<T> query,
            bool condition,
            Expression<Func<T, bool>> predicate)
        {
            return condition ? query.Where(predicate) : query;
        }

        /// <summary>
        /// Filters query using a keyword across multiple string property selectors with OR logic.
        /// </summary>
        /// <typeparam name="T">Entity type.</typeparam>
        /// <param name="query">Source queryable.</param>
        /// <param name="keyword">Keyword to search.</param>
        /// <param name="propertySelectors">Properties to search against.</param>
        /// <returns>Filtered queryable.</returns>
        public static IQueryable<T> WhereKeyword<T>(
            this IQueryable<T> query,
            string? keyword,
            params Expression<Func<T, string?>>[] propertySelectors)
        {
            if (string.IsNullOrWhiteSpace(keyword) || propertySelectors == null || propertySelectors.Length == 0)
            {
                return query;
            }

            var trimmedKeyword = keyword.Trim().ToLower();
            var parameter = Expression.Parameter(typeof(T), "x");
            Expression? combinedExpression = null;

            var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
            var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;
            var keywordExpr = Expression.Constant(trimmedKeyword, typeof(string));

            foreach (var selector in propertySelectors)
            {
                var replacer = new ParameterReplacer(selector.Parameters[0], parameter);
                var propertyExpr = replacer.Visit(selector.Body);

                // Expression: propertyExpr != null && propertyExpr.ToLower().Contains(trimmedKeyword)
                var notNullExpr = Expression.NotEqual(propertyExpr, Expression.Constant(null, typeof(string)));
                var toLowerExpr = Expression.Call(propertyExpr, toLowerMethod);
                var containsExpr = Expression.Call(toLowerExpr, containsMethod, keywordExpr);
                var matchExpr = Expression.AndAlso(notNullExpr, containsExpr);

                combinedExpression = combinedExpression == null
                    ? matchExpr
                    : Expression.OrElse(combinedExpression, matchExpr);
            }

            if (combinedExpression == null)
            {
                return query;
            }

            var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression, parameter);
            return query.Where(lambda);
        }

        private sealed class ParameterReplacer(ParameterExpression source, ParameterExpression target) : ExpressionVisitor
        {
            protected override Expression VisitParameter(ParameterExpression node)
            {
                return node == source ? target : base.VisitParameter(node);
            }
        }
    }
}
