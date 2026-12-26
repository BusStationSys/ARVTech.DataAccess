namespace ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.Maps
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Reflection;

    /// <summary>
    /// Provides cached SQL Server table, primary key, and column metadata mappings for entity type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The entity type to extract database mapping metadata from.</typeparam>
    internal static class ARVTechMap<T>
    {
        private static readonly PropertyInfo[] _properties = typeof(T).GetProperties().Where(propriedade => propriedade.PropertyType.IsValueType || propriedade.PropertyType == typeof(string)).ToArray();

        /// <summary>
        /// Gets the bracket-escaped SQL Server table name (including the <c>[dbo]</c> schema) defined by <see cref="TableAttribute"/> on <typeparamref name="T"/>.
        /// </summary>
        public static readonly string TableName = $"[dbo].[{typeof(T).GetCustomAttribute<TableAttribute>()!.Name}]";

        /// <summary>
        /// Gets the bracket-escaped primary key column name identified by <see cref="KeyAttribute"/> on <typeparamref name="T"/>.
        /// </summary>
        public static readonly string KeyName = GetColumn(_properties.Single(p => p.IsDefined(typeof(KeyAttribute))));

        /// <summary>
        /// Gets a read-only dictionary mapping C# property names of <typeparamref name="T"/> to their bracket-escaped SQL column names.
        /// </summary>
        public static readonly IReadOnlyDictionary<string, string> Columns = _properties.ToDictionary(p => p.Name,
            GetColumn);

        /// <summary>
        /// Resolves the bracket-escaped SQL column name for a property using <see cref="DescriptionAttribute"/>, falling back to the property name.
        /// </summary>
        /// <param name="propertyInfo">The reflection metadata of the entity property.</param>
        /// <returns>The bracket-escaped column name (e.g., <c>[ColumnName]</c>).</returns>
        private static string GetColumn(PropertyInfo propertyInfo)
        {
            return $"[{propertyInfo.GetCustomAttribute<DescriptionAttribute>()?.Description ?? propertyInfo.Name}]";
        }
    }
}