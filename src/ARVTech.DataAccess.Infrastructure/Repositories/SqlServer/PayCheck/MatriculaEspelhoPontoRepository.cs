namespace ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.PayCheck
{
    using ARVTech.DataAccess.Domain.Common;
    using ARVTech.DataAccess.Domain.Entities.PayCheck;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.PayCheck;
    using Dapper;
    using Microsoft.Data.SqlClient;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Transactions;

    public class MatriculaEspelhoPontoRepository : BaseRepository, IMatriculaEspelhoPontoRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MatriculaEspelhoPontoRepository"/> class.
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        public MatriculaEspelhoPontoRepository(SqlConnection connection, SqlTransaction? transaction = null) :
            base(connection, transaction)
        {
            this.MapAttributeToField(
                typeof(
                    CalculoEntity));

            this.MapAttributeToField(
                typeof(
                    MatriculaEntity));

            this.MapAttributeToField(
                typeof(
                    MatriculaEspelhoPontoEntity));

            this.MapAttributeToField(
                typeof(
                    MatriculaEspelhoPontoCalculoEntity));

            this.MapAttributeToField(
                typeof(
                    MatriculaEspelhoPontoMarcacaoEntity));

            this.MapAttributeToField(
                typeof(
                    PessoaFisicaEntity));

            this.MapAttributeToField(
                typeof(
                    PessoaJuridicaEntity));
        }

        /// <summary>
        /// Creates the "Matrícula Espelho Ponto" record.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public MatriculaEspelhoPontoEntity Create(MatriculaEspelhoPontoEntity entity)
        {
            try
            {
                var guid = base._connection.QuerySingle<Guid>(
                    sql: "UspInserirMatriculaEspelhoPonto",
                    param: entity,
                    transaction: this._transaction);

                return this.Get(
                    guid);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Deletes the "Matrícula Espelho Ponto" record.
        /// </summary>
        /// <param name="guid">Guid of "Matrícula Espelho Ponto" record.</param>
        public void Delete(Guid guid)
        {
            try
            {
                if (guid == Guid.Empty)
                    throw new ArgumentNullException(
                        nameof(guid));

                base._connection.Execute(
                    "UspExcluirMatriculaEspelhoPontoPorId",
                    new
                    {
                        Guid = guid,
                    },
                    transaction: this._transaction);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Deletes the "Cálculos" And "Marcações" of "Matrícula Espelho Ponto" records by "Competência" And "Guid of Matrícula".
        /// </summary>
        /// <param name="competencia">"Competência" of "Matrícula" record.</param>
        /// <param name="guidMatricula">Guid of "Matrícula" record.</param>
        public void DeleteCalculosAndMarcacoesByCompetenciaAndGuidMatricula(string competencia, Guid guidMatricula)
        {
            try
            {
                if (string.IsNullOrEmpty(competencia))
                    throw new ArgumentNullException(
                        nameof(competencia));
                else if (guidMatricula == Guid.Empty)
                    throw new ArgumentNullException(
                        nameof(guidMatricula));

                base._connection.Execute(
                    "UspExcluirMatriculaEspelhoPontoVinculosPorCompetenciaEIdMatricula",
                    new
                    {
                        Competencia = competencia,
                        GuidMatricula = guidMatricula,
                    },
                    transaction: this._transaction);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the "Matrícula Espelho Ponto" record.
        /// </summary>
        /// <param name="guid">Guid of "Matrícula Espelho Ponto" record.</param>
        /// <returns>If success, the object with the persistent database record. Otherwise, an exception detailing the problem.</returns>
        public MatriculaEspelhoPontoEntity Get(Guid guid)
        {
            return this.LoadEspelhosPonto("UspObterMatriculaEspelhoPontoPorId",
                new
                {
                    Guid = guid,
                }).FirstOrDefault();
        }

        /// <summary>
        /// Get all "Matrículas Espelhos Ponto" records by "Competência" And "Matrícula".
        /// </summary>
        /// <param name="competencia"></param>
        /// <param name="matricula"></param>
        /// <returns>If success, the object with the persistent database record. Otherwise, an exception detailing the problem.</returns>
        public IEnumerable<MatriculaEspelhoPontoEntity> Get(string competencia, string matricula)
        {
            return this.LoadEspelhosPonto("UspObterMatriculaEspelhoPontoPorCompetenciaEMatricula",
                new
                {
                    Competencia = competencia,
                    Matricula = matricula,
                });
        }

        /// <summary>
        /// Get all "Matrículas Espelhos Ponto" records.
        /// </summary>
        /// <returns>If success, the list with all "Matrículas Espelhos Pagamento" records. Otherwise, an exception detailing the problem.</returns>
        public IEnumerable<MatriculaEspelhoPontoEntity> GetAll()
        {
            return this.LoadEspelhosPonto("UspObterMatriculasEspelhosPonto");
        }

        /// <summary>
        /// Get all "Matrículas Espelhos Ponto" records by "GuidColaborador".
        /// </summary>
        /// <param name="guidColaborador"></param>
        /// <returns></returns>
        public IEnumerable<MatriculaEspelhoPontoEntity> GetByGuidColaborador(Guid guidColaborador)
        {
            return this.LoadEspelhosPonto("UspObterMatriculaEspelhoPontoPorIdColaborador",
                new
                {
                    GuidColaborador = guidColaborador,
                });
        }

        /// <summary>
        /// Imports time tracking (espelho de ponto) data for a given company by executing the stored procedure 'UspImportarArquivoEspelhosPonto'.
        /// </summary>
        /// <param name="cnpj">The CNPJ (Brazilian company identifier) of the company related to the time tracking data.</param>
        /// <param name="content">The raw content of the time tracking file to be processed.</param>
        /// <returns>
        /// A tuple containing:
        /// - dataInicio: The date and time when the import process started;
        /// - dataFim: The date and time when the import process finished;
        /// - quantidadeRegistrosAtualizados: The number of records that were updated;
        /// - quantidadeRegistrosInalterados: The number of records that remained unchanged;
        /// - quantidadeRegistrosInseridos: The number of records that were newly inserted;
        /// - quantidadeRegistrosRejeitados: The number of records that were rejected during the import.
        /// </returns>
        public (DateTime dataInicio, DateTime dataFim, int quantidadeRegistrosAtualizados, int quantidadeRegistrosInalterados, int quantidadeRegistrosInseridos, int quantidadeRegistrosRejeitados) ImportFileEspelhosPonto(string cnpj, string content)
        {
            try
            {
                string sql = "UspImportarArquivoEspelhosPonto";

                var parameters = new
                {
                    Cnpj = cnpj,
                    Conteudo = content,
                };

                return this._connection.QueryFirstOrDefault<(DateTime, DateTime, int, int, int, int)>(
                    sql,
                    parameters,
                    transaction: this._transaction,
                    commandTimeout: ImportCommandTimeout,
                    commandType: CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the "Matrícula Espelho Ponto" record.
        /// </summary>
        /// <param name="guid"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public MatriculaEspelhoPontoEntity Update(Guid guid, MatriculaEspelhoPontoEntity entity)
        {
            try
            {
                entity.Guid = guid;

                this._connection.Execute(
                    "UspAtualizarMatriculaEspelhoPonto",
                    param: new
                    {
                        Guid = guid,
                        GuidMatricula = entity.GuidMatricula,
                        Competencia = entity.Competencia,
                        DataConfirmacao = entity.DataConfirmacao,
                        IpConfirmacao = entity.IpConfirmacao,
                    },
                    commandType: CommandType.StoredProcedure,
                    transaction: this._transaction);

                return this.Get(
                    entity.Guid);
            }
            catch
            {
                throw;
            }
        }

        protected override void Dispose(bool disposing)
        {
            // Call base class implementation.
            base.Dispose(disposing);
        }

        public Task<IEnumerable<MatriculaEspelhoPontoEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<MatriculaEspelhoPontoEntity> GetAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public PagedResult<MatriculaEspelhoPontoEntity> GetAllPaged(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<MatriculaEspelhoPontoEntity>> GetAllPagedAsync(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Single mapping for the Timesheet. The order of types and splitOn follows the order of the
        /// columns in the procedures: Timesheet, Registration, Employee, Employer, Timesheet Calculation, Calculation, and Punch.
        /// </summary>
        /// <param name="procedure">Stored procedure that returns the columns in this order.</param>
        /// <param name="param">Stored procedure parameters.</param>
        /// <returns>One Timesheet per record, with deduplicated Calculations and Punches.</returns>
        private IEnumerable<MatriculaEspelhoPontoEntity> LoadEspelhosPonto(string procedure, object? param = null)
        {
            var espelhosPonto = new Dictionary<Guid, MatriculaEspelhoPontoEntity>();

            this._connection.Query<MatriculaEspelhoPontoEntity, MatriculaEntity, PessoaFisicaEntity, PessoaJuridicaEntity, MatriculaEspelhoPontoCalculoEntity, CalculoEntity, MatriculaEspelhoPontoMarcacaoEntity, MatriculaEspelhoPontoEntity>(
                procedure,
                map: (mapEspelhoPonto, mapMatricula, mapPessoaFisica, mapPessoaJuridica, mapEspelhoPontoCalculo, mapCalculo, mapMarcacao) =>
                {
                    if (!espelhosPonto.TryGetValue(mapEspelhoPonto.Guid, out var current))
                    {
                        mapMatricula.Colaborador = mapPessoaFisica;
                        mapMatricula.Empregador = mapPessoaJuridica;

                        current = mapEspelhoPonto;
                        current.Matricula = mapMatricula;
                        current.MatriculaEspelhoPontoCalculos = new List<MatriculaEspelhoPontoCalculoEntity>();
                        current.MatriculaEspelhoPontoMarcacoes = new List<MatriculaEspelhoPontoMarcacaoEntity>();

                        espelhosPonto.Add(
                            current.Guid,
                            current);
                    }

                    //  O join repete cada Cálculo para cada Marcação. A comparação precisa ser pelo Guid:
                    //  o Dapper cria um objeto novo por linha e Contains() compararia referências.
                    if (mapEspelhoPontoCalculo != null &&
                        !current.MatriculaEspelhoPontoCalculos.Any(
                            mepc => mepc.Guid == mapEspelhoPontoCalculo.Guid))
                    {
                        mapEspelhoPontoCalculo.Calculo = mapCalculo;

                        current.MatriculaEspelhoPontoCalculos.Add(
                            mapEspelhoPontoCalculo);
                    }

                    if (mapMarcacao != null &&
                        !current.MatriculaEspelhoPontoMarcacoes.Any(
                            mepm => mepm.Guid == mapMarcacao.Guid))
                        current.MatriculaEspelhoPontoMarcacoes.Add(
                            mapMarcacao);

                    return current;
                },
                param: param,
                splitOn: "GUID,GUID,GUID,GUID,ID,GUID",
                transaction: this._transaction,
                commandType: CommandType.StoredProcedure);

            return espelhosPonto.Values;
        }
    }
}