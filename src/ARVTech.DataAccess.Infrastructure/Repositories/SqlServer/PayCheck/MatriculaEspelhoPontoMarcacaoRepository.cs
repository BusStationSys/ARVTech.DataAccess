namespace ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.PayCheck
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Threading.Tasks;
    using ARVTech.DataAccess.CQRS.Commands;
    using ARVTech.DataAccess.CQRS.Queries;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Domain.Common;
    using ARVTech.DataAccess.Domain.Entities.PayCheck;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.PayCheck;
    using Dapper;

    public class MatriculaEspelhoPontoMarcacaoRepository : BaseRepository, IMatriculaEspelhoPontoMarcacaoRepository
    {
        private readonly MatriculaEspelhoPontoMarcacaoCommand _matriculaEspelhoPontoMarcacaoCommand;

        private readonly MatriculaEspelhoPontoMarcacaoQuery _matriculaEspelhoPontoMarcacaoQuery;

        /// <summary>
        /// Initializes a new instance of the <see cref="MatriculaEspelhoPontoMarcacaoRepository"/> class.
        /// </summary>
        /// <param name="dbSession">Current connection of the Unit of Work, read on each command.</param>
        public MatriculaEspelhoPontoMarcacaoRepository(IDbSession dbSession) :
            base(dbSession)
        {
            this.MapAttributeToField(
                typeof(
                    MatriculaEspelhoPontoEntity));

            this.MapAttributeToField(
                typeof(
                    MatriculaEspelhoPontoMarcacaoEntity));

            this._matriculaEspelhoPontoMarcacaoCommand = new MatriculaEspelhoPontoMarcacaoCommand();

            this._matriculaEspelhoPontoMarcacaoQuery = new MatriculaEspelhoPontoMarcacaoQuery(dbSession);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public MatriculaEspelhoPontoMarcacaoEntity Create(MatriculaEspelhoPontoMarcacaoEntity entity)
        {
            try
            {
                var guid = this.Connection.QuerySingle<Guid>(
                    sql: this._matriculaEspelhoPontoMarcacaoCommand.CommandTextCreate(),
                    param: entity,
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
        /// 
        /// </summary>
        /// <param name="guid"></param>
        public void Delete(Guid guid)
        {
            try
            {
                this.Connection.Execute(
                    this._matriculaEspelhoPontoMarcacaoCommand.CommandTextDelete(),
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
        /// 
        /// </summary>
        /// <param name="filter"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void DeleteMany(Expression<Func<Guid, bool>> filter)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        public MatriculaEspelhoPontoMarcacaoEntity Get(Guid guid)
        {
            try
            {
                if (guid == Guid.Empty)
                    throw new ArgumentNullException(
                        nameof(guid));

                //  Maneira utilizada para trazer os relacionamentos 1:N.
                var matriculaEspelhoPontoMarcacaoEntity = this.Connection.Query<MatriculaEspelhoPontoMarcacaoEntity, MatriculaEspelhoPontoEntity, MatriculaEspelhoPontoMarcacaoEntity>(
                    sql: this._matriculaEspelhoPontoMarcacaoQuery.CommandTextGetById(),
                    map: (mapMatriculaEspelhoPontoMarcacao, mapMatriculaEspelhoPonto) =>
                    {
                        //mapMatriculaDemonstrativoEventoPagamento.MatriculaDemonstrativoPagamento = mapMatriculaDemonstrativoPagamento;

                        return mapMatriculaEspelhoPontoMarcacao;
                    },
                    param: new
                    {
                        Guid = guid,
                    },
                    splitOn: "GUID,GUID",
                    transaction: this.Transaction);

                return matriculaEspelhoPontoMarcacaoEntity.FirstOrDefault();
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
        public IEnumerable<MatriculaEspelhoPontoMarcacaoEntity> GetAll()
        {
            try
            {
                //  Maneira utilizada para trazer os relacionamentos 1:N.
                var matriculaEspelhoPontoMarcacaoEntities = this.Connection.Query<MatriculaEspelhoPontoMarcacaoEntity, MatriculaEspelhoPontoEntity, MatriculaEspelhoPontoMarcacaoEntity>(
                    sql: this._matriculaEspelhoPontoMarcacaoQuery.CommandTextGetAll(),
                    map: (mapMatriculaDemonstrativoEventoPagamento, mapMatriculaDemonstrativoPagamento) =>
                    {
                        //mapMatriculaDemonstrativoEventoPagamento.MatriculaDemonstrativoPagamento = mapMatriculaDemonstrativoPagamento;

                        return mapMatriculaDemonstrativoEventoPagamento;
                    },
                    splitOn: "GUID,GUID",
                    transaction: this.Transaction);

                return matriculaEspelhoPontoMarcacaoEntities;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guidMatriculaEspelhoPonto"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public MatriculaEspelhoPontoMarcacaoEntity GetByGuidMatriculaEspelhoPontoAndData(Guid guidMatriculaEspelhoPonto, DateTime data)
        {
            try
            {
                if (guidMatriculaEspelhoPonto == Guid.Empty)
                    throw new ArgumentNullException(
                        nameof(guidMatriculaEspelhoPonto));

                //  Maneira utilizada para trazer os relacionamentos 1:N.
                var matriculaEspelhoPontoMarcacaoEntity = this.Connection.Query<MatriculaEspelhoPontoMarcacaoEntity, MatriculaEspelhoPontoEntity, MatriculaEspelhoPontoMarcacaoEntity>(
                    sql: this._matriculaEspelhoPontoMarcacaoQuery.CommandTextGetByGuidMatriculaEspelhoPontoAndData(),
                    map: (mapMatriculaEspelhoPontoMarcacao, mapMatriculaDemonstrativoPagamento) =>
                    {
                        //  mapMatriculaDemonstrativoEventoPagamento.MatriculaDemonstrativoPagamento = mapMatriculaDemonstrativoPagamento;

                        return mapMatriculaEspelhoPontoMarcacao;
                    },
                    param: new
                    {
                        GuidMatriculaEspelhoPonto = guidMatriculaEspelhoPonto,
                        Data = data,
                    },
                    splitOn: "GUID,GUID",
                    transaction: this.Transaction);

                return matriculaEspelhoPontoMarcacaoEntity.FirstOrDefault();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="orderBy"></param>
        /// <param name="top"></param>
        /// <param name="skip"></param>
        /// <param name="includeProperties"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public IEnumerable<MatriculaEspelhoPontoMarcacaoEntity> GetMany(Expression<Func<MatriculaEspelhoPontoMarcacaoEntity, bool>> filter = null, Func<IQueryable<MatriculaEspelhoPontoMarcacaoEntity>, IOrderedQueryable<MatriculaEspelhoPontoMarcacaoEntity>> orderBy = null, int? top = null, int? skip = null, params string[] includeProperties)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<MatriculaEspelhoPontoMarcacaoEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<MatriculaEspelhoPontoMarcacaoEntity> GetAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public PagedResult<MatriculaEspelhoPontoMarcacaoEntity> GetPaged(CustomFiltersQueries<MatriculaEspelhoPontoMarcacaoEntity> customFiltersQueries)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<MatriculaEspelhoPontoMarcacaoEntity>> GetPagedAsync(CustomFiltersQueries<MatriculaEspelhoPontoMarcacaoEntity> customFiltersQueries)
        {
            throw new NotImplementedException();
        }
    }
}