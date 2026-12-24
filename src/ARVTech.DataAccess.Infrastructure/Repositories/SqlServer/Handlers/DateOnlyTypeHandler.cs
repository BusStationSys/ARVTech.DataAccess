namespace ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.Handlers
{
    using System;
    using System.Data;
    using Dapper;

    /// <summary>
    /// Converts SQL Server DATE columns to <see cref="DateOnly"/> and back.
    /// </summary>
    public class DateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
    {
        public override void SetValue(IDbDataParameter parameter, DateOnly value)
        {
            parameter.DbType = DbType.Date;
            parameter.Value = value.ToDateTime(TimeOnly.MinValue);
        }

        public override DateOnly Parse(object value)
        {
            if (value is DateOnly dateOnly)
                return dateOnly;

            return DateOnly.FromDateTime((DateTime)value);
        }
    }
}