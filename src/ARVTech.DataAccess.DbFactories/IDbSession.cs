namespace ARVTech.DataAccess.DbFactories
{
    using Microsoft.Data.SqlClient;

    /// <summary>
    /// Current connection and transaction of a unit of work.
    /// </summary>
    /// <remarks>
    /// Implemented by the Unit of Work and consumed by repositories and queries, which read these
    /// properties on each command. This ensures they all see the latest BeginTransaction, CommitTransaction,
    /// and Rollback without needing to be recreated.
    /// Located in this project because it is the lowest layer, referenced by both CQRS and Infrastructure.
    /// </remarks>
    public interface IDbSession
    {
        /// <summary>
        /// Open connection of the unit of work. It is opened on first use.
        /// </summary>
        SqlConnection Connection { get; }

        /// <summary>
        /// Active transaction, or <c>null</c> when there is no transaction.
        /// </summary>
        SqlTransaction? Transaction { get; }
    }
}