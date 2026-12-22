namespace ARVTech.DataAccess.Infrastructure.UnitOfWork.Interfaces
{
    using System;
    using System.Data;

    public interface IUnitOfWorkAdapter : IDisposable
    {
        IUnitOfWorkRepositoryDestin RepositoriesDestin { get; }

        IUnitOfWorkRepositoryPayCheck RepositoriesPayCheck { get; }

        bool HasActiveTransaction { get; }

        void BeginTransaction();

        void CommitTransaction();

        void Rollback();
    }
}