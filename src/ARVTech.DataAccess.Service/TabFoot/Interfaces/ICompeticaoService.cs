 namespace ARVTech.DataAccess.Service.TabFoot.Interfaces
{
    using ARVTech.DataAccess.Contracts.TabFoot.FiltersRequests;
    using ARVTech.DataAccess.Contracts.TabFoot.Requests;
    using ARVTech.DataAccess.Contracts.TabFoot.Responses;
    using ARVTech.DataAccess.Domain.Common;

    public interface ICompeticaoService
    {
        IEnumerable<CompeticaoResponse> GetAll();

        /// <returns>The record, or <c>null</c> when it does not exist.</returns>
        CompeticaoResponse? Get(Guid id);

        CompeticaoResponse Create(CompeticaoRequest request);

        /// <returns>The updated record, or <c>null</c> when it does not exist.</returns>
        CompeticaoResponse? Update(Guid id, CompeticaoRequest request);

        /// <returns><c>false</c> when the record does not exist.</returns>
        void Delete(Guid id);

        PagedResult<CompeticaoResponse> GetPaged(CompeticaoFilterRequest competicaoFilterRequest);
    }
}