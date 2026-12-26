namespace ARVTech.DataAccess.Service.TabFoot
{
    using ARVTech.DataAccess.Contracts.TabFoot.FiltersRequests;
    using ARVTech.DataAccess.Contracts.TabFoot.Orders;
    using ARVTech.DataAccess.Contracts.TabFoot.Requests;
    using ARVTech.DataAccess.Contracts.TabFoot.Responses;
    using ARVTech.DataAccess.Domain.Common;
    using ARVTech.DataAccess.Domain.Entities.TabFoot;
    using ARVTech.DataAccess.Domain.Enums;
    using ARVTech.DataAccess.Infrastructure.UnitOfWork.Interfaces;
    using ARVTech.DataAccess.Service.TabFoot.Interfaces;
    using AutoMapper;

    public class CompeticaoService : BaseService, ICompeticaoService
    {
        public CompeticaoService(IUnitOfWork unitOfWork, IMapper mapper) :
            base(unitOfWork, mapper)
        { }

        public IEnumerable<CompeticaoResponse> GetAll()
        {
            using (var connection = this._unitOfWork.Create())
            {
                var entities = connection.RepositoriesTabFoot.CompeticaoRepository.GetAll();

                return this._mapper.Map<IEnumerable<CompeticaoResponse>>(entities);
            }
        }

        public CompeticaoResponse? Get(Guid id)
        {
            using (var connection = this._unitOfWork.Create())
            {
                var entity = connection.RepositoriesTabFoot.CompeticaoRepository.Get(id);

                return this._mapper.Map<CompeticaoResponse?>(entity);
            }
        }

        public CompeticaoResponse Create(CompeticaoRequest request)
        {
            var connection = this._unitOfWork.Create();

            try
            {
                connection.BeginTransaction();

                var entity = this._mapper.Map<CompeticaoEntity>(request);

                entity.Id = Guid.NewGuid();

                entity = connection.RepositoriesTabFoot.CompeticaoRepository.Create(entity);

                connection.CommitTransaction();

                return this._mapper.Map<CompeticaoResponse>(entity);
            }
            catch
            {
                connection.Rollback();

                throw;
            }
            finally
            {
                connection.Dispose();
            }
        }

        public CompeticaoResponse? Update(Guid id, CompeticaoRequest request)
        {
            var connection = this._unitOfWork.Create();

            try
            {
                connection.BeginTransaction();

                var entity = connection.RepositoriesTabFoot.CompeticaoRepository.Get(id);

                if (entity is null)
                    return null;    //  O Dispose desfaz a transação, que ainda não alterou nada.

                entity = this._mapper.Map<CompeticaoEntity>(request);

                entity = connection.RepositoriesTabFoot.CompeticaoRepository.Update(id,
                    entity);

                connection.CommitTransaction();

                return this._mapper.Map<CompeticaoResponse>(entity);
            }
            catch
            {
                connection.Rollback();

                throw;
            }
            finally
            {
                connection.Dispose();
            }
        }

        public bool Delete(Guid id)
        {
            var connection = this._unitOfWork.Create();

            try
            {
                connection.BeginTransaction();

                var entity = connection.RepositoriesTabFoot.CompeticaoRepository.Get(id);

                if (entity is null)
                    return false;   //  O Dispose desfaz a transação, que ainda não alterou nada.

                connection.RepositoriesTabFoot.CompeticaoRepository.Delete(id);

                connection.CommitTransaction();

                return true;
            }
            catch
            {
                connection.Rollback();

                throw;
            }
            finally
            {
                connection.Dispose();
            }
        }

        public PagedResult<CompeticaoResponse> GetPaged(CompeticaoFilterRequest competicaoFilterRequest)
        {
            ArgumentNullException.ThrowIfNull(competicaoFilterRequest);

            var customFilterQuery = CreateCustomFilterQuery(competicaoFilterRequest);

            using (var connection = this._unitOfWork.Create())
            {
                var page = connection.RepositoriesTabFoot.CompeticaoRepository.GetPaged(customFilterQuery);

                return new PagedResult<CompeticaoResponse>
                {
                    Data = this._mapper.Map<IEnumerable<CompeticaoResponse>>(page.Data),
                    PageNumber = page.PageNumber,
                    PageSize = page.PageSize,
                    TotalRecords = page.TotalRecords,
                };
            }
        }

        private static CustomFiltersQueries<CompeticaoEntity> CreateCustomFilterQuery(CompeticaoFilterRequest competicaoFilterRequest)
        {
            var customFilterQuery = new CustomFiltersQueries<CompeticaoEntity>
            {
                PageNumber = competicaoFilterRequest.PageNumber,
                PageSize = competicaoFilterRequest.PageSize,
            };

            if (!string.IsNullOrWhiteSpace(competicaoFilterRequest.Descricao))
                customFilterQuery.Where(c => c.Descricao,
                    FilterQueryOperator.Contains,
                    competicaoFilterRequest.Descricao.Trim());

            //  Dentro do período, mesmo que em parte: termina depois do início dele e começa antes do fim.
            if (competicaoFilterRequest.DataInicio.HasValue)
                customFilterQuery.Where(c => c.DataTermino,
                    FilterQueryOperator.GreaterThanOrEqual,
                    competicaoFilterRequest.DataInicio.Value);

            if (competicaoFilterRequest.DataTermino.HasValue)
                customFilterQuery.Where(c => c.DataInicio,
                    FilterQueryOperator.LessThanOrEqual,
                    competicaoFilterRequest.DataTermino.Value);

            switch (competicaoFilterRequest.OrderBy)
            {
                case CompeticaoOrder.DataInicio:
                    customFilterQuery.OrderBy(c => c.DataInicio,
                        competicaoFilterRequest.Descending);

                    break;
                case CompeticaoOrder.DataTermino:
                    customFilterQuery.OrderBy(c => c.DataTermino,
                        competicaoFilterRequest.Descending);

                    break;
                case CompeticaoOrder.Descricao:
                    customFilterQuery.OrderBy(c => c.Descricao,
                        competicaoFilterRequest.Descending);

                    break;
                default:
                    break;
            }

            return customFilterQuery;
        }
    }
}