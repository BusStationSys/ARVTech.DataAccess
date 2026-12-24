namespace ARVTech.DataAccess.Infrastructure.UnitOfWork.SqlServer
{
    using System;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.TabFoot;
    using ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.TabFoot;
    using ARVTech.DataAccess.Infrastructure.UnitOfWork.Interfaces;

    /// <summary>
    /// Repositories for the TabFoot database. Each repository is created on first use
    /// and reused until the end of the unit of work, including across transactions.
    /// </summary>
    public sealed class UnitOfWorkSqlServerRepositoryTabFoot : IUnitOfWorkRepositoryTabFoot
    {
        private readonly IDbSession _dbSession;

        private ICompeticaoRepository? _competicaoRepository;

        public UnitOfWorkSqlServerRepositoryTabFoot(IDbSession dbSession)
        {
            ArgumentNullException.ThrowIfNull(dbSession);

            this._dbSession = dbSession;
        }

        public ICompeticaoRepository CompeticaoRepository
        {
            get
            {
                if (this._competicaoRepository == null)
                    this._competicaoRepository = new CompeticaoRepository(this._dbSession);

                return this._competicaoRepository;
            }
        }
    }
}