namespace ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.TabFoot
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using ARVTech.DataAccess.CQRS.Commands.TabFoot;
    using ARVTech.DataAccess.CQRS.Queries.TabFoot;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Domain.Common;
    using ARVTech.DataAccess.Domain.Entities.TabFoot;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.TabFoot;
    using ARVTech.DataAccess.Infrastructure.Repositories.SqlServer;
    using Dapper;

    public class CompeticaoRepository : BaseRepository, ICompeticaoRepository
    {
        private readonly CompeticaoCommand _competicaoCommand;

        private readonly CompeticaoQuery _competicaoQuery;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbSession">Current connection and transaction of the Unit of Work, read on each command.</param>
        public CompeticaoRepository(IDbSession dbSession) :
            base(dbSession)
        {
            this._competicaoCommand = new CompeticaoCommand();

            this._competicaoQuery = new CompeticaoQuery(dbSession);
        }

        public CompeticaoEntity Create(CompeticaoEntity entity)
        {
            //  As datas de inclusão e alteração são preenchidas pela procedure.
            this.Connection.Execute(
                sql: this._competicaoCommand.CommandTextCreate(),
                param: new
                {
                    entity.Id,
                    entity.Descricao,
                    entity.DataInicio,
                    entity.DataTermino,
                    entity.PontoVitoria,
                    entity.PontoEmpate,
                },
                transaction: this.Transaction,
                commandType: CommandType.StoredProcedure);

            return this.Get(entity.Id);
        }

        public void Delete(Guid id)
        {
            this.Connection.Execute(
                sql: this._competicaoCommand.CommandTextDelete(),
                param: new { Id = id },
                transaction: this.Transaction,
                commandType: CommandType.StoredProcedure);
        }

        public CompeticaoEntity? Get(Guid id)
        {
            return this.Connection.QuerySingleOrDefault<CompeticaoEntity>(
                sql: this._competicaoQuery.CommandTextGetById(),
                param: new
                {
                    Id = id,
                },
                transaction: this.Transaction,
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<CompeticaoEntity> GetAll()
        {
            return this.Connection.Query<CompeticaoEntity>(
                sql: this._competicaoQuery.CommandTextGetAll(),
                transaction: this.Transaction,
                commandType: CommandType.StoredProcedure);
        }

        public PagedResult<CompeticaoEntity> GetPaged(CustomFiltersQueries<CompeticaoEntity> customFiltersQueries)
        {
            return this.QueryPaged(customFiltersQueries);
        }

        public CompeticaoEntity Update(Guid id, CompeticaoEntity entity)
        {
            this.Connection.Execute(
                sql: this._competicaoCommand.CommandTextUpdate(),
                param: new
                {
                    Id = id,
                    entity.Descricao,
                    entity.DataInicio,
                    entity.DataTermino,
                    entity.PontoVitoria,
                    entity.PontoEmpate,
                },
                transaction: this.Transaction,
                commandType: CommandType.StoredProcedure);

            return this.Get(id);
        }
    }
}