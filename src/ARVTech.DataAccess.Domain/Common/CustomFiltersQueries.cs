namespace ARVTech.DataAccess.Domain.Common
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using ARVTech.DataAccess.Domain.Enums;

    /// <summary>
    /// Builds custom filtering, sorting, and pagination criteria for querying entities of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The entity type being queried.</typeparam>
    public sealed class CustomFiltersQueries<T>
    {
        private readonly List<(string column, FilterQueryOperator filterQueryOperator, object value)> _filters = new List<(string column, FilterQueryOperator filterQueryOperator, object value)>();

        /// <summary>
        /// Gets the read-only list of filter conditions applied to the query.
        /// </summary>
        public IReadOnlyList<(string column, FilterQueryOperator filterQueryOperator, object value)> Filters
        {
            get
            {
                return this._filters;
            }
        }

        /// <summary>
        /// Gets the property name used for sorting, or <c>null</c> to sort by the primary key only.
        /// </summary>
        public string? Order { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the results should be sorted in descending order.
        /// </summary>
        public bool Descending { get; private set; }

        /// <summary>
        /// Gets or initializes the 1-based page number to retrieve. Defaults to <c>1</c>.
        /// </summary>
        public int PageNumber { get; init; } = 1;

        /// <summary>
        /// Gets or initializes the maximum number of items per page. Defaults to <c>50</c>.
        /// </summary>
        public int PageSize { get; init; } = 50;

        /// <summary>
        /// Adds a filter condition to the query for the specified entity property.
        /// </summary>
        /// <typeparam name="TValue">The type of the property and filter value.</typeparam>
        /// <param name="column">A lambda expression targeting a direct property of <typeparamref name="T"/>.</param>
        /// <param name="filterQueryOperator">The comparison operator to apply.</param>
        /// <param name="value">The value to compare against. Cannot be <c>null</c>.</param>
        /// <returns>The current <see cref="CustomFiltersQueries{T}"/> instance for method chaining.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="column"/> does not reference a direct property of <typeparamref name="T"/>.</exception>
        public CustomFiltersQueries<T> Where<TValue>(Expression<Func<T, TValue>> column, FilterQueryOperator filterQueryOperator, TValue value)
        {
            ArgumentNullException.ThrowIfNull(value);

            this._filters.Add((GetMemberName(column),
                filterQueryOperator,
                value));

            return this;
        }

        /// <summary>
        /// Sets the sorting property and direction for the query.
        /// </summary>
        /// <typeparam name="TValue">The return type of the selected property.</typeparam>
        /// <param name="column">A lambda expression targeting a direct property of <typeparamref name="T"/>.</param>
        /// <param name="descending"><c>true</c> to sort in descending order; <c>false</c> for ascending order. Defaults to <c>false</c>.</param>
        /// <returns>The current <see cref="CustomFiltersQueries{T}"/> instance for method chaining.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="column"/> does not reference a direct property of <typeparamref name="T"/>.</exception>
        public CustomFiltersQueries<T> OrderBy<TValue>(Expression<Func<T, TValue>> column, bool descending = false)
        {
            this.Order = GetMemberName(column);
            this.Descending = descending;

            return this;
        }

        /// <summary>
        /// Extracts the property or field name from a direct member access expression.
        /// </summary>
        /// <typeparam name="TValue">The return type of the selected member.</typeparam>
        /// <param name="column">A lambda expression targeting a direct property or field of <typeparamref name="T"/>.</param>
        /// <returns>The name of the referenced property or field.</returns>
        /// <exception cref="ArgumentException">Thrown when the expression does not reference a direct member of <typeparamref name="T"/>.</exception>
        private static string GetMemberName<TValue>(Expression<Func<T, TValue>> column)
        {
            if (column.Body is MemberExpression
                {
                    Expression: ParameterExpression,
                }
                expression)
                return expression.Member.Name;

            throw new ArgumentException("Use uma propriedade direta da entidade.", nameof(column));
        }
    }
}