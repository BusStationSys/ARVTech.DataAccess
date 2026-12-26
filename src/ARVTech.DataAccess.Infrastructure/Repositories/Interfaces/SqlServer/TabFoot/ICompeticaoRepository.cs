namespace ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.TabFoot
{
    using System;
    using ARVTech.DataAccess.Domain.Common;
    using ARVTech.DataAccess.Domain.Entities.TabFoot;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.Actions;

    public interface ICompeticaoRepository : ICreateRepository<CompeticaoEntity>, IUpdateRepository<CompeticaoEntity, Guid, CompeticaoEntity>, IDeleteRepository<Guid>
    {
        /// <returns>The matching record, or <c>null</c> when it does not exist.</returns>
        CompeticaoEntity? Get(Guid id);

        PagedResult<CompeticaoEntity> GetPaged(CustomFiltersQueries<CompeticaoEntity> customFiltersQueries);
    }
}