namespace ARVTech.DataAccess.Infrastructure.UnitOfWork.Interfaces
{
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.TabFoot;

    public interface IUnitOfWorkRepositoryTabFoot
    {
        ICompeticaoRepository CompeticaoRepository { get; }
    }
}