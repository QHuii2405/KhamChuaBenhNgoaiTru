using System;
using System.Threading.Tasks;

namespace QL_KCB.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Entities.BenhNhan> BenhNhanRepository { get; }
        
        // Generic repository access for all entities
        IRepository<T> Repository<T>() where T : class;

        Task<int> SaveChangesAsync();
    }
}
