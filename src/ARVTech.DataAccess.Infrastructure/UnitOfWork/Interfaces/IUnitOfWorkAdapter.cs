namespace ARVTech.DataAccess.Infrastructure.UnitOfWork.Interfaces
{
    using System;

    public interface IUnitOfWorkAdapter : IDisposable
    {
        IUnitOfWorkRepositoryDestin RepositoriesDestin { get; }

        IUnitOfWorkRepositoryPayCheck RepositoriesPayCheck { get; }

        IUnitOfWorkRepositoryTabFoot RepositoriesTabFoot { get; }

        bool HasActiveTransaction { get; }

        void BeginTransaction();

        void CommitTransaction();

        void Rollback();
    }
}