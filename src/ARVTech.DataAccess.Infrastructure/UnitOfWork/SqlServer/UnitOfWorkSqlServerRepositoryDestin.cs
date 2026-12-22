namespace ARVTech.DataAccess.Infrastructure.UnitOfWork.SqlServer
{
    using System;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.Destin;
    using ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.Destin;
    using ARVTech.DataAccess.Infrastructure.UnitOfWork.Interfaces;

    public class UnitOfWorkSqlServerRepositoryDestin : IUnitOfWorkRepositoryDestin
    {
        private readonly IDbSession _dbSession;

        private bool _disposedValue;

        public IConcursoRepository ConcursoRepository { get; private set; }

        public IModalidadeRepository ModalidadeRepository { get; private set; }

        public UnitOfWorkSqlServerRepositoryDestin(IDbSession dbSession)
        {
            this._dbSession = dbSession ?? throw new ArgumentNullException(nameof(dbSession));

            this.ConcursoRepository = new ConcursoRepository(dbSession);

            this.ModalidadeRepository = new ModalidadeRepository(dbSession);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!this._disposedValue)
            {
                if (disposing)
                {
                    (this.ConcursoRepository as IDisposable)?.Dispose();

                    this.ConcursoRepository = null;

                    (this.ModalidadeRepository as IDisposable)?.Dispose();

                    this.ModalidadeRepository = null;
                }

                this._disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}