namespace ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.Destin
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Threading.Tasks;
    using ARVTech.DataAccess.CQRS.Commands.Destin;
    using ARVTech.DataAccess.CQRS.Queries.Destin;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Domain.Common;
    using ARVTech.DataAccess.Domain.Entities.Destin;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.Destin;
    using ARVTech.DataAccess.Infrastructure.Repositories.SqlServer;
    using Dapper;
    using Newtonsoft.Json;

    public class ConcursoRepository : BaseRepository, IConcursoRepository
    {
        private readonly ConcursoCommand _concursoCommand;

        private readonly ConcursoQuery _concursoQuery;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConcursoRepository"/> class.
        /// </summary>
        /// <param name="dbSession">Current connection of the Unit of Work, read on each command.</param>
        public ConcursoRepository(IDbSession dbSession) :
            base(dbSession)
        {
            this.MapAttributeToField(
                typeof(
                    ConcursoEntity));

            this._concursoCommand = new ConcursoCommand();

            this._concursoQuery = new ConcursoQuery(
                dbSession);
        }

        /// <summary>
        /// Inserts a new "Concurso" record into the database.
        /// </summary>
        /// <param name="entity">An <see cref="ConcursoEntity"/> object containing the data to be inserted.</param>
        /// <returns>The persisted <see cref="ConcursoEntity"/> object retrieved from the database.</returns>
        /// <exception cref="Exception">Rethrows any exception that occurs during the execution of the SQL command.</exception>
        public ConcursoEntity Create(ConcursoEntity entity)
        {
            try
            {
                var param = new DynamicParameters();

                param.Add("@Id",
                    entity.Id);

                param.Add("@IdModalidade",
                    entity.IdModalidade);

                param.Add("@Numero",
                    entity.Numero);

                param.Add("@DataApuracao",
                    entity.DataApuracao);

                param.Add("@Dezenas",
                    entity.Dezenas != null &&
                    entity.Dezenas.Count() > 0 ?
                        JsonConvert.SerializeObject(entity.Dezenas) :
                        null,
                    DbType.String);

                this.Connection.Execute(
                    sql: this._concursoCommand.CommandTextCreate(),
                    param: param,
                    transaction: this.Transaction);

                return this.Get(
                    entity.Id);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Deletes an "Concurso" record from the database by its ID.
        /// </summary>
        /// <param name="id">The unique identifier of the "Concurso" record to delete.</param>
        /// <exception cref="Exception">Rethrows any exception that occurs during the execution of the delete operation.</exception>
        public void Delete(Guid id)
        {
            try
            {
                this.Connection.Execute(
                    sql: this._concursoCommand.CommandTextDelete(),
                    param: new
                    {
                        Id = id,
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
        /// Retrieves an "Concurso" record from the database by its ID.
        /// </summary>
        /// <param name="id">The unique identifier of the "Concurso" record.</param>
        /// <returns>The matching <see cref="ConcursoEntity"/> instance if found; otherwise, <c>null</c>.</returns>
        /// <exception cref="Exception">Rethrows any exception that occurs during query execution.</exception>
        public ConcursoEntity Get(Guid id)
        {
            try
            {
                var concursoEntity = this.Connection.Query<ConcursoEntity, string, ConcursoEntity>(
                    sql: this._concursoQuery.CommandTextGetById(),
                    map: (concurso, dezenas) =>
                    {
                        concurso.Dezenas = !string.IsNullOrEmpty(dezenas) ?
                            JsonConvert.DeserializeObject<List<ConcursoDezenaEntity>>(dezenas) :
                            null;

                        return concurso;
                    },
                    splitOn: "Dezenas",
                    param: new
                    {
                        Id = id,
                    },
                    transaction: this.Transaction,
                    commandType: CommandType.StoredProcedure);

                return concursoEntity.FirstOrDefault();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves all "Concurso" records from the database.
        /// </summary>
        /// <returns>An <see cref="IEnumerable{ConcursoEntity}"/> containing all "Concurso" records.</returns>
        /// <exception cref="Exception">Rethrows any exception that occurs during query execution.</exception>
        public IEnumerable<ConcursoEntity> GetAll()
        {
            try
            {
                var concursoEntities = this.Connection.Query<ConcursoEntity>(
                    sql: this._concursoQuery.CommandTextGetAll(),
                    transaction: this.Transaction,
                    commandType: CommandType.StoredProcedure);

                return concursoEntities;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IEnumerable<ConcursoEntity>> GetAllAsync()
        {
            return await this.Connection.QueryAsync<ConcursoEntity>(
                sql: this._concursoQuery.CommandTextGetAll(),
                transaction: this.Transaction,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<ConcursoEntity> GetAsync(Guid id)
        {
            var result = await this.Connection.QueryAsync<ConcursoEntity>(
                sql: this._concursoQuery.CommandTextGetById(),
                param: new { Id = id },
                transaction: this.Transaction,
                commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idModalidade"></param>
        /// <param name="numero"></param>
        /// <param name="dataApuracao"></param>
        /// <returns></returns>
        public ConcursoEntity GetByIdModalidadeAndNumeroAndDataApuracao(int idModalidade, int numero, DateTime dataApuracao)
        {
            try
            {
                var concursoEntity = this.Connection.Query<ConcursoEntity, string, ConcursoEntity>(
                    sql: this._concursoQuery.CommandTextGetByIdModalidadeAndNumeroAndDataApuracao(),
                    map: (concurso, dezenas) =>
                    {
                        concurso.Dezenas = !string.IsNullOrEmpty(dezenas) ?
                            JsonConvert.DeserializeObject<List<ConcursoDezenaEntity>>(dezenas) :
                            null;

                        return concurso;
                    },
                    splitOn: "Dezenas",
                    param: new
                    {
                        IdModalidade = idModalidade,
                        Numero = numero,
                        DataApuracao = dataApuracao
                    },
                    transaction: this.Transaction,
                    commandType: CommandType.StoredProcedure);

                return concursoEntity.FirstOrDefault();
            }
            catch
            {
                throw;
            }
        }

        public PagedResult<ConcursoEntity> GetPaged(CustomFiltersQueries<ConcursoEntity> customFiltersQueries)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<ConcursoEntity>> GetPagedAsync(CustomFiltersQueries<ConcursoEntity> customFiltersQueries)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Updates an existing "Concurso" record in the database.
        /// </summary>
        /// <param name="id">The unique identifier of the "Concurso" record to update.</param>
        /// <param name="entity">An <see cref="ConcursoEntity"/> object containing the updated values.</param>
        /// <returns>The updated <see cref="ConcursoEntity"/> retrieved from the database.</returns>
        /// <exception cref="Exception">Rethrows any exception that occurs during the update operation.</exception>
        public ConcursoEntity Update(Guid id, ConcursoEntity entity)
        {
            try
            {
                entity.Id = id;

                this.Connection.Execute(
                    sql: this._concursoCommand.CommandTextUpdate(),
                    param: entity,
                    transaction: this.Transaction,
                    commandType: CommandType.StoredProcedure);

                return this.Get(
                    entity.Id);
            }
            catch
            {
                throw;
            }
        }
    }
}