namespace ARVTech.DataAccess.Infrastructure.Repositories.SqlServer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Globalization;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Domain.Common;
    using ARVTech.DataAccess.Domain.Enums;
    using ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.Handlers;
    using ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.Maps;
    using Dapper;
    using Microsoft.Data.SqlClient;

    public abstract class BaseRepository
    {
        private static readonly HashSet<Type> _mappedTypes = [];

        protected const int IMPORT_COMMANDTIMEOUT = 600;

        private const int MAX_PAGESIZE = 200;

        protected readonly string ParameterSymbol = "@";

        private readonly IDbSession _session;

        /// <summary>
        /// Current connection of the Unit of Work, read on each command.
        /// </summary>
        protected SqlConnection Connection => this._session.Connection;

        /// <summary>
        /// Transação corrente do Unit of Work, lida a cada comando. Sempre reflete o
        /// BeginTransaction/CommitTransaction/Rollback mais recente.
        /// </summary>
        protected SqlTransaction? Transaction => this._session.Transaction;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseRepository"/> class.
        /// </summary>
        /// <param name="dbSession">Current connection and transaction of the Unit of Work..</param>
        protected BaseRepository(IDbSession dbSession)
        {
            this._session = dbSession ?? throw new ArgumentNullException(nameof(dbSession));
        }

        /// <summary>
        /// Registers the Dapper type handlers. Executes only once, before the first repository is created.
        /// </summary>
        static BaseRepository()
        {
            SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
        }

        /// <summary>
        /// Retrieves a <see cref="DataTable"/> from the specified <see cref="IDbCommand"/>.
        /// </summary>
        /// <param name="command">The command to execute.</param>
        /// <returns>A <see cref="DataTable"/> containing the results of the command.</returns>
        protected DataTable GetDataTableFromDataAdapter(IDbCommand command)
        {
            ArgumentNullException.ThrowIfNull(command);

            using (var sqlCommand = this.CreateCommand(
                command.CommandText))
            {
                var dataTable = new DataTable();

                using (var adapter = new SqlDataAdapter(
                    sqlCommand))
                {
                    adapter.Fill(
                        dataTable);
                }

                return dataTable;
            }
        }

        /// <summary>
        /// Creates a SQL command with the specified command text, command type, and optional parameters.   
        /// </summary>
        /// <param name="cmdText">The SQL command text to execute.</param>
        /// <param name="commandType">The type of command. Defaults to <see cref="CommandType.Text"/>.</param>
        /// <param name="parameters">An optional array of SQL parameters to add to the command.</param>
        /// <returns>A configured <see cref="SqlCommand"/> with the specified settings.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="cmdText"/> is null, empty, or contains only whitespace.</exception>
        protected SqlCommand CreateCommand(string cmdText, CommandType commandType = CommandType.Text, SqlParameter[]? parameters = null)
        {
            if (string.IsNullOrWhiteSpace(cmdText))
                throw new ArgumentException("O comando SQL não pode ser nulo ou vazio.", nameof(cmdText));

            var command = new SqlCommand(
                cmdText,
                this.Connection,
                this.Transaction)
            {
                CommandTimeout = 0,
                CommandType = commandType,
            };

            if (parameters != null &&
                parameters.Length > 0)
                foreach (var parameter in parameters)
                    command.Parameters.AddWithValue(parameter.ParameterName,
                        parameter.Value);

            return command;
        }

        /// <summary>
        /// Creates a SQL parameter with the specified name and value.
        /// </summary>
        /// <param name="parameterName">The name of the SQL parameter.</param>
        /// <param name="value">The value of the SQL parameter.</param>
        /// <returns>A configured <see cref="SqlParameter"/> with the specified settings.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="parameterName"/> is null, empty, or contains only whitespace.</exception>
        protected SqlParameter CreateDataParameter(string parameterName, object value)
        {
            if (string.IsNullOrWhiteSpace(parameterName))
                throw new ArgumentException("O nome do parâmetro não pode ser nulo ou vazio.", nameof(parameterName));

            return new SqlParameter(
                parameterName,
                value ?? DBNull.Value);
        }

        /// <summary>
        /// Loads data from the database using the specified SQL query and parameters.
        /// </summary>
        /// <typeparam name="T">The type of the objects to be returned.</typeparam>
        /// <typeparam name="U">The type of the parameters object.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <param name="parameters">The parameters to pass to the SQL query.</param>
        /// <returns>An enumerable collection of objects of type <typeparamref name="T"/>.</returns>
        protected IEnumerable<T> LoadData<T, U>(string sql, U parameters)
        {
            return this.Connection.Query<T>(
                sql,
                parameters,
                transaction: this.Transaction);
        }

        /// <summary>
        /// Retrieves a comma-separated list of all column names from the specified database table.
        /// </summary>
        /// <param name="tableName">The name of the database table.</param>
        /// <param name="alias">Optional table alias to prefix each column name.</param>
        /// <param name="fieldsToIgnore">Semicolon-separated list of column names to exclude from the result.</param>
        /// <returns>A comma-separated string containing all column names from the table, with optional alias prefixes and exclusions applied.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tableName"/> is <see langword="null"/> or empty.</exception>
        protected string GetAllColumnsFromTable(string tableName, string alias = "", string fieldsToIgnore = "")
        {
            if (string.IsNullOrEmpty(tableName))
                throw new ArgumentNullException(nameof(tableName));

            var sbColumns = new StringBuilder();

            string cmdText = $@"SELECT TOP 0 * FROM [dbo].[{tableName}] WHERE 0 = 1";

            using (var command = this.CreateCommand(cmdText))
            {
                using (var reader = command.ExecuteReader())
                {
                    using (var schemaTable = reader.GetSchemaTable())
                    {
                        foreach (DataRow column in schemaTable.Rows)
                        {
                            var columnName = column["ColumnName"].ToString();

                            if (!string.IsNullOrEmpty(
                                alias))
                                sbColumns.AppendFormat(
                                    CultureInfo.InvariantCulture,
                                    "{0}.{1}, ",
                                    alias,
                                    columnName);
                            else
                                sbColumns.AppendFormat(
                                    CultureInfo.InvariantCulture,
                                    "[{0}], ",
                                    columnName);
                        }
                    }
                }
            }

            string columns = sbColumns.ToString().TrimEnd(',', ' ');

            if (!string.IsNullOrEmpty(fieldsToIgnore))
                foreach (var field in from field in fieldsToIgnore.Split(';')
                                      where !string.IsNullOrEmpty(field)
                                      select field)
                {
                    columns = columns.Replace(field, string.Empty).Trim();
                }

            return columns;
        }

        /// <summary>
        /// Maps the properties of the specified entity type to their corresponding database columns.
        /// Uses the <see cref="DescriptionAttribute"/> when present; otherwise, falls back to matching
        /// the column name against the property name (case-insensitive).
        /// </summary>
        /// <param name="entityType">The type of the entity to map.</param>
        protected void MapAttributeToField(Type entityType)
        {
            //  SetTypeMap é global e, a cada chamada, descarta tudo o que o Dapper já compilou para o tipo.
            //  Registrar uma única vez por processo mantém esse cache vivo entre as requisições.
            lock (_mappedTypes)
            {
                if (!_mappedTypes.Add(entityType))
                    return;

                var map = new CustomPropertyTypeMap(entityType, (type, columnName) =>
                {
                    var properties = type.GetProperties();

                    // 1) Tenta encontrar pela DescriptionAttribute.
                    var propertyByDescription = properties.FirstOrDefault(prop => GetDescriptionFromAttribute(prop) == columnName);

                    if (propertyByDescription != null)
                        return propertyByDescription;

                    // 2) Fallback: casa pelo nome da propriedade (case-insensitive),
                    // apenas para propriedades sem DescriptionAttribute definido.
                    return properties.FirstOrDefault(prop => GetDescriptionFromAttribute(prop) == null && string.Equals(prop.Name,
                        columnName,
                        StringComparison.OrdinalIgnoreCase));
                });

                SqlMapper.SetTypeMap(
                    entityType,
                    map);
            }
        }

        /// <summary>
        /// Retrieves the description from the DescriptionAttribute of the specified member.
        /// </summary>
        /// <param name="memberInfo">The member to retrieve the description from.</param>
        /// <returns>The description from the DescriptionAttribute, or <c>null</c> if not found.</returns>
        protected static string? GetDescriptionFromAttribute(MemberInfo memberInfo)
        {
            if (memberInfo == null)
                return null;

            var descriptionAttribute = Attribute.GetCustomAttribute(memberInfo, typeof(DescriptionAttribute), false) as DescriptionAttribute;
            return descriptionAttribute?.Description;
        }

        /// <summary>
        /// Reads one page of the entity's table. Single-table queries only; use a stored procedure for joins.
        /// </summary>
        /// <typeparam name="T">Entity with [Table] and [Key].</typeparam>
        /// <param name="customFiltersQueries">Filters, order and page.</param>
        protected PagedResult<T> QueryPaged<T>(CustomFiltersQueries<T> customFiltersQueries)
        {
            ArgumentNullException.ThrowIfNull(customFiltersQueries);

            if (customFiltersQueries.PageNumber < 1)
                throw new ArgumentException("A página deve ser maior que zero.", nameof(customFiltersQueries));

            if (customFiltersQueries.PageSize < 1 || customFiltersQueries.PageSize > MAX_PAGESIZE)
                throw new ArgumentException($"O tamanho da página deve ficar entre 1 e {MAX_PAGESIZE}.", nameof(customFiltersQueries));

            this.MapAttributeToField(typeof(T));

            var conditions = new List<string>();

            var param = new DynamicParameters();

            foreach (var (column, filterQueryOperator, value) in customFiltersQueries.Filters)
            {
                var columnWhere = ARVTechMap<T>.Columns[column];

                var parameter = $"@p{conditions.Count}";

                string condition = string.Empty;

                switch (filterQueryOperator)
                {
                    case FilterQueryOperator.Equal:
                        condition = $"{columnWhere} = {parameter}";
                        break;

                    case FilterQueryOperator.NotEqual:
                        condition = $"{columnWhere} <> {parameter}";

                        break;

                    case FilterQueryOperator.GreaterThan:
                        condition = $"{columnWhere} > {parameter}";

                        break;

                    case FilterQueryOperator.GreaterThanOrEqual:
                        condition = $"{columnWhere} >= {parameter}";

                        break;

                    case FilterQueryOperator.LessThan:
                        condition = $"{columnWhere} < {parameter}";

                        break;

                    case FilterQueryOperator.LessThanOrEqual:
                        condition = $"{columnWhere} <= {parameter}";

                        break;

                    case FilterQueryOperator.Contains:
                        condition = $"CHARINDEX({parameter}, {columnWhere} COLLATE Latin1_General_CI_AI) > 0";

                        break;

                    default:
                        throw new ArgumentException($"Operador inválido: {filterQueryOperator}.", nameof(customFiltersQueries));
                }

                conditions.Add(condition);

                param.Add(parameter,
                    value);
            }

            //  WHERE clause.
            var where = "WHERE 1 = 1";

            if (conditions.Count > 0)
                where = string.Concat(where,
                    " AND ",
                    string.Join(" AND ",
                        conditions));

            //  ORDER BY clause. A chave desempata: sem ela, um registro poderia se repetir ou sumir entre as páginas.
            var columnOrderBy = customFiltersQueries.Order is null ?
                ARVTechMap<T>.KeyName :
                ARVTechMap<T>.Columns[customFiltersQueries.Order];

            var direction = customFiltersQueries.Descending ?
                "DESC" :
                "ASC";

            var orderBy = $"ORDER BY {columnOrderBy} {direction}";

            if (columnOrderBy != ARVTechMap<T>.KeyName)
                orderBy += $", {ARVTechMap<T>.KeyName}";

            param.Add("@Offset",
                (customFiltersQueries.PageNumber - 1) * customFiltersQueries.PageSize);

            param.Add("@PageSize",
                customFiltersQueries.PageSize);

            //  Tabela e colunas vêm dos atributos da entidade; os valores vão sempre como parâmetro.
            var sql = $@"SELECT COUNT(*)
                           FROM {ARVTechMap<T>.TableName}
                         {where};

                         SELECT {string.Join(", ", ARVTechMap<T>.Columns.Values)}
                           FROM {ARVTechMap<T>.TableName}
                        {where}
                        {orderBy}
                         OFFSET @Offset ROWS
                          FETCH NEXT @PageSize ROWS ONLY";

            using (var grid = this.Connection.QueryMultiple(
                sql,
                param,
                transaction: this.Transaction,
                commandType: CommandType.Text))
            {
                var totalRecords = grid.ReadSingle<int>();

                return new PagedResult<T>
                {
                    Data = grid.Read<T>().AsList(),
                    PageNumber = customFiltersQueries.PageNumber,
                    PageSize = customFiltersQueries.PageSize,
                    TotalRecords = totalRecords,
                };
            }
        }
    }
}