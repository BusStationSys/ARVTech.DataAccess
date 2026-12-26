namespace ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.PayCheck
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Threading.Tasks;
    using ARVTech.DataAccess.CQRS.Commands;
    using ARVTech.DataAccess.CQRS.Queries;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Domain.Common;
    using ARVTech.DataAccess.Domain.Entities.PayCheck;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.PayCheck;
    using Dapper;
    using Newtonsoft.Json;

    public class UsuarioRepository : BaseRepository, IUsuarioRepository
    {
        private readonly UsuarioCommand _usuarioCommand;

        private readonly UsuarioQuery _usuarioQuery;

        /// <summary>
        /// Initializes a new instance of the <see cref="UsuarioRepository"/> class.
        /// </summary>
        /// <param name="dbSession">Current connection of the Unit of Work, read on each command.</param>
        public UsuarioRepository(IDbSession dbSession) :
            base(dbSession)
        {
            this.MapAttributeToField(
                typeof(
                    UsuarioEntity));

            this.MapAttributeToField(
                typeof(
                    UsuarioNotificacaoEntity));

            this.MapAttributeToField(
                typeof(
                    PessoaEntity));

            this.MapAttributeToField(
                typeof(
                    PessoaFisicaEntity));

            this._usuarioCommand = new UsuarioCommand();

            this._usuarioQuery = new UsuarioQuery(dbSession);
        }

        /// <summary>
        /// Creates the "Usuário" record.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public UsuarioEntity Create(UsuarioEntity entity)
        {
            try
            {
                string dataJson = JsonConvert.SerializeObject(entity,
                    Formatting.None,
                    new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                    });

                string sql = "UspSalvarUsuario";

                var guid = this.Connection.QuerySingle<Guid>(
                    sql: sql,
                    param: new
                    {
                        DataJson = dataJson,
                    },
                    commandType: CommandType.StoredProcedure,
                    transaction: this.Transaction);

                return this.Get(
                    guid);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Deletes the "Usuário" record.
        /// </summary>
        /// <param name="guid">Guid of "Usuário" record.</param>
        public void Delete(Guid guid)
        {
            try
            {
                this.Connection.Execute(
                    this._usuarioCommand.CommandTextDelete(),
                    new
                    {
                        Guid = guid,
                    },
                    transaction: this.Transaction);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the "Usuário" record.
        /// </summary>
        /// <param name="guid">Guid of "Usuário" record.</param>
        /// <returns>If success, the object with the persistent database record. Otherwise, an exception detailing the problem.</returns>
        public UsuarioEntity Get(Guid guid)
        {
            try
            {
                if (guid == Guid.Empty)
                    throw new ArgumentNullException(
                        nameof(
                            guid));

                string sql = "uspObterUsuarioPorId";

                //  Maneira utilizada para trazer os relacionamentos 0:N.
                var usuarioResult = new Dictionary<Guid, UsuarioEntity>();

                this.Connection.Query<UsuarioEntity, PessoaFisicaEntity, PessoaEntity, UsuarioEntity>(
                    sql: sql,
                    map: (mapUsuario, mapPessoaFisica, mapPessoa) =>
                    {
                        if (mapUsuario.Guid.HasValue &&
                            !usuarioResult.ContainsKey(
                                mapUsuario.Guid.Value))
                        {
                            //mapUsuario.Colaborador = mapPessoaFisica;
                            //mapUsuario.Colaborador.Pessoa = mapPessoa;

                            usuarioResult.Add(
                                mapUsuario.Guid.Value,
                                mapUsuario);
                        }

                        if (mapUsuario.Guid.HasValue)
                        {
                            UsuarioEntity current = usuarioResult[mapUsuario.Guid.Value];

                            if (mapPessoaFisica != null && current.Colaborador != mapPessoaFisica)
                            {
                                current.Colaborador = mapPessoaFisica;

                                if (mapPessoa != null && current.Colaborador.Pessoa != mapPessoa)
                                    current.Colaborador.Pessoa = mapPessoa;
                            }
                        }

                        return null;
                    },
                    param: new
                    {
                        Guid = guid,
                    },
                    splitOn: "GUID,GUID,GUID",
                    transaction: this.Transaction,
                    commandType: CommandType.StoredProcedure);

                return usuarioResult.Values.FirstOrDefault();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Get all "Usuários" records.
        /// </summary>
        /// <returns>If success, the list with all "Usuários" records. Otherwise, an exception detailing the problem.</returns>
        public IEnumerable<UsuarioEntity> GetAll()
        {
            try
            {
                //  Maneira utilizada para trazer os relacionamentos 0:N.
                var usuariosResult = new Dictionary<Guid, UsuarioEntity>();

                this.Connection.Query<UsuarioEntity, PessoaFisicaEntity, PessoaEntity, UsuarioEntity>(
                    sql: this._usuarioQuery.CommandTextGetAll(),
                    map: (mapUsuario, mapPessoaFisica, mapPessoa) =>
                    {
                        if (mapUsuario.Guid.HasValue &&
                            !usuariosResult.ContainsKey(
                                mapUsuario.Guid.Value))
                        {
                            //mapUsuario.Colaborador = mapPessoaFisica;
                            //mapUsuario.Colaborador.Pessoa = mapPessoa;

                            usuariosResult.Add(
                                (Guid)mapUsuario.Guid,
                                mapUsuario);
                        }

                        if (mapUsuario.Guid.HasValue)
                        {
                            UsuarioEntity current = usuariosResult[mapUsuario.Guid.Value];

                            if (mapPessoaFisica != null && current.Colaborador != mapPessoaFisica)
                            {
                                current.Colaborador = mapPessoaFisica;

                                if (mapPessoa != null && current.Colaborador.Pessoa != mapPessoa)
                                    current.Colaborador.Pessoa = mapPessoa;
                            }
                        }

                        return null;
                    },
                    splitOn: "GUID,GUID,GUID",
                    transaction: this.Transaction);

                return usuariosResult.Values;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Checks if the Username and Password match the registration in the "Usuários" table.
        /// </summary>
        /// <param name="cpfEmailUsername">CPF, Email or Username values.</param>
        /// <returns>If success, the duly authenticated object. Otherwise, an exception is generated stating what happened.</returns>
        public IEnumerable<UsuarioEntity> GetByUsername(string cpfEmailUsername)
        {
            try
            {
                if (string.IsNullOrEmpty(cpfEmailUsername))
                    throw new ArgumentNullException(
                        nameof(
                            cpfEmailUsername));

                string sql = "UspObterUsuarioPorCpfEmailUsername";

                //  Maneira utilizada para trazer os relacionamentos 0:N.
                var usuariosResult = new Dictionary<Guid, UsuarioEntity>();

                this.Connection.Query<UsuarioEntity, PessoaFisicaEntity, PessoaEntity, UsuarioEntity>(
                    sql: sql,
                    map: (mapUsuario, mapPessoaFisica, mapPessoa) =>
                    {
                        if (mapUsuario.Guid.HasValue &&
                            !usuariosResult.ContainsKey(
                                mapUsuario.Guid.Value))
                        {
                            //mapUsuario.Colaborador = mapPessoaFisica;
                            //mapUsuario.Colaborador.Pessoa = mapPessoa;

                            usuariosResult.Add(
                                mapUsuario.Guid.Value,
                                mapUsuario);
                        }

                        if (mapUsuario.Guid.HasValue)
                        {
                            UsuarioEntity current = usuariosResult[mapUsuario.Guid.Value];

                            if (mapPessoaFisica != null && current.Colaborador != mapPessoaFisica)
                            {
                                current.Colaborador = mapPessoaFisica;

                                if (mapPessoa != null && current.Colaborador.Pessoa != mapPessoa)
                                    current.Colaborador.Pessoa = mapPessoa;
                            }
                        }

                        return null;
                    },
                    param: new
                    {
                        Filtro = cpfEmailUsername,
                    },
                    splitOn: "GUID,GUID,GUID",
                    transaction: this.Transaction,
                    commandType: CommandType.StoredProcedure);

                return usuariosResult.Values;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves user notification records from the database by executing the stored procedure 
        /// <c>UspObterUsuariosNotificacoes</c>. Optional parameters can be provided to filter the results.
        /// </summary>
        /// <param name="tipo">Optional filter for the notification type.</param>
        /// <param name="guidUsuario">Optional filter for the user identifier.</param>
        /// <param name="guidMatriculaDemonstrativoPagamento">Optional filter for the payment statement enrollment identifier.</param>
        /// <param name="guidEmpregador">Optional filter for the employer identifier.</param>
        /// <param name="guidColaborador">Optional filter for the employee identifier.</param>
        /// <returns>A collection of <see cref="UsuarioNotificacaoEntity"/> that match the specified criteria.</returns>
        public IEnumerable<UsuarioNotificacaoEntity> GetNotificacoes(string tipo = null, Guid? guidUsuario = null, Guid? guidMatriculaDemonstrativoPagamento = null, Guid? guidEmpregador = null, Guid? guidColaborador = null)
        {
            try
            {
                //if (string.IsNullOrEmpty(cpfEmailUsername))
                //    throw new ArgumentNullException(
                //        nameof(
                //            cpfEmailUsername));

                string sql = "UspObterUsuariosNotificacoes";

                return this.Connection.Query<UsuarioNotificacaoEntity>(
                    sql: sql,
                    param: new
                    {
                        Tipo = tipo,
                        GuidUsuario = guidUsuario,
                        GuidMatriculaDemonstrativoPagamento = guidMatriculaDemonstrativoPagamento,
                        GuidEmpregador = guidEmpregador,
                        GuidColaborador = guidColaborador,
                    },
                    transaction: this.Transaction,
                    commandType: CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public UsuarioEntity Update(Guid guid, UsuarioEntity entity)
        {
            try
            {
                string dataJson = JsonConvert.SerializeObject(
                    entity,
                    Formatting.Indented);

                var param = new
                {
                    DataJson = dataJson,
                };

                string sql = "UspSalvarUsuario";

                var guidRequest = this.Connection.QueryFirstOrDefault<Guid>(
                    sql,
                    param: param,
                    commandType: CommandType.StoredProcedure,
                    transaction: this.Transaction);

                return this.Get(
                    guidRequest);
            }
            catch
            {
                throw;
            }
        }

        public Task<IEnumerable<UsuarioEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<UsuarioEntity> GetAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public PagedResult<UsuarioEntity> GetPaged(CustomFiltersQueries<UsuarioEntity> customFiltersQueries)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<UsuarioEntity>> GetPagedAsync(CustomFiltersQueries<UsuarioEntity> customFiltersQueries)
        {
            throw new NotImplementedException();
        }
    }
}