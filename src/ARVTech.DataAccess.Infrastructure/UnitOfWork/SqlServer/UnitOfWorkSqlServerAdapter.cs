namespace ARVTech.DataAccess.Infrastructure.UnitOfWork.SqlServer
{
    using System;
    using System.Data;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Infrastructure.UnitOfWork.Interfaces;
    using Microsoft.Data.SqlClient;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Unidade de trabalho para SQL Server: dona da conexão e da transação.
    /// </summary>
    /// <remarks>
    /// Não é thread-safe: cada operação de serviço cria a sua instância com <c>IUnitOfWork.Create()</c>.
    /// </remarks>
    public sealed class UnitOfWorkSqlServerAdapter : IUnitOfWorkAdapter, IDbSession
    {
        private enum BancoDados
        {
            Desconhecido,

            Destin,

            PayCheck,

            TabFoot
        }

        private readonly BancoDados _bancoDados;

        private readonly string _nomeBancoDados;

        private readonly string _connectionString;

        private SqlConnection? _connection;

        private SqlTransaction? _transaction;

        private UnitOfWorkSqlServerRepositoryDestin? _repositoriesDestin;

        private UnitOfWorkSqlServerRepositoryPayCheck? _repositoriesPayCheck;

        private UnitOfWorkSqlServerRepositoryTabFoot? _repositoriesTabFoot;

        private bool _disposed;

        public UnitOfWorkSqlServerAdapter(IConfiguration configuration, int? connectionTimeout = null, string applicationName = "")
        {
            ArgumentNullException.ThrowIfNull(configuration);

            var builder = BuildConnectionString(configuration);

            if (connectionTimeout.HasValue)
                builder.ConnectTimeout = connectionTimeout.Value;

            if (!string.IsNullOrWhiteSpace(applicationName))
                builder.ApplicationName = applicationName;

            this._connectionString = builder.ConnectionString;

            this._nomeBancoDados = builder.InitialCatalog;
            this._bancoDados = this.GetDatabase(this._nomeBancoDados);
        }

        private BancoDados GetDatabase(string nomeBancoDados)
        {
            if (nomeBancoDados.Contains("DESTIN",
                StringComparison.OrdinalIgnoreCase))
                return BancoDados.Destin;

            if (nomeBancoDados.Contains("PAYCHECK",
                StringComparison.OrdinalIgnoreCase))
                return BancoDados.PayCheck;

            if (nomeBancoDados.Contains("TABFOOT",
                StringComparison.OrdinalIgnoreCase))
                return BancoDados.TabFoot;

            return BancoDados.Desconhecido;
        }

        private void ThrowIfDatabaseDifferent(BancoDados bancoDados)
        {
            this.ThrowIfDisposed();

            if (this._bancoDados != bancoDados)
                throw new InvalidOperationException(
                    $"Esta operação exige o banco {bancoDados}, mas a conexão aponta para '{this._nomeBancoDados}'. " +
                    "Verifique ConnectionStrings:SqlServer.");
        }

        #region IDbSession (usado pelos repositórios e pelas queries)

        SqlConnection IDbSession.Connection => this.GetOpenConnection();

        SqlTransaction? IDbSession.Transaction
        {
            get
            {
                //  Connection fica null quando o SQL Server encerra a transação (deadlock, por exemplo).
                //  Sem esta checagem, o próximo comando seria gravado fora da transação, sem avisar.
                if (this._transaction != null &&
                    this._transaction.Connection == null)
                    throw new InvalidOperationException("A transação foi encerrada pelo servidor. Refaça a operação.");

                return this._transaction;
            }
        }

        #endregion

        public bool HasActiveTransaction => this._transaction is not null;

        public IUnitOfWorkRepositoryDestin RepositoriesDestin
        {
            get
            {
                this.ThrowIfDatabaseDifferent(BancoDados.Destin);

                return this._repositoriesDestin ??= new UnitOfWorkSqlServerRepositoryDestin(this);
            }
        }

        public IUnitOfWorkRepositoryPayCheck RepositoriesPayCheck
        {
            get
            {
                this.ThrowIfDatabaseDifferent(BancoDados.PayCheck);

                return this._repositoriesPayCheck ??= new UnitOfWorkSqlServerRepositoryPayCheck(this);
            }
        }

        public IUnitOfWorkRepositoryTabFoot RepositoriesTabFoot
        {
            get
            {
                this.ThrowIfDatabaseDifferent(BancoDados.TabFoot);

                return this._repositoriesTabFoot ??= new UnitOfWorkSqlServerRepositoryTabFoot(this);
            }
        }

        public void BeginTransaction()
        {
            this.ThrowIfDisposed();

            if (this._transaction is not null)
                throw new InvalidOperationException("Já existe uma transação ativa. Realize o Commit ou Rollback antes de iniciar uma nova.");

            this._transaction = this.GetOpenConnection().BeginTransaction();
        }

        public void CommitTransaction()
        {
            this.ThrowIfDisposed();

            if (this._transaction is null)
                throw new InvalidOperationException("Nenhuma transação ativa para commitar.");

            try
            {
                this._transaction.Commit();
            }
            catch
            {
                //  O Commit falhou: desfaz o que ainda for possível e relança o erro original.
                this.TryRollback();

                throw;
            }
            finally
            {
                this.ReleaseTransaction();
            }
        }

        public void Rollback()
        {
            //  Idempotente: pode ser chamado no catch do serviço sem verificar antes se há transação.
            if (this._transaction is null)
                return;

            try
            {
                this.TryRollback();
            }
            finally
            {
                this.ReleaseTransaction();
            }
        }

        public void Dispose()
        {
            if (this._disposed)
                return;

            //  Transação ainda aberta significa que não houve Commit: reverte explicitamente.
            if (this._transaction is not null)
            {
                this.TryRollback();
                this.ReleaseTransaction();
            }

            this._repositoriesDestin = null;
            this._repositoriesPayCheck = null;
            this._repositoriesTabFoot = null;

            this._connection?.Dispose();    //  Close() é chamado internamente.
            this._connection = null;

            this._disposed = true;
        }

        private static SqlConnectionStringBuilder BuildConnectionString(IConfiguration configuration)
        {
            //  ConnectionStrings:SqlServer — User Secrets em desenvolvimento ou a variável
            //  de ambiente ConnectionStrings__SqlServer no servidor. Nunca no appsettings.json.
            var connectionString = configuration.GetConnectionString("SqlServer");

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Configuração obrigatória ausente: ConnectionStrings:SqlServer.");

            return new SqlConnectionStringBuilder(connectionString);
        }

        private SqlConnection GetOpenConnection()
        {
            this.ThrowIfDisposed();

            if (this._connection is not null &&
                this._connection.State != ConnectionState.Open &&
                this._transaction is not null)
                //  Reabrir aqui criaria uma conexão nova, fora da transação em andamento.
                throw new InvalidOperationException("A conexão com o banco foi perdida durante a transação.");

            if (this._connection is null ||
                this._connection.State == ConnectionState.Broken)
            {
                this._connection?.Dispose();
                this._connection = new SqlConnection(this._connectionString);
            }

            if (this._connection.State == ConnectionState.Closed)
                this._connection.Open();

            return this._connection;
        }

        private void TryRollback()
        {
            try
            {
                this._transaction?.Rollback();
            }
            catch (Exception exception) when (exception is InvalidOperationException or SqlException)
            {
                //  A conexão caiu ou o servidor já encerrou a transação. Fechar a conexão garante que nada
                //  fique pendente no banco, e não relançar preserva o erro que levou ao Rollback.
                this._connection?.Close();
            }
        }

        private void ReleaseTransaction()
        {
            this._transaction?.Dispose();
            this._transaction = null;
        }

        private void ThrowIfDisposed()
        {
            ObjectDisposedException.ThrowIf(this._disposed, this);
        }
    }
}