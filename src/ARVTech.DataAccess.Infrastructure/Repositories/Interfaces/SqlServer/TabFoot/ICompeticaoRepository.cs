namespace ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.TabFoot
{
    using ARVTech.DataAccess.Domain.Common;
    using ARVTech.DataAccess.Domain.Entities.TabFoot;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.Actions;
    using System;
    using System.Collections.Generic;

    public interface ICompeticaoRepository : ICreateRepository<CompeticaoEntity>, IUpdateRepository<CompeticaoEntity, Guid, CompeticaoEntity>, IDeleteRepository<Guid>
    {
        /// <returns>The matching record, or <c>null</c> when it does not exist.</returns>
        CompeticaoEntity? Get(Guid id);

        IEnumerable<CompeticaoEntity> GetAll();

        PagedResult<CompeticaoEntity> GetPaged(CustomFiltersQueries<CompeticaoEntity> customFiltersQueries);
    }
}