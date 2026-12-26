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

    public class MatriculaEspelhoPontoCalculoRepository : BaseRepository, IMatriculaEspelhoPontoCalculoRepository
    {
        private string? _columnsMatriculasEspelhosPonto;

        private string? _columnsMatriculasEspelhosPontoCalculos;

        /// <summary>
        /// Initializes a new instance of the <see cref="MatriculaEspelhoPontoCalculoRepository"/> class.
        /// </summary>
        /// <param name="dbSession">Current connection of the Unit of Work, read on each command.</param>
        public MatriculaEspelhoPontoCalculoRepository(IDbSession dbSession) :
            base(dbSession)
        {
            this.MapAttributeToField(
                typeof(
                    MatriculaEspelhoPontoEntity));

            this.MapAttributeToField(
                typeof(
                    MatriculaEspelhoPontoCalculoEntity));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public MatriculaEspelhoPontoCalculoEntity Create(MatriculaEspelhoPontoCalculoEntity entity)
        {
            try
            {
                string cmdText = @"     DECLARE @NewGuidMepc UniqueIdentifier
                                            SET @NewGuidMepc = NEWID()

                                    INSERT INTO [{0}].[dbo].[{1}]
                                                ([GUID],
                                                 [GUIDMATRICULA_ESPELHO_PONTO],
                                                 [IDCALCULO],
                                                 [VALOR])
                                         VALUES (@NewGuidMepc,
                                                 {2}GuidMatriculaEspelhoPonto,
                                                 {2}IdCalculo,
                                                 {2}Valor)

                                          SELECT @NewGuidMepc ";

                cmdText = string.Format(
                    CultureInfo.InvariantCulture,
                    cmdText,
                    this.Connection.Database,
                    Constants.TableNameMatriculasEspelhosPontoCalculos,
                    base.ParameterSymbol);

                var guid = this.Connection.QuerySingle<Guid>(
                    sql: cmdText,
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
                string cmdText = @" DELETE
                                      FROM [{0}].[dbo].[{1}]
                                     WHERE [GUID] = {2}Guid ";

                cmdText = string.Format(
                    CultureInfo.InvariantCulture,
                    cmdText,
                    this.Connection.Database,
                    Constants.TableNameMatriculasEspelhosPontoCalculos,
                    this.ParameterSymbol);

                this.Connection.Execute(
                    cmdText,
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
        /// <param name="guid"></param>
        /// <returns></returns>
        public MatriculaEspelhoPontoCalculoEntity Get(Guid guid)
        {
            try
            {
                if (guid == Guid.Empty)
                    throw new ArgumentNullException(
                        nameof(guid));

                //  Maneira utilizada para trazer os relacionamentos 1:N.
                string cmdText = @"      SELECT {0},
                                                {1}
                                           FROM [{2}].[dbo].[{3}] as {4} WITH(NOLOCK)
                                     INNER JOIN [{2}].[dbo].[{5}] as {6} WITH(NOLOCK)
                                             ON {6}.[GUID] = {4}.[GUIDMATRICULA_ESPELHO_PONTO]
                                          WHERE UPPER({4}.[GUID]) = {7}Guid ";

                cmdText = string.Format(
                    CultureInfo.InvariantCulture,
                    cmdText,
                    this.ColumnsMatriculasEspelhosPontoCalculos,
                    this.ColumnsMatriculasEspelhosPonto,
                    this.Connection.Database,
                    Constants.TableNameMatriculasEspelhosPontoCalculos,
                    Constants.TableAliasMatriculasEspelhosPontoCalculos,
                    Constants.TableNameMatriculasEspelhosPonto,
                    Constants.TableAliasMatriculasEspelhosPonto,
                    this.ParameterSymbol);

                var matriculaEspelhoPontoCalculoEntity = this.Connection.Query<MatriculaEspelhoPontoCalculoEntity, MatriculaEspelhoPontoEntity, MatriculaEspelhoPontoCalculoEntity>(
                    cmdText,
                    map: (mapMatriculaEspelhoPontoCalculo, mapMatriculaEspelhoPonto) =>
                    {
                        //mapMatriculaDemonstrativoTotalizadorPagamento.MatriculaDemonstrativoPagamento = mapMatriculaDemonstrativoPagamento;

                        return mapMatriculaEspelhoPontoCalculo;
                    },
                    param: new
                    {
                        Guid = guid,
                    },
                    splitOn: "GUID,GUID",
                    transaction: this.Transaction);

                return matriculaEspelhoPontoCalculoEntity.FirstOrDefault();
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
        public IEnumerable<MatriculaEspelhoPontoCalculoEntity> GetAll()
        {
            try
            {
                //  Maneira utilizada para trazer os relacionamentos 1:N.
                string cmdText = @"      SELECT {0},
                                                {1}
                                           FROM [{2}].[dbo].[{3}] as {4} WITH(NOLOCK)
                                     INNER JOIN [{2}].[dbo].[{5}] as {6} WITH(NOLOCK)
                                             ON {6}.[GUID] = {4}.[GUIDMATRICULA_DEMONSTRATIVO_PAGAMENTO] ";

                cmdText = string.Format(
                    CultureInfo.InvariantCulture,
                    cmdText,
                    this.ColumnsMatriculasEspelhosPontoCalculos,
                    this.ColumnsMatriculasEspelhosPonto,
                    this.Connection.Database,
                    Constants.TableNameMatriculasEspelhosPontoCalculos,
                    Constants.TableAliasMatriculasEspelhosPontoCalculos,
                    Constants.TableNameMatriculasEspelhosPonto,
                    Constants.TableAliasMatriculasEspelhosPonto,
                    this.ParameterSymbol);

                var matriculasEspelhosPontoCalculosEntities = this.Connection.Query<MatriculaEspelhoPontoCalculoEntity, MatriculaEspelhoPontoEntity, MatriculaEspelhoPontoCalculoEntity>(
                    cmdText,
                    map: (mapMatriculaEspelhoPontoCalculo, mapMatriculaEspelhoPonto) =>
                    {
                        //mapMatriculaDemonstrativoTotalizadorPagamento.MatriculaDemonstrativoPagamento = mapMatriculaDemonstrativoPagamento;

                        return mapMatriculaEspelhoPontoCalculo;
                    },
                    splitOn: "GUID,GUID",
                    transaction: this.Transaction);

                return matriculasEspelhosPontoCalculosEntities;
            }
            catch
            {
                throw;
            }
        }

        public Task<IEnumerable<MatriculaEspelhoPontoCalculoEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<MatriculaEspelhoPontoCalculoEntity> GetAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guidMatriculaEspelhoPonto"></param>
        /// <param name="idCalculo"></param>
        /// <returns></returns>
        public MatriculaEspelhoPontoCalculoEntity GetByGuidMatriculaEspelhoPontoAndIdCalculo(Guid guidMatriculaEspelhoPonto, int idCalculo)
        {
            try
            {
                if (guidMatriculaEspelhoPonto == Guid.Empty)
                    throw new ArgumentNullException(
                        nameof(guidMatriculaEspelhoPonto));

                //  Maneira utilizada para trazer os relacionamentos 1:N.
                string cmdText = @"      SELECT {0},
                                                {1}
                                           FROM [{2}].[dbo].[{3}] as {4} WITH(NOLOCK)
                                     INNER JOIN [{2}].[dbo].[{5}] as {6} WITH(NOLOCK)
                                             ON {6}.[GUID] = {4}.[GUIDMATRICULA_ESPELHO_PONTO]
                                          WHERE UPPER({4}.[GUIDMATRICULA_ESPELHO_PONTO]) = {7}GuidMatriculaEspelhoPonto
                                            AND {4}.[IDCALCULO] = {7}IdCalculo ";

                cmdText = string.Format(
                    CultureInfo.InvariantCulture,
                    cmdText,
                    this.ColumnsMatriculasEspelhosPontoCalculos,
                    this.ColumnsMatriculasEspelhosPonto,
                    this.Connection.Database,
                    Constants.TableNameMatriculasEspelhosPontoCalculos,
                    Constants.TableAliasMatriculasEspelhosPontoCalculos,
                    Constants.TableNameMatriculasEspelhosPonto,
                    Constants.TableAliasMatriculasEspelhosPonto,
                    this.ParameterSymbol);

                var matriculaEspelhoPontoCalculoEntity = this.Connection.Query<MatriculaEspelhoPontoCalculoEntity, MatriculaEspelhoPontoEntity, MatriculaEspelhoPontoCalculoEntity>(
                    cmdText,
                    map: (mapMatriculaEspelhoPontoCalculo, mapMatriculaEspelhoPonto) =>
                    {
                        //mapMatriculaDemonstrativoTotalizadorPagamento.MatriculaDemonstrativoPagamento = mapMatriculaDemonstrativoPagamento;

                        return mapMatriculaEspelhoPontoCalculo;
                    },
                    param: new
                    {
                        GuidMatriculaEspelhoPonto = guidMatriculaEspelhoPonto,
                        IdCalculo = idCalculo,
                    },
                    splitOn: "GUID,GUID",
                    transaction: this.Transaction);

                return matriculaEspelhoPontoCalculoEntity.FirstOrDefault();
            }
            catch
            {
                throw;
            }
        }

        public PagedResult<MatriculaEspelhoPontoCalculoEntity> GetPaged(CustomFiltersQueries<MatriculaEspelhoPontoCalculoEntity> customFiltersQueries)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<MatriculaEspelhoPontoCalculoEntity>> GetPagedAsync(CustomFiltersQueries<MatriculaEspelhoPontoCalculoEntity> customFiltersQueries)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets all column names from the "Matrículas Espelhos Ponto" table with alias applied.
        /// </summary>
        private string ColumnsMatriculasEspelhosPonto
        {
            get
            {
                if (this._columnsMatriculasEspelhosPonto is null)
                    this._columnsMatriculasEspelhosPonto = base.GetAllColumnsFromTable(
                        Constants.TableNameMatriculasEspelhosPonto,
                        Constants.TableAliasMatriculasEspelhosPonto);

                return this._columnsMatriculasEspelhosPonto;
            }
        }

        /// <summary>
        /// Gets all column names from the "Matrículas Espelhos Ponto Cálculos" table with alias applied.
        /// </summary>
        private string ColumnsMatriculasEspelhosPontoCalculos
        {
            get
            {
                if (this._columnsMatriculasEspelhosPontoCalculos is null)
                    this._columnsMatriculasEspelhosPontoCalculos = base.GetAllColumnsFromTable(
                        Constants.TableNameMatriculasEspelhosPontoCalculos,
                        Constants.TableAliasMatriculasEspelhosPontoCalculos);

                return this._columnsMatriculasEspelhosPontoCalculos;
            }
        }
    }
}