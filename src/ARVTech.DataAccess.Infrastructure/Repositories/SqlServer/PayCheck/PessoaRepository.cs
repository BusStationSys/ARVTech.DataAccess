namespace ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.PayCheck
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Domain.Common;
    using ARVTech.DataAccess.Domain.Entities.PayCheck;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.PayCheck;
    using ARVTech.Shared;
    using Dapper;

    public class PessoaRepository : BaseRepository, IPessoaRepository
    {
        private string? _columnsPessoas;

        /// <summary>
        /// Initializes a new instance of the <see cref="PessoaRepository"/> class.
        /// </summary>
        /// <param name="dbSession">Current connection of the Unit of Work, read on each command.</param>
        public PessoaRepository(IDbSession dbSession) :
            base(dbSession)
        {
            this.MapAttributeToField(
                typeof(
                    PessoaEntity));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public PessoaEntity Create(PessoaEntity entity)
        {
            try
            {
                entity.Guid = Guid.NewGuid();

                //  Insere o registro na tabela "PESSOAS".
                string cmdText = @" INSERT INTO [{0}].[dbo].[PESSOAS]
                                               ([GUID],
                                                [BAIRRO],
                                                [CEP],
                                                [CIDADE],
                                                [COMPLEMENTO],
                                                [ENDERECO],
                                                [NUMERO],
                                                [UF])
                                        VALUES ({1}Guid,
                                                {1}Bairro,
                                                {1}Cep,
                                                {1}Cidade,
                                                {1}Complemento,
                                                {1}Endereco,
                                                {1}Numero,
                                                {1}Uf) ";

                cmdText = string.Format(
                    CultureInfo.InvariantCulture,
                    cmdText,
                    this.Connection.Database,
                    this.ParameterSymbol);

                this.Connection.Execute(
                    sql: cmdText,
                    param: entity,
                    transaction: this.Transaction);

                return this.Get(
                    entity.Guid);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the "Pessoa" record.
        /// </summary>
        /// <param name="guid">Guid of "Pessoa" record.</param>
        /// <returns>If success, the object with the persistent database record. Otherwise, an exception detailing the problem.</returns>
        public PessoaEntity Get(Guid guid)
        {
            try
            {
                if (guid == Guid.Empty)
                    throw new ArgumentNullException(
                        nameof(guid));

                //  Maneira utilizada para trazer os relacionamentos 1:N.
                string cmdText = @"      SELECT {0}
                                           FROM [{1}].[dbo].[PESSOAS] as P WITH(NOLOCK)
                                          WHERE UPPER(P.GUID) = {2}Guid ";

                cmdText = string.Format(
                    CultureInfo.InvariantCulture,
                    cmdText,
                    this.ColumnsPessoas,
                    this.Connection.Database,
                    this.ParameterSymbol);

                var pessoa = this.Connection.Query<PessoaEntity>(
                    cmdText,
                    param: new
                    {
                        Guid = guid,
                    },
                    this.Transaction);

                return pessoa.FirstOrDefault();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public IEnumerable<PessoaEntity> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PessoaEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<PessoaEntity> GetAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public PagedResult<PessoaEntity> GetPaged(CustomFiltersQueries<PessoaEntity> customFiltersQueries)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<PessoaEntity>> GetPagedAsync(CustomFiltersQueries<PessoaEntity> customFiltersQueries)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets all column names from the "Pessoas" table with alias applied.
        /// </summary>
        private string ColumnsPessoas
        {
            get
            {
                if (this._columnsPessoas is null)
                    this._columnsPessoas = this.GetAllColumnsFromTable(
                        Constants.TableNamePessoas,
                        Constants.TableAliasPessoas);

                return this._columnsPessoas;
            }
        }
    }
}