namespace ARVTech.DataAccess.CQRS.Queries.TabFoot
{
    using ARVTech.DataAccess.DbFactories;

    public class CompeticaoQuery : BaseQuery
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbSession">Current connection and transaction of the Unit of Work.</param>
        public CompeticaoQuery(IDbSession dbSession) :
            base(dbSession)
        { }

        public override string CommandTextGetAll()
        {
            return "UspObterCompeticoes";
        }

        public override string CommandTextGetById()
        {
            return "UspObterCompeticaoPorId";
        }

        public override string CommandTextGetCustom(string where = "", string orderBy = "", uint? pageNumber = null, uint? pageSize = null)
        {
            return "UspObterCompeticoes";
        }
    }
}