namespace ARVTech.DataAccess.Service.TabFoot
{
    using ARVTech.DataAccess.Contracts.TabFoot.Requests;
    using ARVTech.DataAccess.Contracts.TabFoot.Responses;
    using ARVTech.DataAccess.Domain.Entities.TabFoot;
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

                if (connection.RepositoriesTabFoot.CompeticaoRepository.Get(id) == null)
                    return null;    //  O Dispose desfaz a transação, que ainda não alterou nada.

                var entity = this._mapper.Map<CompeticaoEntity>(request);

                entity = connection.RepositoriesTabFoot.CompeticaoRepository.Update(id, entity);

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

        public void Delete(Guid id)
        {
            var connection = this._unitOfWork.Create();

            try
            {
                connection.BeginTransaction();

                //if (connection.RepositoriesTabFoot.CompeticaoRepository.Get(id) == null)
                //        return;   //  O Dispose desfaz a transação, que ainda não alterou nada.

                connection.RepositoriesTabFoot.CompeticaoRepository.Delete(id);

                connection.CommitTransaction();

                //return true;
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
    }
}